namespace dicefight;
internal static class DiveAttackTests
{
    public static int Run(List<string> report)
    {
        int failed=0;
        void Test(string name, Action action) { try { action(); report.Add("PASS "+name); } catch(Exception e) { failed++; report.Add("FAIL "+name+": "+e.Message); } }
        void Check(bool condition) { if(!condition) throw new Exception("조건 불일치"); }
        Combat Duel() { var c=new Combat(); c.Reset(7,13,100,100); c.Players[0].X=500; c.Players[1].X=600; return c; }
        void Wait(Combat c,int n=80) { for(int i=0;i<n;i++)c.Step(default,default); }
        Test("점프 공격: 양측 실제 점프/공격 키와 좌우 방향",()=> {
            foreach(int player in new[]{0,1}) foreach(int facing in new[]{-1,1}) {
                var c=Duel(); var k=new KeyboardInput(); c.Players[player].X=600; c.Players[1-player].X=600+facing*300;
                k.Change(player==0?0x39:KeyboardInput.Numpad0,true); c.StepInput(k.Read(0),k.Read(1)); k.Clear(); Wait(c,24);
                float x=c.Players[player].X, y=c.Players[player].Y;
                k.Change(player==0?0x24:KeyboardInput.NumpadDecimal,true); c.StepInput(k.Read(0),k.Read(1)); k.Clear();
                Check(c.Players[player].DiveQueued && c.Players[player].Attack==null && c.Players[player].Y<y);
                for(int n=0;n<80 && c.Players[player].Attack==null;n++)c.StepInput(k.Read(0),k.Read(1));
                Check(c.Players[player].Attack is {Dive:true, Heavy:false, Height:AttackHeight.High});
                Check(c.Players[player].Attack!.Direction==facing && c.Players[player].Y<y && !c.Players[player].Charging);
                Wait(c,1); Check((c.Players[player].X-x)*facing>0);
            }
        });
        Test("점프 공격: 일반 공격력 피해/한 번 적중/동일 넉백",()=> {
            foreach(int player in new[]{0,1}) {
                var c=Duel(); c.Players[player].Y=430;
                c.Step(player==0?new(Attack:true):default,player==1?new(Attack:true):default);
                int victim=1-player;
                for(int n=0;n<40 && c.Players[victim].Hp==100;n++)c.Step(default,default);
                Check(c.Players[victim].Hp==100-c.Players[player].Power && Math.Abs(c.Players[victim].Knockback)==GameBalance.KnockbackSpeed);
                Check(c.HitEffects.Count==1 && !c.HitEffects[0].Heavy);
                Wait(c); Check(c.Players[victim].Hp==100-c.Players[player].Power);
            }
        });
        Test("점프 공격: 상단 상쇄/중하단 상쇄 제외",()=> {
            foreach(var height in new[]{AttackHeight.High,AttackHeight.Middle,AttackHeight.Low}) {
                var c=Duel(); c.Players[0].Y=470;
                c.Players[0].Attack=new(AttackHeight.High,-GameBalance.DiveStartup,1,dive:true);
                c.Players[1].Attack=new(height,-GameBalance.Startup,-1);
                c.Step(default,default);
                Check(height==AttackHeight.High ? c.Notice=="상쇄!" && c.Players.All(p=>p.Hp==100) : c.Notice=="");
            }
        });
        Test("점프 공격: 웅크림 회피/헛발질 효과 없음",()=> {
            var c=Duel(); c.Players[0].Y=430;
            c.Step(new(Attack:true),new(Crouch:true));
            for(int n=0;n<70;n++)c.Step(default,new(Crouch:true));
            Check(c.Players[1].Hp==100 && c.HitEffects.Count==0);
            c=Duel(); c.Players[0].Y=430; c.Players[1].X=1000; c.Step(new(Attack:true),default); Wait(c);
            Check(c.Players[1].Hp==100 && c.HitEffects.Count==0);
        });
        Test("점프 공격: 공중 중복 입력 차단/착지 후 재사용",()=> {
            var c=Duel(); c.Players[1].X=1100; c.Step(new(Jump:true),default); Wait(c,25);
            c.Step(new(Attack:true),default);
            c.Step(new(Attack:true,Jump:true,Move:-1),default);
            Check(c.Players[0].DiveQueued && c.Players[0].Attack==null && c.Players[0].AirAttackUsed && c.Players[0].VelocityY<0);
            for(int n=0;n<80 && c.Players[0].Attack==null;n++)c.Step(default,default);
            var first=c.Players[0].Attack; Check(first is {Dive:true});
            c.Step(new(Attack:true),default); Check(ReferenceEquals(first,c.Players[0].Attack));
            Wait(c,140); Check(c.Players[0].Grounded && !c.Players[0].AirAttackUsed && !c.Players[0].DiveQueued && c.Players[0].Attack==null);
            c.Step(new(Jump:true),default); Wait(c,15); c.Step(new(Attack:true),default);
            Check(c.Players[0].DiveQueued && c.Players[0].Attack==null);
            for(int n=0;n<80 && c.Players[0].Attack==null;n++)c.Step(default,default);
            Check(c.Players[0].Attack is {Dive:true} && !ReferenceEquals(first,c.Players[0].Attack));
        });
        Test("점프 공격: 착지 후 공격 판정 종료/회복/프레임",()=> {
            var c=Duel(); c.Players[0].Y=599; c.Players[1].X=950;
            c.Step(new(Attack:true),default); var attack=c.Players[0].Attack!;
            Check(c.Players[0].Grounded && attack.LandedAt>=0 && ResourceMap.DiveFrame(attack,c.Time)==9);
            c.Players[1].X=c.Players[0].X+100; Wait(c,15);
            Check(c.Players[1].Hp==100 && c.Players[0].Attack!=null);
            Check(ResourceMap.DiveFrame(attack,attack.LandedAt+attack.Recovery)==11);
            Wait(c,15); Check(c.Players[0].Attack==null);
        });
        Test("점프 공격: 피격 시 취소/경기 초기화",()=> {
            var c=Duel(); c.Players[0].Y=c.Players[1].Y=430;
            c.Players[1].Attack=new(AttackHeight.Middle,-GameBalance.Startup,-1);
            c.Step(new(Attack:true),default);
            Check(c.Players[0].Hp==87 && c.Players[0].Attack==null && c.Players[0].AirAttackUsed);
            c.Reset(7,13,100,100); Check(c.Players.All(p=>!p.AirAttackUsed && p.Attack==null));
        });
        Test("점프 공격: 양측 12프레임 리소스",()=> {
            for(int player=0;player<2;player++) for(int frame=0;frame<12;frame++)
                Check(File.Exists(Path.Combine(ResourceMap.Root,ResourceMap.Fighter(player,"15_jump_attack",frame))));
        });
        Test("점프 공격: 상승 중 입력 시점과 무관하게 같은 최고점에서 발동",()=> {
            var reference=Duel();reference.Players[1].X=1100;reference.Step(new(Jump:true),default);
            while(reference.Players[0].VelocityY<0)reference.Step(default,default);
            float peak=reference.Players[0].Y;double apexTime=reference.Time;
            foreach(int delay in new[]{0,15,35,57}){
                var c=Duel();c.Players[1].X=1100;c.Step(new(Jump:true),default);Wait(c,delay);
                c.StepInput(new(Attack:true),default);
                for(int n=0;n<80 && c.Players[0].Attack==null;n++){
                    Check(c.Players[0].VelocityY<0 && c.Players[0].DiveQueued);
                    c.StepInput(default,default);
                }
                Check(c.Players[0].Attack is {Dive:true} && !c.Players[0].DiveQueued);
                Check(Math.Abs(c.Players[0].Y-peak)<.001 && Math.Abs(c.Time-apexTime)<1e-8);
            }
        });
        Test("점프 공격: 최고점 입력은 즉시 날아차기, 하강 입력은 착지까지 대기",()=> {
            var apex=Duel();apex.Players[1].X=1100;apex.Step(new(Jump:true),default);
            while(apex.Players[0].VelocityY<0)apex.Step(default,default);
            apex.StepInput(new(Attack:true),default);Check(apex.Players[0].Attack is {Dive:true});
            foreach(int owner in new[]{0,1})foreach(var height in Enum.GetValues<AttackHeight>()){
                var c=Duel();c.Players[0].X=300;c.Players[1].X=900;
                c.Step(owner==0?new(Jump:true):default,owner==1?new(Jump:true):default);Wait(c,70);
                var p=c.Players[owner];Check(!p.Grounded && p.VelocityY>0);
                var command=new PlayerCommand(Attack:true,Move:-p.Facing,Height:height);
                c.StepInput(owner==0?command:default,owner==1?command:default);
                Check(p.LandingAttackQueued && p.Attack==null && !p.DiveQueued);
                for(int n=0;n<100 && !p.Grounded;n++){
                    Check(p.Attack==null);c.StepInput(default,default);
                }
                Check(p.Grounded && !p.LandingAttackQueued && p.Attack is {Dive:false,Heavy:false,Special:false});
                Check(p.Attack!.Height==height);
            }
        });
        Test("점프 공격: 하강 예약은 착지 후 일반 피해를 한 번만 적용",()=> {
            var c=Duel();c.Step(new(Jump:true),default);Wait(c,70);
            c.StepInput(new(Attack:true),default);
            for(int n=0;n<100 && !c.Players[0].Grounded;n++){
                c.StepInput(default,default);Check(c.Players[1].Hp==100);
            }
            Check(c.Players[0].Attack is {Dive:false,Heavy:false,Special:false});
            Wait(c,90);Check(c.Players[1].Hp==93);
        });
        Test("점프 공격: 최고점 발동 순간의 상대 방향 사용",()=> {
            var c=Duel();c.Players[0].X=600;c.Players[1].X=1000;
            c.Step(new(Jump:true),default);Wait(c,5);c.StepInput(new(Attack:true),default);
            c.Players[1].X=200;
            for(int n=0;n<80 && c.Players[0].Attack==null;n++)c.StepInput(default,default);
            Check(c.Players[0].Attack is {Dive:true,Direction:-1});
        });
        Test("점프 공격: 상승/하강 예약은 피격/포커스 해제/초기화 시 취소",()=> {
            foreach(int delay in new[]{5,70})foreach(int cancel in new[]{0,1,2}){
                var c=Duel();c.Players[1].X=1000;c.Step(new(Jump:true),default);Wait(c,delay);
                c.StepInput(new(Attack:true),default);
                Check(c.Players[0].DiveQueued || c.Players[0].LandingAttackQueued);
                if(cancel==0){var p=c.Players[0];c.Projectiles.Add(new(1,p.X,p.Y-82,-1,6,c.Time));c.Step(default,default);Check(p.Hp==94);}
                if(cancel==1)c.CancelInput();
                if(cancel==2)c.Reset(7,13,100,100);
                Check(!c.Players[0].DiveQueued && !c.Players[0].LandingAttackQueued);
                for(int n=0;n<160;n++){c.StepInput(default,default);Check(c.Players[0].Attack==null);}
            }
        });
        Test("점프 공격: 히트스톱 중 최고점 예약은 발동하지 않음",()=> {
            var c=Duel();c.Players[1].X=1100;c.Step(new(Jump:true),default);Wait(c,57);
            c.StepInput(new(Attack:true),default);var p=c.Players[0];float y=p.Y;
            p.HitStopRemaining=.05;
            for(int n=0;n<6;n++){c.Step(default,default);Check(p.Attack==null && p.DiveQueued && Math.Abs(p.Y-y)<.001);}
            c.Step(default,default);Check(p.Attack is {Dive:true});
        });
        return failed;
    }
}
