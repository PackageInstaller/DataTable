using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.MakeDamageOrHealWithTargetPassive)]
public class MakeDamageOrHealWithTargetPassiveAction : SkillActionBase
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
					RealMakeEffect(executeParam, OwnerWorld, list[i].ID, entityId, Config);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			RealMakeEffect(executeParam, OwnerWorld, num, entityId, Config);
		}
	}

	private void RealMakeEffect(FSkillActionExecuteParam executeParam, World world, uint targetEntityId, uint casterEntityId, SkillActionConfig Config)
	{
		int byIndex = Config.ActionParamA.GetByIndex(0);
		int byIndex2 = Config.ActionParamA.GetByIndex(1);
		float paramB = (float)Config.ActionParamA.GetByIndex(2) * 0.001f;
		int byIndex3 = Config.ActionParamA.GetByIndex(3);
		bool flag = Config.ActionParamA.GetByIndex(4) == 1;
		List<int> actionParamC = Config.ActionParamC;
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
		if (component == null)
		{
			return;
		}
		int num = 0;
		if (component.PassiveSkillComp.AllSkillDic.TryGetValue(byIndex, out PassiveSkillBase value))
		{
			num = value.GetStack();
		}
		float effectNum = GetEffectNum(num, paramB, byIndex3);
		switch (byIndex2)
		{
		case 0:
		{
			int id = Config.Id;
			BDSource bDSource = executeParam.BDSource;
			ApplyDamageInfo takeDamageInfo = ApplyDamageInfo.SpawnNew_ApplyDamageInfo(targetEntityId, casterEntityId, effectNum, -1, EDamageWay.PassiveSkill, 0u, id, 0, EDamageAttributeMarkers.Normal, EDamageType.Direct, actionParamC, -1, default, bDSource);
			GamePlayStaticUtils.ApplyDamageTo(OwnerWorld, takeDamageInfo);
			break;
		}
		case 1:
		case 2:
		{
			ApplyHealInfo oneObject = CommonObjectPool.Instance().GetOneObject<ApplyHealInfo>();
			if (byIndex2 == 1)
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
		if (flag)
		{
			PassiveSkillUtils.RemovePassiveSKill(OwnerWorld, targetEntityId, casterEntityId, byIndex);
		}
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
