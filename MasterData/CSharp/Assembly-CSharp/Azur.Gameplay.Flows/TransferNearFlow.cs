using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.BlackMask;
using Protocal.ProtoID;

namespace Azur.Gameplay.Flows;

public class TransferNearFlow : BaseFlow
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
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnTransmitStart);
		ETranslateLoadingType loadingType = GetTaskRunningArgs<LoadingTypeArgs>()?.loadingType ?? ETranslateLoadingType.Default;
		LoadingTypeArgs taskRunningArgs = GetTaskRunningArgs<LoadingTypeArgs>();
		float num = ((taskRunningArgs != null && taskRunningArgs.transferFadeIn > 0f) ? taskRunningArgs.transferFadeIn : 0f);
		float fadeOut = ((taskRunningArgs != null && taskRunningArgs.transferFadeOut > 0f) ? taskRunningArgs.transferFadeOut : 0f);
		bool isContinuous = taskRunningArgs?.transferIsContinuous ?? false;
		m_TransferPresentation.Open(loadingType, ETransferPresentationContext.Near, num, fadeOut, isContinuous, closeKiboLoading: true, EBlackMaskSource.TaskBlack, "TransferNearFlow");
		if (m_TransferPresentation.UsesBlackMask)
		{
			await UniTask.WaitForSeconds(num + 0.167f);
			UIManager.BackToRoot();
		}
		BattleManager.ForceOutBattle();
		AzurAssets.SetUnloadStatus(pause: true);
	}

	protected override void OnComplete()
	{
		TagStateManager.ReleaseState(m_transferAbility);
		m_transferAbility = null;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnTransmitOver);
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.TransferSceneComplete);
		NetManager.SendMessage(CSProtoIDType.CSProtoMapLoadFinish);
		m_TransferPresentation.Close("TransferNearFlow");
		ServiceProxy.Instance.Get<MoveService>().IsCanEnableSend(canSend: true);
		AzurAssets.SetUnloadStatus(pause: false);
	}

	protected override void OnEnd()
	{
		GameFlow.flowEvent.Dispatch(EGameFlowEvent.TransferSceneEnd);
	}

	protected override void OnReset()
	{
		m_TransferPresentation.Close("TransferNearFlow.Reset");
	}
}
