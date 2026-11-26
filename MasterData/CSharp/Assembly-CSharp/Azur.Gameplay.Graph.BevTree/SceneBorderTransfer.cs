using Azur.Gameplay.World.Proxy;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("场景边界传送", 0)]
[Description("场景边界部分区域可以执行场景传送功能")]
public class SceneBorderTransfer : CommonUpdateBaseAction
{
	[Name("传送点id", 0)]
	public BBParameter<int> worldBorthPosId;

	[Name("读条时间", 0)]
	public BBParameter<float> time;

	[Name("传送类型", 0)]
	public BBParameter<ETranslateLoadingType> transferShowType = ETranslateLoadingType.Default;

	private bool transferring;

	private SceneBorderTransferCountdownArgs countdownArgs = new SceneBorderTransferCountdownArgs();

	protected override EStartStatus OnStart()
	{
		countdownArgs.posId = worldBorthPosId.value;
		countdownArgs.isTransfer = true;
		countdownArgs.countdown = time.value;
		return EStartStatus.Running;
	}

	protected override bool OnPlay()
	{
		if (transferring)
		{
			return true;
		}
		float num = time.value - elapsedTime;
		if (num <= 0f)
		{
			countdownArgs.isTransfer = false;
			countdownArgs.countdown = 0f;
			ExternalManager.DispatchEvent(EExternalEventType.SceneBorderTransferCountdown, countdownArgs);
			WorldAdapter.setTransferPosId(worldBorthPosId.value, (int)transferShowType.value, TransferOver);
			transferring = true;
			OnEndPlay();
			return true;
		}
		countdownArgs.isTransfer = true;
		countdownArgs.countdown = num;
		ExternalManager.DispatchEvent(EExternalEventType.SceneBorderTransferCountdown, countdownArgs);
		return false;
	}

	protected override void OnStop()
	{
		countdownArgs.isTransfer = false;
		countdownArgs.countdown = time.value - elapsedTime;
		ExternalManager.DispatchEvent(EExternalEventType.SceneBorderTransferCountdown, countdownArgs);
	}

	private void TransferOver()
	{
		transferring = false;
	}
}
