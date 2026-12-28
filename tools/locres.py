"""Чытаньне/запіс .locres (v2–v3)."""
import struct
MAGIC=bytes.fromhex('0e147475674a03fc4a15909dc3377f1b')
def rs(b,p):
    l=struct.unpack_from('<i',b,p)[0]; p+=4
    if l<0: return b[p:p-2*l-2].decode('utf-16le','surrogatepass'),p-2*l
    return (b[p:p+l-1].decode('latin1') if l else ''),p+l
def ws(s):
    if not s: return struct.pack('<i',0)
    if all(ord(c)<128 for c in s): return struct.pack('<i',len(s)+1)+s.encode()+b'\0'
    x=s.encode('utf-16le','surrogatepass'); return struct.pack('<i',-(len(x)//2+1))+x+b'\0\0'
def read(fn):
    b=open(fn,'rb').read(); assert b[:16]==MAGIC,b[:16].hex(); v=b[16]; off=struct.unpack_from('<q',b,17)[0]; n=struct.unpack_from('<I',b,off)[0]; p=off+4; S=[]
    for _ in range(n): s,p=rs(b,p); p+=4; S.append(s)
    p=25; ent,ns=struct.unpack_from('<II',b,p); p+=8; O=[]
    for _ in range(ns):
        nh=struct.unpack_from('<I',b,p)[0]; N,p=rs(b,p+4); c=struct.unpack_from('<I',b,p)[0]; p+=4
        for _ in range(c):
            kh=struct.unpack_from('<I',b,p)[0]; K,p=rs(b,p+4); sh,i=struct.unpack_from('<Ii',b,p); p+=8; O.append((N,nh,K,kh,sh,S[i]))
    assert len(O)==ent,(len(O),ent); return v,O
def write(fn,O,v=3):
    S={}; cnt={}
    for o in O: S.setdefault(o[5],len(S)); cnt[o[5]]=cnt.get(o[5],0)+1
    G={}
    for o in O: G.setdefault((o[0],o[1]),[]).append(o)
    b=bytearray(struct.pack('<II',len(O),len(G)))
    for (N,nh),L in G.items():
        b+=struct.pack('<I',nh)+ws(N)+struct.pack('<I',len(L))
        for o in L: b+=struct.pack('<I',o[3])+ws(o[2])+struct.pack('<Ii',o[4],S[o[5]])
    t=struct.pack('<I',len(S))+b''.join(ws(s)+struct.pack('<i',cnt[s]) for s in S)
    open(fn,'wb').write(MAGIC+bytes([v])+struct.pack('<q',25+len(b))+bytes(b)+t)
