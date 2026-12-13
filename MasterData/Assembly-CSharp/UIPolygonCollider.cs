using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PolygonCollider2D))]
public class UIPolygonCollider : Image
{
	private PolygonCollider2D m_polygon;

	private PolygonCollider2D Polygon
	{
		get
		{
			if (m_polygon != null)
			{
				return m_polygon;
			}
			m_polygon = GetComponent<PolygonCollider2D>();
			return m_polygon;
		}
	}

	protected UIPolygonCollider()
	{
		useLegacyMeshGeneration = true;
	}

	protected override void OnPopulateMesh(VertexHelper _1)
	{
		_1.Clear();
	}

	public override bool IsRaycastLocationValid(Vector2 _1, Camera _1)
	{
		return Polygon.OverlapPoint(_1.ScreenToWorldPoint(_1));
	}
}
