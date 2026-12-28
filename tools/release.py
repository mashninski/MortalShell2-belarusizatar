"""release.py X.Y — зьбірае dist/MortalShell2-Belarusian-vX.Y.zip і .sha256 з translation/ і installer/.
Радок be.jsonl: [прастора імёнаў, яе хэш, ключ, хэш ключа, хэш арыгіналу, беларускі тэкст]."""
import sys,os,json,zipfile,hashlib,struct
T=os.path.dirname(os.path.abspath(__file__)); R=os.path.dirname(T); sys.path.insert(0,T)
import locres,pakw
v=sys.argv[1]; N=f'MortalShell2-Belarusian-v{v}'; D=R+'/dist'; os.makedirs(D,exist_ok=True)
rows=[tuple(json.loads(l)) for l in open(R+'/translation/be.jsonl',encoding='utf8')]
rb=lambda p:open(p,'rb').read(); I=R+'/installer/'; locres.write(D+'/t',rows,3)
P={'MortalShell2/Content/Localization/Game/ru/Game.locres':rb(D+'/t')}; U='MortalShell2/Content/Sparta/UI/Fonts/'
# .ufont = даўжыня + TTF + 4 нулі / length + TTF + 4 zero bytes
for a,b in(('BENote-Italic','PTSerif/PTSerif-Italic'),('BENote-Regular','PTSerif/PTSerif-Regular'),('BETitle-Regular','Cormorant/CormorantUnicase-Regular'),('BETitle-Bold','Cormorant/CormorantUnicase-Bold')):
    d=rb(f'{R}/fonts/{a}.ttf'); P[U+b+'.ufont']=struct.pack('<I',len(d))+d+b'\0'*4
pakw.write(D+'/p',P)
ps=rb(I+'patch.src.ps1').decode('utf-8-sig').replace('{VERSION}',v).replace('\r','').replace('\n','\r\n')
F={'files/Belarusian_P.pak':rb(D+'/p'),'files/Belarusian_P.utoc':rb(T+'/empty.utoc'),'files/Belarusian_P.ucas':b'','files/menu_name.cs':rb(I+'menu_name.cs'),'patch.ps1':ps.encode('utf-8-sig')}
for f in('Install.bat','Uninstall.bat','README_BE.txt','README_EN.txt','LICENSE.txt','OFL.txt'): F[f]=rb(I+f)
os.remove(D+'/t'); os.remove(D+'/p'); z=f'{D}/{N}.zip'
with zipfile.ZipFile(z,'w',zipfile.ZIP_DEFLATED) as Z:
    for n in sorted(F): i=zipfile.ZipInfo(N+'/'+n,(2026,12,28,0,0,0)); i.compress_type=zipfile.ZIP_DEFLATED; Z.writestr(i,F[n])
h=hashlib.sha256(rb(z)).hexdigest(); open(z+'.sha256','w',newline='\n').write(f'{h}  {N}.zip\n'); print(len(rows),os.path.getsize(z),h)
