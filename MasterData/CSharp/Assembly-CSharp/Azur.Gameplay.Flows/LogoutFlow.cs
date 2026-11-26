using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;

namespace Azur.Gameplay.Flows;

public class LogoutFlow : BaseFlow
{
	protected override async UniTask OnStart()
	{
		LoadingAdapter.SetLoadingUIVisible(visible: true);
		await UniTask.WaitForSeconds(0.75f);
		UIManager.BackToRoot();
		UIManager.BackAllFree();
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		LoadingAdapter.SyncLoadingProgress(Progress);
	}

	protected override void OnComplete()
	{
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.LogoutGameOver);
		LoadingAdapter.SetLoadingUIVisible(visible: false);
		base.OnComplete();
	}
}
