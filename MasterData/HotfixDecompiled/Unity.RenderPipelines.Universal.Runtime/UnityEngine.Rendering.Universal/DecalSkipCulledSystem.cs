namespace UnityEngine.Rendering.Universal
{
	internal class DecalSkipCulledSystem
	{
		private DecalEntityManager m_EntityManager;

		private ProfilingSampler m_Sampler;

		private Camera m_Camera;

		public DecalSkipCulledSystem(DecalEntityManager entityManager)
		{
			m_EntityManager = entityManager;
			m_Sampler = new ProfilingSampler("DecalSkipCulledSystem.Execute");
		}

		[IDTag(1)]
		public void Execute(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(1540))
			{
				WrappersManagerImpl.GetPatch(1540).__Gen_Wrap_38(this, camera);
				return;
			}
			using (new ProfilingScope(null, m_Sampler))
			{
				m_Camera = camera;
				for (int i = 0; i < m_EntityManager.chunkCount; i++)
				{
					Execute(m_EntityManager.culledChunks[i], m_EntityManager.culledChunks[i].count);
				}
			}
		}

		[IDTag(0)]
		private void Execute(DecalCulledChunk culledChunk, int count)
		{
			if (WrappersManagerImpl.IsPatched(1541))
			{
				WrappersManagerImpl.GetPatch(1541).__Gen_Wrap_276(this, culledChunk, count);
			}
			else if (count != 0)
			{
				culledChunk.currentJobHandle.Complete();
				for (int i = 0; i < count; i++)
				{
					culledChunk.visibleDecalIndices[i] = i;
				}
				culledChunk.visibleDecalCount = count;
				culledChunk.cameraPosition = m_Camera.transform.position;
				culledChunk.cullingMask = m_Camera.cullingMask;
			}
		}

		internal static ulong GetSceneCullingMaskFromCamera(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(1542))
			{
				return WrappersManagerImpl.GetPatch(1542).__Gen_Wrap_466(camera);
			}
			return 0uL;
		}
	}
}
