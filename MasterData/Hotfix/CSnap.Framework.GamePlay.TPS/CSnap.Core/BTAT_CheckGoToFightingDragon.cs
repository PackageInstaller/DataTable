using CustomGamePlay;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("Bot 是否前往大小龙", 0)]
[Category("行为树/Bot")]
public class BTAT_CheckGoToFightingDragon : BT_ConditionTask
{
	[Name("检查掩码", 0)]
	[Tooltip("选择需要执行的检查项，所有选中的检查项都必须通过")]
	public CheckGoToFightingDragonMask CheckMask = (CheckGoToFightingDragonMask)(-1);

	[Name("当前战斗目标", 0)]
	public BBParameter<int> CurrentTarget;

	[Name("随机结果缓存时间（秒）", 0)]
	[Tooltip("随机结果的有效时间，超过这个时间会重新随机")]
	public BBParameter<float> RandomResultCacheTime = 18f;

	private bool? cachedRandomResult;

	private float cacheTimestamp;

	[Name("防御塔被攻击时间阈值", 0)]
	public BBParameter<float> TurretBeAttackedTime = 5f;

	[Name("正在被龙坑外玩家攻击时间阈值", 0)]
	public BBParameter<float> BeRoleOutDradonAttackedTime = 3f;

	[Name("龙区队友最小人数", 0)]
	public BBParameter<int> MinTeammateCount = 0;

	[Name("龙区队友足够人数", 0)]
	public BBParameter<int> EnoughTeammateCount = 3;

	[Name("失败的检查项（只读）", 0)]
	[Tooltip("记录哪些检查项失败了，可以在程序中使用")]
	public CheckGoToFightingDragonMask FailedChecks;

	[Name("失败原因描述（只读）", 0)]
	[Tooltip("失败原因的文本描述，用于调试显示")]
	public BBParameter<string> FailureReasonDescription = "";

	private int teamIndex;

	public string GetFailureDescription()
	{
		return string.Empty;
	}

	protected override string OnInit()
	{
		string result = base.OnInit();
		if (PawnUtil.GetCombatActor(Context.OwnerEntity) is ITeamAgentGetter teamAgentGetter)
		{
			uint teamGroupID = teamAgentGetter.GetTeamGroupID();
			teamIndex = (int)(teamGroupID - 1);
		}
		return result;
	}

	protected override bool OnCheck()
	{
		FailedChecks = CheckGoToFightingDragonMask.None;
		if ((CheckMask & CheckGoToFightingDragonMask.CheckIsFightingDragon) != 0 && !LevelUtils.IsFightingDragon(Context.AttachedEntityWorld))
		{
			FailedChecks = CheckGoToFightingDragonMask.CheckIsFightingDragon;
			FailureReasonDescription.value = GetFailureDescription();
			return false;
		}
		if ((CheckMask & CheckGoToFightingDragonMask.CheckHasDragonCanFight) != 0 && !LevelUtils.HasDragonCanFight(Context.AttachedEntityWorld))
		{
			FailedChecks = CheckGoToFightingDragonMask.CheckHasDragonCanFight;
			FailureReasonDescription.value = GetFailureDescription();
			return false;
		}
		if ((CheckMask & CheckGoToFightingDragonMask.CheckNotInDragonArea) != 0 && Context.OwnerEntity.HasTag(61))
		{
			FailedChecks = CheckGoToFightingDragonMask.CheckNotInDragonArea;
			FailureReasonDescription.value = GetFailureDescription();
			return false;
		}
		if ((CheckMask & CheckGoToFightingDragonMask.CheckCurTargetNotPawn) != 0 && !CheckCurrentTargetNotPawn())
		{
			FailedChecks = CheckGoToFightingDragonMask.CheckCurTargetNotPawn;
			FailureReasonDescription.value = GetFailureDescription();
			return false;
		}
		if ((CheckMask & CheckGoToFightingDragonMask.CheckBeAttackNow) != 0 && CheckBeAttackByRoleOutDragon())
		{
			FailedChecks = CheckGoToFightingDragonMask.CheckBeAttackNow;
			FailureReasonDescription.value = GetFailureDescription();
			return false;
		}
		if ((CheckMask & CheckGoToFightingDragonMask.CheckTurretNotBeAttacked) != 0 && CheckTurretBeAttacked())
		{
			FailedChecks = CheckGoToFightingDragonMask.CheckTurretNotBeAttacked;
			FailureReasonDescription.value = GetFailureDescription();
			return false;
		}
		if ((CheckMask & CheckGoToFightingDragonMask.CheckDragonAreaTeammate) != 0 && !CheckDragonAreaTeammate())
		{
			FailedChecks = CheckGoToFightingDragonMask.CheckDragonAreaTeammate;
			FailureReasonDescription.value = GetFailureDescription();
			return false;
		}
		if ((CheckMask & CheckGoToFightingDragonMask.CheckChooseFightDragon) != 0 && !CheckChooseFightDragon())
		{
			FailedChecks = CheckGoToFightingDragonMask.CheckChooseFightDragon;
			FailureReasonDescription.value = GetFailureDescription();
			return false;
		}
		FailureReasonDescription.value = GetFailureDescription();
		return true;
	}

	private bool CheckCurrentTargetNotPawn()
	{
		if (CurrentTarget.value == 0)
		{
			return true;
		}
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)CurrentTarget.value);
		if (entity != null && PawnUtil.IsAlive(entity) && entity.HasTag(1001))
		{
			return false;
		}
		return true;
	}

	private bool CheckBeAttackByRoleOutDragon()
	{
		RoleAvatarStateComponent component = Context.OwnerEntity.GetComponent<RoleAvatarStateComponent, Game>();
		if (component == null)
		{
			return false;
		}
		if (component.LastestRayDamageByRoleFrame == 0)
		{
			return false;
		}
		World attachedEntityWorld = Context.AttachedEntityWorld;
		if ((float)(attachedEntityWorld.CommandFrame - component.LastestRayDamageByRoleFrame) * attachedEntityWorld.ConstantCommandFrameInterval < BeRoleOutDradonAttackedTime.value)
		{
			return true;
		}
		return false;
	}

	private bool CheckTurretBeAttacked()
	{
		World attachedEntityWorld = Context.AttachedEntityWorld;
		ARAMGameModeComponent singletonComponent = attachedEntityWorld.GetSingletonComponent<ARAMGameModeComponent>();
		if (singletonComponent == null || singletonComponent.TurretBeAtackedFrame.Count <= teamIndex)
		{
			return false;
		}
		if (singletonComponent.TurretBeAtackedFrame.get_Item(teamIndex) == 0)
		{
			return false;
		}
		if ((float)(attachedEntityWorld.CommandFrame - singletonComponent.TurretBeAtackedFrame.get_Item(teamIndex)) * attachedEntityWorld.ConstantCommandFrameInterval < TurretBeAttackedTime.value)
		{
			return true;
		}
		return false;
	}

	private bool CheckDragonAreaTeammate()
	{
		DragonAreaStateComponent singletonComponent = Context.AttachedEntityWorld.GetSingletonComponent<DragonAreaStateComponent>();
		if (singletonComponent == null || singletonComponent.TeamNum == 0)
		{
			return false;
		}
		if (teamIndex < 0 || teamIndex >= singletonComponent.TeamNumList.Count)
		{
			return false;
		}
		if (MinTeammateCount.value < singletonComponent.TeamNumList.get_Item(teamIndex))
		{
			return singletonComponent.TeamNumList.get_Item(teamIndex) <= EnoughTeammateCount.value;
		}
		return false;
	}

	private bool CheckChooseFightDragon()
	{
		AiRoleAttrTableInterface iConfigData = GameConfigManager.GetIConfigData<AiRoleAttrTableInterface>(Context.AttachedEntityWorld);
		RoleAvatarInfoComponent component = Context.OwnerEntity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (iConfigData == null || component == null)
		{
			return false;
		}
		float time = Time.time;
		if (cachedRandomResult.HasValue && time - cacheTimestamp < RandomResultCacheTime.value)
		{
			return cachedRandomResult.Value;
		}
		bool flag = RandomUtil.worldRandomFloat(0f, 1f) < iConfigData.GetAIDragonProbability(component.AiId);
		cachedRandomResult = flag;
		cacheTimestamp = time;
		return flag;
	}
}
