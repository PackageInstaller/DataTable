using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class YiJianLuBookUITask(string p1) : UITask(typeof(YiJianLuBookUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "YiJianLuBookUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/YiJianLu_ABS/YiJianLuBookUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "YiJianLuBookUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.YiJianLuBookUICtrl"),
			m_ctrlName = "YiJianLuBookUICtrl"
		}
	};

	private YiJianLuBookUICtrl m_uiCtrl;

	private YiJianLuBookUIParam m_uiParam;

	private const MissionType m_missionType = MissionType.MissionType_YiJianLu;

	private List<ConfigDataSwordCompetitionCharacterInfo> m_heroDataList;

	private int m_currHeroIndex = -1;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool StartTask(YiJianLuBookUIParam p1, Action p2 = null)
	{
		string name = typeof(YiJianLuBookUITask).Name;
		UIIntentCustom uIIntentCustom = new UIIntentCustom(name);
		uIIntentCustom.SetParam("data", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true, p3: false, p2) is YiJianLuBookUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[YiJianLuBookUITask] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[YiJianLuBookUITask] {p1}");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitData(p1);
		HandleUIAudio();
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		HandleUIAudio();
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_uiCtrl = m_uiCtrlArray[0] as YiJianLuBookUICtrl;
		m_uiCtrl.SetButtonClickListener("m_btnClose", OnCloseBtnClick);
		m_uiCtrl.SetButtonClickListener("m_activityAchievementButton", OnActivityButtonClick);
		m_uiCtrl.EventOnHeroCardClick += OnHeroCardClick;
		m_uiCtrl.EventOnHeroCardNeedFill += OnHeroCardNeedFill;
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_uiCtrl.EventOnHeroCardClick -= OnHeroCardClick;
		m_uiCtrl.EventOnHeroCardNeedFill -= OnHeroCardNeedFill;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: true));
		}
		RefreshViews();
	}

	private void OnActivityButtonClick(UIControllerBase p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(YiJianLuMainUITask).Name);
			OperateActivityUITask.StartTask(uITaskBase.CurrentIntent, iLBOperationalActivityBase);
			Pause();
			uITaskBase.Pause();
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
	}

	public void OnCloseBtnClick(UIControllerBase p1)
	{
		Quit();
	}

	public void OnHeroCardClick(YiJianLuBookHeroCard p1, ScrollItemBaseUIController p2)
	{
		int itemIndex = p2.ItemIndex;
		if (itemIndex != m_currHeroIndex)
		{
			m_currHeroIndex = itemIndex;
			m_uiCtrl.SelectOneHeroCard(m_currHeroIndex);
			RefreshHeroDetails();
			RefreshHeroAchievementCards(p1: true);
		}
	}

	public void OnHeroCardNeedFill(YiJianLuBookHeroCard p1, ScrollItemBaseUIController p2)
	{
		int itemIndex = p2.ItemIndex;
		ConfigDataSwordCompetitionCharacterInfo p3 = m_heroDataList.get_Item(itemIndex);
		p1.Inflate(p3);
		p1.SetSelectState(itemIndex == m_currHeroIndex);
	}

	public void OnAchievementGetRewardClick(UIControllerBase p1)
	{
		YiJianLuBookAchievementCard yiJianLuBookAchievementCard = p1 as YiJianLuBookAchievementCard;
		int missionId = yiJianLuBookAchievementCard.MissionConfigId;
		if (missionId == -1)
		{
			return;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_playerContext.GamePlayer._0024oyD(missionId);
		if (iLBGamePlayerProcessingMissionBase == null)
		{
			return;
		}
		if (!iLBGamePlayerProcessingMissionBase._0024ije())
		{
			TipWindowUITask.ShowTipWindow(4605, TipWindowUITask.TipType.Normal);
		}
		else if (m_playerContext.GamePlayer._0024pYD(iLBGamePlayerProcessingMissionBase))
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), () =>
			{
				MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = new MissionCompletedConfirmReqNetTask(missionId);
				missionCompletedConfirmReqNetTask2.EventOnStop += OnMissionCompletedConfirmAck;
				missionCompletedConfirmReqNetTask2.Start();
			}, null);
		}
		else
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(missionId);
			missionCompletedConfirmReqNetTask.EventOnStop += OnMissionCompletedConfirmAck;
			missionCompletedConfirmReqNetTask.Start();
		}
	}

	public void OnMissionCompletedConfirmAck(Task p1)
	{
		if (!(p1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask == null");
		}
		else if (missionCompletedConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("MissionCompletedConfirmReqNetTask.IsNetworkError");
		}
		else if (missionCompletedConfirmReqNetTask.Result == 0)
		{
			if (!missionCompletedConfirmReqNetTask.Rewards.IsNullOrEmpty())
			{
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask.Rewards);
			}
			else if (GameStaticVar.gamePlayer._0024pYD(missionCompletedConfirmReqNetTask.MissionInfo))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(m_playerContext.GamePlayer._0024UYD(missionCompletedConfirmReqNetTask.MissionInfo._0024Hje()), out var p2);
				ShowRewardUITask.StartUITask(p2);
			}
			RefreshHeroAchievementCards(p1: false);
			RefreshSelectedHeroCard();
			if (m_uiParam != null && m_uiParam.OnGetReward != null)
			{
				m_uiParam.OnGetReward(missionCompletedConfirmReqNetTask.MissionInfo._0024Hje());
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask.Result);
		}
	}

	public void InitData(UIIntent p1)
	{
		m_uiParam = (p1 as UIIntentCustom).GetClassParam<YiJianLuBookUIParam>("data");
		m_heroDataList = YiJianLuHelper.GetDisplayCharacterInfos();
		m_currHeroIndex = (m_heroDataList.IsNullOrEmpty() ? (-1) : 0);
	}

	public List<ILBGamePlayerProcessingMissionBase> GetProcessingMissions(ConfigDataSwordCompetitionCharacterInfo p1)
	{
		if (p1 == null || p1.SwordAchievements.IsNullOrEmpty())
		{
			return new List<ILBGamePlayerProcessingMissionBase>();
		}
		HashSet<int> achievementIds = new HashSet<int>(p1.SwordAchievements);
		List<ILBGamePlayerProcessingMissionBase> list = m_playerContext.GamePlayer._0024nyD(MissionType.MissionType_YiJianLu).ToList().FindAll((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) =>
		{
			ConfigDataMissionInfo configDataMissionInfo = iLBGamePlayerProcessingMissionBase._0024Gje();
			return configDataMissionInfo != null && achievementIds.Contains(configDataMissionInfo.ID);
		});
		list.Sort(SortProcessingMissions);
		achievementIds.Clear();
		return list;
	}

	public List<ConfigDataMissionInfo> GetCompletedMissions(ConfigDataSwordCompetitionCharacterInfo p1)
	{
		List<ConfigDataMissionInfo> list = new List<ConfigDataMissionInfo>();
		if (p1 == null || p1.SwordAchievements.IsNullOrEmpty())
		{
			return list;
		}
		HashSet<int> hashSet = new HashSet<int>(p1.SwordAchievements);
		foreach (int item in m_playerContext.GamePlayer._0024NyD())
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo != null && configDataMissionInfo.MissionType == MissionType.MissionType_YiJianLu && hashSet.Contains(item))
			{
				list.Add(configDataMissionInfo);
			}
		}
		list.Sort(SortCompletedMissions);
		hashSet.Clear();
		return list;
	}

	private int SortProcessingMissions(ILBGamePlayerProcessingMissionBase p1, ILBGamePlayerProcessingMissionBase p2)
	{
		int num = (p1._0024ije() ? 1 : 0);
		int num2 = (p2._0024ije() ? 1 : 0);
		if (num != num2)
		{
			return -num.CompareTo(num2);
		}
		ConfigDataMissionInfo configDataMissionInfo = p1._0024Gje();
		ConfigDataMissionInfo configDataMissionInfo2 = p2._0024Gje();
		if (configDataMissionInfo.SortId != configDataMissionInfo2.SortId)
		{
			return configDataMissionInfo.SortId.CompareTo(configDataMissionInfo2.SortId);
		}
		return configDataMissionInfo.ID.CompareTo(configDataMissionInfo2.ID);
	}

	private int SortCompletedMissions(ConfigDataMissionInfo p1, ConfigDataMissionInfo p2)
	{
		if (p1.SortId != p2.SortId)
		{
			return p1.SortId.CompareTo(p2.SortId);
		}
		return p1.ID.CompareTo(p2.ID);
	}

	public void Quit()
	{
		PlayUIProcess(m_uiCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	public void RefreshViews()
	{
		RefreshHeroCards();
		RefreshHeroDetails();
		RefreshHeroAchievementCards(m_currPipeLineCtx.m_isInitPipeLine);
		m_uiCtrl.RefreshActivityInfo();
	}

	public void RefreshHeroCards()
	{
		m_uiCtrl.ShowHeroCards(m_heroDataList);
	}

	public void RefreshSelectedHeroCard()
	{
		YiJianLuBookHeroCard yiJianLuBookHeroCard = m_uiCtrl.FindHeroCardByIndex(m_currHeroIndex);
		if (yiJianLuBookHeroCard != null)
		{
			yiJianLuBookHeroCard.RefreshRedPoint();
		}
	}

	public void RefreshHeroDetails()
	{
		if (m_heroDataList.IsIndexValid(m_currHeroIndex))
		{
			ConfigDataSwordCompetitionCharacterInfo p = m_heroDataList.get_Item(m_currHeroIndex);
			m_uiCtrl.ShowHeroDetails(p);
		}
		else
		{
			m_uiCtrl.HideHeroDetails();
		}
	}

	public void RefreshHeroAchievementCards(bool p1)
	{
		if (m_heroDataList.IsIndexValid(m_currHeroIndex))
		{
			ConfigDataSwordCompetitionCharacterInfo p2 = m_heroDataList.get_Item(m_currHeroIndex);
			List<ILBGamePlayerProcessingMissionBase> processingMissions = GetProcessingMissions(p2);
			List<ConfigDataMissionInfo> completedMissions = GetCompletedMissions(p2);
			m_uiCtrl.ShowAchievementCards(processingMissions, completedMissions, OnAchievementGetRewardClick, p1);
		}
		else
		{
			m_uiCtrl.HideAllAchievementCards();
		}
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_YiJianLu");
	}
}
