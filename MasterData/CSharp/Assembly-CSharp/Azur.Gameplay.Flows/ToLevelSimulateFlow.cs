using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;

namespace Azur.Gameplay.Flows;

public class ToLevelSimulateFlow : BaseFlow
{
	protected override async UniTask OnStart()
	{
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: false);
		LoadingAdapter.SetLoadingUIVisible(visible: true);
		UIManager.BackToRoot();
		await UniTask.WaitForSeconds(0.6f);
		CameraManager.ActivateTactics(ECameraType.NewWorld);
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.LateCutWorldStart);
	}

	protected override void OnUpdate()
	{
		LoadingAdapter.SyncLoadingProgress(Progress);
	}

	protected override void OnComplete()
	{
		if (CameraManager.IsFollowingVirtualPoint)
		{
			CameraManager.PlayBindTarget(null);
		}
		LoadingAdapter.SetLoadingUIVisible(visible: false);
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.CutWorldComplete);
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: true);
	}
}
