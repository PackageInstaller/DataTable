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

public sealed class TaiWuXiShuaiMainUIController : UIControllerBase
{
	internal Action<TaiWuXiShuaiMainNodeViewData> ActionOnNodeClick;

	internal Action<int> ActionOnToolSlotClick;

	internal Action<TaiWuXiShuaiCricketInfo, GameObject> ActionOnMasterCricketClick;

	private const string StateShow = "Show";

	private const string StateClose = "Close";

	private const string StateSelect = "Select";

	private const string StateUnselect = "Unselect";

	private const string StateDetailToBattle = "DetailToBattle";

	private const string StateBattleToDetail = "BattleToDetail";

	private int m_entryId;

	private int m_mapId;

	private TaiWuXiShuaiMainItemBuyGroupUIController m_itemBuyGroupCtrl;

	private TaiWuXiShuaiMainBattlePanelUIController m_battlePanelCtrl;

	private TaiWuXiShuaiMainMapLayer m_mapCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./Root/DetailPanel/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_storyButton;

	[AutoBind("./Root/ChangeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_changeController;

	[AutoBind("./Root/DetailPanel/ButtonGroup/MissionButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_missionButton;

	[AutoBind("./Root/DetailPanel/ButtonGroup/MissionButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_missionRedMark;

	[AutoBind("./Root/DetailPanel/ButtonGroup/PictureButton", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_handbookButton;

	[AutoBind("./Root/DetailPanel/ButtonGroup/BagButton", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_jarButton;

	[AutoBind("./Root/DetailPanel/ButtonGroup/ProgressButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cricketLuckButton;

	[AutoBind("./Root/DetailPanel/ButtonGroup/ProgressDesc", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_progressDesc;

	[AutoBind("./Root/DetailPanel/ButtonGroup/ProgressDesc/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_progressDescCloseButton;

	[AutoBind("./Root/DetailPanel/ItemBuyGroup/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toolBuyButton;

	[AutoBind("./Root/DetailPanel/ItemBuyGroup/ProgressDesc1", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_toolProgressDesc1;

	[AutoBind("./Root/DetailPanel/ItemBuyGroup/ProgressDesc1/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_toolProgressDesc1Text;

	[AutoBind("./Root/DetailPanel/ItemBuyGroup/ProgressDesc1/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toolProgressDesc1CloseButton;

	[AutoBind("./Root/DetailPanel/ItemBuyGroup/ProgressDesc2", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_toolProgressDesc2;

	[AutoBind("./Root/DetailPanel/ItemBuyGroup/ProgressDesc2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_toolProgressDesc2Text;

	[AutoBind("./Root/DetailPanel/ItemBuyGroup/ProgressDesc2/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toolProgressDesc2CloseButton;

	[AutoBind("./Root/DetailPanel/ToggleGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_map1Button;

	[AutoBind("./Root/DetailPanel/ToggleGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_map2Button;

	[AutoBind("./Root/BattlePanel/Root/BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battlePanelBgButton;

	[AutoBind("./Root/BattlePanel/Root/Detail/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./Root/DetailPanel/ToggleGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_mapToggleGroup;

	[AutoBind("./Root/DetailPanel/ToggleGroup/Item1", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_map1State;

	[AutoBind("./Root/DetailPanel/ToggleGroup/Item1/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_map1Text;

	[AutoBind("./Root/DetailPanel/ToggleGroup/Item2", AutoBindAttribute.InitState.NotInit, true)]
	public CommonUIStateController m_map2State;

	[AutoBind("./Root/DetailPanel/ToggleGroup/Item2/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_map2Text;

	[AutoBind("./Root/DetailPanel/ButtonGroup/ProgressButton/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_cricketLuckText;

	[AutoBind("./Root/DetailPanel/ButtonGroup/ProgressButton/ProgressBar", AutoBindAttribute.InitState.NotInit, true)]
	public Image m_cricketLuckProgressBar;

	[AutoBind("./Root/DetailPanel/ButtonGroup/PictureButton/RedMark", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_handbookRedMark;

	[AutoBind("./Root/DetailPanel/ButtonGroup/PictureButton/Lock", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_handbookLockMark;

	[AutoBind("./Root/DetailPanel/ButtonGroup/BagButton/Lock", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_jarLockMark;

	[AutoBind("./Root/DetailPanel/ItemBuyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemBuyGroupRoot;

	[AutoBind("./Root/BattlePanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_battlePanel;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitSubControllers();
	}

	public override void Clear()
	{
		ActionOnNodeClick = null;
		ActionOnToolSlotClick = null;
		ActionOnMasterCricketClick = null;
		if (m_itemBuyGroupCtrl != null)
		{
			m_itemBuyGroupCtrl.ActionOnToolSlotClick = null;
		}
		if (m_battlePanelCtrl != null)
		{
			m_battlePanelCtrl.ActionOnCricketClick = null;
		}
		if (m_mapCtrl != null)
		{
			TaiWuXiShuaiMainMapLayer mapCtrl = m_mapCtrl;
			mapCtrl.EventOnNodeClick = (Action<TaiWuXiShuaiMainNodeViewData>)Delegate.Remove(mapCtrl.EventOnNodeClick, new Action<TaiWuXiShuaiMainNodeViewData>(OnNodeClick));
			m_mapCtrl.ClearMap();
		}
		base.Clear();
	}

	internal void RefreshView(int p1, int p2, IReadOnlyList<TaiWuXiShuaiMainNodeViewData> p3, int p4)
	{
		m_entryId = p1;
		m_mapId = p2;
		RefreshMapToggleState(p1);
		RefreshFunctionButtons();
		RefreshCricketLuck(p1);
		RefreshToolProgressDesc();
		m_itemBuyGroupCtrl?.Refresh(p1);
		RefreshMap(p2, p3, p4);
	}

	internal void EnterMap(int p1)
	{
		m_mapCtrl?.SwitchXiShuaiMap(p1);
	}

	internal void RefreshBattlePanel(TaiWuXiShuaiMainNodeViewData p1)
	{
		if (!(m_battlePanelCtrl == null))
		{
			m_battlePanelCtrl.Refresh(p1);
		}
	}

	public UIProcess GetShowUIProcess()
	{
		if (m_mainStateController == null)
		{
			return null;
		}
		if (null != m_changeController)
		{
			m_changeController.SetToUIStateExtra("BattleToDetail", p2: true);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show", p3: false, p4: true));
	}

	public UIProcess GetBattlePanelLayoutChangeProcess(bool p1)
	{
		if (m_changeController == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_changeController, p1 ? "DetailToBattle" : "BattleToDetail");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess GetCloseUIProcess(bool p1 = false)
	{
		if (m_mainStateController == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close", p1));
	}

	public UIProcess GetProgressDescUIProcess(bool p1)
	{
		return GetProgressDescUIProcess(m_progressDesc, p1);
	}

	public UIProcess GetToolProgressDescUIProcess(int p1, bool p2)
	{
		return p1 switch
		{
			0 => GetProgressDescUIProcess(m_toolProgressDesc1, p2), 
			1 => GetProgressDescUIProcess(m_toolProgressDesc2, p2), 
			_ => null, 
		};
	}

	private void InitSubControllers()
	{
		if (m_itemBuyGroupRoot != null)
		{
			m_itemBuyGroupCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiMainItemBuyGroupUIController>(m_itemBuyGroupRoot);
			if (m_itemBuyGroupCtrl != null)
			{
				m_itemBuyGroupCtrl.ActionOnToolSlotClick = OnToolSlotClick;
			}
		}
		if (m_battlePanel != null)
		{
			m_battlePanelCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiMainBattlePanelUIController>(m_battlePanel);
			if (m_battlePanelCtrl != null)
			{
				m_battlePanelCtrl.ActionOnCricketClick = OnMasterCricketClick;
			}
		}
		m_mapCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuXiShuaiMainMapLayer>(gameObject);
		if (m_mapCtrl != null)
		{
			TaiWuXiShuaiMainMapLayer mapCtrl = m_mapCtrl;
			mapCtrl.EventOnNodeClick = (Action<TaiWuXiShuaiMainNodeViewData>)Delegate.Combine(mapCtrl.EventOnNodeClick, new Action<TaiWuXiShuaiMainNodeViewData>(OnNodeClick));
		}
	}

	internal void RefreshMap(int p1, IReadOnlyList<TaiWuXiShuaiMainNodeViewData> p2, int p3)
	{
		m_mapCtrl?.RefreshMapObjects(p1, p2, p3);
	}

	private void RefreshMapToggleState(int p1)
	{
		List<int> unlockedMapIds = GetUnlockedMapIds(p1);
		bool p2 = unlockedMapIds.Count >= 2;
		if (m_mapToggleGroup != null)
		{
			m_mapToggleGroup.SetActiveSafely(p2);
		}
		RefreshMapToggleButton(unlockedMapIds, 0, m_map1Button, m_map1State, m_map1Text);
		RefreshMapToggleButton(unlockedMapIds, 1, m_map2Button, m_map2State, m_map2Text);
	}

	private void RefreshMapToggleButton(IReadOnlyList<int> p1, int p2, ButtonEx p3, CommonUIStateController p4, Text p5)
	{
		int num = ((p2 >= 0 && p2 < p1.Count) ? p1.get_Item(p2) : 0);
		if (p3 != null)
		{
			p3.interactable = num > 0 && num != m_mapId;
		}
		if (p5 != null)
		{
			p5.text = GetMapDisplayName(num);
		}
		if (p4 != null)
		{
			string p6 = ((num == m_mapId) ? "Select" : "Unselect");
			if (p4.GetUIStateDescByName(p6) != null)
			{
				p4.SetToUIStateExtra(p6);
			}
		}
	}

	private void RefreshFunctionButtons()
	{
		bool flag = TaiWuXiShuaiViewDataUtility.IsHandbookUnlocked(m_entryId);
		bool flag2 = TaiWuXiShuaiViewDataUtility.IsJarUnlocked(m_entryId);
		if (m_handbookButton != null)
		{
			m_handbookButton.gameObject.SetActiveSafely(flag);
		}
		if (m_jarButton != null)
		{
			m_jarButton.gameObject.SetActiveSafely(flag2);
		}
		if (m_handbookLockMark != null)
		{
			m_handbookLockMark.SetActiveSafely(!flag);
		}
		if (m_jarLockMark != null)
		{
			m_jarLockMark.SetActiveSafely(!flag2);
		}
		if (m_missionRedMark != null)
		{
			m_missionRedMark.SetActiveSafely(TaiWuXiShuaiMainUITask.HasMissionRewardCanReceive(m_entryId));
		}
		if (m_handbookRedMark != null)
		{
			m_handbookRedMark.SetActiveSafely(flag && TaiWuXiShuaiViewDataUtility.HasHandbookRewardCanReceive(m_entryId));
		}
	}

	private void RefreshCricketLuck(int p1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024Ige(p1);
		int num = configDataTaiWuXiShuaiEntryInfo?.CricketLuckMin ?? 0;
		int num2 = configDataTaiWuXiShuaiEntryInfo?.CricketLuckMax ?? 0;
		int num3 = taiWuXiShuaiEntryInfo?.CricketLuck ?? num;
		if (m_cricketLuckText != null)
		{
			m_cricketLuckText.text = ((num2 > num) ? $"{num3}/{num2}" : num3.ToString());
		}
		if (m_cricketLuckProgressBar != null)
		{
			m_cricketLuckProgressBar.fillAmount = ((num2 <= num) ? 0f : Mathf.Clamp01((float)(num3 - num) / (float)(num2 - num)));
		}
	}

	private void RefreshToolProgressDesc()
	{
		List<ConfigDataTaiWuXiShuaiToolInfo> toolConfigs = TaiWuXiShuaiViewDataUtility.GetToolConfigs();
		RefreshToolProgressDescText(toolConfigs, 0, m_toolProgressDesc1Text);
		RefreshToolProgressDescText(toolConfigs, 1, m_toolProgressDesc2Text);
	}

	private static void RefreshToolProgressDescText(IReadOnlyList<ConfigDataTaiWuXiShuaiToolInfo> p1, int p2, Text p3)
	{
		if (!(p3 == null))
		{
			ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ((p1 != null && p2 >= 0 && p2 < p1.Count) ? p1.get_Item(p2) : null);
			p3.text = ((configDataTaiWuXiShuaiToolInfo == null) ? string.Empty : configDataTaiWuXiShuaiToolInfo.ToolDesc);
		}
	}

	internal int GetVisibleMapIdByIndex(int p1)
	{
		List<int> unlockedMapIds = GetUnlockedMapIds(m_entryId);
		if (p1 < 0 || p1 >= unlockedMapIds.Count)
		{
			return 0;
		}
		return unlockedMapIds.get_Item(p1);
	}

	private List<int> GetUnlockedMapIds(int p1)
	{
		List<int> list = new List<int>();
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(p1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			return list;
		}
		foreach (int mapId in configDataTaiWuXiShuaiEntryInfo.MapIdList)
		{
			if (GameStaticVar.gamePlayer._0024Age(p1, mapId, out var _))
			{
				list.Add(mapId);
			}
		}
		return list;
	}

	private static string GetMapDisplayName(int p1)
	{
		if (p1 <= 0)
		{
			return string.Empty;
		}
		int linkageMapClientId = TaiWuXiShuaiViewDataUtility.GetLinkageMapClientId(p1);
		ConfigDataTaiWuLinkageMapClientInfo configDataTaiWuLinkageMapClientInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuLinkageMapClientInfo(linkageMapClientId);
		if (configDataTaiWuLinkageMapClientInfo != null && !string.IsNullOrEmpty(configDataTaiWuLinkageMapClientInfo.Name))
		{
			return configDataTaiWuLinkageMapClientInfo.Name;
		}
		return p1.ToString();
	}

	private void OnNodeClick(TaiWuXiShuaiMainNodeViewData p1)
	{
		ActionOnNodeClick?.Invoke(p1);
	}

	private void OnToolSlotClick(int p1)
	{
		ActionOnToolSlotClick?.Invoke(p1);
	}

	private void OnMasterCricketClick(TaiWuXiShuaiCricketInfo p1, GameObject p2)
	{
		ActionOnMasterCricketClick?.Invoke(p1, p2);
	}

	private static UIProcess GetProgressDescUIProcess(CommonUIStateController p1, bool p2)
	{
		if (p1 == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(p1, p2 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}
}
