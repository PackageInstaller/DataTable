namespace YIUIFramework
{
	public abstract class YIUILoader
	{
		public static YIUILoader Instance;

		public abstract ETTask<GameObject> InstantiatePanelGameObjectAsync(string loaderName, string resLoadPath, BasePanel uIBase, ParamVo paramVo);

		public abstract ETTask<T> LoadAssetAsync<T>(string resLoadPath, string loaderName) where T : UnityEngine.Object;

		public abstract ETTask<GameObject> InstantiateGameObjectAsync(string resLoadPath, string loaderName);

		public abstract GameObject InstantiateGameObject(string resLoadPath);

		public abstract T LoadAsset<T>(string resLoadPath) where T : UnityEngine.Object;

		public abstract void Release(UnityEngine.Object obj);

		public abstract void ReleaseInstantiate(GameObject gameObject);
	}
}
