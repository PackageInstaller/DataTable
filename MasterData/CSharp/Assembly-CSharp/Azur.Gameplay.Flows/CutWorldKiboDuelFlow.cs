using System.Diagnostics;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Gameplay.Utility;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.BlackMask;
using Protocal.ProtoID;

namespace Azur.Gameplay.Flows;

public class CutWorldKiboDuelFlow : BaseFlow
{
	private const float KiboArenaLoadingDelay = 1f;

	private ProfilerTime _pt;

	private bool old_OPEN_ENTITY_FRAMES_LOAD;

	private bool m_isCloudGame;

	private readonly TransferPresentationController m_TransferPresentation = new TransferPresentationController();

	private Stopwatch m_Watch;

	protected override async UniTask OnStart()
	{
		m_isCloudGame = RuntimeConfigurationManager.IsCloudGame;
		if (Macro.OPEN_LOADINGSCENE_SYNC_LOAD && !m_isCloudGame)
		{
			Macro.forceSyncLoadAssetMask = ACF.SetFlag(Macro.forceSyncLoadAssetMask, 1);
			Macro.isLoadingSceneBlockFrames = true;
			Macro.isLoadingSceneClearPool = true;
		}
		_pt = new ProfilerTime("CutWorldFlow::OnStart");
		old_OPEN_ENTITY_FRAMES_LOAD = Macro.OPEN_ENTITY_FRAMES_LOAD;
		Macro.OPEN_ENTITY_FRAMES_LOAD = false;
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.CutWorldStart);
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: false);
		m_Watch = Stopwatch.StartNew();
		LoadingTypeArgs taskRunningArgs = GetTaskRunningArgs<LoadingTypeArgs>();
		m_TransferPresentation.Open(taskRunningArgs.loadingType, ETransferPresentationContext.KiboDuel, taskRunningArgs.transferFadeIn, taskRunningArgs.transferFadeOut, taskRunningArgs.transferIsContinuous);
		await UniTask.WaitForSeconds(1f);
		UIManager.BackToRoot();
		BattleManager.ForceOutBattle();
		if (Macro.isLoadingSceneBlockFrames)
		{
			await UniTask.Yield();
		}
		CameraManager.ActivateTactics(ECameraType.NewWorld);
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.LateCutWorldStart);
	}

	protected override void OnUpdate()
	{
		m_TransferPresentation.UpdateProgress(Progress);
	}

	protected override void OnComplete()
	{
		_pt.Stamp("CutWorldFlow::OnComplete");
		_pt.Finish();
		m_Watch.Stop();
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.CutWorldComplete);
		NetManager.SendMessage(CSProtoIDType.CSProtoMapLoadFinish);
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: true);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.RefreshForbidFlyArea);
		m_TransferPresentation.Close("CutWorldKiboDuelFlow");
		if (Macro.OPEN_LOADINGSCENE_SYNC_LOAD && !m_isCloudGame)
		{
			Macro.forceSyncLoadAssetMask = ACF.ClearFlag(Macro.forceSyncLoadAssetMask, 1);
			Macro.isLoadingSceneBlockFrames = false;
			Macro.isLoadingSceneClearPool = false;
		}
		Macro.OPEN_ENTITY_FRAMES_LOAD = old_OPEN_ENTITY_FRAMES_LOAD;
	}

	protected override void OnEnd()
	{
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.CutWorldEnd);
	}

	protected override void OnReset()
	{
		m_TransferPresentation.Close("CutWorldKiboDuelFlow.Reset");
	}
}
