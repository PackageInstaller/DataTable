using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TaiWuUnrealSeaUIController : UIControllerBase
{
	public Action<TaiWuUnrealSeaNodeViewData> EventOnBattleNodeClick;

	public Action<TaiWuUnrealSeaNodeViewData> EventOnDialogNodeClick;

	public Action<TaiWuUnrealSeaNodeViewData, int> EventOnBattleButtonClick;

	private const string StateShow = "Show";

	private const string StateClose = "Close";

	private const string StateUnselect = "Unselect";

	private const string StateSelect = "Select";

	private TaiWuUnrealSeaMapLayer m_mapLayer;

	private TaiWuBattleChapterItemInfoUIController m_chapterItemInfoCtrl;

	private PlayerCurrencyUIController m_playerCurrencyCtrl;

	private UnRealSeaStarBonusUICtrl m_starCtrl;

	private TaiWuUnrealSeaViewData m_viewData;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/BattleButton/Root", AutoBindAttribute.InitState.Inactive, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./Root/BattleButton/Root/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_battleRedMark;

	[AutoBind("./Root/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shopButton;

	[AutoBind("./Root/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	[AutoBind("./Root/RewardGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_rewardGroup;

	[AutoBind("./Root/ToggleGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toggleMap1;

	[AutoBind("./Root/ToggleGroup/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toggleMap2;

	[AutoBind("./Root/ToggleGroup/Item1/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_toggleMap1Text;

	[AutoBind("./Root/ToggleGroup/Item2/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_toggleMap2Text;

	[AutoBind("./Root/ChapterItemInfoGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_chapterItemInfoGroup;

	[AutoBind("./Root/Notic", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_notice;

	[AutoBind("./Root/Notic/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_noticeText;

	public TaiWuMapLayerBase MapLayer => m_mapLayer;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mapLayer = GameObjectUtility.AddControllerToGameObject<TaiWuUnrealSeaMapLayer>(gameObject);
		if (m_mapLayer == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] UIController missing TaiWuUnrealSeaMapLayer on prefab root.");
		}
		else
		{
			TaiWuUnrealSeaMapLayer mapLayer = m_mapLayer;
			mapLayer.EventOnBattleNodeClick = (Action<TaiWuUnrealSeaNodeViewData>)Delegate.Combine(mapLayer.EventOnBattleNodeClick, new Action<TaiWuUnrealSeaNodeViewData>(OnBattleNodeClick));
			TaiWuUnrealSeaMapLayer mapLayer2 = m_mapLayer;
			mapLayer2.EventOnDialogNodeClick = (Action<TaiWuUnrealSeaNodeViewData>)Delegate.Combine(mapLayer2.EventOnDialogNodeClick, new Action<TaiWuUnrealSeaNodeViewData>(OnDialogNodeClick));
		}
		InitPlayerCurrency();
		if (m_rewardGroup != null)
		{
			m_starCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaStarBonusUICtrl>(m_rewardGroup);
		}
		if (m_chapterItemInfoGroup == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] UIController missing ChapterItemInfoGroup bind node.");
		}
		else
		{
			m_chapterItemInfoCtrl = GameObjectUtility.AddControllerToGameObject<TaiWuBattleChapterItemInfoUIController>(m_chapterItemInfoGroup);
			if (m_chapterItemInfoCtrl == null)
			{
				TaiWuUnrealSeaUIUtility.DebugLogError("TaiWuUnrealSeaUIController missing TaiWuBattleChapterItemInfoUIController on ChapterItemInfoGroup.");
			}
		}
		if (m_chapterItemInfoCtrl != null)
		{
			TaiWuBattleChapterItemInfoUIController chapterItemInfoCtrl = m_chapterItemInfoCtrl;
			chapterItemInfoCtrl.EventOnBattleButtonClick = (Action<TaiWuUnrealSeaNodeViewData, int>)Delegate.Combine(chapterItemInfoCtrl.EventOnBattleButtonClick, new Action<TaiWuUnrealSeaNodeViewData, int>(OnInfoBattleButtonClick));
			TaiWuBattleChapterItemInfoUIController chapterItemInfoCtrl2 = m_chapterItemInfoCtrl;
			chapterItemInfoCtrl2.EventOnCloseClick = (Action)Delegate.Combine(chapterItemInfoCtrl2.EventOnCloseClick, new Action(CloseChapterInfo));
		}
		SetProgressNotice(_1: false, string.Empty);
	}

	public override void Clear()
	{
		if (m_chapterItemInfoCtrl != null)
		{
			TaiWuBattleChapterItemInfoUIController chapterItemInfoCtrl = m_chapterItemInfoCtrl;
			chapterItemInfoCtrl.EventOnBattleButtonClick = (Action<TaiWuUnrealSeaNodeViewData, int>)Delegate.Remove(chapterItemInfoCtrl.EventOnBattleButtonClick, new Action<TaiWuUnrealSeaNodeViewData, int>(OnInfoBattleButtonClick));
			TaiWuBattleChapterItemInfoUIController chapterItemInfoCtrl2 = m_chapterItemInfoCtrl;
			chapterItemInfoCtrl2.EventOnCloseClick = (Action)Delegate.Remove(chapterItemInfoCtrl2.EventOnCloseClick, new Action(CloseChapterInfo));
		}
		if (m_mapLayer != null)
		{
			TaiWuUnrealSeaMapLayer mapLayer = m_mapLayer;
			mapLayer.EventOnBattleNodeClick = (Action<TaiWuUnrealSeaNodeViewData>)Delegate.Remove(mapLayer.EventOnBattleNodeClick, new Action<TaiWuUnrealSeaNodeViewData>(OnBattleNodeClick));
			TaiWuUnrealSeaMapLayer mapLayer2 = m_mapLayer;
			mapLayer2.EventOnDialogNodeClick = (Action<TaiWuUnrealSeaNodeViewData>)Delegate.Remove(mapLayer2.EventOnDialogNodeClick, new Action<TaiWuUnrealSeaNodeViewData>(OnDialogNodeClick));
			m_mapLayer.ClearMap();
		}
		if (m_playerCurrencyCtrl != null)
		{
			m_playerCurrencyCtrl.Clear();
		}
		base.Clear();
	}

	public void SetBelongUITask(UITaskBase _1)
	{
		if (m_playerCurrencyCtrl != null)
		{
			m_playerCurrencyCtrl.m_belongTask = _1;
		}
	}

	public UIProcess GetShowUIProcess(bool _1)
	{
		if (m_mainStateController == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show", _1: false, _1));
	}

	public UIProcess GetCloseUIProcess(bool _1 = false)
	{
		if (m_mainStateController == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close", _1));
	}

	public void UpdateInfo(TaiWuUnrealSeaViewData _1)
	{
		m_viewData = _1;
		if (m_mapLayer != null)
		{
			m_mapLayer.SetViewData(_1);
		}
		if (m_starCtrl != null)
		{
			m_starCtrl.Show(_1?.SettingConfig);
		}
		UpdateMapToggleState();
		RefreshBattleButtonVisible();
	}

	public void RefreshMapEffects()
	{
		if (m_mapLayer != null)
		{
			m_mapLayer.RefreshMapEffects();
		}
	}

	public bool SwitchMap(int _1)
	{
		int num;
		if (m_mapLayer != null)
		{
			num = (m_mapLayer.SwitchMap(_1) ? 1 : 0);
			if (num != 0)
			{
				m_mapLayer.SyncScrollContentSize();
				m_mapLayer.UpdateMapObject();
				UpdateMapToggleState();
				RefreshProgressNotice(_1);
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}

	public bool SelectBattleNode(TaiWuUnrealSeaNodeViewData _1)
	{
		if (m_mapLayer != null)
		{
			return m_mapLayer.SelectBattleNode(_1);
		}
		return false;
	}

	public bool SelectDialogNode(TaiWuUnrealSeaNodeViewData _1)
	{
		if (m_mapLayer != null)
		{
			return m_mapLayer.SelectDialogNode(_1);
		}
		return false;
	}

	public void OnBattleNodeClick(TaiWuUnrealSeaNodeViewData _1)
	{
		EventOnBattleNodeClick?.Invoke(_1);
	}

	public void OnDialogNodeClick(TaiWuUnrealSeaNodeViewData _1)
	{
		EventOnDialogNodeClick?.Invoke(_1);
	}

	public bool FocusNode(TaiWuUnrealSeaNodeViewData _1)
	{
		if (m_mapLayer != null)
		{
			return m_mapLayer.FocusNode(_1);
		}
		return false;
	}

	public bool ShowChapterInfo(TaiWuUnrealSeaNodeViewData _1)
	{
		if (m_mapLayer == null || !m_mapLayer.TryGetBattleNodeContext(_1, out var _2))
		{
			return false;
		}
		if (_1 == null || !_1.IsBattle || _2 == null)
		{
			return false;
		}
		if (m_chapterItemInfoCtrl == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] ShowChapterInfo missing TaiWuBattleChapterItemInfoUIController.");
			return false;
		}
		if (!m_chapterItemInfoCtrl.AttachToChapterItem(_2))
		{
			return false;
		}
		m_chapterItemInfoCtrl.UpdateInfo(_1);
		m_chapterItemInfoCtrl.PlayShow();
		return true;
	}

	public void CloseChapterInfo()
	{
		if (m_chapterItemInfoCtrl != null)
		{
			m_chapterItemInfoCtrl.PlayHide();
		}
	}

	public void PlaceRolesToNode(TaiWuUnrealSeaNodeViewData _1)
	{
		if (m_mapLayer != null)
		{
			m_mapLayer.PlaceRolesToNode(_1);
		}
	}

	public bool PlayRoleMove(TaiWuUnrealSeaNodeViewData _1, TaiWuUnrealSeaNodeViewData _1, Action _1)
	{
		if (m_mapLayer != null)
		{
			return m_mapLayer.PlayRoleMove(_1, _1, _1);
		}
		return false;
	}

	private void RefreshProgressNotice(int _1)
	{
		bool flag = TaiWuUnrealSeaUIUtility.TryGetProgressNoticeTargetMapName(m_viewData, _1, out var _2);
		SetProgressNotice(flag, _2);
	}

	private void SetProgressNotice(bool _1, string _1)
	{
		if (m_notice != null)
		{
			m_notice.SetActiveSafely(_1);
		}
		m_noticeText.SetTextSafely(_1 ? string.Format(StringTableId.StringTableId_TaiWuXiShuaiSwitchMap.GetString(), _1) : string.Empty);
	}

	private void InitPlayerCurrency()
	{
		if (!(m_playerCurrency == null))
		{
			m_playerCurrencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_playerCurrency);
			if (!(m_playerCurrencyCtrl == null))
			{
				m_playerCurrencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
			}
		}
	}

	private void RefreshBattleButtonVisible()
	{
		if (!(m_battleButton == null))
		{
			bool flag = false;
			bool flag2 = false;
			ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ((m_viewData != null) ? m_viewData.SettingConfig : null);
			if (configDataUnrealSeaSetting != null && GameStaticVar.gamePlayer != null)
			{
				ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024BZD(configDataUnrealSeaSetting.ActivityID);
				flag = configDataTaiWuXiShuaiEntryInfo != null && GameStaticVar.gamePlayer._0024TzD(configDataTaiWuXiShuaiEntryInfo.ID, out var _);
				flag2 = flag && TaiWuXiShuaiMainUITask.HaveRedMark(configDataTaiWuXiShuaiEntryInfo.ID);
			}
			m_battleButton.gameObject.SetActiveSafely(flag);
			if (m_battleRedMark != null)
			{
				m_battleRedMark.SetActiveSafely(flag2);
			}
		}
	}

	public void UpdateMapToggleState()
	{
		int mapIdByIndex = GetMapIdByIndex(0);
		int mapIdByIndex2 = GetMapIdByIndex(1);
		int num = ((m_viewData != null) ? m_viewData.CurrentMapId : 0);
		RefreshMapToggleButton(mapIdByIndex, num, m_toggleMap1, m_toggleMap1Text);
		RefreshMapToggleButton(mapIdByIndex2, num, m_toggleMap2, m_toggleMap2Text);
	}

	private static void RefreshMapToggleButton(int _1, int _1, ButtonEx _1, Text _1)
	{
		SetMapButtonChooseState(_1, _1 == _1);
		if (_1 != null)
		{
			_1.text = GetMapDisplayName(_1);
		}
	}

	private static void SetMapButtonChooseState(ButtonEx _1, bool _1)
	{
		if (!(_1 == null))
		{
			TaiWuUnrealSeaUIUtility.SetState(_1.GetComponent<CommonUIStateController>(), _1 ? "Select" : "Unselect");
		}
	}

	private int GetMapIdByIndex(int _1)
	{
		if (m_viewData == null || m_viewData.ClientConfig == null || _1 < 0 || _1 >= m_viewData.ClientConfig.MapIds.Count)
		{
			return 0;
		}
		return m_viewData.ClientConfig.MapIds.get_Item(_1);
	}

	private static string GetMapDisplayName(int _1)
	{
		if (_1 <= 0)
		{
			return string.Empty;
		}
		ConfigDataTaiWuLinkageMapClientInfo configDataTaiWuLinkageMapClientInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuLinkageMapClientInfo(_1);
		if (configDataTaiWuLinkageMapClientInfo != null && !string.IsNullOrEmpty(configDataTaiWuLinkageMapClientInfo.Name))
		{
			return configDataTaiWuLinkageMapClientInfo.Name;
		}
		return _1.ToString();
	}

	private void OnInfoBattleButtonClick(TaiWuUnrealSeaNodeViewData _1, int _1)
	{
		EventOnBattleButtonClick?.Invoke(_1, _1);
	}
}
