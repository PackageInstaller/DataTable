using System.Threading;
using Cysharp.Threading.Tasks;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class BattleRenderBaseController : TController
{
	protected BattleRenderContrller ctrl;

	public async UniTask Initialize(BattleRenderContrller renderCtrl, CancellationToken loadingCancel)
	{
		ctrl = renderCtrl;
		await OnInitialize(loadingCancel);
		loadingCancel.ThrowIfCancellationRequested();
	}

	protected virtual async UniTask OnInitialize(CancellationToken loadingCancel)
	{
	}

	public void BeforeRestart(BattleEnterPOD result)
	{
		OnBeforeRestart(result);
	}

	protected virtual void OnBeforeRestart(BattleEnterPOD result)
	{
	}

	public async UniTask AfterRestart(BattleEnterPOD result, CancellationToken cancel)
	{
		await OnAfterRestart(result, cancel);
		cancel.ThrowIfCancellationRequested();
	}

	protected virtual async UniTask OnAfterRestart(BattleEnterPOD result, CancellationToken cancel)
	{
	}

	protected override void OnDispose()
	{
		ctrl = null;
	}
}
