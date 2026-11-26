using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;
using UnityEngine.Sprites;

namespace Lens.Framework.UI;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class LRendererSlicedMesh : MonoBehaviour
{
	private const int VertexCount = 16;

	private const int IndexCount = 54;

	[Header("Renderer")]
	[SerializeField]
	private MeshFilter m_MeshFilter;

	[Header("Nine Slice")]
	[FormerlySerializedAs("m_MainSprite")]
	[SerializeField]
	private Sprite m_Sprite;

	[FormerlySerializedAs("m_UseMainSpriteBorder")]
	[SerializeField]
	private bool m_UseSpriteBorder = true;

	[FormerlySerializedAs("m_GeometryBorderPixels")]
	[SerializeField]
	private Vector4 m_CustomBorderPixels = Vector4.zero;

	[Min(0.01f)]
	[SerializeField]
	private float m_PixelsPerUnitMultiplier = 1f;

	[Header("Sampling")]
	[FormerlySerializedAs("m_MainUVRect")]
	[SerializeField]
	private Rect m_UVRect = new Rect(0f, 0f, 1f, 1f);

	private readonly Vector3[] m_Vertices = new Vector3[16];

	private readonly Vector3[] m_Normals = new Vector3[16];

	private readonly Color32[] m_Colors = new Color32[16];

	private readonly Vector2[] m_UVs = new Vector2[16];

	private readonly int[] m_Indices = new int[54];

	private readonly List<Vector2> m_UVList = new List<Vector2>(16);

	private RectTransform m_RectTransform;

	private Mesh m_RuntimeMesh;

	private Mesh m_SourceMesh;

	private bool m_SourceMeshCaptured;

	private bool m_VertexDefaultsInitialized;

	public MeshFilter TargetMeshFilter
	{
		get
		{
			ResolveMeshFilter();
			return m_MeshFilter;
		}
	}

	public Sprite Sprite
	{
		get
		{
			return m_Sprite;
		}
		set
		{
			if (!(m_Sprite == value))
			{
				m_Sprite = value;
				RebuildMesh();
			}
		}
	}

	public Rect UVRect
	{
		get
		{
			return m_UVRect;
		}
		set
		{
			if (!(m_UVRect == value))
			{
				m_UVRect = value;
				RebuildMesh();
			}
		}
	}

	private RectTransform RectTransform
	{
		get
		{
			if (!(m_RectTransform != null))
			{
				return m_RectTransform = transform as RectTransform;
			}
			return m_RectTransform;
		}
	}

	public event Action<Mesh> MeshChanged;

	private void Reset()
	{
		ResolveMeshFilter();
		CaptureSourceMesh();
		RebuildMesh();
	}

	private void Awake()
	{
		ResolveMeshFilter();
		CaptureSourceMesh();
	}

	private void OnEnable()
	{
		ResolveMeshFilter();
		CaptureSourceMesh();
		RebuildMesh();
	}

	private void OnDisable()
	{
		if (gameObject.activeInHierarchy)
		{
			ReleaseRuntimeMesh(restoreSourceMesh: true);
		}
	}

	private void OnDestroy()
	{
		ReleaseRuntimeMesh(restoreSourceMesh: true);
	}

	private void OnRectTransformDimensionsChange()
	{
		if (isActiveAndEnabled)
		{
			RebuildMesh();
		}
	}

	private void OnDidApplyAnimationProperties()
	{
		RebuildMesh();
	}

	public void Refresh()
	{
		ResolveMeshFilter();
		RebuildMesh();
	}

	private void ResolveMeshFilter()
	{
		if (m_MeshFilter == null)
		{
			m_MeshFilter = GetComponentInChildren<MeshFilter>(includeInactive: true);
		}
	}

	private void RebuildMesh()
	{
		if (!isActiveAndEnabled || RectTransform == null || m_MeshFilter == null)
		{
			return;
		}
		Rect rect = RectTransform.rect;
		Rect pixelAdjustedRect = GetPixelAdjustedRect();
		if (pixelAdjustedRect.width <= 0.0001f || pixelAdjustedRect.height <= 0.0001f)
		{
			if (m_RuntimeMesh != null && CanUseTransformSizing())
			{
				Vector3 localScale = m_MeshFilter.transform.localScale;
				localScale.x = 0f;
				localScale.y = 0f;
				m_MeshFilter.transform.localScale = localScale;
			}
			return;
		}
		CaptureSourceMesh();
		EnsureMesh();
		Vector4 borderPixels = GetBorderPixels();
		float multipliedPixelsPerUnit = GetMultipliedPixelsPerUnit();
		bool flag = HasBorder(borderPixels);
		Vector4 values;
		Vector4 values2;
		if (flag)
		{
			Vector4 adjustedGeometryBorder = GetAdjustedGeometryBorder(rect, pixelAdjustedRect, borderPixels, multipliedPixelsPerUnit);
			Vector4 vector = GetSpritePadding() / multipliedPixelsPerUnit;
			values = new Vector4(pixelAdjustedRect.x + vector.x, pixelAdjustedRect.x + adjustedGeometryBorder.x, pixelAdjustedRect.xMax - adjustedGeometryBorder.z, pixelAdjustedRect.xMax - vector.z);
			values2 = new Vector4(pixelAdjustedRect.y + vector.y, pixelAdjustedRect.y + adjustedGeometryBorder.y, pixelAdjustedRect.yMax - adjustedGeometryBorder.w, pixelAdjustedRect.yMax - vector.w);
		}
		else
		{
			Vector4 spritePadding = GetSpritePadding();
			float num = ((m_Sprite != null) ? Mathf.Max(1f, m_Sprite.rect.width) : 1f);
			float num2 = ((m_Sprite != null) ? Mathf.Max(1f, m_Sprite.rect.height) : 1f);
			float num3 = pixelAdjustedRect.x + pixelAdjustedRect.width * spritePadding.x / num;
			float num4 = pixelAdjustedRect.xMax - pixelAdjustedRect.width * spritePadding.z / num;
			float num5 = pixelAdjustedRect.y + pixelAdjustedRect.height * spritePadding.y / num2;
			float num6 = pixelAdjustedRect.yMax - pixelAdjustedRect.height * spritePadding.w / num2;
			values = new Vector4(num3, num3, num4, num4);
			values2 = new Vector4(num5, num5, num6, num6);
		}
		GetSpriteUVs(m_Sprite, borderPixels, m_UVRect, flag, out var us, out var vs);
		bool flag2 = CanUseTransformSizing();
		if (flag2)
		{
			values = NormalizeGrid(values, pixelAdjustedRect.x, pixelAdjustedRect.width);
			values2 = NormalizeGrid(values2, pixelAdjustedRect.y, pixelAdjustedRect.height);
		}
		Color32 color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		int num7 = 0;
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				m_Vertices[num7] = new Vector3(values.get_Item(j), values2.get_Item(i), 0f);
				m_Normals[num7] = new Vector3(0f, 0f, -1f);
				m_Colors[num7] = color;
				m_UVs[num7] = new Vector2(us.get_Item(j), vs.get_Item(i));
				num7++;
			}
		}
		int indicesLength = 0;
		for (int k = 0; k < 3; k++)
		{
			for (int l = 0; l < 3; l++)
			{
				if (!(values.get_Item(l + 1) - values.get_Item(l) <= 1E-06f) && !(values2.get_Item(k + 1) - values2.get_Item(k) <= 1E-06f))
				{
					int num8 = k * 4 + l;
					int num9 = num8 + 1;
					int num10 = num8 + 4;
					int num11 = num10 + 1;
					m_Indices[indicesLength++] = num8;
					m_Indices[indicesLength++] = num10;
					m_Indices[indicesLength++] = num9;
					m_Indices[indicesLength++] = num9;
					m_Indices[indicesLength++] = num10;
					m_Indices[indicesLength++] = num11;
				}
			}
		}
		m_RuntimeMesh.vertices = m_Vertices;
		m_RuntimeMesh.normals = m_Normals;
		if (!m_VertexDefaultsInitialized)
		{
			m_RuntimeMesh.colors32 = m_Colors;
			m_VertexDefaultsInitialized = true;
		}
		m_UVList.Clear();
		m_UVList.AddRange(m_UVs);
		m_RuntimeMesh.SetUVs(0, m_UVList);
		m_RuntimeMesh.SetIndices(m_Indices, 0, indicesLength, MeshTopology.Triangles, 0);
		m_RuntimeMesh.RecalculateBounds();
		AssignSharedMesh(m_RuntimeMesh);
		if (flag2)
		{
			FitMeshTransformToRect(m_RuntimeMesh, pixelAdjustedRect, normalizedRectSpace: true);
		}
	}

	private void CaptureSourceMesh()
	{
		if (!m_SourceMeshCaptured && !(m_MeshFilter == null))
		{
			Mesh sharedMesh = m_MeshFilter.sharedMesh;
			if (!(sharedMesh == m_RuntimeMesh))
			{
				m_SourceMesh = sharedMesh;
				m_SourceMeshCaptured = true;
			}
		}
	}

	private bool CanUseTransformSizing()
	{
		if (m_MeshFilter != null && RectTransform != null && m_MeshFilter.transform != RectTransform)
		{
			return m_MeshFilter.transform.parent == RectTransform;
		}
		return false;
	}

	private void FitMeshTransformToRect(Mesh mesh, Rect rect, bool normalizedRectSpace)
	{
		if (CanUseTransformSizing() && !(mesh == null) && !(rect.width <= 0.0001f) && !(rect.height <= 0.0001f))
		{
			Transform transform = m_MeshFilter.transform;
			float z = (Mathf.Approximately(transform.localScale.z, 0f) ? 1f : transform.localScale.z);
			Vector3 localPosition = transform.localPosition;
			if (normalizedRectSpace)
			{
				transform.localScale = new Vector3(rect.width, rect.height, z);
				localPosition.x = rect.center.x;
				localPosition.y = rect.center.y;
				transform.localPosition = localPosition;
				return;
			}
			Bounds bounds = mesh.bounds;
			float num = Mathf.Max(Mathf.Abs(bounds.size.x), 0.0001f);
			float num2 = Mathf.Max(Mathf.Abs(bounds.size.y), 0.0001f);
			Vector3 vector = new Vector3(rect.width / num, rect.height / num2, z);
			Vector3 vector2 = transform.localRotation * Vector3.Scale(bounds.center, vector);
			localPosition.x = rect.center.x - vector2.x;
			localPosition.y = rect.center.y - vector2.y;
			transform.localScale = vector;
			transform.localPosition = localPosition;
		}
	}

	private void ReleaseRuntimeMesh(bool restoreSourceMesh)
	{
		if (m_RuntimeMesh == null)
		{
			return;
		}
		if (restoreSourceMesh && m_MeshFilter != null && m_MeshFilter.sharedMesh == m_RuntimeMesh)
		{
			AssignSharedMesh(m_SourceMesh);
			if (m_SourceMesh != null && RectTransform != null)
			{
				FitMeshTransformToRect(m_SourceMesh, RectTransform.rect, normalizedRectSpace: false);
			}
		}
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(m_RuntimeMesh);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(m_RuntimeMesh);
		}
		m_RuntimeMesh = null;
		m_VertexDefaultsInitialized = false;
	}

	private void AssignSharedMesh(Mesh mesh)
	{
		if (!(m_MeshFilter == null) && !(m_MeshFilter.sharedMesh == mesh))
		{
			m_MeshFilter.sharedMesh = mesh;
			MeshChanged?.Invoke(mesh);
		}
	}

	private void EnsureMesh()
	{
		if (!(m_RuntimeMesh != null))
		{
			m_RuntimeMesh = new Mesh
			{
				name = name + "_SlicedMesh",
				hideFlags = HideFlags.HideAndDontSave,
				indexFormat = IndexFormat.UInt16
			};
			m_RuntimeMesh.MarkDynamic();
			m_VertexDefaultsInitialized = false;
		}
	}

	private Vector4 GetBorderPixels()
	{
		if (m_UseSpriteBorder && m_Sprite != null)
		{
			return m_Sprite.border;
		}
		return ClampBorder(m_CustomBorderPixels);
	}

	private Rect GetPixelAdjustedRect()
	{
		Rect rect = RectTransform.rect;
		Canvas componentInParent = GetComponentInParent<Canvas>();
		if (componentInParent == null || componentInParent.renderMode == RenderMode.WorldSpace || Mathf.Approximately(componentInParent.scaleFactor, 0f) || !componentInParent.pixelPerfect)
		{
			return rect;
		}
		return RectTransformUtility.PixelAdjustRect(RectTransform, componentInParent);
	}

	private float GetMultipliedPixelsPerUnit()
	{
		float num = 100f;
		Canvas componentInParent = GetComponentInParent<Canvas>();
		if (componentInParent != null)
		{
			num = componentInParent.referencePixelsPerUnit;
		}
		float num2 = ((m_Sprite != null) ? m_Sprite.pixelsPerUnit : num);
		return Mathf.Max(0.0001f, num2 / Mathf.Max(0.0001f, num) * m_PixelsPerUnitMultiplier);
	}

	private Vector4 GetSpritePadding()
	{
		if (!(m_Sprite != null))
		{
			return Vector4.zero;
		}
		return DataUtility.GetPadding(m_Sprite);
	}

	private static bool HasBorder(Vector4 border)
	{
		return border.sqrMagnitude > 1E-06f;
	}

	private static Vector4 NormalizeGrid(Vector4 values, float min, float size)
	{
		float num = 1f / Mathf.Max(size, 0.0001f);
		for (int i = 0; i < 4; i++)
		{
			values.set_Item(i, (values.get_Item(i) - min) * num - 0.5f);
		}
		return values;
	}

	private Vector4 GetAdjustedGeometryBorder(Rect originalRect, Rect adjustedRect, Vector4 borderPixels, float multipliedPixelsPerUnit)
	{
		Vector4 result = borderPixels / multipliedPixelsPerUnit;
		for (int i = 0; i <= 1; i++)
		{
			if (!Mathf.Approximately(originalRect.size.get_Item(i), 0f))
			{
				float num = adjustedRect.size.get_Item(i) / originalRect.size.get_Item(i);
				result.get_Item(i) *= num;
				result.get_Item(i + 2) *= num;
			}
			float num2 = result.get_Item(i) + result.get_Item(i + 2);
			if (adjustedRect.size.get_Item(i) < num2 && !Mathf.Approximately(num2, 0f))
			{
				float num3 = adjustedRect.size.get_Item(i) / num2;
				result.get_Item(i) *= num3;
				result.get_Item(i + 2) *= num3;
			}
		}
		return result;
	}

	private static void GetSpriteUVs(Sprite sprite, Vector4 borderPixels, Rect uvRect, bool hasBorder, out Vector4 us, out Vector4 vs)
	{
		if (sprite == null || sprite.texture == null)
		{
			Vector4 values = (hasBorder ? new Vector4(0f, 0f, 1f, 1f) : new Vector4(0f, 0f, 1f, 1f));
			Vector4 values2 = (hasBorder ? new Vector4(0f, 0f, 1f, 1f) : new Vector4(0f, 0f, 1f, 1f));
			us = ApplyUVRect(values, uvRect.x, uvRect.width);
			vs = ApplyUVRect(values2, uvRect.y, uvRect.height);
			return;
		}
		Vector4 outerUV = DataUtility.GetOuterUV(sprite);
		if (!hasBorder)
		{
			us = ApplyUVRect(new Vector4(outerUV.x, outerUV.x, outerUV.z, outerUV.z), uvRect.x, uvRect.width);
			vs = ApplyUVRect(new Vector4(outerUV.y, outerUV.y, outerUV.w, outerUV.w), uvRect.y, uvRect.height);
			return;
		}
		Vector4 vector;
		if (Approximately(borderPixels, sprite.border))
		{
			vector = DataUtility.GetInnerUV(sprite);
		}
		else
		{
			Rect textureRect = sprite.textureRect;
			float num = (outerUV.z - outerUV.x) / Mathf.Max(1f, textureRect.width);
			float num2 = (outerUV.w - outerUV.y) / Mathf.Max(1f, textureRect.height);
			vector = new Vector4(outerUV.x + borderPixels.x * num, outerUV.y + borderPixels.y * num2, outerUV.z - borderPixels.z * num, outerUV.w - borderPixels.w * num2);
		}
		vector.x = Mathf.Clamp(vector.x, Mathf.Min(outerUV.x, outerUV.z), Mathf.Max(outerUV.x, outerUV.z));
		vector.z = Mathf.Clamp(vector.z, Mathf.Min(outerUV.x, outerUV.z), Mathf.Max(outerUV.x, outerUV.z));
		vector.y = Mathf.Clamp(vector.y, Mathf.Min(outerUV.y, outerUV.w), Mathf.Max(outerUV.y, outerUV.w));
		vector.w = Mathf.Clamp(vector.w, Mathf.Min(outerUV.y, outerUV.w), Mathf.Max(outerUV.y, outerUV.w));
		us = ApplyUVRect(new Vector4(outerUV.x, vector.x, vector.z, outerUV.z), uvRect.x, uvRect.width);
		vs = ApplyUVRect(new Vector4(outerUV.y, vector.y, vector.w, outerUV.w), uvRect.y, uvRect.height);
	}

	private static Vector4 ApplyUVRect(Vector4 values, float offset, float scale)
	{
		float x = values.x;
		float num = values.w - x;
		if (Mathf.Abs(num) < 1E-06f)
		{
			return values;
		}
		for (int i = 0; i < 4; i++)
		{
			float num2 = (values.get_Item(i) - x) / num;
			values.set_Item(i, x + (offset + num2 * scale) * num);
		}
		return values;
	}

	private static Vector4 ClampBorder(Vector4 border)
	{
		border.x = Mathf.Max(0f, border.x);
		border.y = Mathf.Max(0f, border.y);
		border.z = Mathf.Max(0f, border.z);
		border.w = Mathf.Max(0f, border.w);
		return border;
	}

	private static bool Approximately(Vector4 a, Vector4 b)
	{
		if (Mathf.Approximately(a.x, b.x) && Mathf.Approximately(a.y, b.y) && Mathf.Approximately(a.z, b.z))
		{
			return Mathf.Approximately(a.w, b.w);
		}
		return false;
	}
}
