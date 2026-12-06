using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Rendering.Universal;

[MovedFrom("UnityEngine.Rendering.LWRP")]
public static class RenderingUtils
{
	private static List<ShaderTagId> m_LegacyShaderPassNames = new List<ShaderTagId>
	{
		new ShaderTagId("Always"),
		new ShaderTagId("ForwardBase"),
		new ShaderTagId("PrepassBase"),
		new ShaderTagId("Vertex"),
		new ShaderTagId("VertexLMRGBM"),
		new ShaderTagId("VertexLM")
	};

	private static Mesh s_FullscreenMesh = null;

	private static Material s_ErrorMaterial;

	private static Dictionary<RenderTextureFormat, bool> m_RenderTextureFormatSupport = new Dictionary<RenderTextureFormat, bool>();

	public static Mesh fullscreenMesh
	{
		get
		{
			if (s_FullscreenMesh != null)
			{
				return s_FullscreenMesh;
			}
			float y = 1f;
			float y2 = 0f;
			s_FullscreenMesh = new Mesh
			{
				name = "Fullscreen Quad"
			};
			s_FullscreenMesh.SetVertices(new List<Vector3>
			{
				new Vector3(-1f, -1f, 0f),
				new Vector3(-1f, 1f, 0f),
				new Vector3(1f, -1f, 0f),
				new Vector3(1f, 1f, 0f)
			});
			s_FullscreenMesh.SetUVs(0, new List<Vector2>
			{
				new Vector2(0f, y2),
				new Vector2(0f, y),
				new Vector2(1f, y2),
				new Vector2(1f, y)
			});
			s_FullscreenMesh.SetIndices(new int[6] { 0, 1, 2, 2, 1, 3 }, MeshTopology.Triangles, 0, calculateBounds: false);
			s_FullscreenMesh.UploadMeshData(markNoLongerReadable: true);
			return s_FullscreenMesh;
		}
	}

	internal static bool useStructuredBuffer => false;

	private static Material errorMaterial
	{
		get
		{
			if (s_ErrorMaterial == null)
			{
				try
				{
					s_ErrorMaterial = new Material(Shader.Find("Hidden/Universal Render Pipeline/FallbackError"));
				}
				catch
				{
				}
			}
			return s_ErrorMaterial;
		}
	}

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	internal static void RenderObjectsWithError(ScriptableRenderContext context, ref CullingResults cullResults, Camera camera, FilteringSettings filterSettings, SortingCriteria sortFlags)
	{
		if (!(errorMaterial == null))
		{
			SortingSettings sortingSettings = new SortingSettings(camera);
			sortingSettings.criteria = sortFlags;
			SortingSettings sortingSettings2 = sortingSettings;
			DrawingSettings drawingSettings = new DrawingSettings(m_LegacyShaderPassNames.get_Item(0), sortingSettings2);
			drawingSettings.perObjectData = PerObjectData.None;
			drawingSettings.overrideMaterial = errorMaterial;
			drawingSettings.overrideMaterialPassIndex = 0;
			DrawingSettings drawingSettings2 = drawingSettings;
			for (int i = 1; i < m_LegacyShaderPassNames.Count; i++)
			{
				drawingSettings2.SetShaderPassName(i, m_LegacyShaderPassNames.get_Item(i));
			}
			context.DrawRenderers(cullResults, ref drawingSettings2, ref filterSettings);
		}
	}

	internal static void ClearSystemInfoCache()
	{
		m_RenderTextureFormatSupport.Clear();
	}

	public static bool SupportsRenderTextureFormat(RenderTextureFormat format)
	{
		if (!m_RenderTextureFormatSupport.TryGetValue(format, out var value))
		{
			value = SystemInfo.SupportsRenderTextureFormat(format);
			m_RenderTextureFormatSupport.Add(format, value);
		}
		return value;
	}

	internal static int GetLastValidColorBufferIndex(RenderTargetIdentifier[] colorBuffers)
	{
		int num = colorBuffers.Length - 1;
		while (num >= 0 && !(colorBuffers[num] != 0))
		{
			num--;
		}
		return num;
	}

	internal static uint GetValidColorBufferCount(RenderTargetIdentifier[] colorBuffers)
	{
		uint num = 0u;
		if (colorBuffers != null)
		{
			for (int i = 0; i < colorBuffers.Length; i++)
			{
				if (colorBuffers[i] != 0)
				{
					num++;
				}
			}
		}
		return num;
	}

	internal static bool IsMRT(RenderTargetIdentifier[] colorBuffers)
	{
		return GetValidColorBufferCount(colorBuffers) > 1;
	}

	internal static bool Contains(RenderTargetIdentifier[] source, RenderTargetIdentifier value)
	{
		for (int i = 0; i < source.Length; i++)
		{
			if (source[i] == value)
			{
				return true;
			}
		}
		return false;
	}

	internal static int IndexOf(RenderTargetIdentifier[] source, RenderTargetIdentifier value)
	{
		for (int i = 0; i < source.Length; i++)
		{
			if (source[i] == value)
			{
				return i;
			}
		}
		return -1;
	}

	internal static uint CountDistinct(RenderTargetIdentifier[] source, RenderTargetIdentifier value)
	{
		uint num = 0u;
		for (int i = 0; i < source.Length; i++)
		{
			if (source[i] != value && source[i] != 0)
			{
				num++;
			}
		}
		return num;
	}

	internal static int LastValid(RenderTargetIdentifier[] source)
	{
		for (int num = source.Length - 1; num >= 0; num--)
		{
			if (source[num] != 0)
			{
				return num;
			}
		}
		return -1;
	}

	internal static bool Contains(ClearFlag a, ClearFlag b)
	{
		return (a & b) == b;
	}

	internal static bool SequenceEqual(RenderTargetIdentifier[] left, RenderTargetIdentifier[] right)
	{
		if (left.Length != right.Length)
		{
			return false;
		}
		for (int i = 0; i < left.Length; i++)
		{
			if (left[i] != right[i])
			{
				return false;
			}
		}
		return true;
	}
}
