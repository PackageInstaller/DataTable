namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public static class AnimParamHash
{
	public static int SpeedRate;

	public static int InputDirectionMagnitude;

	public static int RunTimeProperty;

	public static int InputDir_X;

	public static int InputDir_Y;

	public static int LookAt_X;

	public static int LookAt_Y;

	public static int MoveDirZ;

	public static int MoveDirX;

	public static int LocomotionX;

	public static int LocomotionZ;

	public static int StraightAngle;

	public static int HorizontalAxis;

	public static int VerticalAxis;

	public static int RunSpeedRate;

	public static int RiderSpeedRate;

	public static int HitProperty;

	public static int MoveDirection;

	public static int LiftAngle;

	public static int SlopAngle;

	public static int RotationRate;

	public static int InputDirEase_X;

	public static int InputDirEase_Y;

	public static int LastUpVelocity;

	public static int OnMount;

	public static int LookAt;

	public static int InputDir_XWithSpeedRate;

	public static int InputDir_YWithSpeedRate;

	public static int OnGround;

	public static int CanMove;

	public static int IsDead;

	public static int InBattle;

	public static int Running;

	public static int FastRunning;

	public static int CanGround;

	public static int CanWaterSurface;

	public static int CanAir;

	public static int Breaking;

	public static int Walk;

	public static int Swim;

	public static int Turn;

	public static int Sprinting;

	public static int TankMode;

	public static int Fondle;

	public static int IgnoreMoveSlide;

	public static int Downing;

	public static int FastRun;

	public static int Run;

	public static int Flying;

	public static int Glide;

	public static int HookFly;

	public static int Caress;

	public static int OverHurt;

	public static int Dismount;

	public static int ObstacleCrossing;

	public static int ObstacleCrossingHighGround;

	public static int Fall;

	public static int FallHigh;

	public static int FastRunFall;

	public static int Rescue;

	public static int Fall_W;

	public static int Invite;

	public static int IsKiboCatchAim;

	public static int KiboCatchAimFall;

	public static int CurrentMoveType;

	public static int MoveStateEnum;

	public static int LagTime;

	public static int SkillLagTime;

	public static int LandOnType;

	public static int SocialActionId;

	public static int WorldAct;

	public static int CaressPosIndex;

	public static int CaressIndex;

	public static int FlyVerticalDir;

	public static int ToHash(string name)
	{
		return name.GetHashCode();
	}
}
