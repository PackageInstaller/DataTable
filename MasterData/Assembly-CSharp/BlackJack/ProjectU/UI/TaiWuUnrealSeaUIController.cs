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
		SetProgressNotice(p1: false, string.Empty);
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

	public void SetBelongUITask(UITaskBase p1)
	{
		if (m_playerCurrencyCtrl != null)
		{
			m_playerCurrencyCtrl.m_belongTask = p1;
		}
	}

	public UIProcess GetShowUIProcess(bool p1)
	{
		if (m_mainStateController == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show", p3: false, p1));
	}

	public UIProcess GetCloseUIProcess(bool p1 = false)
	{
		if (m_mainStateController == null)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close", p1));
	}

	public void UpdateInfo(TaiWuUnrealSeaViewData p1)
	{
		m_viewData = p1;
		if (m_mapLayer != null)
		{
			m_mapLayer.SetViewData(p1);
		}
		if (m_starCtrl != null)
		{
			m_starCtrl.Show(p1?.SettingConfig);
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

	public bool SwitchMap(int p1)
	{
		int num;
		if (m_mapLayer != null)
		{
			num = (m_mapLayer.SwitchMap(p1) ? 1 : 0);
			if (num != 0)
			{
				m_mapLayer.SyncScrollContentSize();
				m_mapLayer.UpdateMapObject();
				UpdateMapToggleState();
				RefreshProgressNotice(p1);
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}

	public bool SelectBattleNode(TaiWuUnrealSeaNodeViewData p1)
	{
		if (m_mapLayer != null)
		{
			return m_mapLayer.SelectBattleNode(p1);
		}
		return false;
	}

	public bool SelectDialogNode(TaiWuUnrealSeaNodeViewData p1)
	{
		if (m_mapLayer != null)
		{
			return m_mapLayer.SelectDialogNode(p1);
		}
		return false;
	}

	public void OnBattleNodeClick(TaiWuUnrealSeaNodeViewData p1)
	{
		EventOnBattleNodeClick?.Invoke(p1);
	}

	public void OnDialogNodeClick(TaiWuUnrealSeaNodeViewData p1)
	{
		EventOnDialogNodeClick?.Invoke(p1);
	}

	public bool FocusNode(TaiWuUnrealSeaNodeViewData p1)
	{
		if (m_mapLayer != null)
		{
			return m_mapLayer.FocusNode(p1);
		}
		return false;
	}

	public bool ShowChapterInfo(TaiWuUnrealSeaNodeViewData p1)
	{
		if (m_mapLayer == null || !m_mapLayer.TryGetBattleNodeContext(p1, out var p2))
		{
			return false;
		}
		if (p1 == null || !p1.IsBattle || p2 == null)
		{
			return false;
		}
		if (m_chapterItemInfoCtrl == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuUnrealSea] ShowChapterInfo missing TaiWuBattleChapterItemInfoUIController.");
			return false;
		}
		if (!m_chapterItemInfoCtrl.AttachToChapterItem(p2))
		{
			return false;
		}
		m_chapterItemInfoCtrl.UpdateInfo(p1);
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

	public void PlaceRolesToNode(TaiWuUnrealSeaNodeViewData p1)
	{
		if (m_mapLayer != null)
		{
			m_mapLayer.PlaceRolesToNode(p1);
		}
	}

	public bool PlayRoleMove(TaiWuUnrealSeaNodeViewData p1, TaiWuUnrealSeaNodeViewData p2, Action p3)
	{
		if (m_mapLayer != null)
		{
			return m_mapLayer.PlayRoleMove(p1, p2, p3);
		}
		return false;
	}

	private void RefreshProgressNotice(int p1)
	{
		bool p2 = TaiWuUnrealSeaUIUtility.TryGetProgressNoticeTargetMapName(m_viewData, p1, out var p3);
		SetProgressNotice(p2, p3);
	}

	private void SetProgressNotice(bool p1, string p2)
	{
		if (m_notice != null)
		{
			m_notice.SetActiveSafely(p1);
		}
		m_noticeText.SetTextSafely(p1 ? string.Format(StringTableId.StringTableId_TaiWuXiShuaiSwitchMap.GetString(), p2) : string.Empty);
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
			bool p = false;
			ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ((m_viewData != null) ? m_viewData.SettingConfig : null);
			if (configDataUnrealSeaSetting != null && GameStaticVar.gamePlayer != null)
			{
				ConfigDataTaiWuXiShuaiEntryInfo configDataTaiWuXiShuaiEntryInfo = GameStaticVar.gamePlayer._0024ige(configDataUnrealSeaSetting.ActivityID);
				flag = configDataTaiWuXiShuaiEntryInfo != null && GameStaticVar.gamePlayer._0024age(configDataTaiWuXiShuaiEntryInfo.ID, out var _);
				p = flag && TaiWuXiShuaiMainUITask.HaveRedMark(configDataTaiWuXiShuaiEntryInfo.ID);
			}
			m_battleButton.gameObject.SetActiveSafely(flag);
			if (m_battleRedMark != null)
			{
				m_battleRedMark.SetActiveSafely(p);
			}
		}
	}

	public void UpdateMapToggleState()
	{
		int mapIdByIndex = GetMapIdByIndex(0);
		int mapIdByIndex2 = GetMapIdByIndex(1);
		int p = ((m_viewData != null) ? m_viewData.CurrentMapId : 0);
		RefreshMapToggleButton(mapIdByIndex, p, m_toggleMap1, m_toggleMap1Text);
		RefreshMapToggleButton(mapIdByIndex2, p, m_toggleMap2, m_toggleMap2Text);
	}

	private static void RefreshMapToggleButton(int p1, int p2, ButtonEx p3, Text p4)
	{
		SetMapButtonChooseState(p3, p2 == p1);
		if (p4 != null)
		{
			p4.text = GetMapDisplayName(p1);
		}
	}

	private static void SetMapButtonChooseState(ButtonEx p1, bool p2)
	{
		if (!(p1 == null))
		{
			TaiWuUnrealSeaUIUtility.SetState(p1.GetComponent<CommonUIStateController>(), p2 ? "Select" : "Unselect");
		}
	}

	private int GetMapIdByIndex(int p1)
	{
		if (m_viewData == null || m_viewData.ClientConfig == null || p1 < 0 || p1 >= m_viewData.ClientConfig.MapIds.Count)
		{
			return 0;
		}
		return m_viewData.ClientConfig.MapIds.get_Item(p1);
	}

	private static string GetMapDisplayName(int p1)
	{
		if (p1 <= 0)
		{
			return string.Empty;
		}
		ConfigDataTaiWuLinkageMapClientInfo configDataTaiWuLinkageMapClientInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuLinkageMapClientInfo(p1);
		if (configDataTaiWuLinkageMapClientInfo != null && !string.IsNullOrEmpty(configDataTaiWuLinkageMapClientInfo.Name))
		{
			return configDataTaiWuLinkageMapClientInfo.Name;
		}
		return p1.ToString();
	}

	private void OnInfoBattleButtonClick(TaiWuUnrealSeaNodeViewData p1, int p2)
	{
		EventOnBattleButtonClick?.Invoke(p1, p2);
	}
}
