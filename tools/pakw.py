"""Запіс .pak v11 бяз сьціску і шыфраваньня. write(шлях,{віртуальны шлях: байты})"""
import struct,hashlib
def fs(s): x=s.encode(); return struct.pack('<i',len(x)+1)+x+b'\0'
def write(fn,files,mount='../../../'):
    data=bytearray(); enc=bytearray(); dirs={'/':{}}
    for k in sorted(files):
        b=files[k]; off=len(data); h=hashlib.sha1(b).digest()
        data+=struct.pack('<QQQI',0,len(b),len(b),0)+h+b'\0'+struct.pack('<I',0)+b
        e=len(enc); enc+=struct.pack('<III',1<<31|1<<30|1<<29,off,len(b))
        d,_,n=k.rpartition('/'); p=''
        for part in d.split('/') if d else []: p+=part+'/'; dirs.setdefault(p,{})
        dirs[p or '/'][n]=e
    D=struct.pack('<I',len(dirs))
    for d in sorted(dirs): D+=fs(d)+struct.pack('<I',len(dirs[d]))+b''.join(fs(n)+struct.pack('<i',e) for n,e in dirs[d].items())
    seed=0
    def fnv(s):
        h=(0xcbf29ce484222325+seed)&(2**64-1)
        for c in s.lower().encode('utf-16le'): h=((h^c)*0x100000001b3)&(2**64-1)
        return h
    PH=struct.pack('<I',len(files)); 
    for k in sorted(files):
        d,_,n=k.rpartition('/'); PH+=struct.pack('<Qi',fnv(k),dirs[d+'/' if d else '/'][n])
    PH+=struct.pack('<I',0)
    io=len(data); head=fs(mount)+struct.pack('<IQ',len(files),seed); size=len(head)+4+36+4+36+4+len(enc)+4
    po=io+size; do=po+len(PH)
    idx=head+struct.pack('<IQQ',1,po,len(PH))+hashlib.sha1(PH).digest()+struct.pack('<IQQ',1,do,len(D))+hashlib.sha1(D).digest()+struct.pack('<I',len(enc))+enc+struct.pack('<I',0)
    assert len(idx)==size
    foot=b'\0'*16+b'\0'+struct.pack('<IIQQ',0x5a6f12e1,11,io,size)+hashlib.sha1(idx).digest()+b'\0'*160
    open(fn,'wb').write(bytes(data)+idx+PH+D+foot)
