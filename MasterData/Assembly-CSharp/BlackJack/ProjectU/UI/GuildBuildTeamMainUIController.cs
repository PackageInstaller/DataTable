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

	private void InitSideToggleItem(GameObject _1)
	{
		GuildBuildSideToggleButtonUIController guildBuildSideToggleButtonUIController = GameObjectUtility.AddControllerToGameObject<GuildBuildSideToggleButtonUIController>(_1);
		guildBuildSideToggleButtonUIController.SetButtonClickListener("m_selectedButtonEx", OnSideToggleItemClick);
		guildBuildSideToggleButtonUIController.UpdateSelectedView(_1: false);
		m_sideToggleControllerList.Add(guildBuildSideToggleButtonUIController);
	}

	private void InitHeroItem(GameObject _1)
	{
		GuildBuildTeamHeroItemUIController guildBuildTeamHeroItemUIController = GameObjectUtility.AddControllerToGameObject<GuildBuildTeamHeroItemUIController>(_1);
		guildBuildTeamHeroItemUIController.EventOnAddItemClick = OnTeamHeroItemAddItemClick;
		guildBuildTeamHeroItemUIController.EventOnHeroItemClick = OnTeamHeroItemHeroItemClick;
		guildBuildTeamHeroItemUIController.EventOnLockItemClick = OnTeamHeroItemLockItemClick;
		guildBuildTeamHeroItemUIController.EventOnHeroCheckClick = OnTeamHeroItemCheckItemClick;
		m_teamHeroItemControllerList.Add(guildBuildTeamHeroItemUIController);
	}

	public UIProcess CreateShowPanelState(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, _1 ? "Show" : "Close", false, true);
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

	public void RefreshHeroPoolSortState(CharacterSortType _1, GuildBuildTeamUITask.HeroSortDirType _1, List<GuildBuildTeamUITask.GuildBuildTeamHeroUIData> _1 = null)
	{
		if (_1 != null)
		{
			m_poolHeroslist = _1;
		}
		m_heroGroupScrollViewRect.normalizedPosition = Vector2.up;
		m_levelButtonText.text = CharacterUtil.GetSortTypeName(_1);
		m_sortButtonCommonUIStateController.SetToUIStateExtra((_1 == GuildBuildTeamUITask.HeroSortDirType.Down) ? "Down" : "Up");
		RefreshHeroPool();
	}

	public void RefreshInfo(int _1, int _1)
	{
		m_maxTeamNum = _1;
		m_maxHeroNum = _1;
	}

	public void InitSideButtonSelected(int _1)
	{
		GuildBuildSideToggleButtonUIController guildBuildSideToggleButtonUIController = m_sideToggleControllerList.get_Item(_1);
		if (!(guildBuildSideToggleButtonUIController != null) || EventOnSideToggleItemClick == null)
		{
			return;
		}
		foreach (GuildBuildSideToggleButtonUIController sideToggleController in m_sideToggleControllerList)
		{
			sideToggleController.UpdateSelectedView(_1: false);
		}
		guildBuildSideToggleButtonUIController.UpdateSelectedView(_1: true);
	}

	public void RefreshSideButtonSelected(int _1)
	{
		GuildBuildSideToggleButtonUIController guildBuildSideToggleButtonUIController = m_sideToggleControllerList.get_Item(_1);
		if (guildBuildSideToggleButtonUIController != null)
		{
			guildBuildSideToggleButtonUIController.UpdateSelectedView(_1: true);
		}
	}

	public void RefreshSideButtonUnSelected(int _1)
	{
		GuildBuildSideToggleButtonUIController guildBuildSideToggleButtonUIController = m_sideToggleControllerList.get_Item(_1);
		if (guildBuildSideToggleButtonUIController != null)
		{
			guildBuildSideToggleButtonUIController.UpdateSelectedView(_1: false);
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
				bool  = false;
				GuildBuildHeroPoolItemUIController guildBuildHeroPoolItemUIController = m_heroPool.Allocate(out );
				if ()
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

	public void RefreshTeamList(List<GuildBuildTeamUITask.GuildBuildTeamHeroUIData> _1)
	{
		if (_1.Count > m_maxHeroNum)
		{
			Debug.LogError("GuildBuildTeamMainUIController RefreshTeamList out of range");
			return;
		}
		int i;
		for (i = 0; i < Enumerable.Count(_1); i++)
		{
			m_teamHeroItemControllerList.get_Item(i).UpdateView(_1.get_Item(i));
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

	public void RefreshBattleAssist(List<ConfigDataBattleAssistInfo> _1, List<ConfigDataBattleAssistInfo> _1)
	{
		bool flag = (_1 != null && _1.Count > 0) || (_1 != null && _1.Count > 0);
		m_battleAssitGroupCommonUIStateController.SetToUIStateExtra(flag ? "Activation" : "None");
		m_battleAssistPool.Deactive();
		if (!flag)
		{
			return;
		}
		foreach (ConfigDataBattleAssistInfo item in _1)
		{
			if (item != null)
			{
				bool _2 = false;
				GuildBuildTeamBattleAssistItemUIController guildBuildTeamBattleAssistItemUIController = m_battleAssistPool.Allocate(out _2);
				if (_2)
				{
					guildBuildTeamBattleAssistItemUIController.EventOnButtonClick = (Action<GuildBuildTeamBattleAssistItemUIController>)Delegate.Combine(guildBuildTeamBattleAssistItemUIController.EventOnButtonClick, new Action<GuildBuildTeamBattleAssistItemUIController>(OnBattleAssistItemClick));
				}
				guildBuildTeamBattleAssistItemUIController.UpdateInfo(item);
			}
		}
		foreach (ConfigDataBattleAssistInfo item2 in _1)
		{
			if (item2 != null)
			{
				bool _3 = false;
				GuildBuildTeamBattleAssistItemUIController guildBuildTeamBattleAssistItemUIController2 = m_battleAssistPool.Allocate(out _3);
				if (_3)
				{
					guildBuildTeamBattleAssistItemUIController2.EventOnButtonClick = (Action<GuildBuildTeamBattleAssistItemUIController>)Delegate.Combine(guildBuildTeamBattleAssistItemUIController2.EventOnButtonClick, new Action<GuildBuildTeamBattleAssistItemUIController>(OnBattleAssistItemClick));
				}
				guildBuildTeamBattleAssistItemUIController2.UpdateGrayInfo(item2);
			}
		}
	}

	public UIProcess OpenOrCloseBattleAssistDetailTip(bool _1)
	{
		m_battleAssistDetailCommonUIStateController.SetToUIStateExtra(_1 ? "Show" : "Close");
		m_assistDetailUICtrl.ShowOrHideAssistDetailPanel(_1);
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_battleAssistDetailCommonUIStateController, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	private void OnBattleAssistItemClick(GuildBuildTeamBattleAssistItemUIController _1)
	{
		if (_1 != null && EventOnBattleAssistItemClick != null)
		{
			EventOnBattleAssistItemClick(_1);
		}
	}

	private void OnHeroPoolItemClick(UIControllerBase _1)
	{
		GuildBuildHeroPoolItemUIController obj = _1 as GuildBuildHeroPoolItemUIController;
		if (EventOnHeroPoolItemClick != null)
		{
			EventOnHeroPoolItemClick(obj);
		}
	}

	private void OnSideToggleItemClick(UIControllerBase _1)
	{
		GuildBuildSideToggleButtonUIController guildBuildSideToggleButtonUIController = _1 as GuildBuildSideToggleButtonUIController;
		if (guildBuildSideToggleButtonUIController != null && EventOnSideToggleItemClick != null)
		{
			EventOnSideToggleItemClick(guildBuildSideToggleButtonUIController);
		}
	}

	private void OnTeamHeroItemAddItemClick(UIControllerBase _1)
	{
		GuildBuildTeamHeroItemUIController guildBuildTeamHeroItemUIController = _1 as GuildBuildTeamHeroItemUIController;
		if (guildBuildTeamHeroItemUIController != null && EventOnTeamHeroItemAddItemClick != null)
		{
			EventOnTeamHeroItemAddItemClick(guildBuildTeamHeroItemUIController);
		}
	}

	private void OnTeamHeroItemHeroItemClick(UIControllerBase _1)
	{
		GuildBuildTeamHeroItemUIController guildBuildTeamHeroItemUIController = _1 as GuildBuildTeamHeroItemUIController;
		if (guildBuildTeamHeroItemUIController != null && EventOnTeamHeroItemHeroItemClick != null)
		{
			EventOnTeamHeroItemHeroItemClick(guildBuildTeamHeroItemUIController);
		}
	}

	private void OnTeamHeroItemLockItemClick(UIControllerBase _1)
	{
		GuildBuildTeamHeroItemUIController guildBuildTeamHeroItemUIController = _1 as GuildBuildTeamHeroItemUIController;
		if (guildBuildTeamHeroItemUIController != null && EventOnTeamHeroItemLockItemClick != null)
		{
			EventOnTeamHeroItemLockItemClick(guildBuildTeamHeroItemUIController);
		}
	}

	private void OnTeamHeroItemCheckItemClick(UIControllerBase _1)
	{
		GuildBuildTeamHeroItemUIController guildBuildTeamHeroItemUIController = _1 as GuildBuildTeamHeroItemUIController;
		if (guildBuildTeamHeroItemUIController != null && EventOnTeamHeroItemCheckItemClick != null)
		{
			EventOnTeamHeroItemCheckItemClick(guildBuildTeamHeroItemUIController);
		}
	}
}
