using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class FogOfWarPass : MonoBehaviour
{
	public class ShaderIds
	{
		public static readonly int m_radiusId = Shader.PropertyToID("_Radius");

		public static readonly int m_blendDistanceId = Shader.PropertyToID("_BlendDistance");

		public static readonly int m_staticDistanceId = Shader.PropertyToID("_StaticDistance");

		public static readonly int m_quadScaleId = Shader.PropertyToID("_QuadScale");

		public static readonly int m_shrinkSize = Shader.PropertyToID("_ShrinkSize");

		public static readonly int m_checkboardContentBuffer = Shader.PropertyToID("_CheckboardContentBuffer");

		public static readonly int m_checkboardInfo = Shader.PropertyToID("_CheckboardInfo");

		public static readonly int m_offsetFillInfo = Shader.PropertyToID("_OffsetFillInfo");

		public static readonly int m_convertSpaceParam = Shader.PropertyToID("_ConvertSpaceParam");

		public static readonly int m_maskOffsetScale = Shader.PropertyToID("_MaskOffsetScale");

		public static readonly int m_maskTexId = Shader.PropertyToID("_MaskTex");
	}

	private int m_maskTexSize = 256;

	[SerializeField]
	public Vector2 m_offsetCoordInSampleStageUsual = new Vector2(0f, 0f);

	[SerializeField]
	public Vector2 m_offsetCoordInSampleStageTopDown = new Vector2(0f, 0f);

	[SerializeField]
	public bool m_autoAdjustCheckBorad = true;

	[SerializeField]
	public Vector2Int m_checkboardSize = new Vector2Int(20, 20);

	[SerializeField]
	public Material m_maskMaterial;

	[SerializeField]
	public bool m_gpuVersion = true;

	[Range(0.1f, 2f)]
	[SerializeField]
	public float m_radius = 1.4f;

	[Range(0.1f, 2f)]
	[SerializeField]
	public float m_blendDistance = 0.8f;

	[SerializeField]
	public bool m_enableBlur = true;

	[SerializeField]
	public Vector3 m_maskOffsetScale = new Vector3(0f, 0f, 1f);

	private static Mesh m_quadMesh = null;

	private Matrix4x4[] m_matrices;

	[SerializeField]
	public Vector2Int m_maskOffset = new Vector2Int(2, 2);

	[Range(0f, 1f)]
	[SerializeField]
	public float m_offsetBaseValue = 0.2f;

	[Range(0f, 1f)]
	[SerializeField]
	public float m_offsetReplaceValue = 0.5f;

	[Range(0f, 5f)]
	[SerializeField]
	public float m_shrinkSize = 3.1f;

	private Texture2D m_maskTex2D;

	private Color32[] m_maskContent;

	[SerializeField]
	public bool m_optimizedCPUVersion = true;

	private Vector4 m_checkboardInfo = new Vector4(1f, 1f, 1f, 1f);

	private Vector4 m_offsetFillInfo = new Vector4(1f, 1f, 1f, 1f);

	[SerializeField]
	public bool m_enableVertexOffset;

	[Range(1f, 5f)]
	[SerializeField]
	public int m_staticDistance = 3;

	private float m_gaussainKernelSize = 3.2f;

	private List<Vector3> m_cellElements = new List<Vector3>();

	private RenderTexture m_maskTex;

	private RenderTexture m_maskTexMiddle;

	private RenderTexture m_depthTex;

	private RenderTexture m_placeholderRT;

	private RenderTargetIdentifier[] m_drawMaskRTs;

	private int m_pixelNumPerCheeckboard = 1;

	private float m_pixelNumOffsetGPUVersion;

	private int m_pixelNumOffsetCPUVersion;

	private int m_pixelNumStaticRegion;

	private float m_uvSizePerCheckboard = 1f;

	private const CameraEvent DrawMaskTexId = CameraEvent.BeforeForwardOpaque;

	private CommandBuffer m_maskCommandBuffer;

	[SerializeField]
	public GameObject m_fogPlane;

	[SerializeField]
	private Material m_fogMaterial;

	private float m_offsetCoordFactorInSample;

	private Vector3 m_convertSpaceParam = new Vector3(0f, 0f, 0f);

	private static string[] m_shaderFeatureName = new string[3] { "_GPU_VERSION", "_ENABLE_VERTEXOFFSET", "_OPTIMIZED" };

	private bool m_enableFogOfWar;

	[SerializeField]
	private Camera m_camera;

	private int m_insuranceValue = 2;

	public static int USEInstacing = 1;

	public static int DRAWEveryFrame = 0;

	private static Mesh QuadMesh
	{
		get
		{
			if (m_quadMesh == null)
			{
				m_quadMesh = CreateQuadMesh();
			}
			return m_quadMesh;
		}
	}

	public float OffsetCoordFactorInSample
	{
		set
		{
			m_offsetCoordFactorInSample = value;
		}
	}

	public bool EnableFogOfWar
	{
		set
		{
			m_enableFogOfWar = value;
		}
	}

	private void Awake()
	{
		InitParams();
	}

	private void OnEnable()
	{
		if (m_fogPlane != null)
		{
			m_fogPlane.SetActive(m_enableFogOfWar);
		}
		if (!(m_camera == null) && m_maskCommandBuffer != null)
		{
			m_camera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, m_maskCommandBuffer);
			m_camera.AddCommandBuffer(CameraEvent.BeforeForwardOpaque, m_maskCommandBuffer);
		}
	}

	private void OnDisable()
	{
		if (m_fogPlane != null)
		{
			m_fogPlane.SetActive(value: false);
		}
		if (!(m_camera == null) && m_maskCommandBuffer != null)
		{
			m_camera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, m_maskCommandBuffer);
		}
	}

	private void OnDestroy()
	{
		DisposeMaskParams();
		m_cellElements.Clear();
	}

	public void InitParams()
	{
		InitMaskParams();
		InitEffectParams();
	}

	private static Mesh CreateQuadMesh()
	{
		float y = 1f;
		float y2 = 0f;
		Mesh mesh = new Mesh
		{
			name = "Fullscreen Quad"
		};
		mesh.SetVertices(new List<Vector3>
		{
			new Vector3(-1f, -1f, 0f),
			new Vector3(-1f, 1f, 0f),
			new Vector3(1f, -1f, 0f),
			new Vector3(1f, 1f, 0f)
		});
		mesh.SetUVs(0, new List<Vector2>
		{
			new Vector2(0f, y2),
			new Vector2(0f, y),
			new Vector2(1f, y2),
			new Vector2(1f, y)
		});
		mesh.SetIndices(new int[6] { 0, 1, 2, 2, 1, 3 }, MeshTopology.Triangles, 0, calculateBounds: false);
		mesh.UploadMeshData(markNoLongerReadable: true);
		mesh.hideFlags = HideFlags.HideAndDontSave;
		return mesh;
	}

	private void InitMaskParams()
	{
		DisposeMaskParams();
		m_maskCommandBuffer = new CommandBuffer
		{
			name = "DrawMaskPass"
		};
		if (m_camera != null)
		{
			m_camera.AddCommandBuffer(CameraEvent.BeforeForwardOpaque, m_maskCommandBuffer);
		}
		int num = Mathf.Max(m_checkboardSize.x, m_checkboardSize.y);
		int num2 = m_maskTexSize;
		if (m_gpuVersion)
		{
			num = ((!m_enableVertexOffset) ? (num + Mathf.CeilToInt((m_radius + m_blendDistance - 0.5f) * 2f)) : (num + Mathf.CeilToInt((m_radius + (float)m_staticDistance - 0.5f) * 2f)));
			if (m_enableBlur)
			{
				num2 -= Mathf.CeilToInt(m_gaussainKernelSize) * 2;
			}
			num2 -= Mathf.CeilToInt(Mathf.Max(Mathf.Abs(m_maskOffsetScale.x), Mathf.Abs(m_maskOffsetScale.y))) * 2;
		}
		else
		{
			if (m_enableVertexOffset)
			{
				num += m_staticDistance * 2;
			}
			num2 -= Mathf.Max(Mathf.Abs(m_maskOffset.x), Mathf.Abs(m_maskOffset.y)) * 2;
			num2 -= Mathf.CeilToInt(m_gaussainKernelSize) * 2;
			num2 -= Mathf.CeilToInt(m_shrinkSize) * 2;
		}
		num2 -= m_insuranceValue;
		m_pixelNumPerCheeckboard = num2 / num;
		m_pixelNumOffsetCPUVersion = (m_maskTexSize - m_pixelNumPerCheeckboard * Mathf.Max(m_checkboardSize.x, m_checkboardSize.y)) / 2;
		m_pixelNumOffsetGPUVersion = (float)m_pixelNumOffsetCPUVersion + 0.5f * (float)m_pixelNumPerCheeckboard;
		m_uvSizePerCheckboard = (float)m_pixelNumPerCheeckboard * 1f / (float)m_maskTexSize;
		m_pixelNumStaticRegion = m_staticDistance * m_pixelNumPerCheeckboard;
		if (m_gpuVersion)
		{
			m_maskTex = new RenderTexture(m_maskTexSize, m_maskTexSize, 0, RenderTextureFormat.RG16, RenderTextureReadWrite.Linear)
			{
				filterMode = FilterMode.Bilinear,
				wrapMode = TextureWrapMode.Clamp
			};
			m_maskTex.Create();
			m_maskTexMiddle = new RenderTexture(m_maskTexSize, m_maskTexSize, 0, RenderTextureFormat.RG16, RenderTextureReadWrite.Linear)
			{
				filterMode = FilterMode.Bilinear,
				wrapMode = TextureWrapMode.Clamp
			};
			m_maskTexMiddle.Create();
			m_depthTex = new RenderTexture(m_maskTexSize, m_maskTexSize, 16, RenderTextureFormat.Depth)
			{
				filterMode = FilterMode.Bilinear,
				wrapMode = TextureWrapMode.Clamp
			};
			m_depthTex.Create();
			m_matrices = new Matrix4x4[m_checkboardSize.x * m_checkboardSize.y];
		}
		else
		{
			m_maskTex = new RenderTexture(m_maskTexSize, m_maskTexSize, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear)
			{
				filterMode = FilterMode.Bilinear,
				wrapMode = TextureWrapMode.Clamp
			};
			m_maskTex.Create();
			m_maskTexMiddle = new RenderTexture(m_maskTexSize, m_maskTexSize, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear)
			{
				filterMode = FilterMode.Bilinear,
				wrapMode = TextureWrapMode.Clamp
			};
			m_maskTexMiddle.Create();
			if (m_optimizedCPUVersion)
			{
				int num3 = m_checkboardSize.x + 2;
				int num4 = m_checkboardSize.y + 2;
				int num5 = m_pixelNumOffsetCPUVersion;
				if (m_enableVertexOffset)
				{
					num3 += m_staticDistance * 2;
					num4 += m_staticDistance * 2;
					num5 -= m_staticDistance * m_pixelNumPerCheeckboard;
				}
				int num6 = num3 * num4;
				num5 -= m_pixelNumPerCheeckboard;
				m_checkboardInfo = new Vector4(num3, num4, (float)num5 * 1f / (float)m_pixelNumPerCheeckboard, (float)m_maskTexSize * 1f / (float)m_pixelNumPerCheeckboard);
				m_offsetFillInfo = new Vector4((float)m_maskOffset.x * 1f / (float)m_pixelNumPerCheeckboard, (float)m_maskOffset.y * 1f / (float)m_pixelNumPerCheeckboard, m_offsetBaseValue, m_offsetReplaceValue);
				m_maskTex2D = new Texture2D(num3, num4, TextureFormat.ARGB32, mipChain: false, linear: true);
				m_maskTex2D.filterMode = FilterMode.Point;
				m_maskContent = new Color32[num6];
				for (int i = 0; i < m_maskContent.Length; i++)
				{
					m_maskContent[i] = new Color(1f, m_offsetBaseValue, 1f, 1f);
				}
			}
			else
			{
				m_maskTex2D = new Texture2D(m_maskTexSize, m_maskTexSize, TextureFormat.ARGB32, mipChain: false, linear: true);
				m_maskContent = new Color32[m_maskTexSize * m_maskTexSize];
				for (int j = 0; j < m_maskContent.Length; j++)
				{
					m_maskContent[j] = new Color(1f, m_offsetBaseValue, 1f, 1f);
				}
			}
		}
		if (m_maskMaterial != null)
		{
			m_maskMaterial.SetFloat(ShaderIds.m_shrinkSize, m_shrinkSize);
			if (m_enableVertexOffset)
			{
				m_maskMaterial.EnableKeyword(m_shaderFeatureName[1]);
			}
			else
			{
				m_maskMaterial.DisableKeyword(m_shaderFeatureName[1]);
			}
			m_maskMaterial.SetVector(ShaderIds.m_checkboardInfo, m_checkboardInfo);
			m_maskMaterial.SetVector(ShaderIds.m_offsetFillInfo, m_offsetFillInfo);
			if (m_optimizedCPUVersion)
			{
				m_maskMaterial.EnableKeyword(m_shaderFeatureName[2]);
			}
			else
			{
				m_maskMaterial.DisableKeyword(m_shaderFeatureName[2]);
			}
		}
	}

	private void DisposeMaskParams()
	{
		m_drawMaskRTs = null;
		if (m_maskCommandBuffer != null)
		{
			if (m_camera != null)
			{
				m_camera.RemoveCommandBuffer(CameraEvent.BeforeForwardOpaque, m_maskCommandBuffer);
			}
			m_maskCommandBuffer.Dispose();
			m_maskCommandBuffer = null;
		}
		if (m_placeholderRT != null)
		{
			RenderTexture.ReleaseTemporary(m_placeholderRT);
			m_placeholderRT = null;
		}
		if (m_maskTex != null)
		{
			m_maskTex.Release();
		}
		if (m_maskTexMiddle != null)
		{
			m_maskTexMiddle.Release();
		}
		if (m_depthTex != null)
		{
			m_depthTex.Release();
		}
		m_matrices = null;
		m_maskContent = null;
	}

	private void DrawMaskTex()
	{
		m_maskCommandBuffer.Clear();
		if (m_enableFogOfWar && m_cellElements.Count != 0)
		{
			if (m_gpuVersion)
			{
				DrawMaskTexGPUVersion();
			}
			else
			{
				DrawMaskTexCPUVersion();
			}
			if (DRAWEveryFrame != 1)
			{
				m_cellElements.Clear();
			}
		}
	}

	private void DrawMaskTexGPUVersion()
	{
		m_maskCommandBuffer.SetRenderTarget(m_maskTex, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.Store, m_depthTex, RenderBufferLoadAction.DontCare, RenderBufferStoreAction.DontCare);
		m_maskCommandBuffer.ClearRenderTarget(clearDepth: true, clearColor: true, Color.black, 1f);
		m_maskMaterial.SetFloat(ShaderIds.m_radiusId, m_radius * m_uvSizePerCheckboard);
		m_maskMaterial.SetFloat(ShaderIds.m_blendDistanceId, m_blendDistance * m_uvSizePerCheckboard);
		m_maskMaterial.SetFloat(ShaderIds.m_staticDistanceId, (float)m_staticDistance * m_uvSizePerCheckboard);
		m_maskMaterial.SetFloat(ShaderIds.m_quadScaleId, (m_radius + Mathf.Max(m_blendDistance, m_staticDistance)) * 2f * m_uvSizePerCheckboard);
		if (SystemInfo.supportsInstancing && m_maskMaterial.enableInstancing && USEInstacing == 1)
		{
			int num = 0;
			foreach (Vector3 cellElement in m_cellElements)
			{
				if (m_matrices.Length > num)
				{
					m_matrices[num] = Matrix4x4.Translate(new Vector3((cellElement.x * (float)m_pixelNumPerCheeckboard + m_pixelNumOffsetGPUVersion) / (float)m_maskTexSize, (cellElement.y * (float)m_pixelNumPerCheeckboard + m_pixelNumOffsetGPUVersion) / (float)m_maskTexSize, cellElement.z));
				}
				num++;
			}
			m_maskCommandBuffer.DrawMeshInstanced(QuadMesh, 0, m_maskMaterial, 0, m_matrices, num);
		}
		else
		{
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			foreach (Vector3 cellElement2 in m_cellElements)
			{
				materialPropertyBlock.SetVector("_CellInfo", new Vector3((cellElement2.x * (float)m_pixelNumPerCheeckboard + m_pixelNumOffsetGPUVersion) / (float)m_maskTexSize, (cellElement2.y * (float)m_pixelNumPerCheeckboard + m_pixelNumOffsetGPUVersion) / (float)m_maskTexSize, cellElement2.z));
				m_maskCommandBuffer.DrawMesh(QuadMesh, Matrix4x4.identity, m_maskMaterial, 0, 0, materialPropertyBlock);
			}
		}
		if (m_enableBlur)
		{
			m_maskCommandBuffer.Blit(m_maskTex, m_maskTexMiddle, m_maskMaterial, 1);
			m_maskCommandBuffer.Blit(m_maskTexMiddle, m_maskTex, m_maskMaterial, 2);
		}
	}

	private void FillMaskTextureData(int _1, int _1, int _1, int _1, float _1, int _1, int _1, Vector2Int _1)
	{
		int num = 0;
		Color color = new Color(1f, m_offsetBaseValue, 1f, 1f);
		int num2 = _1 + _1 * _1;
		int num3 = _1 + _1 * _1;
		for (int i = 0; i < _1; i++)
		{
			for (int j = 0; j < _1; j++)
			{
				num = (num3 + j) * _1 + (num2 + i);
				color = m_maskContent[num];
				color.b = _1;
				m_maskContent[num] = color;
			}
		}
		for (int k = 0; k < _1; k++)
		{
			for (int l = 0; l < _1; l++)
			{
				num = (num3 + _1.y + l) * _1 + (num2 + _1.x + k);
				color = m_maskContent[num];
				color.r = _1;
				color.g = Mathf.Lerp(m_offsetReplaceValue, m_offsetBaseValue, _1);
				m_maskContent[num] = color;
			}
		}
		if (!m_enableVertexOffset)
		{
			return;
		}
		for (int m = 0; m < _1 + 2 * _1; m++)
		{
			for (int n = 0; n < _1 + 2 * _1; n++)
			{
				num = (num3 + n - _1) * _1 + (num2 + m - _1);
				color = m_maskContent[num];
				color.a = _1;
				m_maskContent[num] = color;
			}
		}
	}

	private void DrawMaskTexCPUVersion()
	{
		if (m_optimizedCPUVersion)
		{
			DrawMaskTexCPUVersionOptimized();
			return;
		}
		foreach (Vector3 cellElement in m_cellElements)
		{
			FillMaskTextureData(m_maskTexSize, m_pixelNumOffsetCPUVersion, (int)cellElement.x, (int)cellElement.y, 1f - cellElement.z, m_pixelNumPerCheeckboard, m_pixelNumStaticRegion, m_maskOffset);
		}
		m_maskTex2D.SetPixels32(m_maskContent, 0);
		m_maskTex2D.Apply(updateMipmaps: false);
		m_maskCommandBuffer.Blit(m_maskTex2D, m_maskTexMiddle, m_maskMaterial, 3);
		m_maskCommandBuffer.Blit(m_maskTexMiddle, m_maskTex, m_maskMaterial, 4);
		m_maskCommandBuffer.Blit(m_maskTex, m_maskTexMiddle, m_maskMaterial, 1);
		m_maskCommandBuffer.Blit(m_maskTexMiddle, m_maskTex, m_maskMaterial, 2);
	}

	private void FillCheckboardData(int _1, int _1, int _1, float _1, int _1)
	{
		_1++;
		_1++;
		if (m_enableVertexOffset)
		{
			_1 += _1;
			_1 += _1;
		}
		int num = 0;
		Color color = new Color(1f, 1f, 1f, 1f);
		num = _1 * _1 + _1;
		color = m_maskContent[num];
		color.r = _1;
		m_maskContent[num] = color;
		if (!m_enableVertexOffset)
		{
			return;
		}
		for (int i = 0; i < 2 * _1; i++)
		{
			for (int j = 0; j < 2 * _1; j++)
			{
				num = (_1 + j - _1) * _1 + (_1 + i - _1);
				color = m_maskContent[num];
				color.g = _1;
				m_maskContent[num] = color;
			}
		}
	}

	private void DrawMaskTexCPUVersionOptimized()
	{
		foreach (Vector3 cellElement in m_cellElements)
		{
			FillCheckboardData((int)m_checkboardInfo.x, (int)cellElement.x, (int)cellElement.y, 1f - cellElement.z, m_staticDistance);
		}
		m_maskTex2D.SetPixels32(m_maskContent, 0);
		m_maskTex2D.Apply(updateMipmaps: false);
		m_maskCommandBuffer.Blit(m_maskTex2D, m_maskTexMiddle, m_maskMaterial, 3);
		m_maskCommandBuffer.Blit(m_maskTexMiddle, m_maskTex, m_maskMaterial, 4);
		m_maskCommandBuffer.Blit(m_maskTex, m_maskTexMiddle, m_maskMaterial, 1);
		m_maskCommandBuffer.Blit(m_maskTexMiddle, m_maskTex, m_maskMaterial, 2);
	}

	private void InitEffectParams()
	{
		if (m_fogPlane != null)
		{
			StoreEffectMaterial();
		}
	}

	private void StoreEffectMaterial()
	{
		m_fogMaterial = m_fogPlane.GetComponent<MeshRenderer>().sharedMaterial;
		if (m_fogMaterial != null)
		{
			if (m_gpuVersion)
			{
				m_fogMaterial.EnableKeyword(m_shaderFeatureName[0]);
			}
			else
			{
				m_fogMaterial.DisableKeyword(m_shaderFeatureName[0]);
			}
			if (m_enableVertexOffset)
			{
				m_fogMaterial.EnableKeyword(m_shaderFeatureName[1]);
			}
			else
			{
				m_fogMaterial.DisableKeyword(m_shaderFeatureName[1]);
			}
			m_fogMaterial.SetVector(ShaderIds.m_maskOffsetScale, new Vector4(m_maskOffsetScale.x / (float)m_maskTexSize, m_maskOffsetScale.y / (float)m_maskTexSize, m_maskOffsetScale.z, 1f));
		}
	}

	private void DrawFogOfWarEffect()
	{
		if (m_fogPlane.activeSelf != m_enableFogOfWar)
		{
			m_fogPlane.SetActive(m_enableFogOfWar);
		}
		if (m_enableFogOfWar)
		{
			Vector2 vector = new Vector2(m_pixelNumOffsetGPUVersion * 1f / (float)m_pixelNumPerCheeckboard, m_pixelNumOffsetGPUVersion * 1f / (float)m_pixelNumPerCheeckboard);
			vector += m_offsetCoordInSampleStageUsual + (m_offsetCoordInSampleStageTopDown - m_offsetCoordInSampleStageUsual) * m_offsetCoordFactorInSample;
			vector *= m_convertSpaceParam.z;
			m_fogMaterial.SetTexture(ShaderIds.m_maskTexId, m_maskTex);
			m_fogMaterial.SetVector(ShaderIds.m_convertSpaceParam, new Vector4(m_convertSpaceParam.x - vector.x, m_convertSpaceParam.y - vector.y, 1f / m_convertSpaceParam.z, m_uvSizePerCheckboard));
		}
	}

	public void FillBufferElements(List<Vector3> _1)
	{
		m_cellElements.Clear();
		if (_1.Count != 0)
		{
			m_cellElements.AddRange(_1);
		}
	}

	public void SetCheckboardInfo(float _1, float _1, float _1)
	{
		m_convertSpaceParam = new Vector3(_1, _1, _1);
	}

	public void SetCheckboardSize(int _1, int _1)
	{
		if (m_autoAdjustCheckBorad)
		{
			m_checkboardSize = new Vector2Int(_1, _1);
		}
		m_matrices = new Matrix4x4[m_checkboardSize.x * m_checkboardSize.y];
	}

	public void Init()
	{
		InitParams();
	}

	public void DrawFogOfWar()
	{
		if (!(m_camera == null))
		{
			if (m_maskMaterial != null && m_maskCommandBuffer != null)
			{
				DrawMaskTex();
			}
			if (m_fogPlane != null && m_fogMaterial != null)
			{
				DrawFogOfWarEffect();
			}
		}
	}

	public void SetMainCamera(Camera _1)
	{
		m_camera = _1;
	}
}
