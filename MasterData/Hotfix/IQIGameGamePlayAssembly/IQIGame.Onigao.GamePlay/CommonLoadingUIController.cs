using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class CommonLoadingUIController : ILoadingController, IReusableClass
{
	private UILoading uiLoading;

	public uint MaxStore => 1u;

	public void Start(string customBgPath)
	{
		ManagerCenter.UI.ShowWindowSync<UILoading>(UD_Loading.Create(customBgPath));
		uiLoading = ManagerCenter.UI.GetEntityUI<UILoading>();
		uiLoading.UpdateLoadingProgress(0f);
	}

	public void UpdateProgress(float ratio)
	{
		if (uiLoading != null)
		{
			uiLoading.UpdateLoadingProgress(ratio);
		}
	}

	public void End()
	{
		if (uiLoading != null)
		{
			uiLoading.Close();
		}
		uiLoading = null;
	}

	public void OnReset()
	{
		End();
	}
}
