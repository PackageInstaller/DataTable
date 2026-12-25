using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleSeasonsController : UIControllerBase
{
	public Action<int> OnSelectSeasonEvent;

	private GameObjectPool<RelicBattleSeasonItemController> m_seasonPool = new GameObjectPool<RelicBattleSeasonItemController>();

	[AutoBind("./HistoryButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./HistoryButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_historyBtn;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./InputField/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selectSeasonTxt;

	[AutoBind("./InputField/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_selectSeasonName;

	[AutoBind("./NameScrollView/Viewport/HistoryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./NameScrollView/Viewport/HistoryGroup/NameGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_contentItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_seasonPool.Setup(m_contentItem, m_content);
		m_historyBtn.onClick.AddListener(() =>
		{
			bool flag = m_stateCtrl.CheckCurrentUIState("Down");
			ShowOrHidePanel(!flag, p2: true);
		});
		m_closeBtn.onClick.AddListener(() =>
		{
			ShowOrHidePanel(p1: false, p2: true);
		});
	}

	public void ShowOrHidePanel(bool p1, bool p2)
	{
		m_stateCtrl.SetToUIStateExtra(p1 ? "Down" : "Up", p2);
	}

	public void UpdatePanel(int p1)
	{
		int p2 = 0;
		bool flag = true;
		int curEntryId = RelicBattleMainUtil.GetCurEntryId();
		bool p3;
		foreach (RelicBattleEntryInfo item in GameStaticVar.gamePlayer._0024GAD())
		{
			if (item.Id == curEntryId)
			{
				flag = false;
			}
			RelicBattleSeasonItemController relicBattleSeasonItemController = m_seasonPool.Refresh(p2++, out p3);
			if (p3)
			{
				relicBattleSeasonItemController.EventOnSelect = OnSeasonItemClick;
			}
			relicBattleSeasonItemController.UpdatePanel(item.Id);
		}
		if (flag)
		{
			RelicBattleSeasonItemController relicBattleSeasonItemController2 = m_seasonPool.Refresh(p2++, out p3);
			if (p3)
			{
				relicBattleSeasonItemController2.EventOnSelect = OnSeasonItemClick;
			}
			relicBattleSeasonItemController2.UpdatePanel(curEntryId);
		}
		m_seasonPool.DeactiveFrom(p2);
		m_selectSeasonTxt.text = RelicBattleRankUITask.GetSeasonStr(p1);
		m_selectSeasonName.text = RelicBattleRankUITask.GetSeasonNameStr(p1);
	}

	private void OnSeasonItemClick(int p1)
	{
		ShowOrHidePanel(p1: false, p2: false);
		if (OnSelectSeasonEvent != null)
		{
			OnSelectSeasonEvent(p1);
		}
	}
}
