using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.ApplyDamage)]
public class ApplyDamageAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (OwnerWorld.IsRunningClient())
		{
			PlayAudioInClient(entityId, senderId, Config);
			if (!OwnerWorld.IsStandalone)
			{
				return;
			}
		}
		if (Config.ActionParamA.Count >= 1)
		{
			float damageNum = (float)Config.ActionParamA.GetByIndex(0) * 0.001f;
			int byIndex = Config.ActionParamA.GetByIndex(1);
			bool isRealDamage = Config.ActionParamA.GetByIndex(2) == 1;
			uint damageCasterEntityID = DecideTarget(Config.ActionParamA.GetByIndex(3), entityId, senderId, casterId);
			uint targetEntityID = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
			List<int> actionParamC = Config.ActionParamC;
			EDamageWay damageWay = EDamageWay.PassiveSkill;
			if (executeParam.SkillActionExecuteWay == ESkillActionExecuteWay.Ability)
			{
				damageWay = EDamageWay.Ability;
			}
			ApplyDamageImpl(executeParam, entityId, targetEntityID, damageNum, byIndex, isRealDamage, damageCasterEntityID, damageWay, Config, actionParamC);
		}
	}

	private void ApplyDamageImpl(FSkillActionExecuteParam executeParam, uint entityId, uint targetEntityID, float damageNum, int damageType, bool isRealDamage, uint damageCasterEntityID, EDamageWay damageWay, SkillActionConfig Config, List<int> damageTags)
	{
		if (Config.ActionParamB.Count > 1)
		{
			int byIndex = Config.ActionParamB.GetByIndex(1);
			TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, targetEntityID, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					ApplyDamageToSingleEntity(executeParam, list[i].ID, damageNum, damageType, isRealDamage, damageCasterEntityID, damageWay, Config, damageTags);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			ApplyDamageToSingleEntity(executeParam, targetEntityID, damageNum, damageType, isRealDamage, damageCasterEntityID, damageWay, Config, damageTags);
		}
	}

	private void ApplyDamageToSingleEntity(FSkillActionExecuteParam executeParam, uint targetEntityID, float damageNum, int damageType, bool isRealDamage, uint damageCasterEntityID, EDamageWay damageWay, SkillActionConfig Config, List<int> damageTags)
	{
		float num = damageNum;
		switch (damageType)
		{
		case 1:
			num = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, targetEntityID, EPropertyEnum.MaxHealth) * damageNum;
			break;
		case 2:
			num = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, targetEntityID, EPropertyEnum.MaxArmor) * damageNum;
			break;
		case 3:
		{
			float finalPropertyValue2 = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, targetEntityID, EPropertyEnum.MaxHealth);
			num = (GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, targetEntityID, EPropertyEnum.MaxArmor) + finalPropertyValue2) * damageNum;
			break;
		}
		case 4:
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, damageCasterEntityID, EPropertyEnum.MaxHealth);
			num = (GamePlayStaticUtils.GetFinalPropertyValue(OwnerWorld, damageCasterEntityID, EPropertyEnum.MaxArmor) + finalPropertyValue) * damageNum;
			break;
		}
		}
		EDamageAttributeMarkers eDamageAttributeMarkers = EDamageAttributeMarkers.Normal;
		if (isRealDamage)
		{
			eDamageAttributeMarkers = EDamageAttributeMarkers.RealDamage;
		}
		Entity entity = OwnerWorld.GetEntity(targetEntityID);
		if (entity != null && PawnUtil.IsAlive(entity))
		{
			float damageNum2 = num;
			EDamageWay damageWay2 = damageWay;
			int id = Config.Id;
			uint teamGroupId = TeamUtils.GetTeamGroupId(OwnerWorld, damageCasterEntityID);
			EDamageAttributeMarkers damageAttributeMark = eDamageAttributeMarkers;
			BDSource bDSource = executeParam.BDSource;
			ApplyDamageInfo takeDamageInfo = ApplyDamageInfo.SpawnNew_ApplyDamageInfo(targetEntityID, damageCasterEntityID, damageNum2, -1, damageWay2, damageCasterEntityID, id, (int)teamGroupId, damageAttributeMark, EDamageType.Direct, damageTags, -1, default, bDSource);
			GamePlayStaticUtils.ApplyDamageTo(OwnerWorld, takeDamageInfo);
		}
	}

	private void PlayAudioInClient(uint entityId, uint senderEntityId, SkillActionConfig Config)
	{
		string byIndex = Config.ActionParamE.GetByIndex(0);
		uint num = ((Config.ActionParamB.GetByIndex(0) == 0) ? entityId : senderEntityId);
		int byIndex2 = Config.ActionParamB.GetByIndex(1);
		TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, num, entityId);
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		if (byIndex2 != 0)
		{
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex2, targetFilterContext, list);
		}
		if (Config.ActionParamB.Count > 1)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					AudioUtil.PostEvent(OwnerWorld, list[i].ID, byIndex);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			AudioUtil.PostEvent(OwnerWorld, num, byIndex);
		}
	}
}
