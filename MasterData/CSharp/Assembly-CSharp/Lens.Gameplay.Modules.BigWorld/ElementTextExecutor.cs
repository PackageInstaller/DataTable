using Azur.Core.MMap;
using Gameplay.Utility;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

internal class ElementTextExecutor : IEffectExecutor
{
	public void Execute(ConfigTriggerElementEffect effect, EntityHandle target, int effectIndex, ElementTriggerDataBase triggerData, ElementTriggerDataBase baseTriggerData, TriggerElementContext context, BaseElement owner)
	{
		using (new ProfilerScopeName("EE.ElementText.Execute"))
		{
			if (effect.param1 != 0 && owner.executor?.entity?.data is AliveData)
			{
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
