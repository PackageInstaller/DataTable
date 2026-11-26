using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Description("设置entity为null")]
[Name("设置entity为null", 0)]
public class SetEntityIsNull : CommonOneBaseAction
{
	public BBParameter<EntityWrap> triggerEntity;

	protected override bool OnPlay()
	{
		triggerEntity.value = default;
		return true;
	}
}
