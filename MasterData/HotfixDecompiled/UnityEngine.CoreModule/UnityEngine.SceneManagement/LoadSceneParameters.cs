namespace UnityEngine.SceneManagement
{
	[Serializable]
	public struct LoadSceneParameters(LoadSceneMode mode)
	{
		[SerializeField]
		private LoadSceneMode m_LoadSceneMode = mode;

		[SerializeField]
		private LocalPhysicsMode m_LocalPhysicsMode = LocalPhysicsMode.None;
	}
}
