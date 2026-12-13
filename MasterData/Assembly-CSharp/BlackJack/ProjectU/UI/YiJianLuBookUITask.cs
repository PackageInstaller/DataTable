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

public class YiJianLuBookUITask(string _1) : UITask(typeof(YiJianLuBookUITask).Name)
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

	public static bool StartTask(YiJianLuBookUIParam _1, Action _1 = null)
	{
		string name = typeof(YiJianLuBookUITask).Name;
		UIIntentCustom uIIntentCustom = new UIIntentCustom(name);
		uIIntentCustom.SetParam("data", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, _1: true, _1: false, _1) is YiJianLuBookUITask))
		{
			Debug.LogError($"start {name} error!");
			return false;
		}
		return true;
	}

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[YiJianLuBookUITask] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[YiJianLuBookUITask] {_1}");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitData(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		HandleUIAudio();
		return base.OnResume(_1, _1);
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
			PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: true));
		}
		RefreshViews();
	}

	private void OnActivityButtonClick(UIControllerBase _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_SwordCompetitionNewChapter);
		if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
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

	public void OnCloseBtnClick(UIControllerBase _1)
	{
		Quit();
	}

	public void OnHeroCardClick(YiJianLuBookHeroCard _1, ScrollItemBaseUIController _1)
	{
		int itemIndex = _1.ItemIndex;
		if (itemIndex != m_currHeroIndex)
		{
			m_currHeroIndex = itemIndex;
			m_uiCtrl.SelectOneHeroCard(m_currHeroIndex);
			RefreshHeroDetails();
			RefreshHeroAchievementCards(_1: true);
		}
	}

	public void OnHeroCardNeedFill(YiJianLuBookHeroCard _1, ScrollItemBaseUIController _1)
	{
		int itemIndex = _1.ItemIndex;
		ConfigDataSwordCompetitionCharacterInfo configDataSwordCompetitionCharacterInfo = m_heroDataList.get_Item(itemIndex);
		_1.Inflate(configDataSwordCompetitionCharacterInfo);
		_1.SetSelectState(itemIndex == m_currHeroIndex);
	}

	public void OnAchievementGetRewardClick(UIControllerBase _1)
	{
		YiJianLuBookAchievementCard yiJianLuBookAchievementCard = _1 as YiJianLuBookAchievementCard;
		int missionId = yiJianLuBookAchievementCard.MissionConfigId;
		if (missionId == -1)
		{
			return;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = m_playerContext.GamePlayer._0024URD(missionId);
		if (iLBGamePlayerProcessingMissionBase == null)
		{
			return;
		}
		if (!iLBGamePlayerProcessingMissionBase._0024hBe())
		{
			TipWindowUITask.ShowTipWindow(4605, TipWindowUITask.TipType.Normal);
		}
		else if (m_playerContext.GamePlayer._0024VsD(iLBGamePlayerProcessingMissionBase))
		{
			MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), () =>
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

	public void OnMissionCompletedConfirmAck(Task _1)
	{
		if (!(_1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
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
			else if (GameStaticVar.gamePlayer._0024VsD(missionCompletedConfirmReqNetTask.MissionInfo))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(m_playerContext.GamePlayer._0024bSD(missionCompletedConfirmReqNetTask.MissionInfo._0024GBe()), out var _2);
				ShowRewardUITask.StartUITask(_2);
			}
			RefreshHeroAchievementCards(_1: false);
			RefreshSelectedHeroCard();
			if (m_uiParam != null && m_uiParam.OnGetReward != null)
			{
				m_uiParam.OnGetReward(missionCompletedConfirmReqNetTask.MissionInfo._0024GBe());
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask.Result);
		}
	}

	public void InitData(UIIntent _1)
	{
		m_uiParam = (_1 as UIIntentCustom).GetClassParam<YiJianLuBookUIParam>("data");
		m_heroDataList = YiJianLuHelper.GetDisplayCharacterInfos();
		m_currHeroIndex = (m_heroDataList.IsNullOrEmpty() ? (-1) : 0);
	}

	public List<ILBGamePlayerProcessingMissionBase> GetProcessingMissions(ConfigDataSwordCompetitionCharacterInfo _1)
	{
		if (_1 == null || _1.SwordAchievements.IsNullOrEmpty())
		{
			return new List<ILBGamePlayerProcessingMissionBase>();
		}
		HashSet<int> achievementIds = new HashSet<int>(_1.SwordAchievements);
		List<ILBGamePlayerProcessingMissionBase> list = m_playerContext.GamePlayer._0024TRD(MissionType.MissionType_YiJianLu).ToList().FindAll((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) =>
		{
			ConfigDataMissionInfo configDataMissionInfo = iLBGamePlayerProcessingMissionBase._0024FBe();
			return configDataMissionInfo != null && achievementIds.Contains(configDataMissionInfo.ID);
		});
		list.Sort(SortProcessingMissions);
		achievementIds.Clear();
		return list;
	}

	public List<ConfigDataMissionInfo> GetCompletedMissions(ConfigDataSwordCompetitionCharacterInfo _1)
	{
		List<ConfigDataMissionInfo> list = new List<ConfigDataMissionInfo>();
		if (_1 == null || _1.SwordAchievements.IsNullOrEmpty())
		{
			return list;
		}
		HashSet<int> hashSet = new HashSet<int>(_1.SwordAchievements);
		foreach (int item in m_playerContext.GamePlayer._0024uRD())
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

	private int SortProcessingMissions(ILBGamePlayerProcessingMissionBase _1, ILBGamePlayerProcessingMissionBase _1)
	{
		int num = (_1._0024hBe() ? 1 : 0);
		int num2 = (_1._0024hBe() ? 1 : 0);
		if (num != num2)
		{
			return -num.CompareTo(num2);
		}
		ConfigDataMissionInfo configDataMissionInfo = _1._0024FBe();
		ConfigDataMissionInfo configDataMissionInfo2 = _1._0024FBe();
		if (configDataMissionInfo.SortId != configDataMissionInfo2.SortId)
		{
			return configDataMissionInfo.SortId.CompareTo(configDataMissionInfo2.SortId);
		}
		return configDataMissionInfo.ID.CompareTo(configDataMissionInfo2.ID);
	}

	private int SortCompletedMissions(ConfigDataMissionInfo _1, ConfigDataMissionInfo _1)
	{
		if (_1.SortId != _1.SortId)
		{
			return _1.SortId.CompareTo(_1.SortId);
		}
		return _1.ID.CompareTo(_1.ID);
	}

	public void Quit()
	{
		PlayUIProcess(m_uiCtrl.CreateUIProcess(_1: false), _1: true, delegate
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
			ConfigDataSwordCompetitionCharacterInfo configDataSwordCompetitionCharacterInfo = m_heroDataList.get_Item(m_currHeroIndex);
			m_uiCtrl.ShowHeroDetails(configDataSwordCompetitionCharacterInfo);
		}
		else
		{
			m_uiCtrl.HideHeroDetails();
		}
	}

	public void RefreshHeroAchievementCards(bool _1)
	{
		if (m_heroDataList.IsIndexValid(m_currHeroIndex))
		{
			ConfigDataSwordCompetitionCharacterInfo configDataSwordCompetitionCharacterInfo = m_heroDataList.get_Item(m_currHeroIndex);
			List<ILBGamePlayerProcessingMissionBase> processingMissions = GetProcessingMissions(configDataSwordCompetitionCharacterInfo);
			List<ConfigDataMissionInfo> completedMissions = GetCompletedMissions(configDataSwordCompetitionCharacterInfo);
			m_uiCtrl.ShowAchievementCards(processingMissions, completedMissions, OnAchievementGetRewardClick, _1);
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
