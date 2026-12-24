namespace VGame.Battle.Model
{
	public interface ISceneEntry
	{
		ETTask Run(Scene currentScene, Evt_SceneEntry args);
	}
}
