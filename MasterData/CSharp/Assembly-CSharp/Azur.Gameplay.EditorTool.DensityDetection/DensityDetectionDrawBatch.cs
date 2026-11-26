using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Azur.Gameplay.EditorTool.DensityDetection;

public class DensityDetectionDrawBatch
{
	private Matrix4x4[] m_Matrix4X4s;

	private int m_InstanceCount;

	public void RefreshDrawInfo(List<Vector3> positionList, float radius, int startIndex, int endIndex)
	{
		m_InstanceCount = endIndex - startIndex + 1;
		if (m_Matrix4X4s == null || m_InstanceCount > m_Matrix4X4s.Length)
		{
			m_Matrix4X4s = new Matrix4x4[m_InstanceCount];
		}
		for (int i = startIndex; i <= endIndex; i++)
		{
			m_Matrix4X4s[i - startIndex] = Matrix4x4.TRS(positionList.get_Item(i), Quaternion.identity, Vector3.one * radius);
		}
	}

	public void Draw(CommandBuffer commandBuffer, Mesh mesh, Material material, MaterialPropertyBlock materialPropertyBlock)
	{
		commandBuffer.DrawMeshInstanced(mesh, 0, material, 0, m_Matrix4X4s, m_InstanceCount, materialPropertyBlock);
	}
}
