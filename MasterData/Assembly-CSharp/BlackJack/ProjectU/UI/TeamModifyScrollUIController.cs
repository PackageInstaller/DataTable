using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamModifyScrollUIController : UIControllerBase
{
	public Action<int> actionOnIndexChanged;

	private ScrollRect m_scrollRect;

	private ScrollSnapCenter m_scrollSnap;

	private GameObjectPool m_itemPool;

	private List<TeamModifyItemUIController> m_itemCtrlList = new List<TeamModifyItemUIController>();

	private TeamModifyItemUIController m_selectedItemCtrl;

	private int m_selectedIndex;

	public int selectedIndex => m_selectedIndex;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_scrollRect = GetComponent<ScrollRect>();
		m_scrollSnap = GetComponent<ScrollSnapCenter>();
		m_itemPool = m_scrollRect.content.GetComponent<GameObjectPool>();
		GridLayoutGroup component = m_scrollRect.content.GetComponent<GridLayoutGroup>();
		if (component != null)
		{
			m_scrollSnap.m_itemSize = component.cellSize.y + component.spacing.y;
		}
		m_itemPool.Init(OnItemInit);
		m_scrollSnap.EventOnCenterItemChanged += OnScrollCenterItemChanged;
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		TeamModifyItemUIController teamModifyItemUIController = GameObjectUtility.AddControllerToGameObject<TeamModifyItemUIController>(_1.obj);
		teamModifyItemUIController.actionOnClicked = OnLevelGroupItemClicked;
		_1.AddComponent(teamModifyItemUIController);
	}

	private void OnLevelGroupItemClicked(int _1)
	{
		TeamModifyItemUIController valueSafely = m_itemCtrlList.GetValueSafely(_1);
		if (m_selectedItemCtrl != valueSafely && m_selectedItemCtrl != null)
		{
			m_selectedItemCtrl.SetState(TeamModifyItemUIController.EState.Normal);
		}
		m_scrollSnap.Snap(_1);
	}

	private void OnScrollCenterItemChanged(int _1)
	{
		m_selectedIndex = _1;
		if (m_selectedItemCtrl != null)
		{
			m_selectedItemCtrl.SetState(TeamModifyItemUIController.EState.Normal);
		}
		m_selectedItemCtrl = m_itemCtrlList.GetValueSafely(_1);
		if (m_selectedItemCtrl != null)
		{
			m_selectedItemCtrl.SetState(TeamModifyItemUIController.EState.Selected);
		}
		if (actionOnIndexChanged != null)
		{
			actionOnIndexChanged(_1);
		}
	}

	public void UpdateView(IList<string> _1)
	{
		m_itemCtrlList.Clear();
		m_itemPool.ReleaseAll();
		for (int i = 0; i < _1.Count; i++)
		{
			TeamModifyItemUIController teamModifyItemUIController = m_itemPool.FetchComponent<TeamModifyItemUIController>();
			teamModifyItemUIController.UpdateView(i, _1.get_Item(i));
			teamModifyItemUIController.SetState(TeamModifyItemUIController.EState.Normal);
			m_itemCtrlList.Add(teamModifyItemUIController);
		}
		m_scrollSnap.SetItemCount(_1.Count);
		m_selectedItemCtrl = null;
	}

	public void SnapFirst(bool _1)
	{
		Snap(0, _1);
	}

	public void SnapLast(bool _1)
	{
		Snap(m_itemCtrlList.Count - 1, _1);
	}

	public void Snap(int _1, bool _1)
	{
		m_scrollSnap.Snap(_1, _1);
		m_selectedIndex = _1;
		OnScrollCenterItemChanged(_1);
	}
}
