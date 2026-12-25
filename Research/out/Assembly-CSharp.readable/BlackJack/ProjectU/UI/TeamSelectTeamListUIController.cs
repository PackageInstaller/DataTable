using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamSelectTeamListUIController : UIControllerBase
{
	public enum EState
	{
		Normal,
		Empty,
		Search
	}

	[AutoBind("./TeamScroll", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./TeamScroll", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./TeamScroll/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_itemPool;

	public Action<TeamSelectTeamContext> actionOnTeamJoinBtnClicked;

	private bool m_isEmpty;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Init(OnItemInit);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		TeamSelectTeamListItemUIController teamSelectTeamListItemUIController = GameObjectUtility.AddControllerToGameObject<TeamSelectTeamListItemUIController>(p1.obj);
		p1.AddComponent(teamSelectTeamListItemUIController);
		teamSelectTeamListItemUIController.actionOnJoinBtnClicked = OnJoinBtnClicked;
	}

	public void UpdateView(List<TeamSelectTeamContext> p1, bool p2)
	{
		m_itemPool.ReleaseAll();
		if (p1 != null && p1.Count > 0)
		{
			m_isEmpty = false;
			SetState(EState.Normal);
			for (int i = 0; i < p1.Count; i++)
			{
				TeamSelectTeamListItemUIController teamSelectTeamListItemUIController = m_itemPool.FetchComponent<TeamSelectTeamListItemUIController>();
				teamSelectTeamListItemUIController.SetLargeState(p2);
				teamSelectTeamListItemUIController.UpdateView(p1.get_Item(i));
			}
		}
		else
		{
			m_isEmpty = true;
			SetState(EState.Empty);
		}
	}

	public void ResetPos()
	{
		m_scrollRect.verticalNormalizedPosition = 1f;
	}

	public void SetSearch(bool p1)
	{
		if (p1)
		{
			SetState(EState.Search);
		}
		else if (m_isEmpty)
		{
			SetState(EState.Empty);
		}
		else
		{
			SetState(EState.Normal);
		}
	}

	public void SetState(EState p1)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(p1));
	}

	private void OnJoinBtnClicked(TeamSelectTeamContext p1)
	{
		if (actionOnTeamJoinBtnClicked != null)
		{
			actionOnTeamJoinBtnClicked(p1);
		}
	}

	private string GetStateName(EState p1)
	{
		return p1 switch
		{
			EState.Normal => "Normal", 
			EState.Empty => "NoTeam", 
			EState.Search => "Search", 
			_ => string.Empty, 
		};
	}
}
