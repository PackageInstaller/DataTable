using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Azur.Gameplay.EditorTool.DensityDetection;

public class DensityDetectionDrawer
{
	private static class ShaderIDs
	{
		internal static readonly int ColorArray = Shader.PropertyToID("_ColorArray");

		internal static readonly int Color = Shader.PropertyToID("_Color");
	}

	private const int BATCH_MAX_DRAW_NUM = 512;

	private Color m_Color;

	private EDensityDetectionShapeType m_ShapeType;

	private Mesh m_Mesh;

	private Material m_Material;

	private MaterialPropertyBlock m_MaterialPropertyBlock;

	private int m_DrawBatchCount;

	private List<DensityDetectionDrawBatch> m_BatchList;

	private Matrix4x4[] m_Matrix4X4s;

	private int m_InstanceCount;

	private CommandBuffer m_CommandBuffer;

	public void Init(Color color, EDensityDetectionShapeType shapeType = EDensityDetectionShapeType.Circle)
	{
		m_Color = color;
		m_ShapeType = shapeType;
		m_BatchList = new List<DensityDetectionDrawBatch>();
		InitMesh();
		InitMaterial();
		RenderPipelineManager.endCameraRendering -= EndCameraRendering;
		RenderPipelineManager.endCameraRendering += EndCameraRendering;
	}

	public void RefreshDrawInfo(List<Vector3> positionList = null, float radius = 1f)
	{
		if (positionList == null)
		{
			m_DrawBatchCount = 0;
			return;
		}
		m_DrawBatchCount = Mathf.CeilToInt((float)positionList.Count * 1f / 512f);
		for (int i = 0; i < m_DrawBatchCount; i++)
		{
			if (i >= m_BatchList.Count)
			{
				m_BatchList.Add(new DensityDetectionDrawBatch());
			}
			m_BatchList.get_Item(i).RefreshDrawInfo(positionList, radius, i * 512, Mathf.Min(positionList.Count - 1, (i + 1) * 512 - 1));
		}
	}

	public void SetColor(Color color)
	{
		m_Color = color;
		m_MaterialPropertyBlock.SetColor(ShaderIDs.Color, m_Color);
	}

	public void Draw()
	{
	}

	public void Destory()
	{
		RenderPipelineManager.endCameraRendering -= EndCameraRendering;
		m_CommandBuffer?.Dispose();
		m_CommandBuffer = null;
	}

	private void InitMesh()
	{
		if (!m_Mesh)
		{
			if (m_ShapeType == EDensityDetectionShapeType.Circle)
			{
				m_Mesh = DensityDetectionUtil.CreateCircleMesh(1f, 10f);
			}
			else
			{
				m_Mesh = DensityDetectionUtil.CreateSphereMesh(1f, 24u, 16u);
			}
		}
	}

	private void InitMaterial()
	{
		if (!m_Material)
		{
			Shader shader = null;
			m_Material = new Material(shader);
			m_Material.enableInstancing = true;
			if (m_MaterialPropertyBlock == null)
			{
				m_MaterialPropertyBlock = new MaterialPropertyBlock();
			}
			m_MaterialPropertyBlock.SetColor(ShaderIDs.Color, m_Color);
		}
	}

	private void EndCameraRendering(ScriptableRenderContext context, Camera camera)
	{
		if (m_DrawBatchCount == 0 || m_Mesh == null)
		{
			return;
		}
		if (m_CommandBuffer == null)
		{
			if (m_CommandBuffer == null)
			{
				m_CommandBuffer = new CommandBuffer();
			}
			m_CommandBuffer.name = "[DensityDetectionDrawer]";
		}
		m_CommandBuffer.Clear();
		for (int i = 0; i < m_DrawBatchCount; i++)
		{
			m_BatchList.get_Item(i).Draw(m_CommandBuffer, m_Mesh, m_Material, m_MaterialPropertyBlock);
		}
		context.ExecuteCommandBuffer(m_CommandBuffer);
	}
}
