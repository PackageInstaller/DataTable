using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.ItemBehaviour;

public class ItemBehaviourUtil
{
	public static void AddElement(ItemEntity itemEntity, AliveEntity target, int elementId)
	{
		ConfigObject element = SkillConfigManager.GetElement(elementId);
		if (!(element == null))
		{
			CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
			{
				skillVerifyType = SkillVerifyType.SkillVerifyTypeSkill,
				source_id = itemEntity.data.configId,
				opTime = (ulong)TimeUtility.NowMillisecond
			};
			IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
			element2.SetExecutor(itemEntity.BindHandle, target.BindHandle, itemEntity.data.owner);
			element2?.Parse(element, new SkillSourceStruct(itemEntity.data.ownSkillId, 0, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeNone, itemEntity.data.configId)), verifyInfo);
			target.Execute(element2);
		}
	}

	public static void CastSkill(ItemEntity itemEntity)
	{
		int value = itemEntity.data.behaviourData.GetValue<int>("skillSlot");
		if (value <= 0)
		{
			return;
		}
		SkillProperty.Skill skillBySlot = itemEntity.data.skillProperty.GetSkillBySlot(value);
		if (skillBySlot == null)
		{
			MJLog.LogError("技能槽位{0}没有技能", value);
			return;
		}
		EntityHandle value2 = itemEntity.data.behaviourData.GetValue<EntityHandle>("skillCastTarget");
		Vector3 vector = itemEntity.data.behaviourData.GetValueOrDefault("skillCastPos", Vector3.zero);
		Vector3 valueOrDefault = itemEntity.data.behaviourData.GetValueOrDefault("skillCastOffset", Vector3.zero);
		if (value2 != null)
		{
			itemEntity.data.SetLockTarget(value2);
			vector = value2.entity.data.transform.position + valueOrDefault;
		}
		else
		{
			vector += valueOrDefault;
		}
		itemEntity.data.SetLockPosition(vector);
		if (skillBySlot.id != itemEntity.data.skillSyncInfo.curSkillId)
		{
			using SkillStopTransmitArgs args = ClassManager.Get<SkillStopTransmitArgs>();
			itemEntity.Transmit(ETransmitType.SkillStop, args);
		}
		using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
		skillTransmitArgs.skillId = skillBySlot.id;
		skillTransmitArgs.isRotateToTarget = false;
		itemEntity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
	}

	public static void GoDie(ItemEntity itemEntity)
	{
		EntityManager.OnEntityDead(itemEntity.data.entityId, triggerDyingHandler: false);
	}

	public static void FollowOwner(ItemEntity itemEntity)
	{
		if (itemEntity.deltaTimeFrame > 0f)
		{
			itemEntity.data.owner?.GetEntity<AliveEntity>();
			AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.IsValid())
			{
				Vector3 position = itemEntity.data.transform.position;
				Vector3 position2 = aliveEntity.data.transform.position;
				itemEntity.Translate((position2 - position) / itemEntity.deltaTimeFrame);
			}
		}
	}
}
