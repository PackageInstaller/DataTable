namespace UnityEngine.Rendering.Universal
{
	internal class DecalUpdateCulledSystem
	{
		private DecalEntityManager m_EntityManager;

		private ProfilingSampler m_Sampler;

		public DecalUpdateCulledSystem(DecalEntityManager entityManager)
		{
			m_EntityManager = entityManager;
			m_Sampler = new ProfilingSampler("DecalUpdateCulledSystem.Execute");
		}

		[IDTag(1)]
		public void Execute()
		{
			if (WrappersManagerImpl.IsPatched(1548))
			{
				WrappersManagerImpl.GetPatch(1548).__Gen_Wrap_1(this);
				return;
			}
			using (new ProfilingScope(null, m_Sampler))
			{
				for (int i = 0; i < m_EntityManager.chunkCount; i++)
				{
					Execute(m_EntityManager.culledChunks[i], m_EntityManager.culledChunks[i].count);
				}
			}
		}

		[IDTag(0)]
		private void Execute(DecalCulledChunk culledChunk, int count)
		{
			if (WrappersManagerImpl.IsPatched(1549))
			{
				WrappersManagerImpl.GetPatch(1549).__Gen_Wrap_276(this, culledChunk, count);
			}
			else if (count != 0)
			{
				culledChunk.currentJobHandle.Complete();
				CullingGroup cullingGroups = culledChunk.cullingGroups;
				culledChunk.visibleDecalCount = cullingGroups.QueryIndices(visible: true, culledChunk.visibleDecalIndexArray, 0);
				culledChunk.visibleDecalIndices.CopyFrom(culledChunk.visibleDecalIndexArray);
			}
		}
	}
}
