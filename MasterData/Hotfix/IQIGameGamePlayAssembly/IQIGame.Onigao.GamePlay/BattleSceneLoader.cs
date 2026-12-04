using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class BattleSceneLoader : SceneLoaderProcessDefault
{
	public static BattleSceneLoader instance { get; } = new BattleSceneLoader();

	public override void CloseSceneLoadingWindow()
	{
	}

	public override void OnAsyncLoadProgress(float ratio)
	{
	}

	public override void ShowSceneLoadingWindow()
	{
	}
}
