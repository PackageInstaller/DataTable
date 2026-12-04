using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.MakeDamageOrHealWithDamage)]
public class MakeDamageOrHealWithDamageAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (OwnerWorld.IsRunningClient() && !OwnerWorld.IsStandalone)
		{
			return;
		}
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		if (Config.ActionParamB.Count > 1)
		{
			int byIndex = Config.ActionParamB.GetByIndex(1);
			TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, num, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					RealMakeEffect(OwnerWorld, list[i].ID, entityId, executeParam, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealMakeEffect(OwnerWorld, num, entityId, executeParam, Config);
		}
	}

	private void RealMakeEffect(World world, uint targetEntityId, uint casterEntityId, FSkillActionExecuteParam executeParam, SkillActionConfig Config)
	{
		int byIndex = Config.ActionParamA.GetByIndex(0);
		float num = (float)Config.ActionParamA.GetByIndex(1) * 0.001f;
		float paramB = (float)Config.ActionParamA.GetByIndex(2) * 0.001f;
		int byIndex2 = Config.ActionParamA.GetByIndex(3);
		List<int> actionParamC = Config.ActionParamC;
		ApplyDamageInfo applyDamageInfo = GetApplyDamageInfo(executeParam);
		if (applyDamageInfo == null)
		{
			return;
		}
		float paramA = (float)applyDamageInfo.DamageNum.TotalDamageNum * num;
		float effectNum = GetEffectNum(paramA, paramB, byIndex2);
		switch (byIndex)
		{
		case 0:
		{
			ApplyDamageInfo takeDamageInfo = ApplyDamageInfo.SpawnNew_ApplyDamageInfo(targetEntityId, casterEntityId, effectNum, -1, EDamageWay.PassiveSkill, casterEntityId, Config.Id, (int)TeamUtils.GetTeamGroupId(OwnerWorld, casterEntityId), EDamageAttributeMarkers.Normal, EDamageType.Direct, actionParamC, -1, default, executeParam.BDSource);
			GamePlayStaticUtils.ApplyDamageTo(OwnerWorld, takeDamageInfo);
			break;
		}
		case 1:
		case 2:
		{
			ApplyHealInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyHealInfo>();
			if (byIndex == 1)
			{
				oneObject.HealNum.HealthNum = effectNum;
			}
			else
			{
				oneObject.HealNum.ArmorNum = effectNum;
			}
			oneObject.TargetEntityId = targetEntityId;
			oneObject.CasterEntityId = casterEntityId;
			oneObject.HealWay = EHealWay.PassiveSkill;
			if (executeParam.SkillActionExecuteWay == ESkillActionExecuteWay.Ability)
			{
				oneObject.HealWay = EHealWay.Ability;
			}
			oneObject.SetGamePlayTagContainer(world, Config.ActionParamC);
			oneObject.BDSource = executeParam.BDSource;
			GamePlayStaticUtils.ApplyHealEffectTo(world, oneObject);
			break;
		}
		}
	}

	private ApplyDamageInfo? GetApplyDamageInfo(FSkillActionExecuteParam executeParam)
	{
		if (executeParam.PassiveCommandArgs == null)
		{
			return null;
		}
		if (executeParam.PassiveCommandArgs is OnHitCommandArgs onHitCommandArgs)
		{
			return onHitCommandArgs.CurApplyDamageInfo;
		}
		if (executeParam.PassiveCommandArgs is OnGetHitCommandArgs onGetHitCommandArgs)
		{
			return onGetHitCommandArgs.CurApplyDamageInfo;
		}
		if (executeParam.PassiveCommandArgs is OnCauseDamageCommandArgs onCauseDamageCommandArgs)
		{
			return onCauseDamageCommandArgs.CurApplyDamageInfo;
		}
		if (executeParam.PassiveCommandArgs is OnBeforeGetDamageCommandArgs onBeforeGetDamageCommandArgs)
		{
			return onBeforeGetDamageCommandArgs.CurApplyDamageInfo;
		}
		if (executeParam.PassiveCommandArgs is OnHurtCommandArgs onHurtCommandArgs)
		{
			return onHurtCommandArgs.CurApplyDamageInfo;
		}
		return null;
	}

	private float GetEffectNum(float paramA, float paramB, int calType)
	{
		return calType switch
		{
			0 => paramA + paramB, 
			1 => paramA - paramB, 
			2 => paramA * paramB, 
			3 => paramA / paramB, 
			_ => paramA, 
		};
	}
}
