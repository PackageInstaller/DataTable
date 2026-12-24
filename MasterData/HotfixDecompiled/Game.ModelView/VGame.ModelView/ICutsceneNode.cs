namespace VGame.ModelView
{
	public interface ICutsceneNode
	{
		bool hasEnter { get; set; }

		Cutscene cutscene { get; set; }

		GameObject cutscenePrefab { get; set; }

		GameObject sceneObj { get; set; }

		List<GameObject> additiveSceneObjs { get; set; }

		string name { get; set; }

		Dictionary<GameObject, ActorStateInfo> ChangedCharacterDict { get; set; }

		void OnSetSceneObj();
	}
}
