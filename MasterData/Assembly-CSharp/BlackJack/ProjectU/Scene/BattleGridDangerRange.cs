using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.Rendering;

namespace BlackJack.ProjectU.Scene;

public class BattleGridDangerRange : BattleGridPrefab
{
	private float m_rotate;

	public override Vector3 Offset => new Vector3(0f, 0.0001f, 0f);

	public BattleGridDangerRange(GameObject _1)
		: base(_1)
	{
		_1.transform.rotation = Quaternion.identity;
		_1.transform.localScale = Vector3.one;
	}

	public void InitRendererComponent(Mesh _1)
	{
		m_decalMeshFilter = m_gameObject.GetOrAddComponent<MeshFilter>();
		m_decalMeshFilter.sharedMesh = _1;
		UpdateVertexColor(new Color(0f, 0f, 0f, 0f));
		m_decalMeshRenderer = m_gameObject.GetOrAddComponent<MeshRenderer>();
		m_decalMeshRenderer.lightProbeUsage = LightProbeUsage.Off;
		m_decalMeshRenderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
		m_decalMeshRenderer.receiveShadows = false;
		m_decalMeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
	}

	public void UpdateGridMaterial(ref Color _1, ref Material _1)
	{
		m_decalMeshRenderer.material = _1;
		UpdateVertexColor(_1);
	}

	public DangerRangeGridType CalculateGridTypeAndRotation(BattleGrid _1, BattleGrid _1, BattleGrid _1, BattleGrid _1, BattleGrid _1, BattleGrid _1, BattleGrid _1, BattleGrid _1)
	{
		DangerRangeGridType result = DangerRangeGridType.Edge0Corner0;
		int num = 0;
		if (_1 == null)
		{
			num++;
		}
		if (_1 == null)
		{
			num++;
		}
		if (_1 == null)
		{
			num++;
		}
		if (_1 == null)
		{
			num++;
		}
		int num2 = 0;
		if (_1 == null)
		{
			num2++;
		}
		if (_1 == null)
		{
			num2++;
		}
		if (_1 == null)
		{
			num2++;
		}
		if (_1 == null)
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
				if (_1 != null)
				{
					m_rotate = 180f;
				}
				else if (_1 != null)
				{
					m_rotate = 90f;
				}
				else if (_1 != null)
				{
					m_rotate = 270f;
				}
				else if (_1 != null)
				{
					m_rotate = 0f;
				}
				break;
			case 2:
				if ((_1 == null && _1 == null) || (_1 == null && _1 == null))
				{
					result = DangerRangeGridType.Edge0Corner2Opposite;
					m_rotate = ((_1 == null) ? 90 : 0);
					break;
				}
				result = DangerRangeGridType.Edge0Corner2Neighbor;
				if (_1 == null && _1 == null)
				{
					m_rotate = 0f;
				}
				else if (_1 == null && _1 == null)
				{
					m_rotate = 90f;
				}
				else if (_1 == null && _1 == null)
				{
					m_rotate = 270f;
				}
				else if (_1 == null && _1 == null)
				{
					m_rotate = 180f;
				}
				break;
			case 1:
				result = DangerRangeGridType.Edge0Corner1;
				if (_1 == null)
				{
					m_rotate = 270f;
				}
				else if (_1 == null)
				{
					m_rotate = 180f;
				}
				else if (_1 == null)
				{
					m_rotate = 0f;
				}
				else if (_1 == null)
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
			if (_1 == null)
			{
				m_rotate = 90f;
				if (_1 == null && _1 == null)
				{
					result = DangerRangeGridType.Edge1Corner2;
				}
				else if (_1 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Left;
				}
				else if (_1 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Right;
				}
			}
			else if (_1 == null)
			{
				m_rotate = 270f;
				if (_1 == null && _1 == null)
				{
					result = DangerRangeGridType.Edge1Corner2;
				}
				else if (_1 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Right;
				}
				else if (_1 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Left;
				}
			}
			else if (_1 == null)
			{
				m_rotate = 0f;
				if (_1 == null && _1 == null)
				{
					result = DangerRangeGridType.Edge1Corner2;
				}
				else if (_1 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Left;
				}
				else if (_1 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Right;
				}
			}
			else if (_1 == null)
			{
				m_rotate = 180f;
				if (_1 == null && _1 == null)
				{
					result = DangerRangeGridType.Edge1Corner2;
				}
				else if (_1 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Right;
				}
				else if (_1 == null)
				{
					result = DangerRangeGridType.Edge1Corner1Left;
				}
			}
			break;
		case 2:
			if ((_1 == null && _1 == null) || (_1 == null && _1 == null))
			{
				result = DangerRangeGridType.Edge2OppositeCorner0;
				m_rotate = ((_1 == null) ? 90 : 0);
			}
			else if (_1 == null && _1 == null)
			{
				m_rotate = 90f;
				result = ((_1 == null) ? DangerRangeGridType.Edge2NeighborCorner1 : DangerRangeGridType.Edge2NeighborCorner0);
			}
			else if (_1 == null && _1 == null)
			{
				m_rotate = 180f;
				result = ((_1 == null) ? DangerRangeGridType.Edge2NeighborCorner1 : DangerRangeGridType.Edge2NeighborCorner0);
			}
			else if (_1 == null && _1 == null)
			{
				m_rotate = 0f;
				result = ((_1 == null) ? DangerRangeGridType.Edge2NeighborCorner1 : DangerRangeGridType.Edge2NeighborCorner0);
			}
			else if (_1 == null && _1 == null)
			{
				m_rotate = 270f;
				result = ((_1 == null) ? DangerRangeGridType.Edge2NeighborCorner1 : DangerRangeGridType.Edge2NeighborCorner0);
			}
			break;
		case 3:
			result = DangerRangeGridType.Edge3Corner0;
			if (_1 != null)
			{
				m_rotate = 0f;
			}
			else if (_1 != null)
			{
				m_rotate = 180f;
			}
			else if (_1 != null)
			{
				m_rotate = 270f;
			}
			else if (_1 != null)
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

	protected override void UpdateVertexColor(Color _1)
	{
		_1.b = m_rotate;
		base.UpdateVertexColor(_1);
	}
}
