using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class SummonedDeathSystem : ReactiveSystemBase<Game>
{
	protected override void OnCreate()
	{
		monitors += GetContext<Game>().GetGroup(Matcher.AllOfTags(17, 1004)).OnAdded(OnSummonedDie);
	}

	private void OnSummonedDie(List<Entity> _entities)
	{
		foreach (Entity _entity in _entities)
		{
			_entity.GetComponent<FSMComponent>().CustomFSM?.RequestStateChange(5);
		}
	}
}
