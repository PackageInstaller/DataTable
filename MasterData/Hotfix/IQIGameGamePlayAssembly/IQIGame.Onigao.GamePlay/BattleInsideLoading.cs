using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class BattleInsideLoading : ILoadingController, IReusableClass
{
	private UILoadingTransition uiLoading;

	public uint MaxStore => 1u;

	public void Start(string customBgPath)
	{
		ManagerCenter.UI.ShowWindowSync<UILoadingTransition>();
		uiLoading = ManagerCenter.UI.GetEntityUI<UILoadingTransition>();
		uiLoading.ShowFadeInEfx(skipStartPhase: true);
	}

	public void UpdateProgress(float ratio)
	{
	}

	public void End()
	{
		if (uiLoading != null)
		{
			uiLoading.TryHideFadeInEfx();
			uiLoading = null;
		}
	}

	public void OnReset()
	{
		End();
	}
}
