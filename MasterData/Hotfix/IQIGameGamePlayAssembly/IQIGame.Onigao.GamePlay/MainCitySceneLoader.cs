using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class MainCitySceneLoader : SceneLoaderProcessDefault
{
	public override void CloseSceneLoadingWindow()
	{
		Singleton<LoadingModule>.Instance.EndLoading();
	}

	public override void OnAsyncLoadProgress(float ratio)
	{
		Singleton<LoadingModule>.Instance.current?.UpdateProgress(ratio);
	}

	public override void ShowSceneLoadingWindow()
	{
		Singleton<LoadingModule>.Instance.StartLoading(LoadingModule.LoadingType.MainCity, bgPath);
	}
}
