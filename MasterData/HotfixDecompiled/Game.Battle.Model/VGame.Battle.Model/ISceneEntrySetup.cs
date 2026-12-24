namespace VGame.Battle.Model
{
	public interface ISceneEntrySetup
	{
		ETTask<bool> PrepareAsync(Scene clientScene);

		void Initialize(Scene currentScene);
	}
}
