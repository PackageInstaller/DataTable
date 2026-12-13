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

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		TeamSelectTeamListItemUIController teamSelectTeamListItemUIController = GameObjectUtility.AddControllerToGameObject<TeamSelectTeamListItemUIController>(_1.obj);
		_1.AddComponent(teamSelectTeamListItemUIController);
		teamSelectTeamListItemUIController.actionOnJoinBtnClicked = OnJoinBtnClicked;
	}

	public void UpdateView(List<TeamSelectTeamContext> _1, bool _1)
	{
		m_itemPool.ReleaseAll();
		if (_1 != null && _1.Count > 0)
		{
			m_isEmpty = false;
			SetState(EState.Normal);
			for (int i = 0; i < _1.Count; i++)
			{
				TeamSelectTeamListItemUIController teamSelectTeamListItemUIController = m_itemPool.FetchComponent<TeamSelectTeamListItemUIController>();
				teamSelectTeamListItemUIController.SetLargeState(_1);
				teamSelectTeamListItemUIController.UpdateView(_1.get_Item(i));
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

	public void SetSearch(bool _1)
	{
		if (_1)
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

	public void SetState(EState _1)
	{
		m_mainStateCtrl.SetToUIStateExtra(GetStateName(_1));
	}

	private void OnJoinBtnClicked(TeamSelectTeamContext _1)
	{
		if (actionOnTeamJoinBtnClicked != null)
		{
			actionOnTeamJoinBtnClicked(_1);
		}
	}

	private string GetStateName(EState _1)
	{
		return _1 switch
		{
			EState.Normal => "Normal", 
			EState.Empty => "NoTeam", 
			EState.Search => "Search", 
			_ => string.Empty, 
		};
	}
}
