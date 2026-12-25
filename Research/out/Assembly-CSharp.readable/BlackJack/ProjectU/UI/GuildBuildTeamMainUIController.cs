using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBuildTeamMainUIController : UIControllerBase
{
	public Action<GuildBuildSideToggleButtonUIController> EventOnSideToggleItemClick;

	public Action<GuildBuildTeamHeroItemUIController> EventOnTeamHeroItemAddItemClick;

	public Action<GuildBuildTeamHeroItemUIController> EventOnTeamHeroItemHeroItemClick;

	public Action<GuildBuildTeamHeroItemUIController> EventOnTeamHeroItemLockItemClick;

	public Action<GuildBuildTeamHeroItemUIController> EventOnTeamHeroItemCheckItemClick;

	public Action<GuildBuildHeroPoolItemUIController> EventOnHeroPoolItemClick;

	public Action<GuildBuildTeamBattleAssistItemUIController> EventOnBattleAssistItemClick;

	public BattleAssistDetailInfoUIController m_assistDetailUICtrl;

	private int m_maxTeamNum;

	private int m_maxHeroNum;

	private List<GuildBuildTeamUITask.GuildBuildTeamHeroUIData> m_poolHeroslist = new List<GuildBuildTeamUITask.GuildBuildTeamHeroUIData>();

	private GameObjectPool<GuildBuildHeroPoolItemUIController> m_heroPool = new GameObjectPool<GuildBuildHeroPoolItemUIController>();

	private GameObjectPool<GuildBuildTeamBattleAssistItemUIController> m_battleAssistPool = new GameObjectPool<GuildBuildTeamBattleAssistItemUIController>();

	private List<GuildBuildTeamHeroItemUIController> m_teamHeroItemControllerList = new List<GuildBuildTeamHeroItemUIController>();

	private List<GuildBuildSideToggleButtonUIController> m_sideToggleControllerList = new List<GuildBuildSideToggleButtonUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_uiStateController;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blackImageButtonEx;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeButtonEx;

	[AutoBind("./Detail/TeamEditPanel/BattleAsssitGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleAssitGroupCommonUIStateController;

	[AutoBind("./Detail/TeamEditPanel/BattleAsssitGroup/BattleAsssit", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_battleAssitRootGameObject;

	[AutoBind("./Detail/TeamEditPanel/BattleAsssitGroup/BattleAsssit/BattleAsssitItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_battleAssitItemGameObject;

	[AutoBind("./Detail/BattleAssistDetailComponent/BattleAssistDetailUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_battleAssitInfoBindRootGameObject;

	[AutoBind("./Detail/BattleAssistDetailComponent", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_battleAssistDetailCommonUIStateController;

	[AutoBind("./Detail/BattleAssistDetailComponent/MaskImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleAssistDetailMaskButtonEx;

	[AutoBind("./Detail/TeamEditPanel/HeroListGroup/HeroItem1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem1GameObject;

	[AutoBind("./Detail/TeamEditPanel/HeroListGroup/HeroItem2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem2GameObject;

	[AutoBind("./Detail/TeamEditPanel/HeroListGroup/HeroItem3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem3GameObject;

	[AutoBind("./Detail/TeamEditPanel/HeroListGroup/HeroItem4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem4GameObject;

	[AutoBind("./Detail/TeamEditPanel/HeroListGroup/HeroItem5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem5GameObject;

	[AutoBind("./Detail/HeroListPanel/LevelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelButtonEx;

	[AutoBind("./Detail/HeroListPanel/LevelButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelButtonText;

	[AutoBind("./Detail/HeroListPanel/SortlButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_sortButtonEx;

	[AutoBind("./Detail/HeroListPanel/SortlButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sortButtonCommonUIStateController;

	[AutoBind("./Detail/HeroListPanel/ClearButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clearButtonEx;

	[AutoBind("./Detail/HeroListPanel/AutoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_autoButtonEx;

	[AutoBind("./Detail/HeroListPanel/HeroGroupScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_heroGroupScrollViewRect;

	[AutoBind("./Detail/HeroListPanel/HeroGroupScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroGroupScrollViewContentObject;

	[AutoBind("./Detail/HeroListPanel/HeroGroupScrollView/Viewport/Content/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItem;

	[AutoBind("./Detail/LeftPresetPanel/PresetTeamButton1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_presetTeamButton1;

	[AutoBind("./Detail/LeftPresetPanel/PresetTeamButton2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_presetTeamButton2;

	[AutoBind("./Detail/LeftPresetPanel/PresetTeamButton3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_presetTeamButton3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitSideToggleItem(m_presetTeamButton1);
		InitSideToggleItem(m_presetTeamButton2);
		InitSideToggleItem(m_presetTeamButton3);
		InitHeroItem(m_heroItem1GameObject);
		InitHeroItem(m_heroItem2GameObject);
		InitHeroItem(m_heroItem3GameObject);
		InitHeroItem(m_heroItem4GameObject);
		InitHeroItem(m_heroItem5GameObject);
		m_heroPool.Setup(m_heroItem, m_heroGroupScrollViewContentObject);
		m_heroItem.SetActive(value: false);
		m_battleAssistPool.Setup(m_battleAssitItemGameObject, m_battleAssitRootGameObject);
		m_battleAssitItemGameObject.SetActive(value: false);
		m_assistDetailUICtrl = GameObjectUtility.AddControllerToGameObject<BattleAssistDetailInfoUIController>(m_battleAssitInfoBindRootGameObject);
	}

	private void InitSideToggleItem(GameObject p1)
	{
		GuildBuildSideToggleButtonUIController guildBuildSideToggleButtonUIController = GameObjectUtility.AddControllerToGameObject<GuildBuildSideToggleButtonUIController>(p1);
		guildBuildSideToggleButtonUIController.SetButtonClickListener("m_selectedButtonEx", OnSideToggleItemClick);
		guildBuildSideToggleButtonUIController.UpdateSelectedView(p1: false);
		m_sideToggleControllerList.Add(guildBuildSideToggleButtonUIController);
	}

	private void InitHeroItem(GameObject p1)
	{
		GuildBuildTeamHeroItemUIController guildBuildTeamHeroItemUIController = GameObjectUtility.AddControllerToGameObject<GuildBuildTeamHeroItemUIController>(p1);
		guildBuildTeamHeroItemUIController.EventOnAddItemClick = OnTeamHeroItemAddItemClick;
		guildBuildTeamHeroItemUIController.EventOnHeroItemClick = OnTeamHeroItemHeroItemClick;
		guildBuildTeamHeroItemUIController.EventOnLockItemClick = OnTeamHeroItemLockItemClick;
		guildBuildTeamHeroItemUIController.EventOnHeroCheckClick = OnTeamHeroItemCheckItemClick;
		m_teamHeroItemControllerList.Add(guildBuildTeamHeroItemUIController);
	}

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RegisterActions()
	{
		if (m_teamHeroItemControllerList.Count <= 0)
		{
			return;
		}
		foreach (GuildBuildTeamHeroItemUIController teamHeroItemController in m_teamHeroItemControllerList)
		{
			teamHeroItemController.EventOnAddItemClick = OnTeamHeroItemAddItemClick;
			teamHeroItemController.EventOnHeroItemClick = OnTeamHeroItemHeroItemClick;
			teamHeroItemController.EventOnLockItemClick = OnTeamHeroItemLockItemClick;
			teamHeroItemController.EventOnHeroCheckClick = OnTeamHeroItemCheckItemClick;
		}
	}

	public void RemoveActions()
	{
		if (m_teamHeroItemControllerList.Count <= 0)
		{
			return;
		}
		foreach (GuildBuildTeamHeroItemUIController teamHeroItemController in m_teamHeroItemControllerList)
		{
			teamHeroItemController.EventOnAddItemClick = null;
			teamHeroItemController.EventOnHeroItemClick = null;
			teamHeroItemController.EventOnLockItemClick = null;
			teamHeroItemController.EventOnHeroCheckClick = null;
		}
	}

	public void RefreshHeroPoolSortState(CharacterSortType p1, GuildBuildTeamUITask.HeroSortDirType p2, List<GuildBuildTeamUITask.GuildBuildTeamHeroUIData> p3 = null)
	{
		if (p3 != null)
		{
			m_poolHeroslist = p3;
		}
		m_heroGroupScrollViewRect.normalizedPosition = Vector2.up;
		m_levelButtonText.text = CharacterUtil.GetSortTypeName(p1);
		m_sortButtonCommonUIStateController.SetToUIStateExtra((p2 == GuildBuildTeamUITask.HeroSortDirType.Down) ? "Down" : "Up");
		RefreshHeroPool();
	}

	public void RefreshInfo(int p1, int p2)
	{
		m_maxTeamNum = p1;
		m_maxHeroNum = p2;
	}

	public void InitSideButtonSelected(int p1)
	{
		GuildBuildSideToggleButtonUIController guildBuildSideToggleButtonUIController = m_sideToggleControllerList.get_Item(p1);
		if (!(guildBuildSideToggleButtonUIController != null) || EventOnSideToggleItemClick == null)
		{
			return;
		}
		foreach (GuildBuildSideToggleButtonUIController sideToggleController in m_sideToggleControllerList)
		{
			sideToggleController.UpdateSelectedView(p1: false);
		}
		guildBuildSideToggleButtonUIController.UpdateSelectedView(p1: true);
	}

	public void RefreshSideButtonSelected(int p1)
	{
		GuildBuildSideToggleButtonUIController guildBuildSideToggleButtonUIController = m_sideToggleControllerList.get_Item(p1);
		if (guildBuildSideToggleButtonUIController != null)
		{
			guildBuildSideToggleButtonUIController.UpdateSelectedView(p1: true);
		}
	}

	public void RefreshSideButtonUnSelected(int p1)
	{
		GuildBuildSideToggleButtonUIController guildBuildSideToggleButtonUIController = m_sideToggleControllerList.get_Item(p1);
		if (guildBuildSideToggleButtonUIController != null)
		{
			guildBuildSideToggleButtonUIController.UpdateSelectedView(p1: false);
		}
	}

	public void RefreshHeroPool()
	{
		if (m_poolHeroslist.Count <= 0)
		{
			return;
		}
		m_heroPool.Deactive();
		for (int i = 0; i < Enumerable.Count(m_poolHeroslist); i++)
		{
			if (m_poolHeroslist.get_Item(i).sActor != null)
			{
				bool p = false;
				GuildBuildHeroPoolItemUIController guildBuildHeroPoolItemUIController = m_heroPool.Allocate(out p);
				if (p)
				{
					guildBuildHeroPoolItemUIController.EventOnHeroClick = (Action<GuildBuildHeroPoolItemUIController>)Delegate.Combine(guildBuildHeroPoolItemUIController.EventOnHeroClick, new Action<GuildBuildHeroPoolItemUIController>(OnHeroPoolItemClick));
				}
				guildBuildHeroPoolItemUIController.UpdateView(i, m_poolHeroslist.get_Item(i));
				m_poolHeroslist.get_Item(i).controller = guildBuildHeroPoolItemUIController;
			}
		}
	}

	public void RefreshTeamToggles()
	{
		for (int i = 0; i < 3; i++)
		{
			m_sideToggleControllerList.get_Item(i).UpdateView(i, i >= m_maxTeamNum);
		}
	}

	public void RefreshTeamList(List<GuildBuildTeamUITask.GuildBuildTeamHeroUIData> p1)
	{
		if (p1.Count > m_maxHeroNum)
		{
			Debug.LogError("GuildBuildTeamMainUIController RefreshTeamList out of range");
			return;
		}
		int i;
		for (i = 0; i < Enumerable.Count(p1); i++)
		{
			m_teamHeroItemControllerList.get_Item(i).UpdateView(p1.get_Item(i));
		}
		for (; i < m_maxHeroNum; i++)
		{
			m_teamHeroItemControllerList.get_Item(i).UpdateAdd();
		}
		for (; i < 5; i++)
		{
			m_teamHeroItemControllerList.get_Item(i).UpdateLock();
		}
	}

	public void RefreshBattleAssist(List<ConfigDataBattleAssistInfo> p1, List<ConfigDataBattleAssistInfo> p2)
	{
		bool flag = (p1 != null && p1.Count > 0) || (p2 != null && p2.Count > 0);
		m_battleAssitGroupCommonUIStateController.SetToUIStateExtra(flag ? "Activation" : "None");
		m_battleAssistPool.Deactive();
		if (!flag)
		{
			return;
		}
		foreach (ConfigDataBattleAssistInfo item in p1)
		{
			if (item != null)
			{
				bool p3 = false;
				GuildBuildTeamBattleAssistItemUIController guildBuildTeamBattleAssistItemUIController = m_battleAssistPool.Allocate(out p3);
				if (p3)
				{
					guildBuildTeamBattleAssistItemUIController.EventOnButtonClick = (Action<GuildBuildTeamBattleAssistItemUIController>)Delegate.Combine(guildBuildTeamBattleAssistItemUIController.EventOnButtonClick, new Action<GuildBuildTeamBattleAssistItemUIController>(OnBattleAssistItemClick));
				}
				guildBuildTeamBattleAssistItemUIController.UpdateInfo(item);
			}
		}
		foreach (ConfigDataBattleAssistInfo item2 in p2)
		{
			if (item2 != null)
			{
				bool p4 = false;
				GuildBuildTeamBattleAssistItemUIController guildBuildTeamBattleAssistItemUIController2 = m_battleAssistPool.Allocate(out p4);
				if (p4)
				{
					guildBuildTeamBattleAssistItemUIController2.EventOnButtonClick = (Action<GuildBuildTeamBattleAssistItemUIController>)Delegate.Combine(guildBuildTeamBattleAssistItemUIController2.EventOnButtonClick, new Action<GuildBuildTeamBattleAssistItemUIController>(OnBattleAssistItemClick));
				}
				guildBuildTeamBattleAssistItemUIController2.UpdateGrayInfo(item2);
			}
		}
	}

	public UIProcess OpenOrCloseBattleAssistDetailTip(bool p1)
	{
		m_battleAssistDetailCommonUIStateController.SetToUIStateExtra(p1 ? "Show" : "Close");
		m_assistDetailUICtrl.ShowOrHideAssistDetailPanel(p1);
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_battleAssistDetailCommonUIStateController, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void OnBattleAssistItemClick(GuildBuildTeamBattleAssistItemUIController p1)
	{
		if (p1 != null && EventOnBattleAssistItemClick != null)
		{
			EventOnBattleAssistItemClick(p1);
		}
	}

	private void OnHeroPoolItemClick(UIControllerBase p1)
	{
		GuildBuildHeroPoolItemUIController obj = p1 as GuildBuildHeroPoolItemUIController;
		if (EventOnHeroPoolItemClick != null)
		{
			EventOnHeroPoolItemClick(obj);
		}
	}

	private void OnSideToggleItemClick(UIControllerBase p1)
	{
		GuildBuildSideToggleButtonUIController guildBuildSideToggleButtonUIController = p1 as GuildBuildSideToggleButtonUIController;
		if (guildBuildSideToggleButtonUIController != null && EventOnSideToggleItemClick != null)
		{
			EventOnSideToggleItemClick(guildBuildSideToggleButtonUIController);
		}
	}

	private void OnTeamHeroItemAddItemClick(UIControllerBase p1)
	{
		GuildBuildTeamHeroItemUIController guildBuildTeamHeroItemUIController = p1 as GuildBuildTeamHeroItemUIController;
		if (guildBuildTeamHeroItemUIController != null && EventOnTeamHeroItemAddItemClick != null)
		{
			EventOnTeamHeroItemAddItemClick(guildBuildTeamHeroItemUIController);
		}
	}

	private void OnTeamHeroItemHeroItemClick(UIControllerBase p1)
	{
		GuildBuildTeamHeroItemUIController guildBuildTeamHeroItemUIController = p1 as GuildBuildTeamHeroItemUIController;
		if (guildBuildTeamHeroItemUIController != null && EventOnTeamHeroItemHeroItemClick != null)
		{
			EventOnTeamHeroItemHeroItemClick(guildBuildTeamHeroItemUIController);
		}
	}

	private void OnTeamHeroItemLockItemClick(UIControllerBase p1)
	{
		GuildBuildTeamHeroItemUIController guildBuildTeamHeroItemUIController = p1 as GuildBuildTeamHeroItemUIController;
		if (guildBuildTeamHeroItemUIController != null && EventOnTeamHeroItemLockItemClick != null)
		{
			EventOnTeamHeroItemLockItemClick(guildBuildTeamHeroItemUIController);
		}
	}

	private void OnTeamHeroItemCheckItemClick(UIControllerBase p1)
	{
		GuildBuildTeamHeroItemUIController guildBuildTeamHeroItemUIController = p1 as GuildBuildTeamHeroItemUIController;
		if (guildBuildTeamHeroItemUIController != null && EventOnTeamHeroItemCheckItemClick != null)
		{
			EventOnTeamHeroItemCheckItemClick(guildBuildTeamHeroItemUIController);
		}
	}
}
