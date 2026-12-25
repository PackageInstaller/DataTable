using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenGameMainUIController : UIControllerBase
{
	private Queue<ENFengShenGameGoToFunc> m_gotoFunQueue = new Queue<ENFengShenGameGoToFunc>();

	private List<ENFengShenGameGoToFunc> m_skipFunLst = new List<ENFengShenGameGoToFunc>();

	private GameObjectPool<FengShenGameMainBuffItemUIController> m_buffItemPool = new GameObjectPool<FengShenGameMainBuffItemUIController>();

	private int m_selectEffecGroupId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./UIState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/TopGroup/DayGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_dayCtrl;

	[AutoBind("./Detail/TopGroup/DayGroup/DayText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dayTxt;

	[AutoBind("./Detail/TopGroup/DayGroup/Energy/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_goldIcon;

	[AutoBind("./Detail/TopGroup/DayGroup/Energy/ClickAreaButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tipBtn;

	[AutoBind("./Detail/TopGroup/DayGroup/Energy/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_goldTxt;

	[AutoBind("./Detail/TopGroup/DayGroup/Energy/DailyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_addGoldTxt;

	[AutoBind("./Detail/UnderGroup/HeroHeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_teamBtn;

	[AutoBind("./Detail/UnderGroup/HeroHeadGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_chiefIcon;

	[AutoBind("./Detail/UnderGroup/HeroHeadGroup/LevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTxt;

	[AutoBind("./Detail/UnderGroup/ButtonGroup/TaskButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achieveBtn;

	[AutoBind("./Detail/UnderGroup/ButtonGroup/ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_resetBtn;

	[AutoBind("./Detail/UnderGroup/ButtonGroup/GoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goBtn;

	[AutoBind("./Detail/UnderGroup/ButtonGroup/GoButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_goCtrl;

	[AutoBind("./Detail/UnderGroup/ButtonGroup/SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skipBtn;

	[AutoBind("./Detail/ToggleGroup/JunXieDummy/WayPointItem", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_junxieBtn;

	[AutoBind("./Detail/ToggleGroup/XiuXingDummy/WayPointItem", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_xiuxingBtn;

	[AutoBind("./Detail/ToggleGroup/LianBingDummy/WayPointItem", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_lianbingBtn;

	[AutoBind("./Detail/ToggleGroup/ChengMenZhanDummy/WayPointItem", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleBtn;

	[AutoBind("./Detail/ToggleGroup/ChengMenZhanDummy/WayPointItem", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleCtrl;

	[AutoBind("./Detail/ToggleGroup/ChengMenZhanDummy/WayPointItem/TimeGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleTxt;

	[AutoBind("./Detail/ToggleGroup/EventDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_eventParentTrans;

	[AutoBind("./Detail/UnderGroup/ButtonGroup/TaskButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achieveRedMark;

	[AutoBind("./Detail/UnderGroup/ButtonGroup/GoButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gotoRedMark;

	[AutoBind("./Detail/ToggleGroup/JunXieDummy/WayPointItem/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_junxieRedMark;

	[AutoBind("./Detail/ToggleGroup/XiuXingDummy/WayPointItem/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_xiuxingRedMark;

	[AutoBind("./Detail/ToggleGroup/LianBingDummy/WayPointItem/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lianbingRedMark;

	[AutoBind("./Detail/TopGroup/EventEffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffParentTran;

	[AutoBind("./Detail/TopGroup/EventEffectGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_buffItemParentTran;

	[AutoBind("./Detail/TopGroup/EventEffectGroup/ItemGroup/EffectItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_buffItem;

	[AutoBind("./Detail/TopGroup/EventEffectGroup/TipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buffTipCtrl;

	[AutoBind("./Detail/TopGroup/EventEffectGroup/TipGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffTxt;

	[AutoBind("./Detail/TopGroup/EventEffectGroup/TipGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buffTimeTxt;

	public event Action<string> EventOnMapEventBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_tipBtn.onClick.AddListener(OnCurrencyIconBtnClick);
		for (int i = 0; i < m_eventParentTrans.childCount; i++)
		{
			ButtonEx btn = m_eventParentTrans.GetChild(i).GetComponent<ButtonEx>();
			if (!(null == btn))
			{
				btn.onClick.AddListener(() =>
				{
					OnEventBtnClick(btn);
				});
			}
		}
		m_skipBtn.onClick.AddListener(OnSkipBtnClick);
		m_buffItemPool.Setup(m_buffItem, m_buffItemParentTran);
		m_buffTipCtrl.SetToUIStateExtra("Close", p2: true);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, p1 ? "Show" : "Close"));
	}

	public void UpdatePanel(bool p1)
	{
		if (p1)
		{
			SetUIState(p1: true);
		}
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo != null)
		{
			m_dayTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_TheDayth), UIUtility.GetSingleChineseNumber(FengShenGameUtil.GetServerTotalDay()));
			m_dayCtrl.SetToUIStateExtra(FengShenGameUtil.IsBattleDay() ? "Battle" : "Normal");
			m_addGoldTxt.text = (FengShenGameUtil.IsBattleDay() ? "0" : ("+" + GameStaticVar.gamePlayer._0024RuD()));
			m_goldTxt.text = roundInfo.Gold.ToString();
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(FengShenGameUtil.GetEntryInfo().CurrencyId);
			m_goldIcon.sprite = ((configDataItemInfo != null) ? AssetUtility.GetSprite(configDataItemInfo.ItemIcon) : null);
			m_chiefIcon.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(roundInfo.ChiefId));
			m_levelTxt.text = roundInfo.TeamLevel.ToString();
			bool flag = FengShenGameUtil.IsBattleDay();
			m_battleTxt.transform.parent.SetActiveSafely(!flag);
			m_battleCtrl.SetToUIStateExtra(flag ? "Normal" : "Gray", p2: true);
			if (!flag)
			{
				m_battleTxt.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_FengShenTip5), FengShenGameUtil.GetBattleDayTimer());
			}
			UpdateMissionRedMark();
			UpdateButton();
			UpdateBuffItems();
		}
	}

	public void UpdateMissionRedMark()
	{
		m_achieveRedMark.SetActiveSafely(FengShenGameUtil.HaveMissionRedMark());
	}

	public ENFengShenGameGoToFunc TryAndDequeueTopFunc()
	{
		ENFengShenGameGoToFunc result = m_gotoFunQueue.Dequeue();
		UpdateButton();
		return result;
	}

	public void ResetViewData()
	{
		m_skipFunLst.Clear();
		m_selectEffecGroupId = 0;
		m_buffTipCtrl.SetToUIStateExtra("Close", p2: true);
	}

	public void SetUIState(bool p1)
	{
		m_uiStateController.SetToUIStateExtra(p1 ? "Show" : "Hide");
	}

	private void UpdateButton()
	{
		bool flag = FengShenGameUtil.IsBattleDay();
		m_lianbingBtn.transform.parent.SetActiveSafely(!flag);
		m_junxieBtn.transform.parent.SetActiveSafely(!flag);
		m_eventParentTrans.SetActiveSafely(!flag);
		bool flag2 = FengShenGameUtil.HavePracticeRedMark();
		m_xiuxingRedMark.SetActiveSafely(flag2);
		m_gotoFunQueue.Clear();
		if (flag)
		{
			UpdateFuncQueue(ENFengShenGameGoToFunc.XiuXing, flag2);
			UpdateFuncQueue(ENFengShenGameGoToFunc.Battle, p2: true);
			m_gotoRedMark.SetActiveSafely(flag2 && m_gotoFunQueue.Count > 1);
		}
		else
		{
			bool flag3 = FengShenGameUtil.HaveLianBingRedMark();
			bool flag4 = FengShenGameUtil.HaveJunXieRedMark();
			bool flag5 = FengShenGameUtil.HaveMapEventRedMark();
			m_lianbingRedMark.SetActiveSafely(flag3);
			m_junxieRedMark.SetActiveSafely(flag4);
			UpdateFuncQueue(ENFengShenGameGoToFunc.MapEvent, flag5);
			UpdateFuncQueue(ENFengShenGameGoToFunc.JunXie, flag4);
			UpdateFuncQueue(ENFengShenGameGoToFunc.LianBing, flag3);
			UpdateFuncQueue(ENFengShenGameGoToFunc.XiuXing, flag2);
			UpdateFuncQueue(ENFengShenGameGoToFunc.EndDay, p2: true);
			m_gotoRedMark.SetActiveSafely((flag3 | flag4 | flag2 | flag5) && m_gotoFunQueue.Count > 1);
			UpdateEventButton();
		}
		UpdateGotoButtonCtrl();
	}

	private void UpdateEventButton()
	{
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		if (roundInfo == null)
		{
			return;
		}
		for (int i = 0; i < m_eventParentTrans.childCount; i++)
		{
			m_eventParentTrans.GetChild(i).SetActiveSafely(p2: false);
		}
		for (int j = 0; j < roundInfo.MapEvents.Count; j++)
		{
			if (!roundInfo.MapEvents.get_Item(j).IsFinished && m_eventParentTrans.childCount > roundInfo.MapEvents.get_Item(j).Location)
			{
				m_eventParentTrans.GetChild(roundInfo.MapEvents.get_Item(j).Location).SetActiveSafely(p2: true);
			}
		}
	}

	private void UpdateGotoButtonCtrl()
	{
		switch (m_gotoFunQueue.Peek())
		{
		case ENFengShenGameGoToFunc.XiuXing:
			m_goCtrl.SetToUIStateExtra("XiuXing", p2: true);
			break;
		case ENFengShenGameGoToFunc.JunXie:
			m_goCtrl.SetToUIStateExtra("JunXie", p2: true);
			break;
		case ENFengShenGameGoToFunc.LianBing:
			m_goCtrl.SetToUIStateExtra("LianBin", p2: true);
			break;
		case ENFengShenGameGoToFunc.MapEvent:
			m_goCtrl.SetToUIStateExtra("ShiJian", p2: true);
			break;
		case ENFengShenGameGoToFunc.Battle:
			m_goCtrl.SetToUIStateExtra("ZhanDou", p2: true);
			break;
		case ENFengShenGameGoToFunc.EndDay:
			m_goCtrl.SetToUIStateExtra("End", p2: true);
			break;
		}
		m_skipBtn.gameObject.SetActiveSafely(CanSkipQueueTopFunc(m_gotoFunQueue.Peek()));
	}

	private bool CanSkipQueueTopFunc(ENFengShenGameGoToFunc p1)
	{
		bool result = true;
		if (p1 == ENFengShenGameGoToFunc.EndDay || p1 == ENFengShenGameGoToFunc.Battle)
		{
			result = false;
		}
		if (p1 == ENFengShenGameGoToFunc.MapEvent && FengShenGameUtil.HaveMustHandleMapEvent())
		{
			result = false;
		}
		return result;
	}

	private void UpdateBuffItems()
	{
		FengShenRoundInfo roundInfo = FengShenGameUtil.GetRoundInfo();
		int num = roundInfo?.TrainingInfo.EventEffectGroups.Count ?? 0;
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				FengShenGameMainBuffItemUIController fengShenGameMainBuffItemUIController = m_buffItemPool.Refresh(i, out var p);
				if (p)
				{
					fengShenGameMainBuffItemUIController.OnBuffBtnClick += OnBuffClick;
				}
				fengShenGameMainBuffItemUIController.UpdateItem(roundInfo.TrainingInfo.EventEffectGroups.get_Item(i));
				fengShenGameMainBuffItemUIController.UpdateSelect(m_selectEffecGroupId);
			}
		}
		int num2 = roundInfo?.BattleScheduleEvents.Count ?? 0;
		List<int> list = ((num2 > 0) ? new List<int>() : null);
		if (num2 > 0)
		{
			for (int j = 0; j < num2; j++)
			{
				int effectGroupId = roundInfo.BattleScheduleEvents.get_Item(j).EffectGroupId;
				if (!list.Contains(effectGroupId))
				{
					list.Add(effectGroupId);
					FengShenGameMainBuffItemUIController fengShenGameMainBuffItemUIController2 = m_buffItemPool.Refresh(j + num, out var p2);
					if (p2)
					{
						fengShenGameMainBuffItemUIController2.OnBuffBtnClick += OnBuffClick;
					}
					fengShenGameMainBuffItemUIController2.UpdateItem(effectGroupId);
					fengShenGameMainBuffItemUIController2.UpdateSelect(m_selectEffecGroupId);
				}
			}
		}
		int num3 = list?.Count ?? 0;
		m_buffParentTran.SetActiveSafely(num + num3 > 0);
		m_buffItemPool.DeactiveFrom(num + num3);
	}

	private void OnBuffClick(int p1, int p2)
	{
		if (p1 == m_selectEffecGroupId)
		{
			m_selectEffecGroupId = 0;
		}
		else
		{
			m_selectEffecGroupId = p1;
		}
		List<FengShenGameMainBuffItemUIController> list = m_buffItemPool.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).UpdateSelect(m_selectEffecGroupId);
		}
		m_buffTipCtrl.SetToUIStateExtra((m_selectEffecGroupId > 0) ? "Show" : "Close");
		ConfigDataFengShenEffectGroupInfo configDataFengShenEffectGroupInfo = ConfigDataLoader.Instance.GetConfigDataFengShenEffectGroupInfo(m_selectEffecGroupId);
		if (configDataFengShenEffectGroupInfo != null)
		{
			m_buffTimeTxt.SetActiveSafely(p2 > 0);
			string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
			text = p2 + text;
			string text2 = string.Format(StringTableId.StringTableId_OperationalActivityRemainTime.GetString(), text);
			m_buffTimeTxt.text = text2;
			m_buffTxt.text = ConfigDataUtils._0024Shb(configDataFengShenEffectGroupInfo.EffectNameStrKey) + ":" + ConfigDataUtils._0024Shb(configDataFengShenEffectGroupInfo.EffectDescStrKey);
		}
	}

	private void OnCurrencyIconBtnClick()
	{
		ConfigDataFengShenEntryInfo entryInfo = FengShenGameUtil.GetEntryInfo(p1: true);
		if (entryInfo != null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(entryInfo.CurrencyId);
			CommonItemIconUIController.ShowDefaultItemClickDesc(configDataItemInfo.ItemType, configDataItemInfo.ID, m_tipBtn.gameObject);
		}
	}

	private void OnEventBtnClick(ButtonEx p1)
	{
		if (EventOnMapEventBtnClick != null)
		{
			EventOnMapEventBtnClick(p1.transform.name);
		}
	}

	private void OnSkipBtnClick()
	{
		if (m_gotoFunQueue.Count > 1)
		{
			ENFengShenGameGoToFunc item = m_gotoFunQueue.Dequeue();
			m_skipFunLst.Add(item);
		}
		UpdateButton();
	}

	private void UpdateFuncQueue(ENFengShenGameGoToFunc p1, bool p2)
	{
		if (p2)
		{
			EnqueueFunc(p1);
		}
	}

	private void EnqueueFunc(ENFengShenGameGoToFunc p1)
	{
		bool flag = CanSkipQueueTopFunc(p1);
		if (!(m_skipFunLst.Contains(p1) & flag) && !m_gotoFunQueue.Contains(p1))
		{
			m_gotoFunQueue.Enqueue(p1);
		}
	}
}
