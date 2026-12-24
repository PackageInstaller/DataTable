namespace UnityEngine.Rendering.LookDev
{
	public class StageRuntimeInterface
	{
		private Func<bool, GameObject> m_AddGameObject;

		private Func<Camera> m_GetCamera;

		private Func<Light> m_GetSunLight;

		public object SRPData;

		public Camera camera
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1828))
				{
					return WrappersManagerImpl.GetPatch(1828).__Gen_Wrap_190(this);
				}
				return m_GetCamera?.Invoke();
			}
		}

		public Light sunLight
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1829))
				{
					return WrappersManagerImpl.GetPatch(1829).__Gen_Wrap_692(this);
				}
				return m_GetSunLight?.Invoke();
			}
		}

		public StageRuntimeInterface(Func<bool, GameObject> AddGameObject, Func<Camera> GetCamera, Func<Light> GetSunLight)
		{
			m_AddGameObject = AddGameObject;
			m_GetCamera = GetCamera;
			m_GetSunLight = GetSunLight;
		}

		public GameObject AddGameObject(bool persistent = false)
		{
			if (WrappersManagerImpl.IsPatched(1827))
			{
				return WrappersManagerImpl.GetPatch(1827).__Gen_Wrap_691(this, persistent);
			}
			return m_AddGameObject?.Invoke(persistent);
		}
	}
}
