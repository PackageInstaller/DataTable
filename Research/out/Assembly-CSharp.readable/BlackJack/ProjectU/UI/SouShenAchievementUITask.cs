using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class SouShenAchievementUITask(string p1) : UITask(typeof(SouShenAchievementUITask).Name)
{
	private MissionType m_missionType;

	private int m_achievementType;

	private int m_initAchieveId;

	private List<int> m_missionIds = new List<int>();

	private List<ILBGamePlayerProcessingMissionBase> m_processingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<ConfigDataMissionInfo> m_completedMissionList = new List<ConfigDataMissionInfo>();

	private List<int> m_tabList = new List<int>();

	private Dictionary<int, int> m_compMissionCountDic = new Dictionary<int, int>();

	private Dictionary<int, int> m_missionCountDic = new Dictionary<int, int>();

	private SouShenAchievementUIController m_mainCtrl;

	public const string ParamKey_MissionType = "ParamKey_MissionType";

	public const string ParamKey_SouShenAchieveType = "ParamKey_SouShenAchieveType";

	public const string ParamKey_AchieveId = "ParamKey_AchieveId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SouShenAchievementUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodAchievementUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenAchievementUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenAchievementUIController"),
			m_ctrlName = "SouShenAchievementUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static bool UpdateRedPoint()
	{
		bool result = false;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ConfigDataSouShenAchieveTypeInfo value in ConfigDataLoader.Instance.GetAllConfigDataSouShenAchieveTypeInfo().Values)
		{
			dictionary.set_Item(value.ID, 0);
			int p = 0;
			if (GameStaticVar.gamePlayer._0024QFe((SouShenAchieveType)value.ID, out p))
			{
				dictionary.get_Item(value.ID)++;
				result = true;
			}
		}
		foreach (ConfigDataSouShenAchieveInfo value2 in ConfigDataLoader.Instance.GetAllConfigDataSouShenAchieveInfo().Values)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024oyD(value2.RelateMission);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
			{
				dictionary.get_Item((int)value2.AchieveType)++;
				result = true;
			}
		}
		foreach (int key in dictionary.Keys)
		{
			string p2 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_SOUSHEN_GuildHall_ACHIEVEMENT_TAB), key.ToString());
			Singleton<RedPointSystem>.Instance._0024WPb(p2, dictionary.get_Item(key));
		}
		return result;
	}

	public static SouShenAchievementUITask StartUITask(UIIntent p1, SouShenAchieveType p2 = SouShenAchieveType.SouShenAchieveType_ExploreEvent, int p3 = 0)
	{
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_SouShenAchievement, out var _))
		{
			CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_SouShenAchievement);
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SouShenAchievementUITask).Name);
		uIIntentReturnable.SetParam("ParamKey_MissionType", MissionType.MissionType_SouShen);
		uIIntentReturnable.SetParam("ParamKey_SouShenAchieveType", p2);
		uIIntentReturnable.SetParam("ParamKey_AchieveId", p3);
		SouShenAchievementUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable) as SouShenAchievementUITask;
		if (obj == null)
		{
			Debug.LogError("SouShenAchievementUITask.StartUITask start fail");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.EventOnGetRewardButtonClick -= OnGetRewardButtonClick;
			m_mainCtrl.EventOnTabItemClick -= OnTabButtonClick;
			m_mainCtrl.EventOnGetAchievementButtonClick -= OnGetAchievementButtonClick;
			m_mainCtrl.EventOnCardDetailButtonClick -= OnCardDetailButtonClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SouShenAchievementUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.EventOnGetRewardButtonClick += OnGetRewardButtonClick;
			m_mainCtrl.EventOnTabItemClick += OnTabButtonClick;
			m_mainCtrl.EventOnGetAchievementButtonClick += OnGetAchievementButtonClick;
			m_mainCtrl.EventOnCardDetailButtonClick += OnCardDetailButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_tabList.Clear();
			m_tabList.AddRange(ConfigDataLoader.Instance.GetAllConfigDataSouShenAchieveTypeInfo().Keys);
			ConfigDataSouShenAchieveInfo configDataSouShenAchieveInfo = null;
			foreach (ConfigDataSouShenAchieveInfo value in ConfigDataLoader.Instance.GetAllConfigDataSouShenAchieveInfo().Values)
			{
				if (value.RelateMission == m_initAchieveId)
				{
					configDataSouShenAchieveInfo = value;
					break;
				}
			}
			if (configDataSouShenAchieveInfo != null)
			{
				m_achievementType = (int)configDataSouShenAchieveInfo.AchieveType;
			}
			if (!m_tabList.Contains(m_achievementType))
			{
				m_achievementType = ((m_tabList.Count > 0) ? m_tabList.get_Item(0) : 0);
			}
		}
		else
		{
			m_initAchieveId = 0;
		}
		m_compMissionCountDic.Clear();
		m_missionCountDic.Clear();
		m_missionIds.Clear();
		foreach (ConfigDataSouShenAchieveInfo value2 in ConfigDataLoader.Instance.GetAllConfigDataSouShenAchieveInfo().Values)
		{
			if (m_achievementType == (int)value2.AchieveType)
			{
				m_missionIds.Add(value2.RelateMission);
			}
			if (m_missionCountDic.ContainsKey((int)value2.AchieveType))
			{
				m_missionCountDic.get_Item((int)value2.AchieveType)++;
			}
			else
			{
				m_missionCountDic.set_Item((int)value2.AchieveType, 1);
			}
			if (GameStaticVar.gamePlayer._0024tyD(value2.RelateMission))
			{
				if (m_compMissionCountDic.ContainsKey((int)value2.AchieveType))
				{
					m_compMissionCountDic.get_Item((int)value2.AchieveType)++;
				}
				else
				{
					m_compMissionCountDic.set_Item((int)value2.AchieveType, 1);
				}
			}
		}
		CommonActivityAchievementUITask.GetMissionList(m_missionIds, ref m_processingMissions, ref m_completedMissionList);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.InitPanel(m_tabList);
		}
		m_mainCtrl.UpdateTab(m_compMissionCountDic, m_missionCountDic, m_achievementType);
		m_mainCtrl.UpdateInfo(m_processingMissions, m_completedMissionList, m_initAchieveId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_initAchieveId = 0;
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
		UpdateRedPoint();
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenAchievementUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				ReturnPrevUITask();
				Pause();
			}
		});
	}

	private void OnGetRewardButtonClick(int p1)
	{
		Debug.Log("SouShenAchievementUITask.OnGetRewardButtonClick");
		CommonActivityAchievementUITask.GetMissionReward(p1, (bool flag) =>
		{
			if (flag)
			{
				StartUpdatePipeLine();
				Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
			}
		});
	}

	private void OnGetAchievementButtonClick(int p1)
	{
		Debug.Log("SouShenAchievementUITask.OnGetAchievementButtonClick");
		int p2 = 0;
		if (!GameStaticVar.gamePlayer._0024QFe((SouShenAchieveType)p1, out p2))
		{
			return;
		}
		SouShenGetAchievementNetTask souShenGetAchievementNetTask = new SouShenGetAchievementNetTask((SouShenAchieveType)p1);
		souShenGetAchievementNetTask.EventOnStop += (Task task) =>
		{
			if (task is SouShenGetAchievementNetTask souShenGetAchievementNetTask2)
			{
				if (souShenGetAchievementNetTask2.Result != 0)
				{
					WorldMapUtil.HanleEnterLevelError(souShenGetAchievementNetTask2.Result);
				}
				else
				{
					ConfigDataSouShenAchieveTypeRewardInfo configDataSouShenAchieveTypeRewardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenAchieveTypeRewardInfo(p1);
					List<int> list = new List<int> { configDataSouShenAchieveTypeRewardInfo.RewardCardID };
					SouShenLotteryUITask.StartTask(list, list, p3: false);
					StartUpdatePipeLine();
					Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
				}
			}
		};
		souShenGetAchievementNetTask.Start();
	}

	private void OnCardDetailButtonClick(int p1)
	{
		Debug.Log("SouShenAchievementUITask.OnCardDetailButtonClick");
		_ = m_currIntent;
		SouShenCardDetailUITask.StartUITask(m_currIntent, 0, p1, p4: false);
	}

	private void OnTabButtonClick(int p1)
	{
		Debug.Log("SouShenAchievementUITask.OnTabButtonClick");
		if (m_achievementType != p1)
		{
			m_achievementType = p1;
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_missionType = uIIntentCustom.GetStructParam<MissionType>("ParamKey_MissionType");
			m_achievementType = uIIntentCustom.GetStructParam<int>("ParamKey_SouShenAchieveType");
			m_initAchieveId = uIIntentCustom.GetStructParam<int>("ParamKey_AchieveId");
			uIIntentCustom.SetParam("ParamKey_AchieveId", 0);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
