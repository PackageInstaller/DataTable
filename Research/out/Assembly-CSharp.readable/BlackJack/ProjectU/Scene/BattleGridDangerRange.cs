using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.Rendering;

namespace BlackJack.ProjectU.Scene;

public class BattleGridDangerRange : BattleGridPrefab
{
	private float m_rotate;

	public override Vector3 Offset => new Vector3(0f, 0.0001f, 0f);

	public BattleGridDangerRange(GameObject p1)
		: base(p1)
	{
		p1.transform.rotation = Quaternion.identity;
		p1.transform.localScale = Vector3.one;
	}

	public void InitRendererComponent(Mesh p1)
	{
		m_decalMeshFilter = m_gameObject.GetOrAddComponent<MeshFilter>();
		m_decalMeshFilter.sharedMesh = p1;
		UpdateVertexColor(new Color(0f, 0f, 0f, 0f));
		m_decalMeshRenderer = m_gameObject.GetOrAddComponent<MeshRenderer>();
		m_decalMeshRenderer.lightProbeUsage = LightProbeUsage.Off;
		m_decalMeshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
		m_decalMeshRenderer.receiveShadows = false;
		m_decalMeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
	}

	public void UpdateGridMaterial(ref Color p1, ref Material p2)
	{
		m_decalMeshRenderer.material = p2;
		UpdateVertexColor(p1);
	}

	public DangerRangeGridType CalculateGridTypeAndRotation(BattleGrid p1, BattleGrid p2, BattleGrid p3, BattleGrid p4, BattleGrid p5, BattleGrid p6, BattleGrid p7, BattleGrid p8)
	{
		DangerRangeGridType result = DangerRangeGridType.Edge0Corner0;
		int num = 0;
		if (p1 == null)
		{
			num++;
		}
		if (p2 == null)
		{
			num++;
		}
		if (p3 == null)
		{
			num++;
		}
		if (p4 == null)
		{
			num++;
		}
		int num2 = 0;
		if (p5 == null)
		{
			num2++;
		}
		if (p6 == null)
		{
			num2++;
		}
		if (p7 == null)
		{
			num2++;
		}
		if (p8 == null)
		{
			num2++;
		}
		switch (num)
		{
		case 0:
			switch (num2)
			{
			case 4:
				m_rotate = 0f;
				result = DangerRangeGridType.Edge0Corner4;
				break;
			case 3:
				result = DangerRangeGridType.Edge0Corner3;
				if (p5 != null)
				{
					m_rotate = 180f;
				}
				else if (p6 != null)
				{
					m_rotate = 90f;
				}
				else if (p7 != null)
				{
					m_rotate = 270f;
				}
				else if (p8 != null)
				{
					m_rotate = 0f;
				}
				break;
			case 2:
				if ((p5 == null && p8 == null) || (p6 == null && p7 == null))
				{
					result = DangerRangeGridType.Edge0Corner2Opposite;
					m_rotate = ((p5 == null) ? 90 : 0);
					break;
				}
				result = DangerRangeGridType.Edge0Corner2Neighbor;
				if (p5 == null && p6 == null)
				{
					m_rotate = 0f;
				}
				else if (p5 == null && p7 == null)
				{
					m_rotate = 90f;
				}
				else if (p8 == null && p6 == null)
				{
					m_rotate = 270f;
				}
				else if (p8 == null && p7 == null)
				{
					m_rotate = 180f;
				}
				break;
			case 1:
				result = DangerRangeGridType.Edge0Corner1;
				if (p5 == null)
				{
					m_rotate = 270f;
				}
				else if (p6 == null)
				{
					m_rotate = 180f;
				}
				else if (p7 == null)
				{
					m_rotate = 0f;
				}
				else if (p8 == null)
				{
					m_rotate = 90f;
				}
				break;
			case 0:
				m_rotate = 0f;
				result = DangerRangeGridType.Edge0Corner0;
				break;
			}
			break;
		case 1:
			result = DangerRangeGridType.Edge1Corner0;
			if (p1 == null)
			{
				m_rotate = 90f;
				if (p7 == null && p8 == null)
				{
					result = DangerRangeGridType.Edge1Corner2;
				}
				else if (p7 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Left;
				}
				else if (p8 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Right;
				}
			}
			else if (p2 == null)
			{
				m_rotate = 270f;
				if (p5 == null && p6 == null)
				{
					result = DangerRangeGridType.Edge1Corner2;
				}
				else if (p5 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Right;
				}
				else if (p6 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Left;
				}
			}
			else if (p3 == null)
			{
				m_rotate = 0f;
				if (p5 == null && p7 == null)
				{
					result = DangerRangeGridType.Edge1Corner2;
				}
				else if (p5 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Left;
				}
				else if (p7 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Right;
				}
			}
			else if (p4 == null)
			{
				m_rotate = 180f;
				if (p6 == null && p8 == null)
				{
					result = DangerRangeGridType.Edge1Corner2;
				}
				else if (p6 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Right;
				}
				else if (p8 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Left;
				}
			}
			break;
		case 2:
			if ((p1 == null && p2 == null) || (p3 == null && p4 == null))
			{
				result = DangerRangeGridType.Edge2OppositeCorner0;
				m_rotate = ((p1 == null) ? 90 : 0);
			}
			else if (p1 == null && p3 == null)
			{
				m_rotate = 90f;
				result = ((p7 == null) ? DangerRangeGridType.Edge2NeighborCorner1 : DangerRangeGridType.Edge2NeighborCorner0);
			}
			else if (p1 == null && p4 == null)
			{
				m_rotate = 180f;
				result = ((p8 == null) ? DangerRangeGridType.Edge2NeighborCorner1 : DangerRangeGridType.Edge2NeighborCorner0);
			}
			else if (p2 == null && p3 == null)
			{
				m_rotate = 0f;
				result = ((p5 == null) ? DangerRangeGridType.Edge2NeighborCorner1 : DangerRangeGridType.Edge2NeighborCorner0);
			}
			else if (p2 == null && p4 == null)
			{
				m_rotate = 270f;
				result = ((p6 == null) ? DangerRangeGridType.Edge2NeighborCorner1 : DangerRangeGridType.Edge2NeighborCorner0);
			}
			break;
		case 3:
			result = DangerRangeGridType.Edge3Corner0;
			if (p1 != null)
			{
				m_rotate = 0f;
			}
			else if (p2 != null)
			{
				m_rotate = 180f;
			}
			else if (p3 != null)
			{
				m_rotate = 270f;
			}
			else if (p4 != null)
			{
				m_rotate = 90f;
			}
			break;
		case 4:
			result = DangerRangeGridType.Edge4Corner0;
			m_rotate = 0f;
			break;
		}
		return result;
	}

	protected override void UpdateVertexColor(Color p1)
	{
		p1.b = m_rotate;
		base.UpdateVertexColor(p1);
	}
}
