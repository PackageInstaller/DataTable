using Azur.Core.MMap;
using Gameplay.Utility;
using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

internal class ElementSwitchExecutor : IEffectExecutor
{
	public void Execute(ConfigTriggerElementEffect effect, EntityHandle target, int effectIndex, ElementTriggerDataBase triggerData, ElementTriggerDataBase baseTriggerData, TriggerElementContext context, BaseElement owner)
	{
		using (new ProfilerScopeName("EE.ElementSwitch.Execute"))
		{
			if (context.SwitchElementMap.ContainsKey(effectIndex))
			{
				return;
			}
			ConfigObject targetElement = effect.targetElement;
			if (targetElement == null)
			{
				return;
			}
			AliveEntity entity = target.GetEntity<AliveEntity>();
			if (entity != null)
			{
				CustomBattleVerifyInfo verifyInfo = owner.CreateRelatedVerifyInfo();
				if (triggerData != null)
				{
					verifyInfo.opTime = triggerData.opTimeMs;
				}
				IElement element = ElementRuntimeTypeMap.ParseToElement(targetElement);
				element.SetExecutor(owner.GetExecutor(), target, owner.GetSource());
				element?.Parse(targetElement, new SkillSourceStruct(owner.skillId, owner.skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, owner.elementId)), verifyInfo);
				entity.Execute(element);
				context.SwitchElementMap.Add(effectIndex, element);
				TriggerOnSkillReady(owner);
			}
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
