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

	public void SetPath(IList<Vector3> _1, int _1, Vector3 _1)
	{
		m_pathLocalPositions.Clear();
		if (_1 != null)
		{
			for (int i = 0; i < _1.Count; i++)
			{
				m_pathLocalPositions.Add(_1.get_Item(i));
			}
		}
		m_activePointIndex = Mathf.Clamp(_1, 0, Mathf.Max(0, m_pathLocalPositions.Count - 1));
		m_lineHeadLocalPosition = _1;
		SetVerticesDirty();
	}

	public void SetLineHead(Vector3 _1)
	{
		m_lineHeadLocalPosition = _1;
		SetVerticesDirty();
	}

	public void ClearPath()
	{
		m_pathLocalPositions.Clear();
		m_activePointIndex = 0;
		m_lineHeadLocalPosition = Vector3.zero;
		SetVerticesDirty();
	}

	protected override void OnPopulateMesh(VertexHelper _1)
	{
		_1.Clear();
		int remainingPointCount = RemainingPointCount;
		if (remainingPointCount <= 1 || m_bodySprite == null)
		{
			return;
		}
		Color32 color = this.color;
		Vector4 outerUV = DataUtility.GetOuterUV(m_bodySprite);
		bool flag = CanDrawCorner();
		Vector4 vector = (flag ? DataUtility.GetOuterUV(m_cornerSprite) : Vector4.zero);
		int num = remainingPointCount - 2;
		while (num >= 1)
		{
			int num2 = FindStableBodyRunStart(num);
			AddStableBodyRun(_1, num2, num + 1, flag, outerUV, color);
			num = num2 - 1;
		}
		AddBodySegment(_1, 0, flag, outerUV, color);
		if (flag)
		{
			for (int num3 = remainingPointCount - 2; num3 >= 1; num3--)
			{
				AddCorner(_1, num3, vector, color);
			}
		}
	}

	private Vector2 GetRemainingPoint(int _1)
	{
		if (_1 == 0)
		{
			return m_lineHeadLocalPosition;
		}
		int num = m_activePointIndex + _1;
		if (num < 0 || num >= m_pathLocalPositions.Count)
		{
			return Vector2.zero;
		}
		return m_pathLocalPositions.get_Item(num);
	}

	private Vector2 GetStablePathPoint(int _1)
	{
		int num = m_activePointIndex + _1;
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

	private void AddBodySegment(VertexHelper _1, int _1, bool _1, Vector4 _1, Color32 _1)
	{
		Vector2 remainingPoint = GetRemainingPoint(_1);
		Vector2 remainingPoint2 = GetRemainingPoint(_1 + 1);
		Vector2 stablePathPoint = GetStablePathPoint(_1);
		Vector2 stablePathPoint2 = GetStablePathPoint(_1 + 1);
		if (TryGetDirection(stablePathPoint, stablePathPoint2, out var _2, out var _))
		{
			if (_1 && _1 > 0 && IsCornerAt(_1))
			{
				remainingPoint += _2 * GetCornerBodyReserve();
			}
			if (_1 && _1 + 1 < RemainingPointCount - 1 && IsCornerAt(_1 + 1))
			{
				remainingPoint2 -= _2 * GetCornerBodyReserve();
			}
			AddBodyTiles(_1, remainingPoint, remainingPoint2, _1, _1);
		}
	}

	private int FindStableBodyRunStart(int _1)
	{
		int num = _1;
		while (num > 1 && IsStraightContinuationAt(num))
		{
			num--;
		}
		return num;
	}

	private void AddStableBodyRun(VertexHelper _1, int _1, int _1, bool _1, Vector4 _1, Color32 _1)
	{
		if (_1 < 1 || _1 <= _1)
		{
			return;
		}
		Vector2 stablePathPoint = GetStablePathPoint(_1);
		Vector2 stablePathPoint2 = GetStablePathPoint(_1);
		if (TryGetDirection(stablePathPoint, stablePathPoint2, out var _2, out var _))
		{
			if (_1 && _1 > 0 && IsCornerAt(_1))
			{
				stablePathPoint += _2 * GetCornerBodyReserve();
			}
			if (_1 && _1 < RemainingPointCount - 1 && IsCornerAt(_1))
			{
				stablePathPoint2 -= _2 * GetCornerBodyReserve();
			}
			AddBodyTiles(_1, stablePathPoint, stablePathPoint2, _1, _1);
		}
	}

	private void AddBodyTiles(VertexHelper _1, Vector2 _1, Vector2 _1, Vector4 _1, Color32 _1)
	{
		if (TryGetDirection(_1, _1, out var _2, out var _3))
		{
			float bodyTileLength = GetBodyTileLength();
			int num = Mathf.Max(1, Mathf.FloorToInt(_3 / bodyTileLength)) - 1;
			float num2 = 0f;
			for (int i = 0; i < num; i++)
			{
				AddBodyQuad(_1, _1 + _2 * num2, _1 + _2 * (num2 + bodyTileLength), _1, _1);
				num2 += bodyTileLength;
			}
			if (_3 - num2 > 0.001f)
			{
				AddBodyQuad(_1, _1 + _2 * num2, _1, _1, _1);
			}
		}
	}

	private void AddBodyQuad(VertexHelper _1, Vector2 _1, Vector2 _1, Vector4 _1, Color32 _1)
	{
		if (TryGetDirection(_1, _1, out var _2, out var _))
		{
			Vector2 vector = new Vector2(0f - _2.y, _2.x) * (GetLineWidth() * 0.5f);
			AddQuad(_1, _1 - vector, _1 + vector, _1 + vector, _1 - vector, _1, _1);
		}
	}

	private void AddCorner(VertexHelper _1, int _1, Vector4 _1, Color32 _1)
	{
		if (IsCornerAt(_1))
		{
			Vector2 stablePathPoint = GetStablePathPoint(_1 - 1);
			Vector2 stablePathPoint2 = GetStablePathPoint(_1);
			Vector2 stablePathPoint3 = GetStablePathPoint(_1 + 1);
			if (TryGetDirection(stablePathPoint, stablePathPoint2, out var _2, out var _) && TryGetDirection(stablePathPoint2, stablePathPoint3, out var _4, out var _) && TryGetCornerBasis(_2, _4, out var _6, out var _7))
			{
				float cornerInReserve = GetCornerInReserve();
				float cornerOutReserve = GetCornerOutReserve();
				Vector2 vector = stablePathPoint2 + GetCornerOffset(_7);
				Vector2 vector2 = _6 * (cornerInReserve * 0.5f);
				Vector2 vector3 = _7 * (cornerOutReserve * 0.5f);
				AddCornerQuad(_1, vector - vector3 - vector2, vector + vector3 - vector2, vector + vector3 + vector2, vector - vector3 + vector2, _1, _1);
			}
		}
	}

	private bool IsCornerAt(int _1)
	{
		if (_1 <= 0 || _1 >= RemainingPointCount - 1)
		{
			return false;
		}
		Vector2 stablePathPoint = GetStablePathPoint(_1 - 1);
		Vector2 stablePathPoint2 = GetStablePathPoint(_1);
		Vector2 stablePathPoint3 = GetStablePathPoint(_1 + 1);
		if (!TryGetDirection(stablePathPoint, stablePathPoint2, out var _2, out var _) || !TryGetDirection(stablePathPoint2, stablePathPoint3, out var _4, out var _))
		{
			return false;
		}
		return Mathf.Abs(Vector2.Dot(_2, _4)) < 0.99f;
	}

	private bool IsStraightContinuationAt(int _1)
	{
		if (_1 <= 0 || _1 >= RemainingPointCount - 1)
		{
			return false;
		}
		Vector2 stablePathPoint = GetStablePathPoint(_1 - 1);
		Vector2 stablePathPoint2 = GetStablePathPoint(_1);
		Vector2 stablePathPoint3 = GetStablePathPoint(_1 + 1);
		if (!TryGetDirection(stablePathPoint, stablePathPoint2, out var _2, out var _) || !TryGetDirection(stablePathPoint2, stablePathPoint3, out var _4, out var _))
		{
			return false;
		}
		return Vector2.Dot(_2, _4) > 0.99f;
	}

	private static bool TryGetDirection(Vector2 _1, Vector2 _1, out Vector2 _1, out float _1)
	{
		Vector2 vector = _1 - _1;
		_1 = vector.magnitude;
		if (_1 <= 0.001f)
		{
			_1 = Vector2.zero;
			return false;
		}
		_1 = vector / _1;
		return true;
	}

	private static bool TryGetCornerBasis(Vector2 _1, Vector2 _1, out Vector2 _1, out Vector2 _1)
	{
		_1 += _1;
		if (_1.sqrMagnitude <= 0.001f)
		{
			_1 = Vector2.zero;
			return false;
		}
		_1 -= _1;
		if (_1.sqrMagnitude <= 0.001f)
		{
			_1 = Vector2.zero;
			return false;
		}
		_1.Normalize();
		_1.Normalize();
		return true;
	}

	private Vector2 GetCornerOffset(Vector2 _1)
	{
		if (Mathf.Abs(m_cornerOffset) <= 0.001f)
		{
			return Vector2.zero;
		}
		return -_1 * m_cornerOffset;
	}

	private void AddQuad(VertexHelper _1, Vector2 _1, Vector2 _1, Vector2 _1, Vector2 _1, Vector4 _1, Color32 _1)
	{
		int currentVertCount = _1.currentVertCount;
		_1.AddVert(_1, _1, new Vector2(_1.x, _1.y));
		_1.AddVert(_1, _1, new Vector2(_1.z, _1.y));
		_1.AddVert(_1, _1, new Vector2(_1.z, _1.w));
		_1.AddVert(_1, _1, new Vector2(_1.x, _1.w));
		_1.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		_1.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
	}

	private void AddCornerQuad(VertexHelper _1, Vector2 _1, Vector2 _1, Vector2 _1, Vector2 _1, Vector4 _1, Color32 _1)
	{
		float x = (m_flipCornerUvX ? _1.z : _1.x);
		float x2 = (m_flipCornerUvX ? _1.x : _1.z);
		float y = (m_flipCornerUvY ? _1.w : _1.y);
		float y2 = (m_flipCornerUvY ? _1.y : _1.w);
		int currentVertCount = _1.currentVertCount;
		_1.AddVert(_1, _1, new Vector2(x, y));
		_1.AddVert(_1, _1, new Vector2(x2, y));
		_1.AddVert(_1, _1, new Vector2(x2, y2));
		_1.AddVert(_1, _1, new Vector2(x, y2));
		_1.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		_1.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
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
