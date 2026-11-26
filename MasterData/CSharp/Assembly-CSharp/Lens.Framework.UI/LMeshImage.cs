using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LMeshImage : Image
{
	[SerializeField]
	private Vector2 mRawSpriteSize;

	[SerializeField]
	private Mesh mMesh;

	private List<Vector3> m_tempVertices = new List<Vector3>();

	private List<Vector4> m_tempUVs = new List<Vector4>();

	private List<int> m_tempTriangles = new List<int>();

	public Mesh mesh
	{
		get
		{
			return mMesh;
		}
		set
		{
			if (mMesh != value)
			{
				mMesh = value;
				SetVerticesDirty();
			}
		}
	}

	public Vector2 rawSpriteSize
	{
		get
		{
			return mRawSpriteSize;
		}
		set
		{
			if (!mRawSpriteSize.Equals(value))
			{
				mRawSpriteSize = value;
				SetNativeSize();
			}
		}
	}

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
		if (mMesh == null || sprite == null)
		{
			base.OnPopulateMesh(toFill);
			return;
		}
		toFill.Clear();
		Vector2 pivot = rectTransform.pivot;
		Rect rect = rectTransform.rect;
		if (mRawSpriteSize.Equals(Vector2.zero))
		{
			mRawSpriteSize = new Vector2(mMesh.bounds.size.x + 1f, mMesh.bounds.size.y + 1f);
		}
		Vector2 vector = new Vector2(rect.width / mRawSpriteSize.x, rect.height / mRawSpriteSize.y);
		float num = (0f - pivot.x) * mRawSpriteSize.x;
		float num2 = (0f - pivot.y) * mRawSpriteSize.y;
		Color32 color = this.color;
		mMesh.GetVertices(m_tempVertices);
		mMesh.GetUVs(0, m_tempUVs);
		mMesh.GetTriangles(m_tempTriangles, 0);
		for (int i = 0; i < m_tempVertices.Count; i++)
		{
			Vector3 vector2 = m_tempVertices.get_Item(i);
			Vector4 uv = m_tempUVs.get_Item(i);
			toFill.AddVert(new Vector3((vector2.x + num) * vector.x, (vector2.y + num2) * vector.y), color, uv);
		}
		for (int j = 0; j < m_tempTriangles.Count; j += 3)
		{
			toFill.AddTriangle(m_tempTriangles.get_Item(j), m_tempTriangles.get_Item(j + 1), m_tempTriangles.get_Item(j + 2));
		}
	}

	public override void SetNativeSize()
	{
		float x = mRawSpriteSize.x / pixelsPerUnit;
		float y = mRawSpriteSize.y / pixelsPerUnit;
		rectTransform.anchorMax = rectTransform.anchorMin;
		rectTransform.sizeDelta = new Vector2(x, y);
		SetAllDirty();
	}
}
