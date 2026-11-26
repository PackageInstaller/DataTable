using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

internal interface IEffectExecutor
{
	void Execute(ConfigTriggerElementEffect effect, EntityHandle target, int effectIndex, ElementTriggerDataBase triggerData, ElementTriggerDataBase baseTriggerData, TriggerElementContext context, BaseElement owner);
}
