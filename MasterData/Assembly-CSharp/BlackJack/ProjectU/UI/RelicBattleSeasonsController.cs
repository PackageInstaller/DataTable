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
			ShowOrHidePanel(!flag, _1: true);
		});
		m_closeBtn.onClick.AddListener(() =>
		{
			ShowOrHidePanel(false, true);
		});
	}

	public void ShowOrHidePanel(bool _1, bool _1)
	{
		m_stateCtrl.SetToUIStateExtra(_1 ? "Down" : "Up", _1);
	}

	public void UpdatePanel(int _1)
	{
		int num = 0;
		bool flag = true;
		int curEntryId = RelicBattleMainUtil.GetCurEntryId();
		bool _2;
		foreach (RelicBattleEntryInfo item in GameStaticVar.gamePlayer._0024EZd())
		{
			if (item.Id == curEntryId)
			{
				flag = false;
			}
			RelicBattleSeasonItemController relicBattleSeasonItemController = m_seasonPool.Refresh(num++, out _2);
			if (_2)
			{
				relicBattleSeasonItemController.EventOnSelect = OnSeasonItemClick;
			}
			relicBattleSeasonItemController.UpdatePanel(item.Id);
		}
		if (flag)
		{
			RelicBattleSeasonItemController relicBattleSeasonItemController2 = m_seasonPool.Refresh(num++, out _2);
			if (_2)
			{
				relicBattleSeasonItemController2.EventOnSelect = OnSeasonItemClick;
			}
			relicBattleSeasonItemController2.UpdatePanel(curEntryId);
		}
		m_seasonPool.DeactiveFrom(num);
		m_selectSeasonTxt.text = RelicBattleRankUITask.GetSeasonStr(_1);
		m_selectSeasonName.text = RelicBattleRankUITask.GetSeasonNameStr(_1);
	}

	private void OnSeasonItemClick(int _1)
	{
		ShowOrHidePanel(false, false);
		if (OnSelectSeasonEvent != null)
		{
			OnSelectSeasonEvent(_1);
		}
	}
}
