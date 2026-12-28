// Дэкодэр Oodle Kraken і праўка назвы мовы ў меню. Уласны код, MIT. C# 5 (Windows PowerShell 5.1).
using System; using System.Collections.Generic; using System.IO; using System.Text;
public static class MenuName {
  class Bad : Exception { public Bad(string s) : base(s) {} }
  static void A(bool c, string m) { if (!c) throw new Bad(m); }
  class BR { // біты ад старэйшага; rev — байты з канца
    byte[] d; public long p;
    public BR(byte[] b, int a, int e, bool rev) { d = new byte[e - a]; Array.Copy(b, a, d, 0, e - a); if (rev) Array.Reverse(d); }
    public uint Peek(int n) { if (n == 0) return 0; int q = (int)(p >> 3); ulong w = 0; for (int i = 0; i < 8; i++) w = w << 8 | (q + i < d.Length ? d[q + i] : (byte)0); return (uint)((w >> (64 - (int)(p & 7) - n)) & ((1UL << n) - 1)); }
    public int Get(int n) { uint v = Peek(n); p += n; return (int)v; }
    public int Clz() { uint v = Peek(32); A(v != 0, "clz"); int c = 0; while ((v & 0x80000000) == 0) { v <<= 1; c++; } return c; }
    public int By() { return (int)((p + 7) >> 3); }
  }
  class LR { // біты ад малодшага
    byte[] d; int p; ulong acc; int nb; bool rev; int lo, hi;
    public LR(byte[] b, int a, int e, bool r) { d = b; lo = a; hi = e; rev = r; p = r ? e - 1 : a; }
    public int Peek(int n) { while (nb < n) { byte x = 0; if (rev ? p >= lo : p < hi) x = d[p]; p += rev ? -1 : 1; acc |= (ulong)x << nb; nb += 8; } return (int)(acc & ((1UL << n) - 1)); }
    public int Get(int n) { int v = Peek(n); acc >>= n; nb -= n; return v; }
    public void Skip(int n) { acc >>= n; nb -= n; }
  }
  static int Bsr(int x) { int r = -1; while (x > 0) { x >>= 1; r++; } return r; }
  static int ZZ(int v) { return -(v & 1) ^ (v >> 1); }
  static int Fluff(BR br, int num) {
    if (num == 256) return 0; int x = Math.Min(257 - num, num) * 2, y = Bsr(x - 1) + 1, v = (int)br.Peek(y), z = (1 << y) - x;
    if (v >> 1 >= z) { br.p += y; return v - z; } br.p += y - 1; return v >> 1;
  }
  static int[] Rice(BR br, int n) { var o = new int[n]; for (int i = 0; i < n; i++) { int c = 0; while (br.Get(1) == 0) { c++; A(c < 300, "rice"); } o[i] = c; } return o; }
  static List<int[]> Ranges(BR br, int num, int P, int[] all, int bs) {
    int i = bs, si = 0, used = 0; var o = new List<int[]>();
    if ((P & 1) != 0) { int v = all[i++]; A(v < 8, "rng"); si = br.Get(v + 1) + (1 << (v + 1)) - 1; }
    for (int k = 0; k < P >> 1; k++) { int v = all[i]; int n = br.Get(v) + (1 << v); v = all[i + 1]; int sp = br.Get(v + 1) + (1 << (v + 1)) - 1; i += 2; o.Add(new[] { si, n }); used += n; si += n + sp; }
    A(si < 256 && used < num && si + num - used <= 256, "rng2"); o.Add(new[] { si, num - used }); return o;
  }
  static void Core(byte[] b, int a, int m, int e, int n, int[] lut, byte[] r, int at) {
    var s = new[] { new LR(b, a, m, false), new LR(b, m, e, true), new LR(b, m, e, false) };
    for (int i = 0; i < n; i++) { var q = s[i % 3]; int x = lut[q.Peek(11)]; q.Skip(x >> 8); r[at + i] = (byte)x; }
  }
  static int U(byte[] b, int p, int k) { int v = 0; for (int i = 0; i < k; i++) v |= b[p + i] << (8 * i); return v; }
  static byte[] Huff(byte[] b, int a, int e, int n, int typ) {
    var br = new BR(b, a, e, false); var L = new List<int[]>();
    if (br.Get(1) == 0) {
      if (br.Get(1) == 1) {
        int sym = 0, avg = 32, fb = br.Get(2), skip = br.Get(1);
        while (true) {
          if (skip == 0) sym += br.Get(2 * (br.Clz() + 1)) - 1; skip = 0; if (sym >= 256) break;
          int c = br.Get(2 * (br.Clz() + 1)) - 1; A(sym + c <= 256, "huff");
          for (int i = 0; i < c; i++) { int lz = br.Clz(); int v = br.Get(lz + fb + 1) + ((lz - 1) << fb); int cl = ZZ(v) + ((avg + 2) >> 2); A(cl >= 1 && cl <= 11, "len"); avg = cl + ((3 * avg + 2) >> 2); L.Add(new[] { cl, sym }); sym++; }
          if (sym == 256) break;
        }
        A(sym == 256, "sym");
      } else {
        int c = br.Get(8); A(c != 0, "c0");
        if (c == 1) L.Add(new[] { 0, br.Get(8) });
        else { int cb = br.Get(3); A(cb <= 4, "cb"); for (int i = 0; i < c; i++) { int s = br.Get(8); L.Add(new[] { br.Get(cb) + 1, s }); } }
      }
    } else {
      A(br.Get(1) == 0, "new"); int fb = br.Get(2), num = br.Get(8) + 1, fl = Fluff(br, num); var cl = Rice(br, num + fl); int run = 0x1e; var ls = new int[num]; var ex = new int[num];
      for (int i = 0; i < num; i++) ex[i] = br.Get(fb);
      for (int i = 0; i < num; i++) { int v = ZZ(cl[i] << fb | ex[i]); ls[i] = v + (run >> 2) + 1; run += v; }
      int it = 0; foreach (var g in Ranges(br, num, fl, cl, num)) for (int k = 0; k < g[1]; k++) L.Add(new[] { ls[it++], g[0] + k });
    }
    a += br.By(); var r = new byte[n];
    if (L.Count == 1) { for (int i = 0; i < n; i++) r[i] = (byte)L[0][1]; return r; }
    var lut = new int[2048]; int t = 0;
    for (int l = 1; l < 12; l++) foreach (var x in L) if (x[0] == l) for (int k = 0; k < 1 << (11 - l); k++) { A(t < 2048, "tab"); int v = 0; for (int q = 0; q < 11; q++) if ((t >> q & 1) != 0) v |= 1 << (10 - q); lut[v] = l << 8 | x[1]; t++; }
    A(t == 2048, "tab2");
    if (typ == 1) { Core(b, a + 2, a + 2 + U(b, a, 2), e, n, lut, r, 0); return r; }
    int h = (n + 1) >> 1, m = a + 3 + U(b, a, 3); a += 3; int sl = U(b, a, 2); a += 2; int sr = U(b, m, 2);
    Core(b, a, a + sl, m, h, lut, r, 0); Core(b, m + 2, m + 2 + sr, e, n - h, lut, r, h); return r;
  }
  static byte[] Tans(byte[] b, int a, int e, int n) {
    var br = new BR(b, a, e, false); A(br.Get(1) == 0, "tans"); int LB = br.Get(2) + 8, L = 1 << LB; var S1 = new List<int>(); var S2 = new List<int[]>();
    if (br.Get(1) == 1) {
      int Q = br.Get(3), num = br.Get(8) + 1, fl = Fluff(br, num); var rc = Rice(br, num + fl); var rg = Ranges(br, num, fl, rc, num); int it = 0, avg = 6, tot = 0;
      foreach (var g in rg) for (int k = 0; k < g[1]; k++) {
        int x = Q + rc[it++], v = br.Get(x) + (1 << x) - (1 << Q), q = avg >> 2, lim = 2 * q; if (v <= lim) v = q + ZZ(v); lim = Math.Min(lim, v); v++; avg += lim - q; tot += v;
        if (v == 1) S1.Add(g[0] + k); else S2.Add(new[] { g[0] + k, v });
      }
      A(tot == L, "tot");
    } else {
      int c = br.Get(3) + 1, md = br.Get(Bsr(LB) + 1), wt = 0, tot = 0;
      for (int i = 0; i < c; i++) { int s = br.Get(8); wt += br.Get(md); tot += wt; if (wt == 1) S1.Add(s); else S2.Add(new[] { s, wt }); }
      S2.Add(new[] { br.Get(8), L - tot }); S1.Sort(); S2.Sort((x, y) => x[0].CompareTo(y[0]));
    }
    a += br.By(); int sl = L - S1.Count, sa = sl >> 2; var P = new int[5]; for (int j = 0; j < 4; j++) P[j + 1] = P[j] + sa + ((sl & 3) > j ? 1 : 0);
    var T = new int[L][]; for (int i = 0; i < S1.Count; i++) T[sl + i] = new[] { S1[i], LB, 0 };
    int ws = 0;
    foreach (var g in S2) {
      int s = g[0], wt = g[1];
      if (wt > 4) {
        int sb = Bsr(wt), Z = LB - sb, w = (L - 1) & (wt << Z), X = (1 << (sb + 1)) - wt;
        for (int j = 0; j < 4; j++) { int Y = (wt + ((ws - j - 1) & 3)) >> 2; for (int k = 0; k < Y; k++) { if (X == 0) { Z--; w = 0; X = 1 << 30; } T[P[j]++] = new[] { s, Z, w }; w += 1 << Z; X--; } }
      } else {
        int bt = ((1 << wt) - 1) << (ws & 3); bt |= bt >> 4; bt &= 15; int ww = wt;
        for (int i = 0; i < 4; i++) if ((bt >> i & 1) != 0) { int Z = LB - Bsr(ww); T[P[i]++] = new[] { s, Z, (L - 1) & (ww << Z) }; ww++; }
      }
      ws += wt;
    }
    var F = new LR(b, a, e, false); var G = new LR(b, a, e, true); var st = new int[5]; for (int i = 0; i < 5; i++) st[i] = (i & 1) == 0 ? F.Get(LB) : G.Get(LB);
    var o = new byte[n]; bool fw = true; int z = 0;
    for (int i = 0; i < n - 5; i++) { var x = T[st[z]]; o[i] = (byte)x[0]; st[z] = (fw ? F : G).Get(x[1]) + x[2]; if (++z == 5) { z = 0; fw = !fw; } }
    for (int i = 0; i < 5; i++) o[n - 5 + i] = (byte)st[i]; return o;
  }
  static byte[] Rle(byte[] b, int a, int e, int n) {
    var o = new byte[n]; if (e - a == 1) { for (int i = 0; i < n; i++) o[i] = b[a]; return o; }
    byte[] c; if (b[a] != 0) { int u; var x = DBytes(b, a, e, out u); c = new byte[x.Length + e - a - u]; x.CopyTo(c, 0); Array.Copy(b, a + u, c, x.Length, e - a - u); } else { c = new byte[e - a - 1]; Array.Copy(b, a + 1, c, 0, c.Length); }
    int p = 0, q = c.Length, w = 0; byte rb = 0;
    while (p < q) {
      int k = c[q - 1], cp = 0, rl = 0;
      if (k == 0 || k >= 0x30) { q--; cp = ~k & 15; rl = k >> 4; }
      else if (k >= 0x10) { int v = (c[q - 2] | k << 8) - 4096; q -= 2; cp = v & 63; rl = v >> 6; }
      else if (k == 1) { rb = c[p++]; q--; }
      else if (k >= 9) { rl = ((c[q - 2] | k << 8) - 0x8ff) * 128; q -= 2; }
      else { cp = ((c[q - 2] | k << 8) - 511) * 64; q -= 2; }
      Array.Copy(c, p, o, w, cp); p += cp; w += cp; for (int i = 0; i < rl; i++) o[w++] = rb;
    }
    A(p == q && w == n, "rle"); return o;
  }
  static byte[] DBytes(byte[] b, int a, int e, out int used) {
    int s = b[a], t = s >> 4 & 7, n, h, z;
    if (t == 0) { if (s >= 0x80) { n = (s << 8 | b[a + 1]) & 0xfff; h = 2; } else { n = s << 16 | b[a + 1] << 8 | b[a + 2]; h = 3; } var o = new byte[n]; Array.Copy(b, a + h, o, 0, n); used = h + n; return o; }
    if (s >= 0x80) { int v = b[a] << 16 | b[a + 1] << 8 | b[a + 2]; z = v & 0x3ff; n = z + (v >> 10 & 0x3ff) + 1; h = 3; }
    else { uint v = (uint)b[a + 1] << 24 | (uint)b[a + 2] << 16 | (uint)b[a + 3] << 8 | b[a + 4]; z = (int)(v & 0x3ffff); n = (int)((v >> 18 | (uint)s << 14) & 0x3ffff) + 1; h = 5; }
    int B = a + h, E = B + z; byte[] r;
    if (t == 2 || t == 4) r = Huff(b, B, E, n, t >> 1); else if (t == 1) r = Tans(b, B, E, n); else if (t == 3) r = Rle(b, B, E, n);
    else if (t == 5) { int c = b[B]; A(c < 0x80, "multi"); B++; var m = new MemoryStream(); for (int i = 0; i < c; i++) { int u; var x = DBytes(b, B, E, out u); m.Write(x, 0, x.Length); B += u; } r = m.ToArray(); }
    else throw new Bad("type");
    A(r.Length == n, "size"); used = h + z; return r;
  }
  static void Lz(int mode, byte[] b, int a, int e, int n, byte[] o, ref int w) {
    int bas = w, u; if (bas == 0) { Array.Copy(b, a, o, 0, 8); w = 8; a += 8; }
    var lit = DBytes(b, a, e, out u); a += u; var cmd = DBytes(b, a, e, out u); a += u; int sc = 0; byte[] ex = null, po;
    if ((b[a] & 0x80) != 0) { sc = b[a] - 127; a++; po = DBytes(b, a, e, out u); a += u; if (sc != 1) { ex = DBytes(b, a, e, out u); a += u; } } else { po = DBytes(b, a, e, out u); a += u; }
    var pl = DBytes(b, a, e, out u); a += u; var X = new BR(b, a, e, false); var Y = new BR(b, a, e, true); int z = Y.Clz(); Y.p += z; int nl = Y.Get(z + 1) - 1; var off = new int[po.Length];
    for (int i = 0; i < po.Length; i++) {
      var r = (i & 1) != 0 ? Y : X; int v = po[i], d;
      if (sc == 0) { if (v < 0xf0) { int k = (v >> 4) + 4; d = (((1 << k) | r.Get(k)) << 4) + (v & 15) - 248; } else { int k = v - 0xf0 + 4; d = 8322816 + (((1 << k) | r.Get(k)) << 12); d += r.Get(12); } off[i] = -d; }
      else { d = ((8 + (v & 7)) << (v >> 3)) | r.Get(v >> 3); d = 8 - d; off[i] = sc == 1 ? d : sc * d - (sbyte)ex[i]; }
    }
    var big = new int[nl]; for (int i = 0; i < nl; i++) { var r = (i & 1) != 0 ? Y : X; int k = r.Clz(); r.p += k; big[i] = r.Get(k + 7) - 64; }
    A(X.By() + Y.By() == e - a, "sync"); int ib = 0, il = 0, io = 0, lp = 0; var ln = new int[pl.Length]; for (int i = 0; i < pl.Length; i++) ln[i] = (pl[i] == 255 ? big[ib++] + 255 : pl[i]) + 3;
    int l0 = -8, l1 = -8, l2 = -8;
    for (int i = 0; i <= cmd.Length; i++) {
      int f = i < cmd.Length ? cmd[i] : 0, c = i < cmd.Length ? ((f & 3) == 3 ? ln[il++] : f & 3) : lit.Length - lp;
      for (int j = 0; j < c; j++) { o[w] = mode == 1 ? lit[lp] : (byte)(lit[lp] + o[w + l0]); lp++; w++; }
      if (i == cmd.Length) break;
      int k = f >> 6, d; if (k == 3) { d = off[io++]; l2 = l1; l1 = l0; } else if (k == 2) { d = l2; l2 = l1; l1 = l0; } else if (k == 1) { d = l1; l1 = l0; } else d = l0; l0 = d;
      int m = f >> 2 & 15; m = m != 15 ? m + 2 : 14 + ln[il++]; A(w + d >= 0, "off"); for (int j = 0; j < m; j++) { o[w] = o[w + d]; w++; }
    }
    A(w - bas == n, "lz");
  }
  public static byte[] Block(byte[] b, int n) {
    int p = 0, w = 0; var o = new byte[n];
    while (w < n) {
      A((b[p] & 15) == 12, "hdr"); bool raw = (b[p] >> 6 & 1) != 0; A((b[p + 1] & 127) == 6, "ня Kraken"); bool ck = b[p + 1] >> 7 != 0; p += 2; int q = Math.Min(n - w, 0x40000);
      if (raw) { Array.Copy(b, p, o, w, q); w += q; p += q; continue; }
      int z = (b[p] << 16 | b[p + 1] << 8 | b[p + 2]) & 0x3ffff; if (z == 0x3ffff) { for (int i = 0; i < q; i++) o[w++] = b[p + 3]; p += 4; continue; }
      z++; p += ck ? 6 : 3; int E = p + z; if (z == q) { Array.Copy(b, p, o, w, q); w += q; p = E; continue; }
      int end = w + q;
      while (w < end) {
        int c = Math.Min(end - w, 0x20000), h = b[p] << 16 | b[p + 1] << 8 | b[p + 2];
        if ((h & 0x800000) == 0) { int u; var x = DBytes(b, p, E, out u); A(x.Length == c, "ent"); x.CopyTo(o, w); w += c; p += u; }
        else { p += 3; int u = h & 0x7ffff, m = h >> 19 & 15; if (u < c) Lz(m, b, p, p + u, c, o, ref w); else { Array.Copy(b, p, o, w, c); w += c; } p += u; }
      }
      p = E;
    }
    return o;
  }
  static long BE(byte[] b, long p, int k) { long v = 0; for (int i = 0; i < k; i++) v = v << 8 | b[p + i]; return v; }
  static long LE(byte[] b, long p, int k) { long v = 0; for (int i = k - 1; i >= 0; i--) v = v << 8 | b[p + i]; return v; }
  public static byte[] ReadChunk(string bas, byte[] id) {
    var b = File.ReadAllBytes(bas + ".utoc"); int hs = BitConverter.ToInt32(b, 20), ec = BitConverter.ToInt32(b, 24), bs = BitConverter.ToInt32(b, 44), ph = BitConverter.ToInt32(b, 84), nh = BitConverter.ToInt32(b, 96), i;
    for (i = 0; i < ec; i++) { int k = 0; while (k < 12 && b[hs + 12 * i + k] == id[k]) k++; if (k == 12) break; } A(i < ec, "няма файла меню");
    long ol = hs + 12L * ec, cb = ol + 10L * ec + 4L * ph + 4L * nh, off = BE(b, ol + 10L * i, 5), len = BE(b, ol + 10L * i + 5, 5); A(len > 0 && len < 4000000, "памер"); var o = new MemoryStream();
    using (var f = new FileStream(bas + ".ucas", FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
      for (long k = off / bs; k < (off + len + bs - 1) / bs; k++) { long q = cb + 12 * k; int c = (int)LE(b, q + 5, 3), n = (int)LE(b, q + 8, 3); var d = new byte[(c + 15) & ~15]; f.Position = LE(b, q, 5); int g = 0, x; while (g < d.Length && (x = f.Read(d, g, d.Length - g)) > 0) g += x; var r = b[q + 11] != 0 ? Block(d, n) : d; o.Write(r, 0, n); }
    var res = new byte[len]; Array.Copy(o.ToArray(), off % bs, res, 0, len); return res;
  }
  // Чытае файл меню з гульні, мяняе ў ім назву мовы і запісвае асобны кантэйнер мода. Гульню не зьмяняе.
  public static void Make(string gameContainer, string idHex, string from, string to, string outBase) {
    A(from.Length == to.Length, "даўжыня"); var id = new byte[12]; for (int i = 0; i < 12; i++) id[i] = Convert.ToByte(idHex.Substring(2 * i, 2), 16);
    var b = ReadChunk(gameContainer, id); byte[] x = Encoding.Unicode.GetBytes(from), y = Encoding.Unicode.GetBytes(to); int at = -1, cnt = 0;
    for (int i = 0; i + x.Length <= b.Length; i++) { int k = 0; while (k < x.Length && b[i + k] == x[k]) k++; if (k == x.Length) { at = i; cnt++; } } A(cnt == 1, "назва мовы: " + cnt); y.CopyTo(b, at);
    var src = File.ReadAllBytes(gameContainer + ".utoc"); int hs = BitConverter.ToInt32(src, 20), B = BitConverter.ToInt32(src, 44), nb = (b.Length + B - 1) / B; A(hs == 144 && src[16] >= 1, "фармат"); 
    var t = new MemoryStream(); var h = new byte[hs]; Array.Copy(src, h, hs); Action<int, uint> W = (p, v) => BitConverter.GetBytes(v).CopyTo(h, p);
    W(24, 1); W(28, (uint)nb); W(36, 0); W(40, 32); W(44, (uint)B); W(48, 0); W(52, 1); for (int i = 56; i < 64; i++) h[i] = 255; for (int i = 64; i < 84; i++) h[i] = 0; W(84, 1); for (int i = 88; i < 96; i++) h[i] = 255; W(96, 0);
    t.Write(h, 0, hs); t.Write(id, 0, 12); Action<long, int, bool> N = (v, k, big) => { for (int i = 0; i < k; i++) t.WriteByte((byte)(v >> 8 * (big ? k - 1 - i : i))); };
    N(0, 5, true); N(b.Length, 5, true); N(0xffffffff, 4, false); var u = new MemoryStream();
    for (int k = 0; k < nb; k++) { int c = Math.Min(B, b.Length - k * B); N(u.Length, 5, false); N(c, 3, false); N(c, 3, false); t.WriteByte(0); u.Write(b, k * B, c); while (u.Length % 16 != 0) u.WriteByte(0); }
    t.Write(new byte[24], 0, 24); File.WriteAllBytes(outBase + ".ucas", u.ToArray()); File.WriteAllBytes(outBase + ".utoc", t.ToArray());
  }
}
