using Azur.Gameplay.Flows;
using Azur.Gameplay.World.Proxy;

namespace Lens.Gameplay.UI.BlackMask;

public sealed class TransferPresentationController
{
	public ETransferPresentationRoute Route { get; private set; }

	public bool UsesBlackMask => Route == ETransferPresentationRoute.BlackMask;

	public void Open(ETranslateLoadingType loadingType, ETransferPresentationContext context, float fadeIn = 0f, float fadeOut = 0f, bool isContinuous = false, bool closeKiboLoading = true, EBlackMaskSource? handoffSource = null, string handoffReason = null)
	{
		Close("TransferPresentationController.Reopen");
		Route = BlackMaskHelper.ResolveTransferPresentation(loadingType, context, fadeIn, fadeOut, isContinuous, out var request);
		if (handoffSource.HasValue)
		{
			BlackMaskManager instance = BlackMaskManager.Instance;
			EBlackMaskSource value = handoffSource.Value;
			string reason = handoffReason ?? "TransferPresentationController.Open";
			bool isContinuous2 = Route == ETransferPresentationRoute.BlackMask;
			instance.Close(value, reason, null, null, isContinuous2);
		}
		switch (Route)
		{
		case ETransferPresentationRoute.BlackMask:
			request.CloseKiboLoading = (context == ETransferPresentationContext.Near) | closeKiboLoading;
			BlackMaskManager.Instance.Play(request);
			break;
		case ETransferPresentationRoute.LegacyLoading:
			LoadingAdapter.SetLoadingUIVisible(visible: true, (int)loadingType);
			break;
		}
	}

	public void UpdateProgress(float progress)
	{
		if (Route == ETransferPresentationRoute.LegacyLoading)
		{
			LoadingAdapter.SyncLoadingProgress(progress);
		}
	}

	public void Close(string reason)
	{
		ETransferPresentationRoute route = Route;
		Route = ETransferPresentationRoute.None;
		switch (route)
		{
		case ETransferPresentationRoute.BlackMask:
			BlackMaskManager.Instance.Close(EBlackMaskSource.Transfer, reason);
			LoadingAdapter.SetLoadingUIVisible(visible: false);
			break;
		case ETransferPresentationRoute.LegacyLoading:
			LoadingAdapter.SetLoadingUIVisible(visible: false);
			break;
		}
	}
}
