namespace VGame.Battle.Model
{
	public interface ISceneLoadPipeline
	{
		ETTask<bool> PrepareSceneLoad(Scene clientScene, SceneSwitchContext context);

		ETTask LoadAndEnterScene(Scene clientScene, SceneSwitchContext context);

		ETTask CompleteSceneLoad(Scene clientScene, SceneSwitchContext context);
	}
}
