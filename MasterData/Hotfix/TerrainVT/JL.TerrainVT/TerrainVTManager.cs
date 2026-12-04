using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace JL.TerrainVT;

[RequireComponent(typeof(FileLoader))]
public class TerrainVTManager : MonoBehaviour
{
	public int m_FullTileSize = 64;

	public int m_AllAddressNum = 50;

	public int m_TileTextureSize = 512;

	public float m_DistancePerTileTexel = 5f;

	public Vector2 m_MaxBorder = Vector2.one * 250f;

	public Vector2 m_MinBorder = -Vector2.one * 250f;

	private Vector2 m_BorderSize;

	private int m_LastFrameCount;

	private Camera m_MainCamera;

	private Transform m_MainCameraTransform;

	private TileNode m_TileRoot;

	private float m_CurrentFOV;

	public static float LodConvertParam;

	public static Vector2 NodeDistToWorldDist;

	public static float LodBias = 2f;

	private FileLoader m_Loader;

	private VTRenderPagePass m_PageRenderPass;

	private void Start()
	{
		m_TileRoot = TileNode.CreateRoot(m_FullTileSize, m_AllAddressNum, LoadTileTexture);
		m_BorderSize = m_MaxBorder - m_MinBorder;
		NodeDistToWorldDist = m_BorderSize / m_FullTileSize;
		m_Loader = GetComponent<FileLoader>();
		m_PageRenderPass = new VTRenderPagePass(RenderPassEvent.BeforeRendering, m_TileTextureSize, m_TileTextureSize, m_AllAddressNum, 1, m_FullTileSize);
		m_Loader.OnLoadComplete += OnLoadComplete;
		Vector2 vector = m_MaxBorder - m_MinBorder;
		m_DistancePerTileTexel = ((vector.x > vector.y) ? vector.x : vector.y) / (float)m_FullTileSize;
	}

	private void Update()
	{
		if (Time.frameCount <= m_LastFrameCount)
		{
			return;
		}
		m_LastFrameCount = Time.frameCount;
		if (m_MainCamera == null)
		{
			m_MainCamera = Camera.main;
			if (!(m_MainCamera != null))
			{
				return;
			}
			m_MainCameraTransform = m_MainCamera.transform;
		}
		if (m_CurrentFOV != m_MainCamera.fieldOfView)
		{
			LodConvertParam = Mathf.Tan(m_MainCamera.fieldOfView * (MathF.PI / 180f) / (float)Screen.height / 2f) * 2f / m_DistancePerTileTexel * (float)m_TileTextureSize;
			m_CurrentFOV = m_MainCamera.fieldOfView;
		}
		TileNode.UpdateLeaveStates(GetPosForTerrain(m_MainCameraTransform.position));
		if (!VTRenderPagePass.HasAdded)
		{
			RenderPipelineManager.beginCameraRendering += EnqueuePageRenderPass;
		}
	}

	private void LoadTileTexture(TileNode node)
	{
		node.LoadRequest = m_Loader.Request(node.TileX, node.TileZ, node.LodLevel, node.AddressingIndex, node);
	}

	private void OnLoadComplete(LoadRequest request, Texture2D[] textures)
	{
		if (VTRenderPagePass.LoadedData != null)
		{
			TileNode.TryReleaseReference(request.Node);
			PageTexture item = new PageTexture
			{
				ZeroX = (float)request.PageX / (float)m_FullTileSize,
				ZeroY = (float)request.PageY / (float)m_FullTileSize,
				Size = (float)(1 << request.MipLevel) / (float)m_FullTileSize,
				Index = request.NodeIndex,
				normalizeIndex = (float)request.NodeIndex / (float)m_AllAddressNum,
				Textures = textures
			};
			VTRenderPagePass.LoadedData.Enqueue(item);
			if (!VTRenderPagePass.HasAdded)
			{
				RenderPipelineManager.beginCameraRendering += EnqueuePageRenderPass;
			}
		}
	}

	private void EnqueuePageRenderPass(ScriptableRenderContext context, Camera camera)
	{
		if (VTRenderPagePass.HasAdded)
		{
			RenderPipelineManager.beginCameraRendering -= EnqueuePageRenderPass;
		}
		else if (camera.cameraType == CameraType.Game)
		{
			UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
			if (universalAdditionalCameraData.renderType == CameraRenderType.Base)
			{
				universalAdditionalCameraData.scriptableRenderer.EnqueuePass(m_PageRenderPass);
				VTRenderPagePass.HasAdded = true;
				RenderPipelineManager.beginCameraRendering -= EnqueuePageRenderPass;
			}
		}
	}

	private Vector2 GetPosForTerrain(Vector3 camWorldPos)
	{
		return (new Vector2(camWorldPos.x, camWorldPos.z) - m_MinBorder) / m_BorderSize * m_FullTileSize;
	}

	private void OnDrawGizmosSelected()
	{
		DrawBox(new Vector3(m_MinBorder.x, 0f, m_MinBorder.y), new Vector3(m_MaxBorder.x, 1f, m_MaxBorder.y));
	}

	private void DrawBox(Vector3 min, Vector3 max)
	{
		Vector3 start = min;
		Vector3 vector = new Vector3(min.x, min.y, max.z);
		Vector3 vector2 = new Vector3(min.x, max.y, min.z);
		Vector3 vector3 = new Vector3(max.x, min.y, min.z);
		Vector3 end = new Vector3(min.x, max.y, max.z);
		Vector3 end2 = new Vector3(max.x, min.y, max.z);
		Vector3 end3 = new Vector3(max.x, max.y, min.z);
		Vector3 start2 = max;
		Debug.DrawLine(start, vector, Color.yellow);
		Debug.DrawLine(start, vector2, Color.yellow);
		Debug.DrawLine(start, vector3, Color.yellow);
		Debug.DrawLine(start2, end, Color.yellow);
		Debug.DrawLine(start2, end2, Color.yellow);
		Debug.DrawLine(start2, end3, Color.yellow);
		Debug.DrawLine(vector, end, Color.yellow);
		Debug.DrawLine(vector, end2, Color.yellow);
		Debug.DrawLine(vector2, end, Color.yellow);
		Debug.DrawLine(vector2, end3, Color.yellow);
		Debug.DrawLine(vector3, end2, Color.yellow);
		Debug.DrawLine(vector3, end3, Color.yellow);
	}

	private void DrawTileNode(TileNode node)
	{
		Vector3 start = TileIndexToPosition(node.TileX, node.TileZ);
		Vector3 vector = TileIndexToPosition(node.TileX, node.TileZ + node.TileSize);
		Vector3 vector2 = TileIndexToPosition(node.TileX + node.TileSize, node.TileZ);
		Vector3 end = TileIndexToPosition(node.TileX + node.TileSize, node.TileZ + node.TileSize);
		Color green = Color.green;
		Debug.DrawLine(start, vector, green, 0.01f);
		Debug.DrawLine(start, vector2, green, 0.01f);
		Debug.DrawLine(vector2, end, green, 0.01f);
		Debug.DrawLine(vector, end, green, 0.01f);
	}

	private Vector3 TileIndexToPosition(int tileX, int tileZ)
	{
		Vector2 vector = new Vector2((float)tileX * m_BorderSize.x / (float)m_FullTileSize, (float)tileZ * m_BorderSize.y / (float)m_FullTileSize);
		vector += m_MinBorder;
		return new Vector3(vector.x, 0f, vector.y);
	}
}
