# Python mirror of Program.cs logic (same validation/stock rules).
class Store:
    def __init__(self): self.d={}
    def create(self,name,price,stock):
        if not name.strip() or price<0 or stock<0: return 400,None
        i=max(self.d,default=0)+1; self.d[i]={'id':i,'name':name.strip(),'price':price,'stock':stock}; return 201,self.d[i]
    def sell(self,i,q):
        if i not in self.d: return 404,None
        if q<=0: return 400,None
        if q>self.d[i]['stock']: return 400,None
        self.d[i]['stock']-=q; return 200,self.d[i]
s=Store(); tests=[]
tests.append(s.create('Beard Oil',499,10)[0]==201)
tests.append(s.create('',10,1)[0]==400)
tests.append(s.create('X',-1,1)[0]==400)
tests.append(s.sell(1,3)[1]['stock']==7)
tests.append(s.sell(1,99)[0]==400)
tests.append(s.sell(9,1)[0]==404)
print(f"{sum(tests)}/{len(tests)} mirror tests passed"); assert all(tests)
