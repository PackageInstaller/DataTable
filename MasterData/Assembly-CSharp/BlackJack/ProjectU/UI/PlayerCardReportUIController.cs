using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class PlayerCardReportUIController : UIControllerBase
{
	public List<PlayerCardHeroSettingItemUI> m_charSettingItemUIList = new List<PlayerCardHeroSettingItemUI>();

	private List<PeakArenaInfo> m_peakArenaInfos = new List<PeakArenaInfo>();

	private BusinessCard m_cardInfo;

	private bool m_isMyself;

	private GameObjectPool<PlayerCardReportItemUIController> m_itemPool = new GameObjectPool<PlayerCardReportItemUIController>();

	private GameObjectPool<PlayerCardReportItem2UIController> m_item2Pool = new GameObjectPool<PlayerCardReportItem2UIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Detail/BGImages/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Detail/BattleRemind/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Detail/BattleRemindItem2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleRemindItem2;

	[AutoBind("./Detail/BattleRemindItem1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleRemindItem1;

	[AutoBind("./Detail/BottomTipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bottomTipGroup;

	[AutoBind("./Detail/BottomTipGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./Detail/BGImages/TitleGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleGroup1;

	[AutoBind("./Detail/BGImages/TitleGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_titleGroup2;

	[AutoBind("./Detail/SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchState;

	[AutoBind("./Detail/BGImages/ToggleGroupBack/HeadToggleZhulu", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_headToggleZhulu;

	[AutoBind("./Detail/BGImages/ToggleGroupBack/HeadToggleHero", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_headToggleHero;

	[AutoBind("./Detail/BGImages/ToggleGroup/zhuluToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_zhuluToggle;

	[AutoBind("./Detail/BGImages/ToggleGroup/HeroToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroToggle;

	[AutoBind("./Detail/HeroMessage/Group/AttributeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_attributeGroup;

	[AutoBind("./Detail/HeroMessage/Group/JuexueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_juexueGroup;

	[AutoBind("./Detail/HeroMessage/Group/SoulGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soulGroup;

	[AutoBind("./Detail/HeroMessage/Group/EquipGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_equipGroup;

	[AutoBind("./Detail/HeroMessage/Group/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	public event Action<PlayerCardHeroSettingItemUI, bool> EventOnCharShowSettingClick;

	public event Action<PlayerCardReportItem2UIController, bool> EventOnSelect;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetData(BusinessCard p1)
	{
		m_cardInfo = p1;
		m_isMyself = m_cardInfo.Summary.UserId.Equals(GameStaticVar.gamePlayer._0024qkD());
	}

	public void SwitchAndUpdateReportUI()
	{
		m_switchState.SetToUIStateExtra("Zhulu", p2: true);
		SetSelectToggle(p1: true);
		ShowList();
		ShowContent();
	}

	public void SwitchAndUpdateCharSettingUI()
	{
		SetSelectToggle(p1: false);
		RefreshCharSettingUI();
		m_switchState.SetToUIStateExtra("Hero", p2: true);
	}

	public void CleanCache()
	{
	}

	public void ShowZhuLuToggle(bool p1)
	{
		m_zhuluToggle.SetActiveSafely(p1);
		m_headToggleZhulu.SetActiveSafely(p1);
	}

	public void ShowHeroToggle(bool p1)
	{
		m_heroToggle.SetActiveSafely(p1);
		m_headToggleHero.SetActiveSafely(p1);
	}

	public void SetSelectToggle(bool p1)
	{
		if (p1)
		{
			m_zhuluToggle.GetComponent<CommonUIStateController>().SetToUIStateExtra("Select");
			if (m_heroToggle.gameObject.activeSelf)
			{
				m_heroToggle.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
			}
		}
		else
		{
			m_heroToggle.GetComponent<CommonUIStateController>().SetToUIStateExtra("Select");
			if (m_zhuluToggle.gameObject.activeSelf)
			{
				m_zhuluToggle.GetComponent<CommonUIStateController>().SetToUIStateExtra("Unselect");
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemPool.Setup(m_battleRemindItem2.gameObject, m_content);
		m_item2Pool.Setup(m_battleRemindItem1.gameObject, m_content);
		m_battleRemindItem2.SetActiveSafely(p2: false);
		m_battleRemindItem1.SetActiveSafely(p2: false);
		InitCharShowSettingUIs();
	}

	private void InitCharShowSettingUIs()
	{
		m_charSettingItemUIList.Clear();
		InitCharShowSettingUI(m_attributeGroup, CharacterShowSwitchType.Property);
		InitCharShowSettingUI(m_juexueGroup, CharacterShowSwitchType.Skill);
		InitCharShowSettingUI(m_soulGroup, CharacterShowSwitchType.Soul);
		InitCharShowSettingUI(m_equipGroup, CharacterShowSwitchType.Jewelry);
		InitCharShowSettingUI(m_starGroup, CharacterShowSwitchType.StarCrystal);
	}

	private void InitCharShowSettingUI(GameObject p1, CharacterShowSwitchType p2)
	{
		PlayerCardHeroSettingItemUI playerCardHeroSettingItemUI = GameObjectUtility.AddControllerToGameObject<PlayerCardHeroSettingItemUI>(p1);
		m_charSettingItemUIList.Add(playerCardHeroSettingItemUI);
		playerCardHeroSettingItemUI.SetShowSwitchType(p2);
		playerCardHeroSettingItemUI.EventOnToggleClick += (PlayerCardHeroSettingItemUI arg, bool arg2) =>
		{
			if (EventOnCharShowSettingClick != null)
			{
				EventOnCharShowSettingClick(arg, arg2);
			}
		};
	}

	private void ShowList()
	{
		m_titleGroup1.SetActiveSafely(p2: false);
		m_titleGroup2.SetActiveSafely(p2: false);
		m_itemPool.Deactive();
		m_item2Pool.Deactive();
		if (m_isMyself)
		{
			m_titleGroup1.SetActiveSafely(p2: true);
			ShowItem2List();
		}
		else
		{
			m_titleGroup2.SetActiveSafely(p2: true);
			ShowItemList();
		}
	}

	private void ShowItemList()
	{
		m_peakArenaInfos.Clear();
		m_peakArenaInfos.AddRange(m_cardInfo.CardInfo.PeakArenaInfos);
		for (int num = m_peakArenaInfos.Count - 1; num >= 0; num--)
		{
			m_itemPool.Allocate(out var _).ShowView(m_peakArenaInfos.get_Item(num), m_isMyself, num);
		}
	}

	private void ShowItem2List()
	{
		m_peakArenaInfos.Clear();
		m_peakArenaInfos.AddRange(m_cardInfo.CardInfo.PeakArenaInfos);
		for (int num = m_peakArenaInfos.Count - 1; num >= 0; num--)
		{
			PlayerCardReportItem2UIController playerCardReportItem2UIController = m_item2Pool.Allocate(out var p);
			if (p)
			{
				playerCardReportItem2UIController.EventOnShowCb += OnEventOnShowCb;
			}
			playerCardReportItem2UIController.ShowView(m_peakArenaInfos.get_Item(num), m_isMyself, num);
			playerCardReportItem2UIController.SetSelect(num == m_cardInfo.CardInfo.SelectedPeakArenaIndex);
		}
	}

	public int BagItemRareCompare(PeakArenaInfo p1, PeakArenaInfo p2)
	{
		return p2.SeasonId - p1.SeasonId;
	}

	private void OnEventOnShowCb(PlayerCardReportItem2UIController p1)
	{
		bool arg = p1.m_index == m_cardInfo.CardInfo.SelectedPeakArenaIndex;
		if (EventOnSelect != null)
		{
			EventOnSelect(p1, arg);
		}
	}

	private void ShowContent()
	{
		m_bottomTipGroup.SetActiveSafely(m_isMyself);
		if (m_isMyself)
		{
			bool flag = m_cardInfo.Summary._0024ZIb(PeakArenaFlag.HistoryRecord);
			CommonUIStateController component = m_button.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				component.SetToUIStateExtra(flag ? "Inactivate" : "Activate");
			}
		}
	}

	private void RefreshCharSettingUI()
	{
		foreach (PlayerCardHeroSettingItemUI charSettingItemUI in m_charSettingItemUIList)
		{
			charSettingItemUI.RefreshShowUIBySwitchSetting();
		}
	}
}
