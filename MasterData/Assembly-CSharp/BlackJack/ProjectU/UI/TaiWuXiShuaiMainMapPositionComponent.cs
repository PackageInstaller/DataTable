using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiMainMapPositionComponent : TaiWuMapComponentBase
{
	private IReadOnlyList<TaiWuXiShuaiMainNodeViewData> m_nodeList;

	public void UpdateInfo(IReadOnlyList<TaiWuXiShuaiMainNodeViewData> p1)
	{
		m_nodeList = p1;
	}

	public bool TryGetMapAnchoredPosition(out Vector2 p1)
	{
		p1 = Vector2.zero;
		if (Owner == null || Owner.MapScrollContent == null)
		{
			return false;
		}
		p1 = Owner.MapScrollContent.anchoredPosition;
		return true;
	}

	public bool RestoreMapAnchoredPosition(Vector2 p1)
	{
		if (Owner == null || Owner.MapScrollContent == null || Owner.MapViewport == null)
		{
			return false;
		}
		if (Owner.MapScrollRect != null)
		{
			Owner.MapScrollRect.StopMovement();
			Owner.MapScrollRect.velocity = Vector2.zero;
		}
		Owner.MapScrollContent.anchoredPosition = TaiWuMapViewportComponent.ClampContentPosition(Owner.MapScrollContent, Owner.MapViewport, p1);
		return true;
	}

	public bool FocusFirstUnlockedNode()
	{
		TaiWuXiShuaiMainNodeViewData p = FindFirstUnlockedNode();
		return FocusNode(p);
	}

	public override void Clear()
	{
		m_nodeList = null;
	}

	private bool FocusNode(TaiWuXiShuaiMainNodeViewData p1)
	{
		if (Owner == null || p1 == null || p1.LinkageMapClientId != Owner.CurrentMapId)
		{
			return false;
		}
		return Owner.FocusGrid(p1.GridX, p1.GridY);
	}

	private TaiWuXiShuaiMainNodeViewData FindFirstUnlockedNode()
	{
		if (m_nodeList == null)
		{
			return null;
		}
		for (int i = 0; i < m_nodeList.Count; i++)
		{
			TaiWuXiShuaiMainNodeViewData taiWuXiShuaiMainNodeViewData = m_nodeList.get_Item(i);
			if (IsDefaultFocusNode(taiWuXiShuaiMainNodeViewData))
			{
				return taiWuXiShuaiMainNodeViewData;
			}
		}
		return null;
	}

	private static bool IsDefaultFocusNode(TaiWuXiShuaiMainNodeViewData p1)
	{
		return TaiWuXiShuaiViewDataUtility.IsMainMapNodeVisible(p1);
	}
}
