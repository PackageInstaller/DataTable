using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.BlackMask;
using Protocal.ProtoID;

namespace Azur.Gameplay.Flows;

public class TransferKiboDuelFlow : BaseFlow
{
	private TagState m_transferAbility;

	private readonly TransferPresentationController m_TransferPresentation = new TransferPresentationController();

	protected override async UniTask OnStart()
	{
		if (m_transferAbility == null)
		{
			m_transferAbility = TagStateManager.CreateState("Player/transfer");
		}
		m_transferAbility.TryActive();
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: false);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnTransmitStart);
		LoadingTypeArgs taskRunningArgs = GetTaskRunningArgs<LoadingTypeArgs>();
		BlackMaskManager.Instance.Close(EBlackMaskSource.TaskBlack, "TransferKiboDuelFlow");
		m_TransferPresentation.Open(taskRunningArgs.loadingType, ETransferPresentationContext.KiboDuel, taskRunningArgs.transferFadeIn, taskRunningArgs.transferFadeOut, taskRunningArgs.transferIsContinuous);
		UIManager.BackToRoot();
		BattleManager.ForceOutBattle();
		await UniTask.WaitForSeconds(0.6f);
	}

	protected override void OnUpdate()
	{
		m_TransferPresentation.UpdateProgress(Progress);
	}

	protected override void OnComplete()
	{
		TagStateManager.ReleaseState(m_transferAbility);
		m_transferAbility = null;
		SmartGC.Instance.GCClearMedium();
		m_TransferPresentation.Close("TransferKiboDuelFlow");
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnTransmitOver);
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.TransferSceneComplete);
		NetManager.SendMessage(CSProtoIDType.CSProtoMapLoadFinish);
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: true);
	}

	protected override void OnEnd()
	{
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.TransferSceneEnd);
	}

	protected override void OnReset()
	{
		m_TransferPresentation.Close("TransferKiboDuelFlow.Reset");
	}
}
