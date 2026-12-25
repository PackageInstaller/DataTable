using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaRewardUIController : UIControllerBase
{
	public Action EventOnClose;

	public Action<ArenaRewardTabType> EventOnTabChanged;

	public Action<int, int> EventOnGetLevelReward;

	public Action<int> EventOnGetMissionReward;

	private readonly List<ConfigDataArenaSeasonLevelInfo> m_arenaSeasonLevelInfo = new List<ConfigDataArenaSeasonLevelInfo>();

	private readonly List<ArenaShiLunMissionUIData> m_shiLunMissions = new List<ArenaShiLunMissionUIData>();

	private readonly List<ArenaShiLunItemUIController> m_shiLunItemCtrls = new List<ArenaShiLunItemUIController>();

	private readonly List<ArenaRewardMapItemUIController> m_arenaRewardMaps = new List<ArenaRewardMapItemUIController>();

	private ArenaPlayerInfo m_arenaPlayerInfo;

	private ConfigDataArenaSeasonLevelInfo m_currentLevelInfo;

	private ArenaRewardTabType m_tabType;

	private int m_currentSelectMapId;

	private int m_currentLevel;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainUIState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_blackBGButton;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_closeButton;

	[AutoBind("./RewardToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_rewardToggle;

	[AutoBind("./RewardToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_rewardToggleState;

	[AutoBind("./ShiLunToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_shiLunToggle;

	[AutoBind("./ShiLunToggle", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_shiLunToggleState;

	[AutoBind("./ToggleBG2", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_toggleBG2;

	[AutoBind("./RewardToggle/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_rewardRedMark;

	[AutoBind("./ShiLunToggle/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_shiLunRedMark;

	[AutoBind("./BGs/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_explainButton;

	[AutoBind("./TopInfo/LevelIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_levelIcon;

	[AutoBind("./TopInfo/LevelIcon/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./TopInfo/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_expTextNum;

	[AutoBind("./TopInfo/Exp/ExpProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_expProgressBar;

	[AutoBind("./TopInfo/Time/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_leftTimetext;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected LoopVerticalScrollRect m_rewardItemScrollView;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected EasyObjectPool m_rewardItemPool;

	[AutoBind("./ShiLunScrollView", AutoBindAttribute.InitState.NotInit, false)]
	protected ScrollRect m_shiLunScrollView;

	[AutoBind("./ShiLunScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_shiLunContent;

	[AutoBind("./BGs/ResetGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_resetTimeText;

	[AutoBind("./Tips", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_tipsState;

	[AutoBind("./Tips/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_tipsBackButton;

	[AutoBind("./MapSelecteGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mapSelecteGroupUIState;

	[AutoBind("./MapSelecteGroup/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_mapSelecteGroupBlackBGButton;

	[AutoBind("./MapSelecteGroup/RewardListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_mapSelecteGroupContent;

	[AutoBind("./MapSelecteGroup/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_mapSelecteGroupConfirmButton;

	[AutoBind("./Prefab/ArenaRewardItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_arenaRewardItem;

	[AutoBind("./Prefab/MapSelectItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_mapSelectItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_blackBGButton", OnCloseButtonClickCallBack);
		SetButtonClickListener("m_closeButton", OnCloseButtonClickCallBack);
		SetButtonClickListener("m_rewardToggle", OnRewardToggleClick);
		SetButtonClickListener("m_shiLunToggle", OnShiLunToggleClick);
		SetButtonClickListener("m_explainButton", OnExplainButtonClick);
		SetButtonClickListener("m_tipsBackButton", OnTipsBackButtonClick);
		SetButtonClickListener("m_mapSelecteGroupBlackBGButton", OnMapSelecteGroupCloseButtonClickCallBack);
		SetButtonClickListener("m_mapSelecteGroupConfirmButton", OnMapSelecteGroupConfirmButtonClickCallBack);
		PrefabControllerCreater.CreateAllControllers(m_arenaRewardItem);
		m_rewardItemPool.EventOnPoolObjectCreated += OnItemPoolObjectCreated;
		m_rewardItemPool.CreatePools();
		m_mainUIState.SetActiveSafely(p2: false);
	}

	public override void Clear()
	{
		m_rewardItemPool.EventOnPoolObjectCreated -= OnItemPoolObjectCreated;
		foreach (ArenaRewardMapItemUIController arenaRewardMap in m_arenaRewardMaps)
		{
			arenaRewardMap.EventOnSelectMapCallBack -= EventOnSelectMapCallBack;
		}
		m_arenaRewardMaps.Clear();
		m_arenaSeasonLevelInfo.Clear();
		m_shiLunMissions.Clear();
		m_shiLunItemCtrls.Clear();
		EventOnClose = null;
		EventOnTabChanged = null;
		EventOnGetLevelReward = null;
		EventOnGetMissionReward = null;
		base.Clear();
	}

	public void ShowUI(ArenaPlayerInfo p1, ConfigDataArenaSeasonLevelInfo p2, List<ConfigDataArenaSeasonLevelInfo> p3, List<ArenaShiLunMissionUIData> p4, ArenaRewardTabType p5)
	{
		m_tabType = p5;
		RefreshData(p1, p2, p3, p4);
		m_shiLunScrollView.StopMovement();
		m_shiLunScrollView.verticalNormalizedPosition = 1f;
		m_mainUIState.SetToUIStateExtra("Show", p2: false, p3: false);
	}

	public void RefreshData(ArenaPlayerInfo p1, ConfigDataArenaSeasonLevelInfo p2, List<ConfigDataArenaSeasonLevelInfo> p3, List<ArenaShiLunMissionUIData> p4)
	{
		m_arenaPlayerInfo = p1;
		m_currentLevelInfo = p2;
		m_arenaSeasonLevelInfo.Clear();
		m_arenaSeasonLevelInfo.AddRange(p3);
		m_shiLunMissions.Clear();
		m_shiLunMissions.AddRange(p4);
		bool flag = m_shiLunMissions.Count > 0;
		m_rewardToggle.SetActiveSafely(flag);
		m_shiLunToggle.SetActiveSafely(flag);
		m_toggleBG2.SetActiveSafely(flag);
		if (!flag)
		{
			m_tabType = ArenaRewardTabType.Reward;
		}
		SetTab(m_tabType, p2: false);
		RefreshArenaReward();
		RefreshShiLunMissions();
		UpdateCountdown(GameStaticVar.gamePlayer._0024PUd());
	}

	public void CloseUI(Action p1)
	{
		m_mainUIState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			m_mainUIState.SetActiveSafely(p2: false);
			p1?.Invoke();
		});
	}

	public void RefreshArenaReward()
	{
		m_rewardItemScrollView.totalCount = m_arenaSeasonLevelInfo.Count;
		m_rewardItemScrollView.RefillCells();
		m_leftTimetext.text = ArenaHelper._0024Meb(m_arenaPlayerInfo.Season);
		if (m_currentLevelInfo != null)
		{
			m_levelIcon.sprite = AssetUtility.GetSprite(m_currentLevelInfo.Icon);
			m_levelText.text = ConfigDataUtils._0024Shb(m_currentLevelInfo.LevelTextStrKey);
			m_expTextNum.text = $"{m_arenaPlayerInfo.Exp}/{m_currentLevelInfo.Exp}";
			m_expProgressBar.fillAmount = ((m_currentLevelInfo.Exp > 0) ? ((float)m_arenaPlayerInfo.Exp * 1f / (float)m_currentLevelInfo.Exp) : 0f);
		}
	}

	public void RefreshShiLunMissions()
	{
		EnsureShiLunItemControllers();
		for (int i = 0; i < m_shiLunItemCtrls.Count; i++)
		{
			bool flag = i < m_shiLunMissions.Count;
			m_shiLunItemCtrls.get_Item(i).gameObject.SetActiveSafely(flag);
			if (flag)
			{
				m_shiLunItemCtrls.get_Item(i).UpdateView(m_shiLunMissions.get_Item(i));
			}
		}
	}

	public void UpdateCountdown(DateTime p1)
	{
		TimeSpan p2 = GameStaticVar.gamePlayer._0024fHD() - p1;
		if (GameStaticVar.gamePlayer._0024JHD())
		{
			p2 = TimeSpan.FromHours(2.0);
		}
		m_resetTimeText.SetTextSafely(FormatCountdown(p2, p2: false));
		foreach (ArenaShiLunItemUIController shiLunItemCtrl in m_shiLunItemCtrls)
		{
			shiLunItemCtrl.UpdateCountdown(p1);
		}
	}

	public void UpdateTabRedPoint(bool p1, bool p2)
	{
		m_rewardRedMark.SetActiveSafely(p1);
		m_shiLunRedMark.SetActiveSafely(p2);
	}

	public static string FormatCountdown(TimeSpan p1, bool p2)
	{
		if (p1.TotalSeconds <= 0.0)
		{
			return string.Empty;
		}
		string arg;
		if (p1.Days > 0)
		{
			arg = UIUtility.TimeSpanToStringJustDay(p1, p2: false);
		}
		else
		{
			arg = ((p1.Hours >= 1) ? UIUtility.TimeSpanToStringJustHour(p1, p2: false) : UIUtility.TimeSpanToStringJustMinu(p1));
		}
		return string.Format((p2 ? StringTableId.StringTableId_CommonUnlockTimeTip : StringTableId.StringTableId_CommonEndTimeTip).GetString(), arg);
	}

	private void EnsureShiLunItemControllers()
	{
		if (m_shiLunItemCtrls.Count > 0)
		{
			return;
		}
		if (m_shiLunMissions.Count > m_shiLunContent.childCount && m_shiLunContent.childCount > 0)
		{
			GameObject p = m_shiLunContent.GetChild(0).gameObject;
			while (m_shiLunContent.childCount < m_shiLunMissions.Count)
			{
				GameObjectInstanteUtil.Instantiate(p, m_shiLunContent);
			}
		}
		for (int i = 0; i < m_shiLunContent.childCount; i++)
		{
			ArenaShiLunItemUIController arenaShiLunItemUIController = GameObjectUtility.AddControllerToGameObject<ArenaShiLunItemUIController>(m_shiLunContent.GetChild(i).gameObject);
			arenaShiLunItemUIController.EventOnGetReward = OnShiLunMissionReward;
			m_shiLunItemCtrls.Add(arenaShiLunItemUIController);
		}
	}

	private void SetTab(ArenaRewardTabType p1, bool p2)
	{
		m_tabType = p1;
		bool flag = p1 == ArenaRewardTabType.Reward;
		m_rewardToggleState.SetToUIStateExtra(flag ? "Select" : "Unselect");
		bool activeSelf = m_shiLunToggleState.gameObject.activeSelf;
		m_shiLunToggleState.SetToUIStateExtra(flag ? "Unselect" : "Select");
		m_shiLunToggleState.SetActiveSafely(activeSelf);
		if (p2)
		{
			EventOnTabChanged?.Invoke(p1);
		}
	}

	private void OnRewardToggleClick(UIControllerBase p1)
	{
		SetTab(ArenaRewardTabType.Reward, p2: true);
	}

	private void OnShiLunToggleClick(UIControllerBase p1)
	{
		SetTab(ArenaRewardTabType.ShiLun, p2: true);
	}

	private void OnExplainButtonClick(UIControllerBase p1)
	{
		m_tipsState.SetActiveSafely(p2: true);
		m_tipsState.SetToUIStateExtra("Show");
	}

	private void OnTipsBackButtonClick(UIControllerBase p1)
	{
		m_tipsState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			m_tipsState.SetActiveSafely(p2: false);
		});
	}

	private void OnItemPoolObjectCreated(string p1, GameObject p2)
	{
		ArenaRewardItemUIController component = p2.GetComponent<ArenaRewardItemUIController>();
		component.Init();
		component.RegisterItemNeedFillEvent(OnRankItemNeedFill);
		component.EventOnGetReward = OnReceiveReward;
	}

	private void OnRankItemNeedFill(UIControllerBase p1)
	{
		ArenaRewardItemUIController arenaRewardItemUIController = p1 as ArenaRewardItemUIController;
		if (arenaRewardItemUIController == null)
		{
			return;
		}
		int itemIndex = arenaRewardItemUIController.ScrollItemCtrl.ItemIndex;
		if (itemIndex >= m_arenaSeasonLevelInfo.Count)
		{
			Debug.LogError("[arena] reward index out of range exception");
			return;
		}
		ConfigDataArenaSeasonLevelInfo configDataArenaSeasonLevelInfo = m_arenaSeasonLevelInfo.get_Item(itemIndex);
		ArenaRewardItemUIController.GetAwardState p2;
		if (m_arenaPlayerInfo.RewardReceivedLevel.Contains(configDataArenaSeasonLevelInfo.Level))
		{
			p2 = ArenaRewardItemUIController.GetAwardState.Received;
		}
		else
		{
			int receivedAwardLevel = 1;
			m_arenaPlayerInfo.RewardReceivedLevel.ForEach((int num) =>
			{
				if (num > receivedAwardLevel)
				{
					receivedAwardLevel = num;
				}
			});
			p2 = ((receivedAwardLevel + 1 == configDataArenaSeasonLevelInfo.Level && configDataArenaSeasonLevelInfo.Level <= m_arenaPlayerInfo.Level) ? ArenaRewardItemUIController.GetAwardState.CanGetAward : ArenaRewardItemUIController.GetAwardState.CannotGetAward);
		}
		arenaRewardItemUIController.UpdateView(configDataArenaSeasonLevelInfo, p2);
	}

	private void OnReceiveReward(ConfigDataArenaSeasonLevelInfo p1)
	{
		m_currentLevel = p1.Level;
		if (p1.HasMapReward && m_arenaPlayerInfo.NextLevelRewardBattleMapIds.Count > 0)
		{
			m_mapSelecteGroupUIState.SetToUIStateExtra("Show");
			int num = 0;
			foreach (int nextLevelRewardBattleMapId in m_arenaPlayerInfo.NextLevelRewardBattleMapIds)
			{
				ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(nextLevelRewardBattleMapId);
				if (configDataArenaBattleInfo != null)
				{
					ArenaRewardMapItemUIController arenaRewardMapItemUIController;
					if (m_arenaRewardMaps.Count > num)
					{
						arenaRewardMapItemUIController = m_arenaRewardMaps.get_Item(num);
					}
					else
					{
						arenaRewardMapItemUIController = GameObjectUtility.AddControllerToGameObject<ArenaRewardMapItemUIController>(GameObjectInstanteUtil.Instantiate(m_mapSelectItem, m_mapSelecteGroupContent));
						arenaRewardMapItemUIController.EventOnSelectMapCallBack += EventOnSelectMapCallBack;
						m_arenaRewardMaps.Add(arenaRewardMapItemUIController);
					}
					arenaRewardMapItemUIController.UpdateInfo(configDataArenaBattleInfo, num == 0);
					if (num == 0)
					{
						m_currentSelectMapId = configDataArenaBattleInfo.ID;
					}
					m_arenaRewardMaps.get_Item(num++).SetActiveSafely(p2: true);
				}
			}
			while (num < m_arenaRewardMaps.Count)
			{
				m_arenaRewardMaps.get_Item(num++).SetActiveSafely(p2: false);
			}
		}
		else
		{
			EventOnGetLevelReward?.Invoke(m_currentLevel, 0);
		}
	}

	private void OnCloseButtonClickCallBack(UIControllerBase p1)
	{
		EventOnClose?.Invoke();
	}

	private void OnMapSelecteGroupCloseButtonClickCallBack(UIControllerBase p1)
	{
		m_mapSelecteGroupUIState.SetToUIStateExtra("Close");
	}

	private void OnMapSelecteGroupConfirmButtonClickCallBack(UIControllerBase p1)
	{
		m_mapSelecteGroupUIState.SetToUIStateExtra("Close");
		EventOnGetLevelReward?.Invoke(m_currentLevel, m_currentSelectMapId);
	}

	private void EventOnSelectMapCallBack(int p1)
	{
		m_currentSelectMapId = p1;
	}

	private void OnShiLunMissionReward(int p1)
	{
		EventOnGetMissionReward?.Invoke(p1);
	}
}
