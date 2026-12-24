namespace UnityEngine.Rendering.Universal
{
	internal class DecalDrawErrorSystem : DecalDrawSystem
	{
		private DecalTechnique m_Technique;

		public DecalDrawErrorSystem(DecalEntityManager entityManager, DecalTechnique technique)
			: base("DecalDrawErrorSystem.Execute", entityManager)
		{
			m_Technique = technique;
		}

		protected override int GetPassIndex(DecalCachedChunk decalCachedChunk)
		{
			if (WrappersManagerImpl.IsPatched(1459))
			{
				return WrappersManagerImpl.GetPatch(1459).__Gen_Wrap_151(this, decalCachedChunk);
			}
			switch (m_Technique)
			{
			case DecalTechnique.DBuffer:
				if (decalCachedChunk.passIndexDBuffer != -1 || decalCachedChunk.passIndexEmissive != -1)
				{
					return -1;
				}
				return 0;
			case DecalTechnique.ScreenSpace:
				if (decalCachedChunk.passIndexScreenSpace != -1)
				{
					return -1;
				}
				return 0;
			case DecalTechnique.GBuffer:
				if (decalCachedChunk.passIndexGBuffer != -1)
				{
					return -1;
				}
				return 0;
			case DecalTechnique.Invalid:
				return 0;
			default:
				return 0;
			}
		}

		protected override Material GetMaterial(DecalEntityChunk decalEntityChunk)
		{
			if (WrappersManagerImpl.IsPatched(1460))
			{
				return WrappersManagerImpl.GetPatch(1460).__Gen_Wrap_448(this, decalEntityChunk);
			}
			return m_EntityManager.errorMaterial;
		}

		public Material <>iFixBaseProxy_GetMaterial(DecalEntityChunk P0)
		{
			return base.GetMaterial(P0);
		}
	}
}
