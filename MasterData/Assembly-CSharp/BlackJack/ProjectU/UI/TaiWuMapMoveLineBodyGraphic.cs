using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

[AddComponentMenu("UI/TaiWu/TaiWuMapMoveLineBodyGraphic")]
public class TaiWuMapMoveLineBodyGraphic : MaskableGraphic
{
	private const float MinSegmentLength = 0.001f;

	private const float DefaultBodySize = 24f;

	private const float DefaultCornerInReserve = 32f;

	private const float DefaultCornerOutReserve = 20f;

	private const float DefaultCornerBodyReserve = 10f;

	private const float DefaultCornerOffset = 10f;

	[SerializeField]
	private Sprite m_bodySprite;

	[SerializeField]
	private Sprite m_cornerSprite;

	[SerializeField]
	private float m_lineWidth = 24f;

	[SerializeField]
	private float m_bodyTileLength = 24f;

	[SerializeField]
	private float m_cornerInReserve = 32f;

	[SerializeField]
	private float m_cornerOutReserve = 20f;

	[SerializeField]
	private float m_cornerBodyReserve = 10f;

	[SerializeField]
	private float m_cornerOffset = 10f;

	[SerializeField]
	private bool m_flipCornerUvX = true;

	[SerializeField]
	private bool m_flipCornerUvY;

	private int m_activePointIndex;

	private Vector3 m_lineHeadLocalPosition;

	private readonly List<Vector3> m_pathLocalPositions = new List<Vector3>();

	public override Texture mainTexture
	{
		get
		{
			if (m_bodySprite != null)
			{
				return m_bodySprite.texture;
			}
			if (m_cornerSprite != null)
			{
				return m_cornerSprite.texture;
			}
			return base.mainTexture;
		}
	}

	private int RemainingPointCount => m_pathLocalPositions.Count - m_activePointIndex;

	public void SetPath(IList<Vector3> p1, int p2, Vector3 p3)
	{
		m_pathLocalPositions.Clear();
		if (p1 != null)
		{
			for (int i = 0; i < p1.Count; i++)
			{
				m_pathLocalPositions.Add(p1.get_Item(i));
			}
		}
		m_activePointIndex = Mathf.Clamp(p2, 0, Mathf.Max(0, m_pathLocalPositions.Count - 1));
		m_lineHeadLocalPosition = p3;
		SetVerticesDirty();
	}

	public void SetLineHead(Vector3 p1)
	{
		m_lineHeadLocalPosition = p1;
		SetVerticesDirty();
	}

	public void ClearPath()
	{
		m_pathLocalPositions.Clear();
		m_activePointIndex = 0;
		m_lineHeadLocalPosition = Vector3.zero;
		SetVerticesDirty();
	}

	protected override void OnPopulateMesh(VertexHelper p1)
	{
		p1.Clear();
		int remainingPointCount = RemainingPointCount;
		if (remainingPointCount <= 1 || m_bodySprite == null)
		{
			return;
		}
		Color32 color = this.color;
		Vector4 outerUV = DataUtility.GetOuterUV(m_bodySprite);
		bool flag = CanDrawCorner();
		Vector4 p2 = (flag ? DataUtility.GetOuterUV(m_cornerSprite) : Vector4.zero);
		int num = remainingPointCount - 2;
		while (num >= 1)
		{
			int num2 = FindStableBodyRunStart(num);
			AddStableBodyRun(p1, num2, num + 1, flag, outerUV, color);
			num = num2 - 1;
		}
		AddBodySegment(p1, 0, flag, outerUV, color);
		if (flag)
		{
			for (int num3 = remainingPointCount - 2; num3 >= 1; num3--)
			{
				AddCorner(p1, num3, p2, color);
			}
		}
	}

	private Vector2 GetRemainingPoint(int p1)
	{
		if (p1 == 0)
		{
			return m_lineHeadLocalPosition;
		}
		int num = m_activePointIndex + p1;
		if (num < 0 || num >= m_pathLocalPositions.Count)
		{
			return Vector2.zero;
		}
		return m_pathLocalPositions.get_Item(num);
	}

	private Vector2 GetStablePathPoint(int p1)
	{
		int num = m_activePointIndex + p1;
		if (num < 0 || num >= m_pathLocalPositions.Count)
		{
			return Vector2.zero;
		}
		return m_pathLocalPositions.get_Item(num);
	}

	private bool CanDrawCorner()
	{
		if (m_cornerSprite == null)
		{
			return false;
		}
		if (m_bodySprite == null)
		{
			return true;
		}
		return m_bodySprite.texture == m_cornerSprite.texture;
	}

	private void AddBodySegment(VertexHelper p1, int p2, bool p3, Vector4 p4, Color32 p5)
	{
		Vector2 remainingPoint = GetRemainingPoint(p2);
		Vector2 remainingPoint2 = GetRemainingPoint(p2 + 1);
		Vector2 stablePathPoint = GetStablePathPoint(p2);
		Vector2 stablePathPoint2 = GetStablePathPoint(p2 + 1);
		if (TryGetDirection(stablePathPoint, stablePathPoint2, out var p6, out var _))
		{
			if (p3 && p2 > 0 && IsCornerAt(p2))
			{
				remainingPoint += p6 * GetCornerBodyReserve();
			}
			if (p3 && p2 + 1 < RemainingPointCount - 1 && IsCornerAt(p2 + 1))
			{
				remainingPoint2 -= p6 * GetCornerBodyReserve();
			}
			AddBodyTiles(p1, remainingPoint, remainingPoint2, p4, p5);
		}
	}

	private int FindStableBodyRunStart(int p1)
	{
		int num = p1;
		while (num > 1 && IsStraightContinuationAt(num))
		{
			num--;
		}
		return num;
	}

	private void AddStableBodyRun(VertexHelper p1, int p2, int p3, bool p4, Vector4 p5, Color32 p6)
	{
		if (p2 < 1 || p3 <= p2)
		{
			return;
		}
		Vector2 stablePathPoint = GetStablePathPoint(p2);
		Vector2 stablePathPoint2 = GetStablePathPoint(p3);
		if (TryGetDirection(stablePathPoint, stablePathPoint2, out var p7, out var _))
		{
			if (p4 && p2 > 0 && IsCornerAt(p2))
			{
				stablePathPoint += p7 * GetCornerBodyReserve();
			}
			if (p4 && p3 < RemainingPointCount - 1 && IsCornerAt(p3))
			{
				stablePathPoint2 -= p7 * GetCornerBodyReserve();
			}
			AddBodyTiles(p1, stablePathPoint, stablePathPoint2, p5, p6);
		}
	}

	private void AddBodyTiles(VertexHelper p1, Vector2 p2, Vector2 p3, Vector4 p4, Color32 p5)
	{
		if (TryGetDirection(p2, p3, out var p6, out var p7))
		{
			float bodyTileLength = GetBodyTileLength();
			int num = Mathf.Max(1, Mathf.FloorToInt(p7 / bodyTileLength)) - 1;
			float num2 = 0f;
			for (int i = 0; i < num; i++)
			{
				AddBodyQuad(p1, p2 + p6 * num2, p2 + p6 * (num2 + bodyTileLength), p4, p5);
				num2 += bodyTileLength;
			}
			if (p7 - num2 > 0.001f)
			{
				AddBodyQuad(p1, p2 + p6 * num2, p3, p4, p5);
			}
		}
	}

	private void AddBodyQuad(VertexHelper p1, Vector2 p2, Vector2 p3, Vector4 p4, Color32 p5)
	{
		if (TryGetDirection(p2, p3, out var p6, out var _))
		{
			Vector2 vector = new Vector2(0f - p6.y, p6.x) * (GetLineWidth() * 0.5f);
			AddQuad(p1, p2 - vector, p2 + vector, p3 + vector, p3 - vector, p4, p5);
		}
	}

	private void AddCorner(VertexHelper p1, int p2, Vector4 p3, Color32 p4)
	{
		if (IsCornerAt(p2))
		{
			Vector2 stablePathPoint = GetStablePathPoint(p2 - 1);
			Vector2 stablePathPoint2 = GetStablePathPoint(p2);
			Vector2 stablePathPoint3 = GetStablePathPoint(p2 + 1);
			if (TryGetDirection(stablePathPoint, stablePathPoint2, out var p5, out var _) && TryGetDirection(stablePathPoint2, stablePathPoint3, out var p7, out var _) && TryGetCornerBasis(p5, p7, out var p9, out var p10))
			{
				float cornerInReserve = GetCornerInReserve();
				float cornerOutReserve = GetCornerOutReserve();
				Vector2 vector = stablePathPoint2 + GetCornerOffset(p10);
				Vector2 vector2 = p9 * (cornerInReserve * 0.5f);
				Vector2 vector3 = p10 * (cornerOutReserve * 0.5f);
				AddCornerQuad(p1, vector - vector3 - vector2, vector + vector3 - vector2, vector + vector3 + vector2, vector - vector3 + vector2, p3, p4);
			}
		}
	}

	private bool IsCornerAt(int p1)
	{
		if (p1 <= 0 || p1 >= RemainingPointCount - 1)
		{
			return false;
		}
		Vector2 stablePathPoint = GetStablePathPoint(p1 - 1);
		Vector2 stablePathPoint2 = GetStablePathPoint(p1);
		Vector2 stablePathPoint3 = GetStablePathPoint(p1 + 1);
		if (!TryGetDirection(stablePathPoint, stablePathPoint2, out var p2, out var _) || !TryGetDirection(stablePathPoint2, stablePathPoint3, out var p4, out var _))
		{
			return false;
		}
		return Mathf.Abs(Vector2.Dot(p2, p4)) < 0.99f;
	}

	private bool IsStraightContinuationAt(int p1)
	{
		if (p1 <= 0 || p1 >= RemainingPointCount - 1)
		{
			return false;
		}
		Vector2 stablePathPoint = GetStablePathPoint(p1 - 1);
		Vector2 stablePathPoint2 = GetStablePathPoint(p1);
		Vector2 stablePathPoint3 = GetStablePathPoint(p1 + 1);
		if (!TryGetDirection(stablePathPoint, stablePathPoint2, out var p2, out var _) || !TryGetDirection(stablePathPoint2, stablePathPoint3, out var p4, out var _))
		{
			return false;
		}
		return Vector2.Dot(p2, p4) > 0.99f;
	}

	private static bool TryGetDirection(Vector2 p1, Vector2 p2, out Vector2 p3, out float p4)
	{
		Vector2 vector = p2 - p1;
		p4 = vector.magnitude;
		if (p4 <= 0.001f)
		{
			p3 = Vector2.zero;
			return false;
		}
		p3 = vector / p4;
		return true;
	}

	private static bool TryGetCornerBasis(Vector2 p1, Vector2 p2, out Vector2 p3, out Vector2 p4)
	{
		p3 = p1 + p2;
		if (p3.sqrMagnitude <= 0.001f)
		{
			p4 = Vector2.zero;
			return false;
		}
		p4 = p2 - p1;
		if (p4.sqrMagnitude <= 0.001f)
		{
			p3 = Vector2.zero;
			return false;
		}
		p3.Normalize();
		p4.Normalize();
		return true;
	}

	private Vector2 GetCornerOffset(Vector2 p1)
	{
		if (Mathf.Abs(m_cornerOffset) <= 0.001f)
		{
			return Vector2.zero;
		}
		return -p1 * m_cornerOffset;
	}

	private void AddQuad(VertexHelper p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, Vector4 p6, Color32 p7)
	{
		int currentVertCount = p1.currentVertCount;
		p1.AddVert(p2, p7, new Vector2(p6.x, p6.y));
		p1.AddVert(p3, p7, new Vector2(p6.z, p6.y));
		p1.AddVert(p4, p7, new Vector2(p6.z, p6.w));
		p1.AddVert(p5, p7, new Vector2(p6.x, p6.w));
		p1.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		p1.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
	}

	private void AddCornerQuad(VertexHelper p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5, Vector4 p6, Color32 p7)
	{
		float x = (m_flipCornerUvX ? p6.z : p6.x);
		float x2 = (m_flipCornerUvX ? p6.x : p6.z);
		float y = (m_flipCornerUvY ? p6.w : p6.y);
		float y2 = (m_flipCornerUvY ? p6.y : p6.w);
		int currentVertCount = p1.currentVertCount;
		p1.AddVert(p2, p7, new Vector2(x, y));
		p1.AddVert(p3, p7, new Vector2(x2, y));
		p1.AddVert(p4, p7, new Vector2(x2, y2));
		p1.AddVert(p5, p7, new Vector2(x, y2));
		p1.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		p1.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
	}

	private float GetLineWidth()
	{
		if (m_lineWidth > 0.001f)
		{
			return m_lineWidth;
		}
		if (!(m_bodySprite != null))
		{
			return 24f;
		}
		return Mathf.Max(0.001f, m_bodySprite.rect.width);
	}

	private float GetBodyTileLength()
	{
		if (m_bodyTileLength > 0.001f)
		{
			return m_bodyTileLength;
		}
		if (!(m_bodySprite != null))
		{
			return 24f;
		}
		return Mathf.Max(0.001f, m_bodySprite.rect.height);
	}

	private float GetCornerInReserve()
	{
		if (m_cornerInReserve > 0.001f)
		{
			return m_cornerInReserve;
		}
		if (!(m_cornerSprite != null))
		{
			return 32f;
		}
		return Mathf.Max(0.001f, m_cornerSprite.rect.height);
	}

	private float GetCornerOutReserve()
	{
		if (m_cornerOutReserve > 0.001f)
		{
			return m_cornerOutReserve;
		}
		if (!(m_cornerSprite != null))
		{
			return 20f;
		}
		return Mathf.Max(0.001f, m_cornerSprite.rect.width);
	}

	private float GetCornerBodyReserve()
	{
		if (!(m_cornerBodyReserve > 0.001f))
		{
			return 10f;
		}
		return m_cornerBodyReserve;
	}
}
