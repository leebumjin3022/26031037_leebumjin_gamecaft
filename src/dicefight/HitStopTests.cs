namespace dicefight;
internal static class HitStopTests
{
    public static int Run(List<string> report)
    {
        int failed=0;
        void Test(string name,Action action){try{action();report.Add("PASS 히트스톱/효과: "+name);}catch(Exception e){failed++;report.Add("FAIL 히트스톱/효과: "+name+": "+e.Message);}}
        void Check(bool value,string message="조건 불일치"){if(!value)throw new Exception(message);}
        void Near(double actual,double expected){Check(Math.Abs(actual-expected)<1e-6,$"{actual} != {expected}");}
        Combat Duel(){var c=new Combat();c.Reset(7,13,100,100);c.Players[0].X=500;c.Players[1].X=600;return c;}
        void Wait(Combat c,int ticks){for(int n=0;n<ticks;n++)c.Step(default,default);}
        void Strike(Combat c,int attacker=0,bool heavy=false,bool dive=false)
        {
            var p=c.Players[attacker];
            if(dive)p.Y=480;
            p.Attack=new(dive?AttackHeight.High:AttackHeight.Middle,c.Time-(heavy?GameBalance.HeavyStartup:dive?GameBalance.DiveStartup:GameBalance.Startup),attacker==0?1:-1,heavy,dive);
            c.Step(default,default);
        }
        Test("양쪽 일반/강공격/날아차기 적중 시간",()=>{
            foreach(int owner in new[]{0,1})foreach(int kind in new[]{0,1,2}){
                var c=Duel();Strike(c,owner,kind==1,kind==2);
                Check(c.Players[1-owner].Hp<100);
                Near(c.Players[owner].HitStopRemaining,.05);Near(c.Players[1-owner].HitStopRemaining,.12);
            }
        });
        Test("정지 중 위치/중력/넉백/경직/동작 시간 보존 후 정확한 재개",()=>{
            var c=Duel();Strike(c);var a=c.Players[0];var b=c.Players[1];
            double age=c.Time-a.Attack!.Started, animation=b.AnimationTime;float x=b.X,y=b.Y,vy=b.VelocityY;
            Wait(c,6);Near(c.Time-a.Attack!.Started,age);Near(a.HitStopRemaining,0);Near(b.AnimationTime,animation);
            Near(b.X,x);Near(b.Y,y);Near(b.VelocityY,vy);Near(b.Knockback,GameBalance.KnockbackSpeed);Near(b.Stun,GameBalance.HitStun);
            c.Step(default,default);Check(c.Time-a.Attack!.Started>age && b.HitStopRemaining>0);
            Wait(c,7);Near(b.X,x);Near(b.AnimationTime,animation);
            c.Step(default,default);Near(b.HitStopRemaining,0);Near(b.AnimationTime-animation,15*GameBalance.Step-.12);
            Check(b.X>x && b.Stun<GameBalance.HitStun);
        });
        Test("장풍 양측 발사자 정지/팀별 적중 이미지/쿨다운",()=>{
            foreach(int owner in new[]{0,1}){
                var c=Duel();var a=c.Players[owner];var b=c.Players[1-owner];a.SpecialCooldown=4;
                c.Projectiles.Add(new(owner,b.X,b.Y-82,owner==0?1:-1,6,0));c.Step(default,default);
                Near(a.HitStopRemaining,.05);Near(b.HitStopRemaining,.12);Check(c.HitEffects.Single().ProjectileOwner==owner);
                Near(a.SpecialCooldown,4-GameBalance.Step-2.5);
            }
        });
        Test("공격자 이동/입력 정지, 무관한 장풍과 효과 시간은 진행",()=>{
            var c=Duel();c.Players[0].X=200;c.Players[1].X=900;
            c.Projectiles.Add(new(0,900,518,1,6,0));c.Projectiles.Add(new(0,400,150,1,6,0));c.Step(default,default);
            float x=c.Players[0].X, shotX=c.Projectiles.Single().X;
            for(int i=0;i<6;i++)c.StepInput(new(Move:1,Jump:true,Attack:true),default);
            Near(c.Players[0].X,x);Check(c.Players[0].Grounded && c.Players[0].Attack==null);
            Check(c.Projectiles.Single().X>shotX && c.Time>c.HitEffects.Single().Started);
            c.StepInput(new(Move:1),default);Check(c.Players[0].X>x);
        });
        Test("동시 적중은 양쪽 .12초/짧은 공격자 정지로 덮어쓰지 않음",()=>{
            var c=Duel();c.Players[0].Attack=new(AttackHeight.High,-GameBalance.Startup,1);c.Players[1].Attack=new(AttackHeight.Low,-GameBalance.Startup,-1);
            c.Step(default,default);Check(c.Players.All(p=>p.Hp<100));foreach(var p in c.Players)Near(p.HitStopRemaining,.12);
        });
        Test("피격 떨림은 좌우로 감쇠하고 실제 좌표는 고정",()=>{
            var c=Duel();Strike(c);var p=c.Players[1];float x=p.X,y=p.Y;var body=p.Body;
            float first=ResourceMap.HitShakeOffset(p);Wait(c,3);float second=ResourceMap.HitShakeOffset(p);
            Check(first*second<0 && Math.Abs(second)<Math.Abs(first));Near(p.X,x);Near(p.Y,y);Check(p.Body==body);
            Wait(c,12);Near(ResourceMap.HitShakeOffset(p),0);
        });
        Test("공중 KO도 먼저 정지하고 사망 동작/낙하는 이후 진행",()=>{
            var c=Duel();c.Players[0].Y=c.Players[1].Y=450;c.Players[1].Hp=1;Strike(c);
            var p=c.Players[1];float y=p.Y;Check(c.Result=="1P 승리");
            Wait(c,14);Near(p.Y,y);Near(p.AnimationTime-p.DefeatStarted,0);
            Wait(c,1);Check(p.Y>y && p.AnimationTime>p.DefeatStarted);
        });
        Test("모든 상쇄 위치에 효과/피해 및 히트스톱 없음",()=>{
            for(int kind=0;kind<3;kind++){
                var c=Duel();
                if(kind==0){c.Players[0].Attack=new(AttackHeight.Middle,-GameBalance.Startup,1);c.Players[1].Attack=new(AttackHeight.Middle,-GameBalance.Startup,-1);}
                if(kind==1){c.Players[1].Attack=new(AttackHeight.Middle,-GameBalance.Startup,-1);c.Projectiles.Add(new(0,550,518,1,6,0));}
                if(kind==2){c.Projectiles.Add(new(0,300,300,1,6,0));c.Projectiles.Add(new(1,340,300,-1,6,0));}
                c.Step(default,default);Check(c.Notice=="상쇄!" && c.ClashEffects.Count==1 && c.HitEffects.Count==0);
                Check(c.Players.All(p=>p.Hp==100 && p.HitStopRemaining==0));
                var fx=c.ClashEffects.Single();Check(kind==2?fx.X is >300 and <340:fx.X is >500 and <600);
                Wait(c,46);Check(c.ClashEffects.Count==0);
            }
        });
        Test("헛치기/회피는 정지 및 적중 효과 없음",()=>{
            var c=Duel();c.Players[1].X=1000;Strike(c);Check(c.HitEffects.Count==0 && c.Players.All(p=>p.HitStopRemaining==0));
            c=Duel();c.Players[0].Attack=new(AttackHeight.Middle,-GameBalance.Startup,1);c.Step(default,new(Crouch:true));
            Check(c.HitEffects.Count==0 && c.Players.All(p=>p.HitStopRemaining==0));
        });
        Test("차징 효과 12프레임 반복/피격 및 해제 취소",()=>{
            Check(Enumerable.Range(0,12).Select(i=>ResourceMap.ChargeEffectFrame((i+.1)/24)).Distinct().Count()==12);
            Check(ResourceMap.ChargeEffectFrame(.5)==0 && ResourceMap.ChargeEffectFrame(1.0)==0);
            var c=Duel();c.Step(new(Move:-1,Attack:true,AttackHeld:true),default);
            for(int n=0;n<100;n++)c.Step(new(AttackHeld:true),default);Check(c.Players[0].Charging);
            c.Step(default,default);Check(!c.Players[0].Charging && c.Players[0].Attack?.Heavy==true);
            c=Duel();c.Step(new(Move:-1,Attack:true,AttackHeld:true),default);Strike(c,1);Check(!c.Players[0].Charging);
        });
        Test("재시작은 모든 정지/떨림/효과 초기화",()=>{
            var c=Duel();Strike(c);c.ClashEffects.Add(new(500,500,1,c.Time));c.Reset(7,13,100,100);
            Check(c.Players.All(p=>p.HitStopRemaining==0 && p.HitShakeRemaining==0 && p.AnimationTime==0));
            Check(c.HitEffects.Count==0 && c.ClashEffects.Count==0);
        });
        Test("새 5세트 60프레임 리소스 존재",()=>{
            for(int f=0;f<12;f++){
                Check(File.Exists(Path.Combine(ResourceMap.Root,ResourceMap.AttackClash(f))));
                for(int p=0;p<2;p++)foreach(string path in new[]{ResourceMap.ProjectileHit(p,f),ResourceMap.HeavyCharge(p,f)})
                    Check(File.Exists(Path.Combine(ResourceMap.Root,path)));
            }
        });
        return failed;
    }
}
