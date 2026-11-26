using Azur.Core.MMap;
using Gameplay.Utility;
using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

internal class ElementInjectorExecutor : IEffectExecutor
{
	public void Execute(ConfigTriggerElementEffect effect, EntityHandle target, int effectIndex, ElementTriggerDataBase triggerData, ElementTriggerDataBase baseTriggerData, TriggerElementContext context, BaseElement owner)
	{
		using (new ProfilerScopeName("EE.ElementInjector.Execute"))
		{
			ConfigObject targetElement = effect.targetElement;
			if (targetElement == null)
			{
				return;
			}
			EntityHandle source = owner.GetSource();
			if (source == null || !source.IsValid())
			{
				return;
			}
			AliveEntity entity = target.GetEntity<AliveEntity>();
			if (entity == null || !entity.isAlive)
			{
				return;
			}
			CustomBattleVerifyInfo verifyInfo = owner.CreateRelatedVerifyInfo();
			if (triggerData != null)
			{
				verifyInfo.opTime = triggerData.opTimeMs;
			}
			IElement element = ElementRuntimeTypeMap.ParseToElement(targetElement);
			bool flag = (element.snapshot = owner.snapshot && owner.snapshotKey != 0);
			element.snapshotKey = (flag ? owner.snapshotKey : 0);
			element.inheritSnapshot = flag;
			element.parentUniqueId = owner.uniqueId;
			EntityHandle attacker = owner.GetAttacker();
			if (effect.bParam1 && triggerData != null)
			{
				EElementTriggerEventType triggerEventType = triggerData.triggerEventType;
				if (triggerEventType == EElementTriggerEventType.AfterReceiveDamage || triggerEventType == EElementTriggerEventType.AfterReceiveDamageActually || triggerEventType == EElementTriggerEventType.AfterReceiveCriticalDamage || triggerEventType == EElementTriggerEventType.BeforeReceiveDamage)
				{
					EntityHandle target2 = triggerData.target;
					if (target2 != null && target2.IsValid())
					{
						attacker = target2;
					}
				}
			}
			element.SetExecutor(attacker, target, source);
			element?.Parse(targetElement, new SkillSourceStruct(owner.skillId, owner.skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, owner.elementId)), verifyInfo);
			if (!flag)
			{
				element.inheritSnapshot = false;
				element.snapshotKey = 0uL;
			}
			element.isFromStackElement = owner.isFromStackElement;
			if (context.DeleteChildElementWhenFree && element.isLasting)
			{
				context.ChildElementList.Add((element.uniqueId, entity.data.entityId, entity.data.UUID));
			}
			entity.Execute(element);
			TriggerOnSkillReady(owner);
		}
	}

	private static void TriggerOnSkillReady(BaseElement owner)
	{
		using ElementTriggerParams elementTriggerParams = ClassManager.Get<ElementTriggerParams>();
		elementTriggerParams.entity = owner.GetSource();
		elementTriggerParams.element = owner;
		SmartTriggerManager.Trigger(ETriggerType.OnTriggerElementTrigger, elementTriggerParams);
	}
}
