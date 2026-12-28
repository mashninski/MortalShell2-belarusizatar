"""embolden.py крыніца.ttf вынік.ttf сіла назва — патаўшчае контуры (алгарытм FT_Outline_Embolden, рост на палову ў кожны бок), шырыні літар не мяняюцца. Патрэбны fontTools."""
import sys,math
from fontTools.ttLib import TTFont
from fontTools.ttLib.tables._g_l_y_f import GlyphCoordinates
def fat(pts,s):
    n=len(pts); o=[]
    for i in range(n):
        x,y=pts[i]; j=i-1
        while pts[j]==(x,y) and j>i-n: j-=1
        k=(i+1)%n
        while pts[k]==(x,y) and k!=i: k=(k+1)%n
        ax,ay=x-pts[j][0],y-pts[j][1]; bx,by=pts[k][0]-x,pts[k][1]-y; la=math.hypot(ax,ay) or 1; lb=math.hypot(bx,by) or 1; ax/=la;ay/=la;bx/=lb;by/=lb
        d=ax*bx+ay*by
        if d>-0.94: q=(1+d); nx,ny=-(ay+by)/q,(ax+bx)/q; m=min(math.hypot(nx,ny),2); h=math.hypot(nx,ny) or 1; nx,ny=nx/h*m,ny/h*m
        else: nx,ny=0,0
        o.append((x+nx*s/2,y+ny*s/2))
    return o
def run(a,b,s,name):
    t=TTFont(a); g=t['glyf']; s=s*t['head'].unitsPerEm/1000
    for n in t.getGlyphOrder():
        q=g[n]
        if q.isComposite() or q.numberOfContours<=0: 
            if q.isComposite(): q.removeHinting()
            continue
        P=list(q.coordinates); st=0; R=[]; area=0
        for e in q.endPtsOfContours: c=P[st:e+1]; area+=sum(c[i-1][0]*c[i][1]-c[i][0]*c[i-1][1] for i in range(len(c))); st=e+1
        st=0
        for e in q.endPtsOfContours: R+=fat(P[st:e+1],s if area<0 else -s); st=e+1
        q.coordinates=GlyphCoordinates([(round(x),round(y)) for x,y in R]); q.removeHinting(); q.recalcBounds(g)
    for x in('fpgm','prep','cvt ','hdmx','VDMX','LTSH','DSIG'):
        if x in t: del t[x]
    h=t['hmtx']
    for n in t.getGlyphOrder(): 
        if getattr(g[n],'xMin',None) is not None: g[n].recalcBounds(g); h[n]=(h[n][0],g[n].xMin)
    if name:
        for r in t['name'].names:
            if r.nameID in(1,3,4,6,16,17,18): r.string=name.replace(' ','') if r.nameID==6 else name
    t.save(b)
if __name__=='__main__': run(sys.argv[1],sys.argv[2],float(sys.argv[3]),sys.argv[4])
