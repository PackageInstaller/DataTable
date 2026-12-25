using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleHistoryListItemUIController : UIControllerBase
{
	private int m_itemIndex;

	private BattleHistoryUITask.RecordUIData m_data;

	private List<BattleHistoryHeroItemUIController> m_heroCtrls = new List<BattleHistoryHeroItemUIController>(5);

	[AutoBind("./ReplayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_replayBtn;

	[AutoBind("./RoundGroup/AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_roundTxt;

	[AutoBind("./BattlePowerGroup/AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battlePowerTxt;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_heroListView;

	[AutoBind("./ScrollView/Viewport/HorizontalLayout", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./ScrollView/Viewport/HorizontalLayout/HeroItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroPrefab;

	public int ItemIndex => m_itemIndex;

	public BattleHistoryUITask.RecordUIData Data => m_data;

	public event Action<BattleHistoryListItemUIController> EventOnItemUpdate;

	public event Action<BattleHistoryListItemUIController> EventOnItemClick;

	public event Action<BattleHistoryListItemUIController> EventOnReplayBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_itemBtn", OnItemClick);
		SetButtonClickListener("m_replayBtn", OnReplayBtnClick);
		PoolObject component = GetComponent<PoolObject>();
		if (component != null)
		{
			component.EventOnScrollCellIndex += ScrollCellIndex;
		}
		m_heroPrefab.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		base.Clear();
		EventOnItemClick = null;
		EventOnItemUpdate = null;
		EventOnReplayBtnClick = null;
		m_data = null;
	}

	public void RefreshView(BattleHistoryUITask.RecordUIData p1)
	{
		m_data = p1;
		RefreshPower();
		RefreshHeroList();
	}

	private void RefreshPower()
	{
		if (m_data != null && m_data.info != null)
		{
			m_roundTxt.text = m_data.info.TurnCount.ToString();
			m_battlePowerTxt.text = m_data.info.BattlePower.ToString();
		}
	}

	private void RefreshHeroList(bool p1 = true)
	{
		List<PassLevelRecordCharInfo> list = ((m_data != null && m_data.info != null) ? m_data.info.CharInfoList : null);
		int i = 0;
		if (list != null)
		{
			for (; i < list.Count; i++)
			{
				BattleHistoryHeroItemUIController orCreateHeroCtrl = GetOrCreateHeroCtrl(i);
				orCreateHeroCtrl.SetActiveSafely(p2: true);
				orCreateHeroCtrl.RefreshView(list.get_Item(i));
			}
		}
		for (; i < m_heroCtrls.Count; i++)
		{
			m_heroCtrls.get_Item(i).SetActiveSafely(p2: false);
		}
		if (m_heroListView.enabled & p1)
		{
			m_heroListView.horizontalNormalizedPosition = 0f;
		}
	}

	private BattleHistoryHeroItemUIController GetOrCreateHeroCtrl(int p1)
	{
		if (p1 < m_heroCtrls.Count)
		{
			return m_heroCtrls.get_Item(p1);
		}
		BattleHistoryHeroItemUIController battleHistoryHeroItemUIController = GameObjectUtility.AddControllerToGameObject<BattleHistoryHeroItemUIController>(GameObjectInstanteUtil.Instantiate(m_heroPrefab, m_content.transform));
		m_heroCtrls.Add(battleHistoryHeroItemUIController);
		return battleHistoryHeroItemUIController;
	}

	private void ScrollCellIndex(int p1)
	{
		m_itemIndex = p1;
		if (EventOnItemUpdate != null)
		{
			EventOnItemUpdate(this);
		}
	}

	private void OnItemClick(UIControllerBase p1)
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}

	private void OnReplayBtnClick(UIControllerBase p1)
	{
		if (EventOnReplayBtnClick != null)
		{
			EventOnReplayBtnClick(this);
		}
	}
}
