using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TaiWuMapRoleMoveLineComponent : TaiWuMapComponentBase
{
	private const string LineRootPath = "Lines";

	private const string LineGraphicPath = "Line";

	private RectTransform m_roleRoot;

	private TaiWuMapMoveLineBodyGraphic m_lineGraphic;

	private int m_activePointIndex;

	private bool m_hasPath;

	private readonly List<Vector2Int> m_pathGrids = new List<Vector2Int>();

	private readonly List<Vector3> m_pathLinePositions = new List<Vector3>();

	public override void Init(TaiWuMapLayerBase _1)
	{
		base.Init(_1);
		m_roleRoot = ((_1 != null) ? _1.RolesRoot : null);
		RectTransform rectTransform = TaiWuUnrealSeaUIUtility.FindRectTransform(TaiWuUnrealSeaUIUtility.FindRectTransform(m_roleRoot, "Lines"), "Line");
		m_lineGraphic = ((rectTransform != null) ? rectTransform.GetComponent<TaiWuMapMoveLineBodyGraphic>() : null);
		if (m_lineGraphic != null)
		{
			m_lineGraphic.ClearPath();
			m_lineGraphic.gameObject.SetActiveSafely(_1: false);
		}
	}

	public bool ShowPath(IList<Vector2Int> _1, TaiWuRoleGridMover.TryGetGridPositionDelegate _1)
	{
		ClearPath();
		if (m_roleRoot == null || m_lineGraphic == null || _1 == null || _1.Count <= 1 || _1 == null)
		{
			return false;
		}
		for (int i = 0; i < _1.Count; i++)
		{
			if (!_1(_1.get_Item(i), out var _2))
			{
				ClearPath();
				return false;
			}
			m_pathLinePositions.Add(RoleLocalToLineLocal(_2));
			m_pathGrids.Add(_1.get_Item(i));
		}
		m_activePointIndex = 0;
		m_hasPath = m_pathLinePositions.Count > 1;
		if (m_hasPath)
		{
			m_lineGraphic.gameObject.SetActiveSafely(_1: true);
			m_lineGraphic.SetPath(m_pathLinePositions, m_activePointIndex, m_pathLinePositions.get_Item(m_activePointIndex));
		}
		return m_hasPath;
	}

	public void UpdateLineHead(Vector3 _1)
	{
		if (m_hasPath && !(m_lineGraphic == null) && m_activePointIndex >= 0 && m_activePointIndex + 1 < m_pathLinePositions.Count)
		{
			m_lineGraphic.SetLineHead(RoleLocalToLineLocal(_1));
		}
	}

	public void ConsumeReachedGrid(Vector2Int _1, Vector3 _1)
	{
		if (m_hasPath && !(m_lineGraphic == null) && m_activePointIndex >= 0 && m_activePointIndex + 1 < m_pathGrids.Count && !(m_pathGrids.get_Item(m_activePointIndex + 1) != _1))
		{
			m_activePointIndex++;
			if (m_activePointIndex >= m_pathLinePositions.Count - 1)
			{
				ClearPath();
			}
			else
			{
				m_lineGraphic.SetPath(m_pathLinePositions, m_activePointIndex, RoleLocalToLineLocal(_1));
			}
		}
	}

	public void ClearPath()
	{
		if (m_lineGraphic != null)
		{
			m_lineGraphic.ClearPath();
			m_lineGraphic.gameObject.SetActiveSafely(_1: false);
		}
		m_pathGrids.Clear();
		m_pathLinePositions.Clear();
		m_activePointIndex = 0;
		m_hasPath = false;
	}

	public override void Clear()
	{
		ClearPath();
	}

	private Vector3 RoleLocalToLineLocal(Vector3 _1)
	{
		return _1;
	}
}
