using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class AnimationConst
{
	public enum AniLayerCharacter
	{
		Base,
		Interact
	}

	public const float CommonTransitionDuration = 0.1f;

	public const float FastTransitionDuration = 0.1f;

	public static readonly int Param_Speed = StringToHash("Speed");

	public static readonly int Param_JoyStickPower = StringToHash("JoyStickPower");

	public static readonly int Param_JumpStart = StringToHash("JumpStart");

	public static readonly int Param_JumpEnd = StringToHash("JumpEnd");

	public static readonly int Name_State_TurnLeft = StringToHash("TurnLeft");

	public static readonly int Name_State_TurnRight = StringToHash("TurnRight");

	public static readonly int Param_Die = StringToHash("Die");

	public static readonly int Param_Born = StringToHash("Born");

	public static readonly int Param_Charge = StringToHash("Charge");

	public static readonly int Param_Rush = StringToHash("Rush");

	public static readonly int Param_Reset = StringToHash("Reset");

	public static readonly int Param_StartMove = StringToHash("StartMove");

	public static readonly int Name_Attact = StringToHash("Attack");

	public static readonly int Name_JumpStart = StringToHash("Jump_Start");

	public static readonly int Name_Die = StringToHash("Die");

	public static readonly int Name_Born = StringToHash("Born");

	public static readonly int Name_State_Open1 = StringToHash("State_Open1");

	public static readonly int Name_State_Close2 = StringToHash("State_Close2");

	public static readonly int Name_Hit = StringToHash("Hit");

	public static readonly int Name_StandMove = StringToHash("StandMove");

	public static readonly int Name_Idle = StringToHash("Idle");

	public static readonly int Name_LongIdle = StringToHash("LongIdle");

	public static readonly int Name_Stand2Idle = StringToHash("Stand2Idle");

	public static readonly int Name_Warn = StringToHash("Warn");

	public static readonly int Name_Brake = StringToHash("Brake");

	public static readonly int Name_Walk = StringToHash("Walk");

	public static readonly int Name_BattleIdle = StringToHash("BattleIdle");

	public static readonly int Name_Survey = StringToHash("Survey");

	private static int StringToHash(string name)
	{
		return Animator.StringToHash(name);
	}
}
