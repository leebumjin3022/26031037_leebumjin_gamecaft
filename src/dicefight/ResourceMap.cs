namespace dicefight;

public static class ResourceMap
{
    public static readonly string Root = Path.Combine(AppContext.BaseDirectory, "resource");
    public const string Main = "bcakground/mainground.png", Dice = "bcakground/diceground.png", Arena = "bcakground/battleground.png";
    public const string Title = "logo/title.png";
    public const string BlueWin = "logo/bluewin.png", RedWin = "logo/redwin.png";
    public const string Music = "bgm/Asian_Drums-Kevin_Maclead.mp3";
    public const int Frames = 12, RotationFrames = 12;
    public const double FramesPerSecond = 20;
    public const double IdleFramesPerSecond = 3.6;
    public const int CrouchFrame = 6;
    public const double CrouchFps = 40;
    public static int CrouchPose(double seconds) => Math.Min(CrouchFrame, (int)(seconds * CrouchFps));

    public static int CrouchedAttackFrame(double age)
    {
        if (age < GameBalance.Startup) return 4;
        if (age < GameBalance.Startup + GameBalance.Active)
            return 5 + Math.Min(1, (int)((age - GameBalance.Startup) / GameBalance.Active * 2));
        return 7 + Math.Min(1, (int)((age - GameBalance.Startup - GameBalance.Active) / GameBalance.Recovery * 2));
    }
    public const double WalkCycleDistance = 140;
    public static int IdleFrame(double seconds)
    {
        return (int)(seconds * IdleFramesPerSecond) % Frames;
    }
    public static int WalkFrame(double distance) => (int)(distance / WalkCycleDistance * Frames) % Frames;
    public static string Digit(char digit) => $"ui/numbers/{digit}.png";
    public const string HpFrame = "ui/health/hp_frame.png";
    public static string HpFill(int player) => player == 0 ? "ui/health/hp_fill_blue.png" : "ui/health/hp_fill_red.png";
    public static readonly RectangleF HpInterior = new(64f / 1024, 48f / 204, 896f / 1024, 112f / 204);
    public const float HeavyImpactSize = 185;
    public static string HeavyImpact(int frame) => $"effects/heavy_impact/frame_{frame + 1:00}.png";
    public static int HeavyFrame(double age)
    {
        if (age < GameBalance.HeavyStartup) return Math.Min(3, (int)(age / GameBalance.HeavyStartup * 4));
        if (age < GameBalance.HeavyStartup + GameBalance.HeavyActive)
            return 4 + Math.Min(2, (int)((age - GameBalance.HeavyStartup) / GameBalance.HeavyActive * 3));
        return 7 + Math.Min(4, (int)((age - GameBalance.HeavyStartup - GameBalance.HeavyActive) / GameBalance.HeavyRecovery * 5));
    }
    public static int DiveFrame(AttackState attack, double time)
    {
        double age = Math.Max(0, time - attack.Started);
        if (attack.LandedAt >= 0)
            return 9 + Math.Min(2, (int)((time - attack.LandedAt) / attack.Recovery * 3));
        return age < attack.Startup ? Math.Min(2, (int)(age / attack.Startup * 3)) : Math.Min(8, 3 + (int)((age - attack.Startup) * 18));
    }
    public const float ProjectileSize=100;
    public const float ProjectileHitSize=180, ClashSize=220;
    public const double ChargeEffectFps=24;
    public static string ProjectileHit(int owner,int frame) => $"effects/projectile_hit_{(owner==0?"blue":"red")}/frame_{frame+1:00}.png";
    public static string AttackClash(int frame) => $"effects/attack_clash/frame_{frame+1:00}.png";
    public static string HeavyCharge(int player,int frame) => $"effects/heavy_charge_{(player==0?"blue":"red")}/frame_{frame+1:00}.png";
    public static int ChargeEffectFrame(double age) => (int)(Math.Max(0,age)*ChargeEffectFps)%Frames;

    public static float HitShakeOffset(Fighter player)
    {
        if(player.HitShakeRemaining<=1e-8)return 0;
        double elapsed=GameBalance.VictimHitStop-player.HitShakeRemaining;
        float amplitude=3.5f*(float)(player.HitShakeRemaining/GameBalance.VictimHitStop);
        return ((int)(elapsed*60)%2==0 ? 1 : -1)*amplitude;
    }
    public static string Projectile(int owner,int frame) => $"effects/projectile_{(owner==0?"blue":"red")}/frame_{frame+1:00}.png";
    public static int CastFrame(double age) => age<GameBalance.CastStartup
        ? Math.Min(5,(int)(age/GameBalance.CastStartup*6))
        : 6+Math.Min(5,(int)((age-GameBalance.CastStartup)/GameBalance.CastRecovery*6));
    public const string ClashImage = "logo/cancel.png";
    public const int ShockwaveFrames = 12;
    public const double ShockwaveFps = 32;
    public const double ShockwaveDuration = ShockwaveFrames / ShockwaveFps;
    public const float ShockwaveSize = 140;
    public static string Shockwave(int frame) => $"effects/shockwave/frame_{frame + 1:00}.png";
    public const float SpriteCanvasSize = 200;
    public const float SpriteFootY = 478f / 512;
    public static RectangleF SpriteRectangle => new(-SpriteCanvasSize / 2,
        -SpriteCanvasSize * SpriteFootY, SpriteCanvasSize, SpriteCanvasSize);
    public const double DefeatFps = 12;
    public const double ResultDelay = 1.15;
    public const int SourceFacing = 1;
    public static string Face(int value) => $"dice/faces/face_{value}.png";
    public static string Rotation(int frame) => $"dice/rotation/rotation_{frame + 1:00}.png";
    public static string Fighter(int player, string state, int frame) => $"team {(player == 0 ? "blue" : "red")}/{state}/frame_{frame + 1:00}.png";
}
