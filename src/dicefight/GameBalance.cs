namespace dicefight;

public static class GameBalance
{
    public const int Width = 1200, Height = 720;
    public const float Floor = 600, Left = 45, Right = 1155;
    public const float BodyWidth = 64, BodyHeight = 154;
    public const float CrouchHeight = 92;
    public const float MoveSpeed = 280;
    public const float JumpSpeed = 900, Gravity = 1800;
    public const float Reach = 100, AttackThickness = 38;
    public static float AttackOffset(AttackHeight height) => height switch
    { AttackHeight.High => 130, AttackHeight.Middle => 82, _ => 27 };
    public const double Startup = .15, Active = .10, Recovery = .30;
    public const double ClashWindow = .09;
    public const float KnockbackSpeed = 340, KnockbackDecay = 1100;
    public const double HitStun = .24;
    public const double AttackerHitStop = .05, VictimHitStop = .12;
    public const double DiceDuration = 1.1, Countdown = 3;
    public const double Step = 1.0 / 120, MaxElapsed = .1;
    public static readonly bool CancelAttackOnHit = true;
    public static readonly bool SimultaneousDifferentHeightTrades = true;
    public static readonly bool DoubleKnockoutIsDraw = true;
    public const double DoubleTapWindow = .20;
    public const double CastStartup = .24, CastRecovery = .28;
    public const double SpecialCooldown = 5, SpecialHitRefund = 2.5;
    public const float ProjectileSpeed = 510, ProjectileWidth = 58, ProjectileHeight = 44;
    public static int SpecialDamage(int power) => (int)Math.Round(power * .8, MidpointRounding.AwayFromZero);
    public const double DiveStartup = .08, DiveActive = .70, DiveRecovery = .22;
    public const float DiveSpeedX = 420, DiveSpeedY = 480, DiveReach = 76;
    public const double ChargeTime = .5;
    public const double HeavyStartup = .16, HeavyActive = .12, HeavyRecovery = .34;
    public const float HeavyReach = 135;
    public static int HeavyDamage(int power) => (int)Math.Round(power * 1.5, MidpointRounding.AwayFromZero);
    public static int AttackStat(int first, int second) => 4 + first * second;
    public static int HealthStat(int first, int second) => 64 + first * second;
}
