using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiMainMapPositionComponent : TaiWuMapComponentBase
{
	private IReadOnlyList<TaiWuXiShuaiMainNodeViewData> m_nodeList;

	public void UpdateInfo(IReadOnlyList<TaiWuXiShuaiMainNodeViewData> _1)
	{
		m_nodeList = _1;
	}

	public bool TryGetMapAnchoredPosition(out Vector2 _1)
	{
		_1 = Vector2.zero;
		if (Owner == null || Owner.MapScrollContent == null)
		{
			return false;
		}
		_1 = Owner.MapScrollContent.anchoredPosition;
		return true;
	}

	public bool RestoreMapAnchoredPosition(Vector2 _1)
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
		Owner.MapScrollContent.anchoredPosition = TaiWuMapViewportComponent.ClampContentPosition(Owner.MapScrollContent, Owner.MapViewport, _1);
		return true;
	}

	public bool FocusFirstUnlockedNode()
	{
		TaiWuXiShuaiMainNodeViewData taiWuXiShuaiMainNodeViewData = FindFirstUnlockedNode();
		return FocusNode(taiWuXiShuaiMainNodeViewData);
	}

	public override void Clear()
	{
		m_nodeList = null;
	}

	private bool FocusNode(TaiWuXiShuaiMainNodeViewData _1)
	{
		if (Owner == null || _1 == null || _1.LinkageMapClientId != Owner.CurrentMapId)
		{
			return false;
		}
		return Owner.FocusGrid(_1.GridX, _1.GridY);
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

	private static bool IsDefaultFocusNode(TaiWuXiShuaiMainNodeViewData _1)
	{
		return TaiWuXiShuaiViewDataUtility.IsMainMapNodeVisible(_1);
	}
}
