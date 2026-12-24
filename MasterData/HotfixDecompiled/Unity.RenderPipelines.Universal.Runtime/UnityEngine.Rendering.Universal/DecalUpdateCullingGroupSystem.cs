namespace UnityEngine.Rendering.Universal
{
	internal class DecalUpdateCullingGroupSystem
	{
		private float[] m_BoundingDistance = new float[1];

		private Camera m_Camera;

		private DecalEntityManager m_EntityManager;

		private ProfilingSampler m_Sampler;

		public float boundingDistance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1553))
				{
					return WrappersManagerImpl.GetPatch(1553).__Gen_Wrap_7(this);
				}
				return m_BoundingDistance[0];
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1554))
				{
					WrappersManagerImpl.GetPatch(1554).__Gen_Wrap_13(this, value);
				}
				else
				{
					m_BoundingDistance[0] = value;
				}
			}
		}

		public DecalUpdateCullingGroupSystem(DecalEntityManager entityManager, float drawDistance)
		{
			m_EntityManager = entityManager;
			m_BoundingDistance[0] = drawDistance;
			m_Sampler = new ProfilingSampler("DecalUpdateCullingGroupsSystem.Execute");
		}

		[IDTag(1)]
		public void Execute(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(1555))
			{
				WrappersManagerImpl.GetPatch(1555).__Gen_Wrap_38(this, camera);
				return;
			}
			using (new ProfilingScope(null, m_Sampler))
			{
				m_Camera = camera;
				for (int i = 0; i < m_EntityManager.chunkCount; i++)
				{
					Execute(m_EntityManager.cachedChunks[i], m_EntityManager.culledChunks[i], m_EntityManager.culledChunks[i].count);
				}
			}
		}

		[IDTag(0)]
		public void Execute(DecalCachedChunk cachedChunk, DecalCulledChunk culledChunk, int count)
		{
			if (WrappersManagerImpl.IsPatched(1556))
			{
				WrappersManagerImpl.GetPatch(1556).__Gen_Wrap_50(this, cachedChunk, culledChunk, count);
				return;
			}
			cachedChunk.currentJobHandle.Complete();
			CullingGroup cullingGroups = culledChunk.cullingGroups;
			cullingGroups.targetCamera = m_Camera;
			cullingGroups.SetDistanceReferencePoint(m_Camera.transform.position);
			cullingGroups.SetBoundingDistances(m_BoundingDistance);
			cachedChunk.boundingSpheres.CopyTo(cachedChunk.boundingSphereArray);
			cullingGroups.SetBoundingSpheres(cachedChunk.boundingSphereArray);
			cullingGroups.SetBoundingSphereCount(count);
			culledChunk.cameraPosition = m_Camera.transform.position;
			culledChunk.cullingMask = m_Camera.cullingMask;
		}

		internal static ulong GetSceneCullingMaskFromCamera(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(1557))
			{
				return WrappersManagerImpl.GetPatch(1557).__Gen_Wrap_466(camera);
			}
			return 0uL;
		}
	}
}
