using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class AvatarRendererSystem : ReactiveSystemBase<Game>
{
	protected override void OnCreate()
	{
		monitors += GetContext<Game>().GetGroup(Matcher.AllOf(ComponentIndex<Game, RenderSettingComponent>.value)).OnModified(OnRenderSettingModify);
	}

	private void OnRenderSettingModify(List<Entity> entities)
	{
		foreach (Entity entity in entities)
		{
			entity.GetComponent<RenderSettingComponent, Game>();
		}
	}
}
