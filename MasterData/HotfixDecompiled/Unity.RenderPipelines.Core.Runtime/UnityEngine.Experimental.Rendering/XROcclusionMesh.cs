namespace UnityEngine.Experimental.Rendering
{
	internal class XROcclusionMesh
	{
		private XRPass m_Pass;

		private Mesh m_CombinedMesh;

		private Material m_Material;

		private int m_CombinedMeshHashCode;

		private static readonly ProfilingSampler k_OcclusionMeshProfilingSampler = new ProfilingSampler("XR Occlusion Mesh");

		internal bool hasValidOcclusionMesh
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(51))
				{
					return WrappersManagerImpl.GetPatch(51).__Gen_Wrap_17(this);
				}
				if (IsOcclusionMeshSupported())
				{
					if (m_Pass.singlePassEnabled)
					{
						return m_CombinedMesh != null;
					}
					return m_Pass.GetOcclusionMesh() != null;
				}
				return false;
			}
		}

		internal XROcclusionMesh(XRPass xrPass)
		{
			m_Pass = xrPass;
		}

		internal void SetMaterial(Material mat)
		{
			if (WrappersManagerImpl.IsPatched(50))
			{
				WrappersManagerImpl.GetPatch(50).__Gen_Wrap_7(this, mat);
			}
			else
			{
				m_Material = mat;
			}
		}

		internal void RenderOcclusionMesh(CommandBuffer cmd)
		{
			if (WrappersManagerImpl.IsPatched(52))
			{
				WrappersManagerImpl.GetPatch(52).__Gen_Wrap_7(this, cmd);
			}
			else
			{
				if (!IsOcclusionMeshSupported())
				{
					return;
				}
				using (new ProfilingScope(cmd, k_OcclusionMeshProfilingSampler))
				{
					if (m_Pass.singlePassEnabled)
					{
						if (m_CombinedMesh != null && SystemInfo.supportsRenderTargetArrayIndexFromVertexShader)
						{
							m_Pass.StopSinglePass(cmd);
							cmd.EnableShaderKeyword("XR_OCCLUSION_MESH_COMBINED");
							cmd.DrawMesh(m_CombinedMesh, Matrix4x4.identity, m_Material);
							cmd.DisableShaderKeyword("XR_OCCLUSION_MESH_COMBINED");
							m_Pass.StartSinglePass(cmd);
						}
					}
					else
					{
						Mesh occlusionMesh = m_Pass.GetOcclusionMesh();
						if (occlusionMesh != null)
						{
							cmd.DrawMesh(occlusionMesh, Matrix4x4.identity, m_Material);
						}
					}
				}
			}
		}

		internal void UpdateCombinedMesh()
		{
			int hashCode;
			if (WrappersManagerImpl.IsPatched(31))
			{
				WrappersManagerImpl.GetPatch(31).__Gen_Wrap_12(this);
			}
			else if (IsOcclusionMeshSupported() && m_Pass.singlePassEnabled && TryGetOcclusionMeshCombinedHashCode(out hashCode))
			{
				if (m_CombinedMesh == null || hashCode != m_CombinedMeshHashCode)
				{
					CreateOcclusionMeshCombined();
					m_CombinedMeshHashCode = hashCode;
				}
			}
			else
			{
				m_CombinedMesh = null;
				m_CombinedMeshHashCode = 0;
			}
		}

		private bool IsOcclusionMeshSupported()
		{
			if (WrappersManagerImpl.IsPatched(32))
			{
				return WrappersManagerImpl.GetPatch(32).__Gen_Wrap_17(this);
			}
			if (m_Pass.enabled)
			{
				return m_Material != null;
			}
			return false;
		}

		private bool TryGetOcclusionMeshCombinedHashCode(out int hashCode)
		{
			if (WrappersManagerImpl.IsPatched(36))
			{
				return WrappersManagerImpl.GetPatch(36).__Gen_Wrap_20(this, out hashCode);
			}
			hashCode = 17;
			for (int i = 0; i < m_Pass.viewCount; i++)
			{
				Mesh occlusionMesh = m_Pass.GetOcclusionMesh(i);
				if (occlusionMesh != null)
				{
					hashCode = hashCode * 23 + occlusionMesh.GetHashCode();
					continue;
				}
				hashCode = 0;
				return false;
			}
			return true;
		}

		private void CreateOcclusionMeshCombined()
		{
			if (WrappersManagerImpl.IsPatched(38))
			{
				WrappersManagerImpl.GetPatch(38).__Gen_Wrap_12(this);
				return;
			}
			CoreUtils.Destroy(m_CombinedMesh);
			m_CombinedMesh = new Mesh();
			m_CombinedMesh.indexFormat = IndexFormat.UInt16;
			int num = 0;
			uint num2 = 0u;
			for (int i = 0; i < m_Pass.viewCount; i++)
			{
				Mesh occlusionMesh = m_Pass.GetOcclusionMesh(i);
				num += occlusionMesh.vertexCount;
				num2 += occlusionMesh.GetIndexCount(0);
			}
			Vector3[] array = new Vector3[num];
			ushort[] array2 = new ushort[num2];
			int num3 = 0;
			int num4 = 0;
			for (int j = 0; j < m_Pass.viewCount; j++)
			{
				Mesh occlusionMesh2 = m_Pass.GetOcclusionMesh(j);
				int[] indices = occlusionMesh2.GetIndices(0);
				occlusionMesh2.vertices.CopyTo(array, num3);
				for (int k = 0; k < occlusionMesh2.vertices.Length; k++)
				{
					array[num3 + k].z = j;
				}
				for (int l = 0; l < indices.Length; l++)
				{
					int num5 = num3 + indices[l];
					array2[num4 + l] = (ushort)num5;
				}
				num3 += occlusionMesh2.vertexCount;
				num4 += indices.Length;
			}
			m_CombinedMesh.vertices = array;
			m_CombinedMesh.SetIndices(array2, MeshTopology.Triangles, 0);
		}
	}
}
