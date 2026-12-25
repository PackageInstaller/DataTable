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

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		TeamModifyItemUIController teamModifyItemUIController = GameObjectUtility.AddControllerToGameObject<TeamModifyItemUIController>(p1.obj);
		teamModifyItemUIController.actionOnClicked = OnLevelGroupItemClicked;
		p1.AddComponent(teamModifyItemUIController);
	}

	private void OnLevelGroupItemClicked(int p1)
	{
		TeamModifyItemUIController valueSafely = m_itemCtrlList.GetValueSafely(p1);
		if (m_selectedItemCtrl != valueSafely && m_selectedItemCtrl != null)
		{
			m_selectedItemCtrl.SetState(TeamModifyItemUIController.EState.Normal);
		}
		m_scrollSnap.Snap(p1);
	}

	private void OnScrollCenterItemChanged(int p1)
	{
		m_selectedIndex = p1;
		if (m_selectedItemCtrl != null)
		{
			m_selectedItemCtrl.SetState(TeamModifyItemUIController.EState.Normal);
		}
		m_selectedItemCtrl = m_itemCtrlList.GetValueSafely(p1);
		if (m_selectedItemCtrl != null)
		{
			m_selectedItemCtrl.SetState(TeamModifyItemUIController.EState.Selected);
		}
		if (actionOnIndexChanged != null)
		{
			actionOnIndexChanged(p1);
		}
	}

	public void UpdateView(IList<string> p1)
	{
		m_itemCtrlList.Clear();
		m_itemPool.ReleaseAll();
		for (int i = 0; i < p1.Count; i++)
		{
			TeamModifyItemUIController teamModifyItemUIController = m_itemPool.FetchComponent<TeamModifyItemUIController>();
			teamModifyItemUIController.UpdateView(i, p1.get_Item(i));
			teamModifyItemUIController.SetState(TeamModifyItemUIController.EState.Normal);
			m_itemCtrlList.Add(teamModifyItemUIController);
		}
		m_scrollSnap.SetItemCount(p1.Count);
		m_selectedItemCtrl = null;
	}

	public void SnapFirst(bool p1)
	{
		Snap(0, p1);
	}

	public void SnapLast(bool p1)
	{
		Snap(m_itemCtrlList.Count - 1, p1);
	}

	public void Snap(int p1, bool p2)
	{
		m_scrollSnap.Snap(p1, p2);
		m_selectedIndex = p1;
		OnScrollCenterItemChanged(p1);
	}
}
