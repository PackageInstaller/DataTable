using UnityEngine;

namespace CustomGamePlay;

[CreateAssetMenu(menuName = "AI/GlobalCombatParam")]
public class GlobalCombatParam : ScriptableObject
{
	[Header("战斗分配")]
	public int EngagerCount = 1;

	public int AmbuserCount = 1;

	public int DefenderCount = 1;

	public float SentryBroadcastRadius = 5f;

	[Header("战斗区域")]
	public float PlayerCombatAreaRadius = 8f;

	public int MaxAttackNum = 4;

	public int MaxFireNum = 2;

	public float DispatchInterval = 1f;

	[Header("绝对领域半径")]
	public float PlayerAbsoluteAreaRadius = 2f;

	public float AbsoluteAreaMinueScore = 1f;

	public float CanSeePlayerAddScore;

	public float InWeaponRangeAddScore;

	[Header("EQS选点")]
	public float EQSRadius = 4f;

	public float EQSAngleDegress = 60f;

	public float InEQSAdd = 0.2f;

	public float OutEQSMinus = 0.4f;

	[Header("以下参数暂时用不到")]
	public float SunuckAway_DistanceForStealth = 8f;

	public float TimeForAdvancing = 6f;

	public float TimeForFlanking = 6f;

	public int MinShooters = 3;

	public int MaxShooters = 4;

	public float TimeDelayToReplaceAnEngager = 6f;

	[Header("其他参数")]
	[Tooltip("处在准心的AI计算分数时会乘以这个数值,与AISenseDamageConfig中的InCrosshairMulti不同的是,那个InCrosshairMulti仅仅是对伤害的威胁值进行加法")]
	public float InCrosshairScoreAdd;

	public float CurrentTargetScoreAdd;

	[Tooltip("【同伴】非战斗状态下是否跟随玩家的速度限制")]
	public float FollowPlayerSpeedLimit = 1f;

	[Tooltip("距离玩家最远距离，超过则进行传送")]
	public float MaxDistanceToPlayer = 2f;

	public float HitColorDuration = 0.25f;
}
