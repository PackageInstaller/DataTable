using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuRankUIController : RankingListUIController
{
	private readonly GameObjectPool<SixXuanXuRankEntryToggleUIController> m_entryTogglePool = new GameObjectPool<SixXuanXuRankEntryToggleUIController>();

	private readonly List<SixXuanXuRankEntryToggleUIController> m_entryToggles = new List<SixXuanXuRankEntryToggleUIController>();

	private SixXuanXuRankTeamDamageUIController m_teamDamageCtrl;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_toggleGroupRoot;

	[AutoBind("./Margin/ToggleScrollRect/ViewPort/ToggleGroup/BattleToggle1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_battleToggleTemplate;

	[AutoBind("./TeamDamage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_teamDamageRoot;

	public event Action<int> EventOnEntryToggleClick;

	public event Action<RankingListPlayerInfo> EventOnDetailBtnClick;

	public event Action<CharSimpleInfo> EventOnHeroItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_entryTogglePool.Setup(m_battleToggleTemplate, m_toggleGroupRoot);
		m_battleToggleTemplate.SetActiveSafely(_1: false);
		m_teamDamageCtrl = GameObjectUtility.AddControllerToGameObject<SixXuanXuRankTeamDamageUIController>(m_teamDamageRoot);
		m_teamDamageCtrl.EventOnHeroItemClick += OnTeamDamageHeroItemClick;
		m_teamDamageCtrl.HidePanel(_1: true);
	}

	public override void Clear()
	{
		if (ScrollPool != null)
		{
			ScrollPool.EventOnPoolObjectCreated -= OnPoolObjectCreated;
		}
		if (m_teamDamageCtrl != null)
		{
			m_teamDamageCtrl.EventOnHeroItemClick -= OnTeamDamageHeroItemClick;
		}
		EventOnEntryToggleClick = null;
		EventOnDetailBtnClick = null;
		EventOnHeroItemClick = null;
		m_entryToggles.Clear();
		m_teamDamageCtrl = null;
		base.Clear();
	}

	protected override void InitOnBindFieldsCompleted()
	{
		ScrollPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		ScrollPool.CreatePools();
		SixXuanXuRankItemUIController sixXuanXuRankItemUIController = GameObjectUtility.AddControllerToGameObject<SixXuanXuRankItemUIController>(SelfItem);
		sixXuanXuRankItemUIController.Init(sixXuanXuRankItemUIController);
		sixXuanXuRankItemUIController.EventOnPlayerStrongCharClick = OnSelfDetailBtnClick;
		m_selfItemCtrl = sixXuanXuRankItemUIController;
		ScrollPool.poolInfo[0].prefab.SetActiveSafely(_1: false);
	}

	protected override void OnPoolObjectCreated(string _1, GameObject _1)
	{
		SixXuanXuRankItemUIController sixXuanXuRankItemUIController = GameObjectUtility.AddControllerToGameObject<SixXuanXuRankItemUIController>(_1);
		sixXuanXuRankItemUIController.Init(sixXuanXuRankItemUIController);
		sixXuanXuRankItemUIController.EventOnUIItemNeedFill = OnUIItemNeedFill;
		sixXuanXuRankItemUIController.EventOnUIItemClick = OnUIItemClick;
		sixXuanXuRankItemUIController.EventOnPlayerStrongCharClick = OnPlayerDetailBtnClick;
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(StateCtrl, _1 ? "Open" : "Close", false, true));
	}

	public void BuildEntryToggles(List<ConfigDataSixXuanXuEntryInfo> _1, int _1)
	{
		m_entryToggles.Clear();
		m_entryTogglePool.Deactive();
		if (_1 == null)
		{
			return;
		}
		SixXuanXuRankEntryToggleUIController sixXuanXuRankEntryToggleUIController = null;
		for (int i = 0; i < _1.Count; i++)
		{
			SixXuanXuRankEntryToggleUIController sixXuanXuRankEntryToggleUIController2 = m_entryTogglePool.Allocate(out var _2);
			if (!(sixXuanXuRankEntryToggleUIController2 == null))
			{
				if (_2)
				{
					sixXuanXuRankEntryToggleUIController2.Init(OnEntryToggleClick);
				}
				sixXuanXuRankEntryToggleUIController2.UpdateEntry(_1.get_Item(i), _1.get_Item(i).Name);
				m_entryToggles.Add(sixXuanXuRankEntryToggleUIController2);
				if (_1.get_Item(i).ID == _1)
				{
					sixXuanXuRankEntryToggleUIController = sixXuanXuRankEntryToggleUIController2;
				}
			}
		}
		if (sixXuanXuRankEntryToggleUIController != null)
		{
			sixXuanXuRankEntryToggleUIController.SetSelected(_1: true);
		}
		foreach (SixXuanXuRankEntryToggleUIController entryToggle in m_entryToggles)
		{
			if (entryToggle != sixXuanXuRankEntryToggleUIController)
			{
				entryToggle.SetSelected(_1: false);
			}
		}
	}

	public void UpdateRank(RankingListType _1, int _1, RankingListInfo _1)
	{
		ShowRankingList(_1, _1);
	}

	public void ShowTeamDamage(SixXuanXuRankDetailInfo _1, ConfigDataSixXuanXuEntryInfo _1)
	{
		if (!(m_teamDamageCtrl == null))
		{
			m_teamDamageCtrl.ShowPanel(_1, _1);
		}
	}

	private void OnEntryToggleClick(int _1)
	{
		if (EventOnEntryToggleClick != null)
		{
			EventOnEntryToggleClick(_1);
		}
	}

	private void OnSelfDetailBtnClick(UIControllerBase _1)
	{
		if (EventOnDetailBtnClick != null)
		{
			RankingListPlayerInfo selfRankingListPlayerInfo = GetSelfRankingListPlayerInfo();
			EventOnDetailBtnClick(selfRankingListPlayerInfo);
		}
	}

	private void OnPlayerDetailBtnClick(UIControllerBase _1)
	{
		if (EventOnDetailBtnClick != null)
		{
			RankingListItemController rankingListItemController = _1 as RankingListItemController;
			if (!(rankingListItemController == null) && m_rankingListInfo != null && m_rankingListInfo.PlayerList != null && rankingListItemController.ItemIndex >= 0 && rankingListItemController.ItemIndex < m_rankingListInfo.PlayerList.Count)
			{
				EventOnDetailBtnClick(m_rankingListInfo.PlayerList.get_Item(rankingListItemController.ItemIndex));
			}
		}
	}

	private RankingListPlayerInfo GetSelfRankingListPlayerInfo()
	{
		if (m_rankingListInfo == null || m_rankingListInfo.PlayerList == null || m_rankingListInfo.CurrRank == int.MaxValue)
		{
			return null;
		}
		int num = m_rankingListInfo.CurrRank - 1;
		if (num < 0 || num >= m_rankingListInfo.PlayerList.Count)
		{
			return null;
		}
		return m_rankingListInfo.PlayerList.get_Item(num);
	}

	private void OnTeamDamageHeroItemClick(CharSimpleInfo _1)
	{
		if (EventOnHeroItemClick != null)
		{
			EventOnHeroItemClick(_1);
		}
	}
}
