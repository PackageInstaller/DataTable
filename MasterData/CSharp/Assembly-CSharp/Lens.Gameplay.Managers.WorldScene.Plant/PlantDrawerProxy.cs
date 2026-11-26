using System;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class PlantDrawerProxy : IDisposable
{
	private uint[] m_bufWithArgsData = new uint[5];

	private ComputeBuffer m_argsBuffer;

	private Mesh m_mesh;

	private Material m_material;

	private int m_subMeshIndex;

	private int m_preZPassIndex;

	private int m_gbufferPassIndex;

	public Material material => m_material;

	public PlantDrawerProxy(PlantGroupData plantGroupData, int lodIndex, int subMeshIndex, bool useCutLod = false)
	{
		LODUnit lODUnit = (useCutLod ? plantGroupData.cutLodUnits[lodIndex] : plantGroupData.lodUnits[lodIndex]);
		m_mesh = lODUnit.mesh;
		Material material = (PlantConstants.USE_OVERRIDE ? PlantConstants.OVERRIDE_MAT : lODUnit.materials[subMeshIndex]);
		if (material == null)
		{
			MJLog.LogError("[Plant] PlantDrawerProxy material is null (useOverride={0}, subMeshIndex={1}), skip drawing.", PlantConstants.USE_OVERRIDE, subMeshIndex);
			m_subMeshIndex = subMeshIndex;
			m_preZPassIndex = -1;
			m_gbufferPassIndex = -1;
			m_bufWithArgsData[0] = lODUnit.mesh.GetIndexCount(subMeshIndex);
			m_bufWithArgsData[1] = 0u;
			m_bufWithArgsData[2] = lODUnit.mesh.GetIndexStart(subMeshIndex);
			m_bufWithArgsData[3] = lODUnit.mesh.GetBaseVertex(subMeshIndex);
			m_argsBuffer = new ComputeBuffer(5, 4, ComputeBufferType.DrawIndirect);
			m_argsBuffer.SetData(m_bufWithArgsData);
			return;
		}
		m_material = AssetManager.Instance.NewMaterial("PlantDrawerProxy", material);
		m_material.hideFlags = HideFlags.HideAndDontSave;
		m_subMeshIndex = subMeshIndex;
		m_bufWithArgsData[0] = lODUnit.mesh.GetIndexCount(subMeshIndex);
		m_bufWithArgsData[1] = 0u;
		m_bufWithArgsData[2] = lODUnit.mesh.GetIndexStart(subMeshIndex);
		m_bufWithArgsData[3] = lODUnit.mesh.GetBaseVertex(subMeshIndex);
		m_argsBuffer = new ComputeBuffer(5, 4, ComputeBufferType.DrawIndirect);
		m_argsBuffer.SetData(m_bufWithArgsData);
		m_material.DisableKeyword("_INSTANCE_INDIRECT");
		m_material.EnableKeyword("_AZUR_INSTANCE_INDIRECT");
		m_material.EnableKeyword("_PREFAB_BRUSH");
		m_preZPassIndex = m_material.FindPass("PreZ");
		m_gbufferPassIndex = m_material.FindPass("UniversalGBuffer");
		if (m_gbufferPassIndex == -1)
		{
			m_gbufferPassIndex = m_material.FindPass("GBUFFER");
		}
	}

	public void SetCounterValue(CommandBuffer cmd, ComputeBuffer indexBuffer)
	{
		cmd.CopyCounterValue(indexBuffer, m_argsBuffer, 4u);
	}

	public uint ReadInstanceCount()
	{
		if (m_argsBuffer == null)
		{
			return 0u;
		}
		uint[] array = new uint[5];
		m_argsBuffer.GetData(array);
		return array[1];
	}

	public void DrawPreZ(CommandBuffer cmd)
	{
		if (m_preZPassIndex != -1)
		{
			cmd.DrawMeshInstancedIndirect(m_mesh, m_subMeshIndex, m_material, m_preZPassIndex, m_argsBuffer);
		}
	}

	public void DrawGbuffer(CommandBuffer cmd)
	{
		if (m_gbufferPassIndex != -1)
		{
			cmd.DrawMeshInstancedIndirect(m_mesh, m_subMeshIndex, m_material, m_gbufferPassIndex, m_argsBuffer);
		}
	}

	public void Dispose()
	{
		if (m_argsBuffer != null)
		{
			m_argsBuffer.Dispose();
			m_argsBuffer = null;
		}
		if (m_material != null)
		{
			AssetManager.Instance.DestroyNewAsset(m_material);
			m_material = null;
		}
	}
}
