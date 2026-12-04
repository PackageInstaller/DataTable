using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class EntranceStageSystem : MonoUpdateSystemBase<Game>
{
	public EntranceStageSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, EntranceStageFsmComponent>.value);
	}

	protected override void MonoUpdate(Entity entity, float deltaTime)
	{
		EntranceStageFsmComponent component = entity.GetComponent<EntranceStageFsmComponent, Game>();
		if (component != null && component.CustomFSM != null && component.CustomFSM.HasInitFSM)
		{
			component.CustomFSM.OnLogic(deltaTime);
			if (entity.IsAutonomousEntity(GetWorld()))
			{
				component.CurrentState = component.CustomFSM.ActiveState.name;
			}
		}
	}
}
