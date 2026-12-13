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

	internal void RefreshView(int _1, int _1, IReadOnlyList<TaiWuXiShuaiMainNodeViewData> _1, int _1)
	{
		m_entryId = _1;
		m_mapId = _1;
		RefreshMapToggleState(_1);
		RefreshFunctionButtons();
		RefreshCricketLuck(_1);
		RefreshToolProgressDesc();
		m_itemBuyGroupCtrl?.Refresh(_1);
		RefreshMap(_1, _1, _1);
	}

	internal void EnterMap(int _1)
	{
		m_mapCtrl?.SwitchXiShuaiMap(_1);
	}

	internal void RefreshBattlePanel(TaiWuXiShuaiMainNodeViewData _1)
	{
		if (!(m_battlePanelCtrl == null))
		{
			m_battlePanelCtrl.Refresh(_1);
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
			m_changeController.SetToUIStateExtra("BattleToDetail", true);
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show", false, true));
	}

	public UIProcess GetBattlePanelLayoutChangeProcess(bool _1)
	{
		if (m_changeController == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_changeController, _1 ? "DetailToBattle" : "BattleToDetail");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public UIProcess GetCloseUIProcess(bool _1 = false)
	{
		if (m_mainStateController == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close", _1));
	}

	public UIProcess GetProgressDescUIProcess(bool _1)
	{
		return GetProgressDescUIProcess(m_progressDesc, _1);
	}

	public UIProcess GetToolProgressDescUIProcess(int _1, bool _1)
	{
		return _1 switch
		{
			0 => GetProgressDescUIProcess(m_toolProgressDesc1, _1), 
			1 => GetProgressDescUIProcess(m_toolProgressDesc2, _1), 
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

	internal void RefreshMap(int _1, IReadOnlyList<TaiWuXiShuaiMainNodeViewData> _1, int _1)
	{
		m_mapCtrl?.RefreshMapObjects(_1, _1, _1);
	}

	private void RefreshMapToggleState(int _1)
	{
		List<int> unlockedMapIds = GetUnlockedMapIds(_1);
		bool flag = unlockedMapIds.Count >= 2;
		if (m_mapToggleGroup != null)
		{
			m_mapToggleGroup.SetActiveSafely(flag);
		}
		RefreshMapToggleButton(unlockedMapIds, 0, m_map1Button, m_map1State, m_map1Text);
		RefreshMapToggleButton(unlockedMapIds, 1, m_map2Button, m_map2State, m_map2Text);
	}

	private void RefreshMapToggleButton(IReadOnlyList<int> _1, int _1, ButtonEx _1, CommonUIStateController _1, Text _1)
	{
		int num = ((_1 >= 0 && _1 < _1.Count) ? _1.get_Item(_1) : 0);
		if (_1 != null)
		{
			_1.interactable = num > 0 && num != m_mapId;
		}
		if (_1 != null)
		{
			_1.text = GetMapDisplayName(num);
		}
		if (_1 != null)
		{
			string text = ((num == m_mapId) ? "Select" : "Unselect");
			if (_1.GetUIStateDescByName(text) != null)
			{
				_1.SetToUIStateExtra(text);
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

	private void RefreshCricketLuck(int _1)
	{
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		TaiWuXiShuaiEntryInfo taiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024afe(_1);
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

	private static void RefreshToolProgressDescText(IReadOnlyList<ConfigDataTaiWuXiShuaiToolInfo> _1, int _1, Text _1)
	{
		if (!(_1 == null))
		{
			ConfigDataTaiWuXiShuaiToolInfo configDataTaiWuXiShuaiToolInfo = ((_1 != null && _1 >= 0 && _1 < _1.Count) ? _1.get_Item(_1) : null);
			_1.text = ((configDataTaiWuXiShuaiToolInfo == null) ? string.Empty : configDataTaiWuXiShuaiToolInfo.ToolDesc);
		}
	}

	internal int GetVisibleMapIdByIndex(int _1)
	{
		List<int> unlockedMapIds = GetUnlockedMapIds(m_entryId);
		if (_1 < 0 || _1 >= unlockedMapIds.Count)
		{
			return 0;
		}
		return unlockedMapIds.get_Item(_1);
	}

	private List<int> GetUnlockedMapIds(int _1)
	{
		List<int> list = new List<int>();
		ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiEntryInfo(_1);
		if (configDataTaiWuXiShuaiEntryInfo == null)
		{
			return list;
		}
		foreach (int mapId in configDataTaiWuXiShuaiEntryInfo.MapIdList)
		{
			if (GameStaticVar.gamePlayer._0024sEe(_1, mapId, out var _))
			{
				list.Add(mapId);
			}
		}
		return list;
	}

	private static string GetMapDisplayName(int _1)
	{
		if (_1 <= 0)
		{
			return string.Empty;
		}
		int linkageMapClientId = TaiWuXiShuaiViewDataUtility.GetLinkageMapClientId(_1);
		ConfigDataTaiWuLinkageMapClientInfo configDataTaiWuLinkageMapClientInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuLinkageMapClientInfo(linkageMapClientId);
		if (configDataTaiWuLinkageMapClientInfo != null && !string.IsNullOrEmpty(configDataTaiWuLinkageMapClientInfo.Name))
		{
			return configDataTaiWuLinkageMapClientInfo.Name;
		}
		return _1.ToString();
	}

	private void OnNodeClick(TaiWuXiShuaiMainNodeViewData _1)
	{
		ActionOnNodeClick?.Invoke(_1);
	}

	private void OnToolSlotClick(int _1)
	{
		ActionOnToolSlotClick?.Invoke(_1);
	}

	private void OnMasterCricketClick(TaiWuXiShuaiCricketInfo _1, GameObject _1)
	{
		ActionOnMasterCricketClick?.Invoke(_1, _1);
	}

	private static UIProcess GetProgressDescUIProcess(CommonUIStateController _1, bool _1)
	{
		if (_1 == null)
		{
			return null;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(_1, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}
}
