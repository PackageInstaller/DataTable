using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/Common")]
[Name("切换动画覆写层", 0)]
[Description("使用PlayableAnimator控制entity切换覆写动画类型")]
public class AnimatorOverrideChange : ActionTask
{
	[Name("覆写类型Id", 0)]
	public int overrideTypeId;

	protected override void OnExecute()
	{
		if (entity.GetEntity<AliveEntity>().data.animator != null)
		{
			entity.GetEntity<AliveEntity>().data.animator.SetOverrideTypeId(overrideTypeId);
		}
		EndAction();
	}
}
