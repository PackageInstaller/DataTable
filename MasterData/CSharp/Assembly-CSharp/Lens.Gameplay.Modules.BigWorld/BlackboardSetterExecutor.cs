using Azur.Core.MMap;
using Gameplay.Utility;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

internal class BlackboardSetterExecutor : IEffectExecutor
{
	public void Execute(ConfigTriggerElementEffect effect, EntityHandle target, int effectIndex, ElementTriggerDataBase triggerData, ElementTriggerDataBase baseTriggerData, TriggerElementContext context, BaseElement owner)
	{
		using (new ProfilerScopeName("EE.BlackboardSetter.Execute"))
		{
			AliveEntity entity = target.GetEntity<AliveEntity>();
			if (entity?.ai?.graph?.blackboard != null)
			{
				switch (effect.param1)
				{
				case 0:
					entity.ai.graph.blackboard.SetVariableValue(effect.strParam1, effect.param2);
					break;
				case 1:
					entity.ai.graph.blackboard.SetVariableValue(effect.strParam1, effect.fParam1);
					break;
				}
			}
		}
	}
}
