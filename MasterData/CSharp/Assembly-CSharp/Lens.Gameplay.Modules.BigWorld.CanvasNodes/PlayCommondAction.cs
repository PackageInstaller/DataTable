using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("播放指挥官动作召唤奇波")]
[Name("播放指挥官动作", 0)]
public class PlayCommondAction : ActionTask
{
	[Name("动作名字", 0)]
	public BBParameter<string> actionName = "Skill5";

	private bool isPlaying;

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (!isPlaying)
		{
			entity.GetEntity<AliveEntity>().data.animator.CrossFadeInFixedTime(actionName.value, 0.25f);
			isPlaying = true;
		}
		else if (entity.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.2)
		{
			entity.GetEntity<AliveEntity>().data.aiProperty.isPlayingCommondAction = true;
			isPlaying = false;
			EndAction(success: true);
		}
	}
}
