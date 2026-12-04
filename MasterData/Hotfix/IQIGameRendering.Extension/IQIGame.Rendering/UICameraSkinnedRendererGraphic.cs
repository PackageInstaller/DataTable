using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace IQIGame.Rendering;

[AddComponentMenu("")]
internal sealed class UICameraSkinnedRendererGraphic : MaskableGraphic
{
	private Mesh _mesh;

	private readonly CombineInstance[] _combine = new CombineInstance[1];

	private readonly List<Vector4> _canvasUV0 = new List<Vector4>();

	public override Texture mainTexture
	{
		get
		{
			if (!(material != null) || !(material.mainTexture != null))
			{
				return Texture2D.whiteTexture;
			}
			return material.mainTexture;
		}
	}

	public void SetMesh(Mesh bakedMesh, int subMesh)
	{
		if (_mesh == null)
		{
			_mesh = new Mesh
			{
				name = "UI Skinned Submesh",
				hideFlags = HideFlags.DontSave
			};
			_mesh.MarkDynamic();
		}
		_mesh.Clear();
		_mesh.indexFormat = bakedMesh.indexFormat;
		_combine[0].mesh = bakedMesh;
		_combine[0].subMeshIndex = subMesh;
		_mesh.CombineMeshes(_combine, mergeSubMeshes: true, useMatrices: false);
		if (_mesh.HasVertexAttribute(VertexAttribute.TexCoord0) && _mesh.GetVertexAttributeFormat(VertexAttribute.TexCoord0) == VertexAttributeFormat.Float16)
		{
			_mesh.GetUVs(0, _canvasUV0);
			_mesh.SetUVs(0, _canvasUV0);
		}
		_mesh.RecalculateBounds();
		SetVerticesDirty();
	}

	protected override void UpdateGeometry()
	{
		canvasRenderer.SetMesh(_mesh);
	}

	public override void Cull(Rect clipRect, bool validRect)
	{
		bool flag = !validRect || _mesh == null || _mesh.vertexCount == 0 || canvas == null;
		if (!flag)
		{
			Bounds bounds = _mesh.bounds;
			Matrix4x4 matrix4x = canvas.rootCanvas.transform.worldToLocalMatrix * transform.localToWorldMatrix;
			Vector2 lhs = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
			Vector2 lhs2 = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
			for (int i = 0; i < 8; i++)
			{
				Vector3 point = bounds.center + Vector3.Scale(bounds.extents, new Vector3(((i & 1) == 0) ? (-1f) : 1f, ((i & 2) == 0) ? (-1f) : 1f, ((i & 4) == 0) ? (-1f) : 1f));
				Vector2 rhs = matrix4x.MultiplyPoint3x4(point);
				lhs = Vector2.Min(lhs, rhs);
				lhs2 = Vector2.Max(lhs2, rhs);
			}
			flag = !clipRect.Overlaps(Rect.MinMaxRect(lhs.x, lhs.y, lhs2.x, lhs2.y), allowInverse: true);
		}
		if (canvasRenderer.cull != flag)
		{
			canvasRenderer.cull = flag;
			onCullStateChanged.Invoke(flag);
			OnCullingChanged();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (_mesh != null)
		{
			Object.Destroy(_mesh);
		}
	}
}
