#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.AddPassiveSkillToAbilityTargetEntity)]
public class AddPassiveSkillToAbilityTargetEntityAction : SkillActionBase
{
	private const int ExpirationSecond = 5;

	public override SkillActionContextBase AllocSkillActionContextBase()
	{
		AddPassiveSkillToAbilityTargetEntityActionContext oneObject = CommonObjectPool.Instance().GetOneObject<AddPassiveSkillToAbilityTargetEntityActionContext>();
		oneObject.Reset();
		return oneObject;
	}

	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (executeParam.SkillActionExecuteWay != ESkillActionExecuteWay.PassiveSkill)
		{
			return;
		}
		if (executeParam.PassiveTriggerTiming == EPassiveSkillActionTriggerTiming.SkillRemove)
		{
			OnExecuteRemove(entityId, senderId, casterId, Config, ref executeParam);
		}
		else
		{
			if (!OwnerWorld.IsRunningDedicatedServer() && !OwnerWorld.IsStandalone)
			{
				return;
			}
			if (executeParam.ActionContextBase == null || !(executeParam.ActionContextBase is AddPassiveSkillToAbilityTargetEntityActionContext addPassiveSkillToAbilityTargetEntityActionContext))
			{
				Log.Error($"[AddPassiveSkillToAbilityTargetEntityAction] id:{Config.Id} executeParam.ActionContextBase is not AddPassiveSkillToAbilityTargetEntityActionContext");
				return;
			}
			Entity entity = OwnerWorld.GetEntity(entityId);
			if (entity == null)
			{
				return;
			}
			PlayerAimViewComponent playerAimViewComponent = entity.Get<PlayerAimViewComponent>();
			if (playerAimViewComponent == null)
			{
				return;
			}
			int byIndex = Config.ActionParamA.GetByIndex(0);
			int byIndex2 = Config.ActionParamB.GetByIndex(0);
			int byIndex3 = Config.ActionParamB.GetByIndex(1);
			if (byIndex2 > 0 && CheckCoolDownChange(OwnerWorld, entity, Config, addPassiveSkillToAbilityTargetEntityActionContext, ref executeParam, playerAimViewComponent))
			{
				return;
			}
			uint lastAddEntityId = addPassiveSkillToAbilityTargetEntityActionContext.LastAddEntityId;
			uint num = playerAimViewComponent.AbilityTargetEntityId;
			if (math.abs((int)(OwnerWorld.CommandFrame - playerAimViewComponent.AbilityReportCommandFrame)) > 5 * OwnerWorld.CommandFrameRate)
			{
				num = 0u;
			}
			int num2 = (addPassiveSkillToAbilityTargetEntityActionContext.IsCooldownState ? byIndex3 : byIndex);
			if (num != lastAddEntityId && (num == 0 || !PassiveSkillUtils.IsPassiveSkillExist(OwnerWorld, num, num2)))
			{
				if (lastAddEntityId != 0)
				{
					RealRemovePassiveSkill(OwnerWorld, Config, num2, entity.ID, lastAddEntityId, ref executeParam);
				}
				addPassiveSkillToAbilityTargetEntityActionContext.LastAddEntityId = num;
				if (num != 0)
				{
					RealAddPassiveSkill(OwnerWorld, Config, num2, entity.ID, num, ref executeParam);
				}
			}
		}
	}

	private void OnExecuteRemove(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, ref FSkillActionExecuteParam executeParam)
	{
		if (OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone)
		{
			if (executeParam.ActionContextBase == null || !(executeParam.ActionContextBase is AddPassiveSkillToAbilityTargetEntityActionContext addPassiveSkillToAbilityTargetEntityActionContext))
			{
				Log.Error($"[AddPassiveSkillToAbilityTargetEntityAction] id:{Config.Id} executeParam.ActionContextBase is not AddPassiveSkillToAbilityTargetEntityActionContext");
			}
			else if (addPassiveSkillToAbilityTargetEntityActionContext.LastAddEntityId != 0)
			{
				int byIndex = Config.ActionParamA.GetByIndex(0);
				Config.ActionParamB.GetByIndex(0);
				int byIndex2 = Config.ActionParamB.GetByIndex(1);
				int skillId = (addPassiveSkillToAbilityTargetEntityActionContext.IsCooldownState ? byIndex2 : byIndex);
				RealRemovePassiveSkill(OwnerWorld, Config, skillId, entityId, addPassiveSkillToAbilityTargetEntityActionContext.LastAddEntityId, ref executeParam);
			}
		}
	}

	private bool CheckCoolDownChange(World world, Entity entity, SkillActionConfig Config, AddPassiveSkillToAbilityTargetEntityActionContext context, ref FSkillActionExecuteParam executeParam, PlayerAimViewComponent playerAimViewComponent)
	{
		int byIndex = Config.ActionParamA.GetByIndex(0);
		int byIndex2 = Config.ActionParamB.GetByIndex(0);
		int byIndex3 = Config.ActionParamB.GetByIndex(1);
		if (byIndex2 == 0)
		{
			return false;
		}
		if (context.IsCooldownState)
		{
			if (!PassiveSkillUtils.IsPassiveSkillExist(world, entity.ID, byIndex2))
			{
				uint lastAddEntityId = context.LastAddEntityId;
				uint abilityTargetEntityId = playerAimViewComponent.AbilityTargetEntityId;
				if (lastAddEntityId != 0)
				{
					RealRemovePassiveSkill(world, Config, byIndex3, entity.ID, lastAddEntityId, ref executeParam);
				}
				if (abilityTargetEntityId != 0 && !PassiveSkillUtils.IsPassiveSkillExist(world, abilityTargetEntityId, byIndex))
				{
					RealAddPassiveSkill(world, Config, byIndex, entity.ID, abilityTargetEntityId, ref executeParam);
					context.LastAddEntityId = abilityTargetEntityId;
				}
				else
				{
					context.LastAddEntityId = 0u;
				}
				context.IsCooldownState = false;
				return true;
			}
		}
		else if (PassiveSkillUtils.IsPassiveSkillExist(world, entity.ID, byIndex2))
		{
			uint lastAddEntityId2 = context.LastAddEntityId;
			uint abilityTargetEntityId2 = playerAimViewComponent.AbilityTargetEntityId;
			if (lastAddEntityId2 != 0)
			{
				RealRemovePassiveSkill(world, Config, byIndex, entity.ID, lastAddEntityId2, ref executeParam);
			}
			if (abilityTargetEntityId2 != 0 && !PassiveSkillUtils.IsPassiveSkillExist(world, abilityTargetEntityId2, byIndex3))
			{
				RealAddPassiveSkill(world, Config, byIndex3, entity.ID, abilityTargetEntityId2, ref executeParam);
				context.LastAddEntityId = abilityTargetEntityId2;
			}
			else
			{
				context.LastAddEntityId = 0u;
			}
			context.IsCooldownState = true;
			return true;
		}
		return false;
	}

	private void RealAddPassiveSkill(World ownerWorld, SkillActionConfig Config, int skillId, uint casterEntityId, uint targetEntityId, ref FSkillActionExecuteParam executeParam)
	{
		if (skillId == executeParam.PassiveSkillBase?.SkillID)
		{
			Log.Error($"[AddPassiveSkillAction][exception] PassiveId:{skillId}] repeat add self!!! checkConfig!!!");
			return;
		}
		PassiveSkillFromParams fromParams = PassiveSkillFromParams.Default();
		fromParams.targetEntity = ownerWorld.GetEntity(targetEntityId);
		fromParams.casterEntity = ownerWorld.GetEntity(casterEntityId);
		fromParams.skillId = skillId;
		fromParams.BDSource = executeParam.BDSource;
		fromParams.RankFactorThousand = executeParam.RankFactor.RankFactorThousand;
		fromParams.addStack = 1;
		PassiveSkillUtils.AddPassiveSkill(ownerWorld, fromParams);
		if (executeParam.SkillActionExecuteWay == ESkillActionExecuteWay.PassiveSkill && executeParam.PassiveSkillBase != null && casterEntityId == targetEntityId)
		{
			executeParam.PassiveSkillBase.AddBindingPassiveId(skillId);
		}
	}

	private void RealRemovePassiveSkill(World ownerWorld, SkillActionConfig Config, int skillId, uint casterEntityId, uint targetEntityId, ref FSkillActionExecuteParam executeParam)
	{
		if (skillId == executeParam.PassiveSkillBase?.SkillID)
		{
			Log.Error($"[AddPassiveSkillAction][exception] PassiveId:{skillId}] repeat remove self!!! checkConfig!!!");
		}
		else
		{
			PassiveSkillUtils.RemovePassiveSKill(ownerWorld, targetEntityId, casterEntityId, skillId, 0, executeParam.BDSource);
		}
	}
}
