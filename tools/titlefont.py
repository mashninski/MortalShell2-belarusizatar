"""titlefont.py крыніца.ttf вынік.ttf ТАЎШЧЫНЯ МАЛЫЯ ВЯЛІКІЯ "Назва" — Cormorant Unicase (OFL): літары на 27 % ніжэйшыя за ангельскія Trajan у тым самым надпісе, таму павялічваем: малыя (капітэль) і вялікія, з шырынёй; потым шчыльнасьць (embolden.py)."""
import sys,unicodedata
from fontTools.ttLib import TTFont
from fontTools.ttLib.tables._g_l_y_f import GlyphCoordinates
import embolden
a,b,s,lo,up,name=sys.argv[1:7]; lo=float(lo); up=float(up); t=TTFont(a); g=t['glyf']; h=t['hmtx']; K={}
for c,n in t.getBestCmap().items(): 
    k=unicodedata.category(chr(c)); K[n]=max(K.get(n,0),lo if k=='Ll' else up if k in('Lu','Nd') else up)
for n in t.getGlyphOrder():
    q=g[n]; k=K.get(n,up)
    if q.isComposite():
        # складаныя літары разгортваем, каб маштаб быў той самы для ўсёй літары
        co,e,f=q.getCoordinates(g); from fontTools.ttLib.tables._g_l_y_f import Glyph
        r=Glyph(); r.numberOfContours=len(e); r.coordinates=GlyphCoordinates(co); r.endPtsOfContours=list(e); r.flags=f; from fontTools.ttLib.tables.ttProgram import Program; r.program=Program(); r.program.fromBytecode(b''); g.glyphs[n]=q=r; r.recalcBounds(g)
    q._k=k
for n in t.getGlyphOrder():
    q=g[n]; k=K.get(n,up)
    if q.numberOfContours>0: q.coordinates=GlyphCoordinates([(round(x*k),round(y*k)) for x,y in q.coordinates]); q.recalcBounds(g)
    w,l=h[n]; h[n]=(round(w*k),round(l*k))
t.save(b); embolden.run(b,b,float(s),name)
