using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameMissionUICtrl : UIControllerBase
{
	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/DoorWithoutTearsMissionPanel.prefab";

	private IEnumerator m_doWeeklyTimeUpdate;

	public List<FlopGameMissionTabBarGroup> m_tabBarGroups;

	public List<ConfigDataMissionInfo> m_missionCfgs;

	private string m_format1;

	private string m_format2;

	private string m_format3;

	private string m_format4;

	private string m_format5;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleGroupStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBlackBG;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_loopScrollRect;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_layout;

	[AutoBind("./Detail/ListScrollView/Viewport/Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_RootOfPrefabs;

	[AutoBind("./Detail/ListScrollView/Viewport/Prefab/MissionItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemPrefab;

	[AutoBind("./Detail/TitleGroup/LimitedTimeTips/TimeGorup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtWeeklyRemainTime;

	[AutoBind("./Detail/TitleGroup/LimitedTimeTips/TipsText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtWeeklyRefreshTips;

	[AutoBind("./Detail/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_hightlightTabsRoot;

	[AutoBind("./Detail/RightButtonGrey", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_darkTabsRoot;

	public ProjectUPlayerContext PlayerContext
	{
		get
		{
			if (GameManager.Instance == null)
			{
				return null;
			}
			return GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		}
	}

	public string FormatOfWeeklyRefreshTips
	{
		get
		{
			if (string.IsNullOrEmpty(m_format1))
			{
				m_format1 = ConfigDataUtils._0024thb(StringTableId.StringTableId_TearlessGateMissionTip1);
			}
			return m_format1;
		}
	}

	public string FormatOfDayHourMinute
	{
		get
		{
			if (string.IsNullOrEmpty(m_format2))
			{
				m_format2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Format_DayHourMinute);
			}
			return m_format2;
		}
	}

	public string FormatOfHourMinute
	{
		get
		{
			if (string.IsNullOrEmpty(m_format3))
			{
				m_format3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Format_HourMinute);
			}
			return m_format3;
		}
	}

	public string FormatOfMinute
	{
		get
		{
			if (string.IsNullOrEmpty(m_format4))
			{
				m_format4 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Format_Minute);
			}
			return m_format4;
		}
	}

	public string FormatOfDayHour
	{
		get
		{
			if (string.IsNullOrEmpty(m_format5))
			{
				m_format5 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Format_DayHour);
			}
			return m_format5;
		}
	}

	public event Action<int, int> EventOnMissionCompletedConfirmResp;

	public event Action<FlopGameMissionTabBarGroup> EventOnDarkTabBarClicked;

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[FlopGameMissionUICtrl] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[FlopGameMissionUICtrl] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[FlopGameMissionUICtrl] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[FlopGameMissionUICtrl] {p1}");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitViews();
	}

	public override void Clear()
	{
		base.Clear();
	}

	private void InitViews()
	{
		SetWeeklyRefreshTipsRaw(string.Empty);
		SetWeeklyRemainTimeRaw("--");
		m_tabBarGroups = new List<FlopGameMissionTabBarGroup>(3);
		for (int i = 0; i < m_hightlightTabsRoot.childCount; i++)
		{
			Transform child = m_hightlightTabsRoot.GetChild(i);
			if (!child.name.StartsWith("Mission_"))
			{
				continue;
			}
			try
			{
				string text = child.name.Split('_')[1];
				if (int.TryParse(text, out var result))
				{
					Transform transform = m_darkTabsRoot.Find("MissionGrey_" + text);
					if ((bool)transform && result >= 0 && result < 1)
					{
						FlopGameMissionTabBarGroup flopGameMissionTabBarGroup = new FlopGameMissionTabBarGroup((FlopGameMissionTab)result, child.gameObject, transform.gameObject);
						flopGameMissionTabBarGroup.SetDarkBarClick(OnDarkTabBarClicked);
						m_tabBarGroups.Add(flopGameMissionTabBarGroup);
					}
				}
			}
			catch (Exception ex)
			{
				LogError(ex.Message);
			}
		}
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_missionItemPrefab);
		GameObjectUtility.AddControllerToGameObject<FlopGameMissionCard>(m_missionItemPrefab);
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_RootOfPrefabs.SetActiveSafely(p2: false);
		m_missionItemPrefab.SetActiveSafely(p2: true);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (p1 == "MissionItemPool")
		{
			ScrollItemBaseUIController component = p2.GetComponent<ScrollItemBaseUIController>();
			FlopGameMissionCard component2 = p2.GetComponent<FlopGameMissionCard>();
			bool p3 = false;
			component.Init(component2, p3);
			component.EventOnUIItemNeedFill = OnMissionCardNeedFill;
		}
	}

	private void OnMissionCardNeedFill(UIControllerBase p1)
	{
		FlopGameMissionCard flopGameMissionCard = p1 as FlopGameMissionCard;
		flopGameMissionCard.Initlize("FlopGameMissionCard", p2: true);
		int itemIndex = p1.gameObject.GetComponent<ScrollItemBaseUIController>().ItemIndex;
		if (m_missionCfgs.IsIndexValid(itemIndex))
		{
			ConfigDataMissionInfo configDataMissionInfo = m_missionCfgs.get_Item(itemIndex);
			flopGameMissionCard.Inflate(configDataMissionInfo.ID);
			flopGameMissionCard.SetGetRewardButtonClickListener(OnMissionCardGetRewardBtnClicked);
		}
		else
		{
			LogError("Can't inflate missionCard at index " + itemIndex);
			flopGameMissionCard.SetGetRewardButtonClickListener(null);
		}
	}

	private void OnMissionCardGetRewardBtnClicked(UIControllerBase p1)
	{
		FlopGameMissionCard flopGameMissionCard = p1 as FlopGameMissionCard;
		int missionId = flopGameMissionCard.MissionConfigId;
		if (missionId <= 0)
		{
			LogError("Can't click getRewardBtn! missionId " + missionId);
			return;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = PlayerContext.GamePlayer._0024oyD(missionId);
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			if (iLBGamePlayerProcessingMissionBase._0024ije())
			{
				if (PlayerContext.GamePlayer._0024pYD(iLBGamePlayerProcessingMissionBase))
				{
					MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), () =>
					{
						MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = new MissionCompletedConfirmReqNetTask(missionId);
						missionCompletedConfirmReqNetTask2.EventOnStop += OnMissionCompletedConfirmResp;
						missionCompletedConfirmReqNetTask2.Start();
					}, null);
				}
				else
				{
					MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(missionId);
					missionCompletedConfirmReqNetTask.EventOnStop += OnMissionCompletedConfirmResp;
					missionCompletedConfirmReqNetTask.Start();
				}
			}
			else
			{
				TipWindowUITask.ShowTipWindow(4605, TipWindowUITask.TipType.Normal);
			}
		}
		else if (!PlayerContext.GamePlayer._0024tyD(missionId))
		{
			TipWindowUITask.ShowTipWindow(4605, TipWindowUITask.TipType.Normal);
		}
	}

	private void OnMissionCompletedConfirmResp(Task p1)
	{
		if (!(p1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask == null");
			return;
		}
		if (missionCompletedConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask.IsNetworkError");
			return;
		}
		if (missionCompletedConfirmReqNetTask.Result == 0)
		{
			if (!missionCompletedConfirmReqNetTask.Rewards.IsNullOrEmpty())
			{
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask.Rewards);
			}
			else if (GameStaticVar.gamePlayer._0024pYD(missionCompletedConfirmReqNetTask.MissionInfo))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(PlayerContext.GamePlayer._0024UYD(missionCompletedConfirmReqNetTask.MissionInfo._0024Hje()), out var p2);
				ShowRewardUITask.StartUITask(p2);
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask.Result);
		}
		if (EventOnMissionCompletedConfirmResp != null)
		{
			EventOnMissionCompletedConfirmResp(missionCompletedConfirmReqNetTask.Result, missionCompletedConfirmReqNetTask.MissionId);
		}
	}

	private void OnDarkTabBarClicked(FlopGameMissionTabBarGroup p1)
	{
		if (EventOnDarkTabBarClicked != null)
		{
			EventOnDarkTabBarClicked(p1);
		}
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowAsWeeklyMissionTab()
	{
		m_missionCfgs = FlopGameMissionUIHelper.GetFlopGameWeeklyMissionConfigs(p1: true);
		RefreshTabPanel(FlopGameMissionTab.WeeklyMissionTab);
		RefreshMissionCards(m_missionCfgs);
	}

	public void RefreshTabPanel(FlopGameMissionTab p1)
	{
		RefreshTabBars(p1);
		if (p1 == FlopGameMissionTab.WeeklyMissionTab)
		{
			m_titleGroupStateCtrl.SetToUIStateExtra("WeeklyMission");
			RefreshWeeklyTime(p1: true);
		}
		if (p1 != FlopGameMissionTab.WeeklyMissionTab)
		{
			StopDoWeeklyTimeUpdate();
		}
	}

	public void RefreshTabBars(FlopGameMissionTab p1)
	{
		foreach (FlopGameMissionTabBarGroup tabBarGroup in m_tabBarGroups)
		{
			if (tabBarGroup.Tab == p1)
			{
				tabBarGroup.Select();
			}
			else
			{
				tabBarGroup.UnSelect();
			}
			bool redPointActive = FlopGameMissionUIHelper.HasMissionTabRedPoint(tabBarGroup.Tab);
			tabBarGroup.SetRedPointActive(redPointActive);
		}
	}

	public void RefreshMissionCards(List<ConfigDataMissionInfo> p1)
	{
		int totalCount = p1?.Count ?? 0;
		m_loopScrollRect.totalCount = totalCount;
		m_loopScrollRect.RefillCells();
	}

	public FlopGameMissionCard FindMissionCardByIndex(int p1)
	{
		foreach (GameObject item in m_loopScrollRect.GetActiveGameObjectListInContext())
		{
			ScrollItemBaseUIController component = item.GetComponent<ScrollItemBaseUIController>();
			if ((bool)component && component.ItemIndex == p1)
			{
				return item.GetComponent<FlopGameMissionCard>();
			}
		}
		return null;
	}

	public void RefreshWeeklyTime(bool p1)
	{
		StopDoWeeklyTimeUpdate();
		if (p1 && gameObject.activeInHierarchy)
		{
			m_doWeeklyTimeUpdate = DoWeeklyTimeUpdate();
			StartCoroutine(m_doWeeklyTimeUpdate);
		}
		else
		{
			InternalRefreshWeeklyTime();
		}
	}

	private void InternalRefreshWeeklyTime()
	{
		ProjectUPlayerContext playerContext = PlayerContext;
		if (playerContext != null)
		{
			DateTime currServerTime = playerContext.GetCurrServerTime();
			DateTime dateTime = UnnaturalTimeCalculator._0024dNb(currServerTime);
			SetWeeklyRefreshTips(dateTime);
			SetWeeklyRemainTime(dateTime - currServerTime);
		}
	}

	private IEnumerator DoWeeklyTimeUpdate()
	{
		while (GameManager.Instance != null)
		{
			InternalRefreshWeeklyTime();
			ProjectUPlayerContext playerContext = PlayerContext;
			if (playerContext != null)
			{
				float time = Mathf.Clamp(60f - (float)playerContext.GetCurrServerTime().Second, 0.1f, 60f);
				yield return new WaitForSecondsRealtime(time);
				continue;
			}
			break;
		}
	}

	private void StopDoWeeklyTimeUpdate()
	{
		if (m_doWeeklyTimeUpdate != null)
		{
			StopCoroutine(m_doWeeklyTimeUpdate);
			m_doWeeklyTimeUpdate = null;
		}
	}

	public void SetWeeklyRefreshTips(DateTime p1)
	{
		string weeklyRefreshTipsRaw = string.Format(FormatOfWeeklyRefreshTips, p1.Month, p1.Day);
		SetWeeklyRefreshTipsRaw(weeklyRefreshTipsRaw);
	}

	public void SetWeeklyRefreshTipsRaw(string p1)
	{
		m_txtWeeklyRefreshTips.SetTextSafely(p1);
	}

	public void SetWeeklyRemainTime(TimeSpan p1)
	{
		int num = Mathf.CeilToInt((float)p1.TotalMinutes);
		string weeklyRemainTimeRaw;
		if (num <= 0)
		{
			weeklyRemainTimeRaw = string.Format(FormatOfMinute, 0);
		}
		else if (num > 0 && num < 60)
		{
			int num2 = num;
			weeklyRemainTimeRaw = string.Format(FormatOfMinute, num2);
		}
		else if (num >= 60 && num < 1440)
		{
			int num3 = num / 60;
			int num4 = num - num3 * 60;
			weeklyRemainTimeRaw = string.Format(FormatOfHourMinute, num3, num4);
		}
		else
		{
			int num5 = num / 1440;
			int num6 = (num - num5 * 1440) / 60;
			int num7 = num - num5 * 1440 - num6 * 60;
			weeklyRemainTimeRaw = string.Format(FormatOfDayHourMinute, num5, num6, num7);
		}
		SetWeeklyRemainTimeRaw(weeklyRemainTimeRaw);
	}

	public void SetWeeklyRemainTimeRaw(string p1)
	{
		m_txtWeeklyRemainTime.SetTextSafely(p1);
	}
}
