namespace UnityEngine.Rendering.Universal
{
	internal abstract class DecalDrawSystem
	{
		protected DecalEntityManager m_EntityManager;

		private Matrix4x4[] m_WorldToDecals;

		private Matrix4x4[] m_NormalToDecals;

		private float[] m_DecalLayerMasks;

		private ProfilingSampler m_Sampler;

		public Material overrideMaterial { get; set; }

		public DecalDrawSystem(string sampler, DecalEntityManager entityManager)
		{
			m_EntityManager = entityManager;
			m_WorldToDecals = new Matrix4x4[250];
			m_NormalToDecals = new Matrix4x4[250];
			m_DecalLayerMasks = new float[250];
			m_Sampler = new ProfilingSampler(sampler);
		}

		[IDTag(1)]
		public void Execute(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(1447))
			{
				WrappersManagerImpl.GetPatch(1447).__Gen_Wrap_38(this, cmd);
				return;
			}
			using (new ProfilingScope(cmd, m_Sampler))
			{
				for (int i = 0; i < m_EntityManager.chunkCount; i++)
				{
					Execute(cmd, m_EntityManager.entityChunks[i], m_EntityManager.cachedChunks[i], m_EntityManager.drawCallChunks[i], m_EntityManager.entityChunks[i].count);
				}
			}
		}

		protected virtual Material GetMaterial(DecalEntityChunk decalEntityChunk)
		{
			if (WrappersManagerImpl.IsPatched(1451))
			{
				return WrappersManagerImpl.GetPatch(1451).__Gen_Wrap_448(this, decalEntityChunk);
			}
			return decalEntityChunk.material;
		}

		protected abstract int GetPassIndex(DecalCachedChunk decalCachedChunk);

		[IDTag(0)]
		private void Execute(CommandBuffer cmd, DecalEntityChunk decalEntityChunk, DecalCachedChunk decalCachedChunk, DecalDrawCallChunk decalDrawCallChunk, int count)
		{
			if (WrappersManagerImpl.IsPatched(1449))
			{
				WrappersManagerImpl.GetPatch(1449).__Gen_Wrap_299(this, cmd, decalEntityChunk, decalCachedChunk, decalDrawCallChunk, count);
				return;
			}
			decalCachedChunk.currentJobHandle.Complete();
			decalDrawCallChunk.currentJobHandle.Complete();
			Material material = GetMaterial(decalEntityChunk);
			int passIndex = GetPassIndex(decalCachedChunk);
			if (count != 0 && passIndex != -1 && !(material == null))
			{
				if (SystemInfo.supportsInstancing && material.enableInstancing)
				{
					DrawInstanced(cmd, decalEntityChunk, decalCachedChunk, decalDrawCallChunk, passIndex);
				}
				else
				{
					Draw(cmd, decalEntityChunk, decalCachedChunk, decalDrawCallChunk, passIndex);
				}
			}
		}

		[IDTag(0)]
		private void Draw(CommandBuffer cmd, DecalEntityChunk decalEntityChunk, DecalCachedChunk decalCachedChunk, DecalDrawCallChunk decalDrawCallChunk, int passIndex)
		{
			if (WrappersManagerImpl.IsPatched(1455))
			{
				WrappersManagerImpl.GetPatch(1455).__Gen_Wrap_299(this, cmd, decalEntityChunk, decalCachedChunk, decalDrawCallChunk, passIndex);
				return;
			}
			Mesh decalProjectorMesh = m_EntityManager.decalProjectorMesh;
			Material material = GetMaterial(decalEntityChunk);
			decalCachedChunk.propertyBlock.SetVector("unity_LightData", new Vector4(1f, 1f, 1f, 0f));
			int subCallCount = decalDrawCallChunk.subCallCount;
			for (int i = 0; i < subCallCount; i++)
			{
				DecalSubDrawCall decalSubDrawCall = decalDrawCallChunk.subCalls[i];
				for (int j = decalSubDrawCall.start; j < decalSubDrawCall.end; j++)
				{
					decalCachedChunk.propertyBlock.SetMatrix("_NormalToWorld", decalDrawCallChunk.normalToDecals[j]);
					decalCachedChunk.propertyBlock.SetFloat("_DecalLayerMaskFromDecal", decalDrawCallChunk.renderingLayerMasks[j]);
					cmd.DrawMesh(decalProjectorMesh, decalDrawCallChunk.decalToWorlds[j], material, 0, passIndex, decalCachedChunk.propertyBlock);
				}
			}
		}

		[IDTag(0)]
		private void DrawInstanced(CommandBuffer cmd, DecalEntityChunk decalEntityChunk, DecalCachedChunk decalCachedChunk, DecalDrawCallChunk decalDrawCallChunk, int passIndex)
		{
			if (WrappersManagerImpl.IsPatched(1452))
			{
				WrappersManagerImpl.GetPatch(1452).__Gen_Wrap_299(this, cmd, decalEntityChunk, decalCachedChunk, decalDrawCallChunk, passIndex);
				return;
			}
			Mesh decalProjectorMesh = m_EntityManager.decalProjectorMesh;
			Material material = GetMaterial(decalEntityChunk);
			decalCachedChunk.propertyBlock.SetVector("unity_LightData", new Vector4(1f, 1f, 1f, 0f));
			int subCallCount = decalDrawCallChunk.subCallCount;
			for (int i = 0; i < subCallCount; i++)
			{
				DecalSubDrawCall decalSubDrawCall = decalDrawCallChunk.subCalls[i];
				NativeArray<Matrix4x4>.Copy(decalDrawCallChunk.decalToWorlds.Reinterpret<Matrix4x4>(), decalSubDrawCall.start, m_WorldToDecals, 0, decalSubDrawCall.count);
				NativeArray<Matrix4x4>.Copy(decalDrawCallChunk.normalToDecals.Reinterpret<Matrix4x4>(), decalSubDrawCall.start, m_NormalToDecals, 0, decalSubDrawCall.count);
				NativeArray<float>.Copy(decalDrawCallChunk.renderingLayerMasks.Reinterpret<float>(), decalSubDrawCall.start, m_DecalLayerMasks, 0, decalSubDrawCall.count);
				decalCachedChunk.propertyBlock.SetMatrixArray("_NormalToWorld", m_NormalToDecals);
				decalCachedChunk.propertyBlock.SetFloatArray("_DecalLayerMaskFromDecal", m_DecalLayerMasks);
				cmd.DrawMeshInstanced(decalProjectorMesh, 0, material, passIndex, m_WorldToDecals, decalSubDrawCall.end - decalSubDrawCall.start, decalCachedChunk.propertyBlock);
			}
		}

		[IDTag(3)]
		public void Execute(in CameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(1512))
			{
				WrappersManagerImpl.GetPatch(1512).__Gen_Wrap_447(this, ref cameraData);
				return;
			}
			using (new ProfilingScope(null, m_Sampler))
			{
				for (int i = 0; i < m_EntityManager.chunkCount; i++)
				{
					Execute(in cameraData, m_EntityManager.entityChunks[i], m_EntityManager.cachedChunks[i], m_EntityManager.drawCallChunks[i], m_EntityManager.entityChunks[i].count);
				}
			}
		}

		[IDTag(2)]
		private void Execute(in CameraData cameraData, DecalEntityChunk decalEntityChunk, DecalCachedChunk decalCachedChunk, DecalDrawCallChunk decalDrawCallChunk, int count)
		{
			if (WrappersManagerImpl.IsPatched(1513))
			{
				WrappersManagerImpl.GetPatch(1513).__Gen_Wrap_456(this, ref cameraData, decalEntityChunk, decalCachedChunk, decalDrawCallChunk, count);
				return;
			}
			decalCachedChunk.currentJobHandle.Complete();
			decalDrawCallChunk.currentJobHandle.Complete();
			Material material = GetMaterial(decalEntityChunk);
			int passIndex = GetPassIndex(decalCachedChunk);
			if (count != 0 && passIndex != -1 && !(material == null))
			{
				if (SystemInfo.supportsInstancing && material.enableInstancing)
				{
					DrawInstanced(in cameraData, decalEntityChunk, decalCachedChunk, decalDrawCallChunk);
				}
				else
				{
					Draw(in cameraData, decalEntityChunk, decalCachedChunk, decalDrawCallChunk);
				}
			}
		}

		[IDTag(1)]
		private void Draw(in CameraData cameraData, DecalEntityChunk decalEntityChunk, DecalCachedChunk decalCachedChunk, DecalDrawCallChunk decalDrawCallChunk)
		{
			if (WrappersManagerImpl.IsPatched(1515))
			{
				WrappersManagerImpl.GetPatch(1515).__Gen_Wrap_455(this, ref cameraData, decalEntityChunk, decalCachedChunk, decalDrawCallChunk);
				return;
			}
			Mesh decalProjectorMesh = m_EntityManager.decalProjectorMesh;
			Material material = GetMaterial(decalEntityChunk);
			int subCallCount = decalDrawCallChunk.subCallCount;
			for (int i = 0; i < subCallCount; i++)
			{
				DecalSubDrawCall decalSubDrawCall = decalDrawCallChunk.subCalls[i];
				for (int j = decalSubDrawCall.start; j < decalSubDrawCall.end; j++)
				{
					decalCachedChunk.propertyBlock.SetMatrix("_NormalToWorld", decalDrawCallChunk.normalToDecals[j]);
					decalCachedChunk.propertyBlock.SetFloat("_DecalLayerMaskFromDecal", decalDrawCallChunk.renderingLayerMasks[j]);
					Graphics.DrawMesh(decalProjectorMesh, decalDrawCallChunk.decalToWorlds[j], material, decalCachedChunk.layerMasks[j], cameraData.camera, 0, decalCachedChunk.propertyBlock);
				}
			}
		}

		[IDTag(1)]
		private void DrawInstanced(in CameraData cameraData, DecalEntityChunk decalEntityChunk, DecalCachedChunk decalCachedChunk, DecalDrawCallChunk decalDrawCallChunk)
		{
			if (WrappersManagerImpl.IsPatched(1514))
			{
				WrappersManagerImpl.GetPatch(1514).__Gen_Wrap_455(this, ref cameraData, decalEntityChunk, decalCachedChunk, decalDrawCallChunk);
				return;
			}
			Mesh decalProjectorMesh = m_EntityManager.decalProjectorMesh;
			Material material = GetMaterial(decalEntityChunk);
			decalCachedChunk.propertyBlock.SetVector("unity_LightData", new Vector4(1f, 1f, 1f, 0f));
			int subCallCount = decalDrawCallChunk.subCallCount;
			for (int i = 0; i < subCallCount; i++)
			{
				DecalSubDrawCall decalSubDrawCall = decalDrawCallChunk.subCalls[i];
				NativeArray<Matrix4x4>.Copy(decalDrawCallChunk.decalToWorlds.Reinterpret<Matrix4x4>(), decalSubDrawCall.start, m_WorldToDecals, 0, decalSubDrawCall.count);
				NativeArray<Matrix4x4>.Copy(decalDrawCallChunk.normalToDecals.Reinterpret<Matrix4x4>(), decalSubDrawCall.start, m_NormalToDecals, 0, decalSubDrawCall.count);
				NativeArray<float>.Copy(decalDrawCallChunk.renderingLayerMasks.Reinterpret<float>(), decalSubDrawCall.start, m_DecalLayerMasks, 0, decalSubDrawCall.count);
				decalCachedChunk.propertyBlock.SetMatrixArray("_NormalToWorld", m_NormalToDecals);
				decalCachedChunk.propertyBlock.SetFloatArray("_DecalLayerMaskFromDecal", m_DecalLayerMasks);
				Graphics.DrawMeshInstanced(decalProjectorMesh, 0, material, m_WorldToDecals, decalSubDrawCall.count, decalCachedChunk.propertyBlock, ShadowCastingMode.On, receiveShadows: true, 0, cameraData.camera);
			}
		}
	}
}
