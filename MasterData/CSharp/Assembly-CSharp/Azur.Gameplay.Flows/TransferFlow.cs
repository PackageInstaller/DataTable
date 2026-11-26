using System.Threading;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.BlackMask;
using Protocal.ProtoID;

namespace Azur.Gameplay.Flows;

public class TransferFlow : BaseFlow
{
	private TagState m_transferAbility;

	private readonly TransferPresentationController m_TransferPresentation = new TransferPresentationController();

	protected override async UniTask OnStart()
	{
		CancellationToken startCancellationToken = StartCancellationToken;
		if (m_transferAbility == null)
		{
			m_transferAbility = TagStateManager.CreateState("Player/transfer");
		}
		m_transferAbility.TryActive();
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: false);
		MJLog.LogImportant("[LogTag.FLOW : {0}]场景内传送流程开始", "[GameFlow]", ELogModule.GameFlowTask);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnTransmitStart);
		LoadingTypeArgs taskRunningArgs = GetTaskRunningArgs<LoadingTypeArgs>();
		m_TransferPresentation.Open(taskRunningArgs.loadingType, ETransferPresentationContext.Standard, taskRunningArgs.transferFadeIn, taskRunningArgs.transferFadeOut, taskRunningArgs.transferIsContinuous, taskRunningArgs.transferCloseKiboLoading, EBlackMaskSource.TaskBlack, "TransferFlow");
		if (taskRunningArgs.loadingType != ETranslateLoadingType.NearNoBlack)
		{
			UIManager.BackToRoot();
		}
		BattleManager.ForceOutBattle();
		await UniTask.WaitForSeconds(0.75f, ignoreTimeScale: false, PlayerLoopTiming.Update, startCancellationToken);
		CameraManager.SetWorldCameraColliderEnable(enable: false);
		AzurAssets.SetUnloadStatus(pause: true);
	}

	protected override void OnUpdate()
	{
		m_TransferPresentation.UpdateProgress(Progress);
	}

	protected override void OnComplete()
	{
		MJLog.LogImportant("[LogTag.FLOW : {0}]场景内传送流程流程完成", "[GameFlow]", ELogModule.GameFlowTask);
		TagStateManager.ReleaseState(m_transferAbility);
		m_transferAbility = null;
		m_TransferPresentation.Close("TransferFlow");
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnTransmitOver);
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.TransferSceneComplete);
		NetManager.SendMessage(CSProtoIDType.CSProtoMapLoadFinish);
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: true);
		AzurAssets.SetUnloadStatus(pause: false);
	}

	protected override void OnEnd()
	{
		CameraManager.SetWorldCameraColliderEnable(enable: true);
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.TransferSceneEnd);
	}

	protected override void OnReset()
	{
		m_TransferPresentation.Close("TransferFlow.Reset");
	}
}
