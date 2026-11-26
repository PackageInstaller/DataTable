using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/Common")]
[Description("强制退出Break状态")]
[Name("强制退出Break状态", 0)]
[Icon("WheelchairMove", false, "")]
public class ForceExitWeakBreak : ActionTask
{
	private bool isNeedWaitExitBreak;

	protected override void OnExecute()
	{
		if (!entity.GetEntity<AliveEntity>().data.controlProperty.inWeakState)
		{
			EndAction(success: true);
			return;
		}
		isNeedWaitExitBreak = true;
		if (entity.GetEntity<AliveEntity>().data.controlProperty.GetWeakState() == EWeakBreakState.WeakBreaking)
		{
			entity.GetEntity<AliveEntity>().Transmit(ETransmitType.ForceExitWeakBreak, null);
		}
	}

	protected override void OnUpdate()
	{
		if (isNeedWaitExitBreak && !entity.GetEntity<AliveEntity>().data.animator.GetCurrentStateName(0).Contains("Break") && entity.GetEntity<AliveEntity>().data.controlProperty.GetWeakState() == EWeakBreakState.None)
		{
			EndAction(success: true);
		}
	}

	protected override void OnStop()
	{
		isNeedWaitExitBreak = false;
	}
}
