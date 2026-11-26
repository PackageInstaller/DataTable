using Azur.Gameplay.World.Proxy;

namespace Azur.Gameplay.Flows;

public class LoadingTypeArgs : FlowTaskArgs
{
	public ETranslateLoadingType loadingType;

	public float transferFadeIn;

	public float transferFadeOut;

	public bool transferIsContinuous;

	public bool transferCloseKiboLoading = true;

	public override void Reset()
	{
		loadingType = ETranslateLoadingType.Default;
		transferFadeIn = 0f;
		transferFadeOut = 0f;
		transferIsContinuous = false;
		transferCloseKiboLoading = true;
	}
}
