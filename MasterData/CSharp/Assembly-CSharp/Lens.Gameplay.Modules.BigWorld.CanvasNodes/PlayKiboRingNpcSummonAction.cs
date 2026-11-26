using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("播放擂台NPC召唤奇波动作")]
[Name("播放NPC召唤动作", 0)]
public class PlayKiboRingNpcSummonAction : ActionTask
{
	private bool isPlaying;

	private List<string> actionNames;

	private int actionIdx;

	protected override void OnExecute()
	{
		actionNames = KiboDuelAPI.GetMapData().GetNpcSummonAction();
		actionIdx = 0;
		base.OnExecute();
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (!isPlaying)
		{
			if (actionNames.Count <= 0)
			{
				EndAction(success: false);
				return;
			}
			entity.GetEntity<AliveEntity>().data.animator.CrossFade(actionNames.get_Item(0), 0.1f);
			isPlaying = true;
			return;
		}
		AnimatorStateInfo currentAnimatorStateInfo = entity.GetEntity<AliveEntity>().data.animator.GetCurrentAnimatorStateInfo(0);
		if (!(currentAnimatorStateInfo.normalizedTime > 0.9))
		{
			return;
		}
		for (int i = 0; i < actionNames.Count; i++)
		{
			if (actionNames.get_Item(i) == currentAnimatorStateInfo.name)
			{
				actionIdx = i;
				break;
			}
		}
		if (!PlayNextAction())
		{
			isPlaying = false;
			entity.GetEntity<AliveEntity>().data.animator.CrossFade("Idle", 0.1f);
			EndAction();
		}
	}

	private bool PlayNextAction()
	{
		actionIdx++;
		if (actionIdx >= actionNames.Count)
		{
			return false;
		}
		entity.GetEntity<AliveEntity>().data.animator.CrossFade(actionNames.get_Item(actionIdx), 0.1f);
		return true;
	}
}
