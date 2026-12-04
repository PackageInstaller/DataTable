using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class AbilitySlotHandleSystem : ExecuteSystemBase<Game>
{
	public AbilitySlotHandleSystem(IMatcher matcher)
		: base(matcher)
	{
	}

	public AbilitySlotHandleSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1002);
	}

	public override void Execute()
	{
		World world = GetWorld();
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		foreach (Entity curEntity in entities)
		{
			HandleAbilitySlot(world, curEntity);
		}
	}

	private void HandleAbilitySlot(World world, Entity curEntity)
	{
		curEntity.GetComponent<AbilitySlotComponent, Game>();
	}
}
