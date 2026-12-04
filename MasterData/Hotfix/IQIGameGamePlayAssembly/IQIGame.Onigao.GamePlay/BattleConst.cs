using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public class BattleConst
{
	public const int MaxRound = 20;

	public const int StartRound = 0;

	public const int StrikeRound = -1;

	public const int TeamRedIndex = 0;

	public const int TeamBlueIndex = 1;

	public const int SkillCastNum = 5;

	public const int WeaknessBreakRound = 2;

	public const int RealCure = 0;

	public const int CureOut = 1;

	public const int FinalDamage = 2;

	public const int Crit = 3;

	public const int TargetNum = 4;

	public const int BattleEnd = 1000000;

	public const int ToRoundStart = 1000001;

	public const int CommonFlankRange = 45;

	public const int CommonBackRange = 120;

	public const int DeadState_Dead = 0;

	public const int DeadState_Relive = 1;

	public const int DeadState_Fake = 2;

	public const int SkillLvParamProcessFormula = 120;

	public const int MaxSkillExecuteInRound = 10;

	public const int MaxSkillExecuteInBattle = 100;

	public static EAttributeType[] SummonAttrType = new EAttributeType[7]
	{
		EAttributeType.MaxHp,
		EAttributeType.Atk,
		EAttributeType.Def,
		EAttributeType.Crit,
		EAttributeType.CritDamage,
		EAttributeType.Speed,
		EAttributeType.MoveRange
	};

	public const int WorldDirectionAngle = 45;

	public const int DotCritFormula = 0;

	public static LFloat WeaknessDamageRate => new LFloat(isUseRawVal: true, 20000L);

	public static int WeaknessBreakSpRecover => 3;

	public static int RoundStartSpRecover => 20;

	public static LVector2 SelfForward => LVector2.right;

	public static LVector2 EnemyForward => LVector2.left;
}
