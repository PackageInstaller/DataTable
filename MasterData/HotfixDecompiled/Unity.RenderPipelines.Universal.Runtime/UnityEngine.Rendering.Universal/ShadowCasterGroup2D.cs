namespace UnityEngine.Rendering.Universal
{
	[MovedFrom("UnityEngine.Experimental.Rendering.Universal")]
	public abstract class ShadowCasterGroup2D : MonoBehaviour
	{
		[SerializeField]
		internal int m_ShadowGroup;

		private List<ShadowCaster2D> m_ShadowCasters;

		internal virtual void CacheValues()
		{
			if (WrappersManagerImpl.IsPatched(645))
			{
				WrappersManagerImpl.GetPatch(645).__Gen_Wrap_1(this);
			}
			else if (m_ShadowCasters != null)
			{
				for (int i = 0; i < m_ShadowCasters.Count; i++)
				{
					m_ShadowCasters[i].CacheValues();
				}
			}
		}

		public List<ShadowCaster2D> GetShadowCasters()
		{
			if (WrappersManagerImpl.IsPatched(607))
			{
				return WrappersManagerImpl.GetPatch(607).__Gen_Wrap_245(this);
			}
			return m_ShadowCasters;
		}

		public int GetShadowGroup()
		{
			if (WrappersManagerImpl.IsPatched(856))
			{
				return WrappersManagerImpl.GetPatch(856).__Gen_Wrap_12(this);
			}
			return m_ShadowGroup;
		}

		public void RegisterShadowCaster2D(ShadowCaster2D shadowCaster2D)
		{
			if (WrappersManagerImpl.IsPatched(986))
			{
				WrappersManagerImpl.GetPatch(986).__Gen_Wrap_38(this, shadowCaster2D);
				return;
			}
			if (m_ShadowCasters == null)
			{
				m_ShadowCasters = new List<ShadowCaster2D>();
			}
			m_ShadowCasters.Add(shadowCaster2D);
		}

		public void UnregisterShadowCaster2D(ShadowCaster2D shadowCaster2D)
		{
			if (WrappersManagerImpl.IsPatched(982))
			{
				WrappersManagerImpl.GetPatch(982).__Gen_Wrap_38(this, shadowCaster2D);
			}
			else if (m_ShadowCasters != null)
			{
				m_ShadowCasters.Remove(shadowCaster2D);
			}
		}
	}
}
