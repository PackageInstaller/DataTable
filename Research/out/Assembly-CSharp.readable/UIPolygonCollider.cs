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

	protected override void OnPopulateMesh(VertexHelper p1)
	{
		p1.Clear();
	}

	public override bool IsRaycastLocationValid(Vector2 p1, Camera p2)
	{
		return Polygon.OverlapPoint(p2.ScreenToWorldPoint(p1));
	}
}
