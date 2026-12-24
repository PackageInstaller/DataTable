namespace VGame.Mono
{
	public interface IConfigLoader
	{
		T LoadScriptableObject<T>(string path) where T : UnityEngine.Object;

		void UnloadScriptableObject<T>(T obj) where T : UnityEngine.Object;

		GameObject LoadPrefab(string path);

		void UnloadPrefab(GameObject obj);
	}
}
