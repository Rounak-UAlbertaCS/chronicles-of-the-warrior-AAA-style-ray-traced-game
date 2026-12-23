using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// In the church scene the player build garbles IMGUI text (ghost copies, shifted lines). There, labels are drawn
// glyph by glyph from the font atlas instead; every other scene keeps plain IMGUI labels.
public static class Gx
{
    static bool Glyph => SceneManager.GetActiveScene().name == "KnightChurch";
    public static void Label(Rect r, string s) => Label(r, s, GUI.skin.label);
    public static void Label(Rect r, GUIContent c, GUIStyle st) => Label(r, c.text, st);
    public static void Label(Rect r, string s, GUIStyle st) { if (Glyph) Draw(r, s, st); else GUI.Label(r, s, st); }

    static Material mat;
    struct Run { public string s; public Color c; }
    static void Draw(Rect r, string s, GUIStyle st)
    {
        if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(s)) return;
        var font = st.font ? st.font : GUI.skin.font; if (!font) return;
        int size = st.fontSize > 0 ? st.fontSize : 14; var fs = st.fontStyle; var baseCol = st.normal.textColor * GUI.color;
        var runs = Parse(s, baseCol, st.richText);
        var all = new System.Text.StringBuilder(); foreach (var u in runs) all.Append(u.s);
        font.RequestCharactersInTexture(all.ToString(), size, fs);
        float lineH = size * 1.25f, asc = size * 0.95f;
        var lines = new List<List<KeyValuePair<char, Color>>> { new List<KeyValuePair<char, Color>>() }; var widths = new List<float> { 0f };
        foreach (var u in runs) foreach (var ch in u.s)
        {   if (ch == '\n') { lines.Add(new List<KeyValuePair<char, Color>>()); widths.Add(0f); continue; }
            int li = lines.Count - 1; lines[li].Add(new KeyValuePair<char, Color>(ch, u.c)); widths[li] += font.GetCharacterInfo(ch, out var ci, size, fs) ? ci.advance : size * 0.3f; }
        int h = (int)st.alignment % 3, v = (int)st.alignment / 3; float blockH = lines.Count * lineH;
        float y = v == 0 ? r.y : v == 1 ? r.y + (r.height - blockH) * 0.5f : r.yMax - blockH;
        if (!mat) mat = new Material(font.material);
        mat.mainTexture = font.material.mainTexture; mat.SetPass(0);
        GL.PushMatrix(); GL.LoadPixelMatrix(); GL.Begin(GL.QUADS);
        for (int i = 0; i < lines.Count; i++)
        {   float x = h == 0 ? r.x : h == 1 ? r.x + (r.width - widths[i]) * 0.5f : r.xMax - widths[i]; float baseY = y + i * lineH + asc;
            foreach (var p in lines[i])
            {   if (!font.GetCharacterInfo(p.Key, out var ci, size, fs)) { x += size * 0.3f; continue; }
                GL.Color(p.Value);
                float x0 = x + ci.minX, x1 = x + ci.maxX, y0 = baseY - ci.maxY, y1 = baseY - ci.minY;
                GL.TexCoord(ci.uvTopLeft); GL.Vertex3(x0, y0, 0); GL.TexCoord(ci.uvTopRight); GL.Vertex3(x1, y0, 0);
                GL.TexCoord(ci.uvBottomRight); GL.Vertex3(x1, y1, 0); GL.TexCoord(ci.uvBottomLeft); GL.Vertex3(x0, y1, 0);
                x += ci.advance; } }
        GL.End(); GL.PopMatrix();
    }
    static List<Run> Parse(string s, Color baseCol, bool rich)
    {
        var o = new List<Run>(); if (!rich) { o.Add(new Run { s = s, c = baseCol }); return o; }
        var stack = new Stack<Color>(); var col = baseCol; int i = 0; var sb = new System.Text.StringBuilder();
        while (i < s.Length)
        {   if (s[i] == '<') { int e = s.IndexOf('>', i); if (e > i) { var tag = s.Substring(i + 1, e - i - 1).Trim().ToLowerInvariant();
                    if (tag.StartsWith("color=") || tag == "/color" || tag == "b" || tag == "/b" || tag == "i" || tag == "/i")
                    {   if (sb.Length > 0) { o.Add(new Run { s = sb.ToString(), c = col }); sb.Clear(); }
                        if (tag.StartsWith("color=")) { stack.Push(col); if (ColorUtility.TryParseHtmlString(tag.Substring(6).Trim('"', '\''), out var c2)) col = new Color(c2.r, c2.g, c2.b, c2.a * baseCol.a); }
                        else if (tag == "/color" && stack.Count > 0) col = stack.Pop();
                        i = e + 1; continue; } } }
            sb.Append(s[i]); i++; }
        if (sb.Length > 0) o.Add(new Run { s = sb.ToString(), c = col }); return o;
    }
}
