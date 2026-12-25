using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CommonActivityAchievementUITask(string p1) : UITask(p1)
{
	private enum ActivityType
	{
		None,
		FuTuTa,
		YueLing,
		SpringMusicGame
	}

	private ActivityType m_curActivityType;

	private MissionType m_missionType;

	private List<int> m_missionIds;

	private List<ILBGamePlayerProcessingMissionBase> m_processingMissions = new List<ILBGamePlayerProcessingMissionBase>();

	private List<ConfigDataMissionInfo> m_completedMissionList = new List<ConfigDataMissionInfo>();

	private CommonActivityAchievementUIController m_mainCtrl;

	private Action m_actionOnPause;

	private Action m_actionOnGetReward;

	private bool m_showGetAll;

	public const string ParamKey_MissionType = "type";

	public const string ParamKey_MissionId = "id";

	public const string ParamKey_ActionOnPause = "pause";

	public const string ParamKey_ActionOnGetReward = "get";

	public const string ParamKey_Title = "title";

	public const string ParamKey_ShowGetAll = "all";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CommonActivityAchievementUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/CommonAchievemtUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CommonActivityAchievementUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CommonActivityAchievementUIController"),
			m_ctrlName = "CommonActivityAchievementUIController"
		}
	};

	public static string TaskName = "CommonActivityAchievementUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, MissionType p2, Action p3 = null, Action p4 = null, string p5 = null, bool p6 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
		uIIntentReturnable.SetParam("type", p2);
		uIIntentReturnable.SetParam("pause", p3);
		uIIntentReturnable.SetParam("get", p4);
		uIIntentReturnable.SetParam("title", p5);
		uIIntentReturnable.SetParam("all", p6);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is CommonActivityAchievementUITask))
		{
			Debug.LogError("CommonActivityAchievementUITask.StartUITask start fail");
		}
	}

	public static void StartUITask(UIIntent p1, List<int> p2, Action p3 = null, Action p4 = null, string p5 = null, bool p6 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, TaskName);
		uIIntentReturnable.SetParam("id", p2);
		uIIntentReturnable.SetParam("pause", p3);
		uIIntentReturnable.SetParam("get", p4);
		uIIntentReturnable.SetParam("title", p5);
		uIIntentReturnable.SetParam("all", p6);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is CommonActivityAchievementUITask))
		{
			Debug.LogError("CommonActivityAchievementUITask.StartUITask start fail");
		}
	}

	public static bool HasReadPoint(MissionType p1)
	{
		foreach (ILBGamePlayerProcessingMissionBase item in (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024nyD(p1))
		{
			if (item._0024ije())
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasRedPoint(List<int> p1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || p1 == null || p1.Count < 1)
		{
			return false;
		}
		foreach (int item in p1)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024oyD(item);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
			{
				return true;
			}
		}
		return false;
	}

	public static void GetMissionList(MissionType p1, ref List<ILBGamePlayerProcessingMissionBase> p2, ref List<ConfigDataMissionInfo> p3)
	{
		IEnumerable<ILBGamePlayerProcessingMissionBase> enumerable = GameStaticVar.gamePlayer._0024nyD(p1);
		IEnumerable<int> enumerable2 = GameStaticVar.gamePlayer._0024NyD();
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		List<ILBGamePlayerProcessingMissionBase> list2 = new List<ILBGamePlayerProcessingMissionBase>();
		Dictionary<int, ILBGamePlayerProcessingMissionBase> dictionary = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();
		Dictionary<int, ILBGamePlayerProcessingMissionBase> dictionary2 = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();
		p2.Clear();
		p3.Clear();
		foreach (ILBGamePlayerProcessingMissionBase item in enumerable)
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024Gje();
			if (configDataMissionInfo == null || (!item._0024ije() && configDataMissionInfo.IsClientHide))
			{
				continue;
			}
			if (item._0024ije())
			{
				int groupId = configDataMissionInfo.GroupId;
				if (groupId != 0)
				{
					if (dictionary.ContainsKey(groupId))
					{
						if (dictionary.TryGetValue(groupId, out var value) && value._0024Hje() > configDataMissionInfo.ID)
						{
							dictionary.set_Item(groupId, item);
						}
					}
					else
					{
						dictionary.Add(groupId, item);
					}
				}
				else
				{
					list.Add(item);
				}
				continue;
			}
			int groupId2 = configDataMissionInfo.GroupId;
			if (groupId2 != 0)
			{
				if (dictionary2.ContainsKey(groupId2))
				{
					if (dictionary2.TryGetValue(groupId2, out var value2) && value2._0024Hje() > configDataMissionInfo.ID)
					{
						dictionary2.set_Item(groupId2, item);
					}
				}
				else
				{
					dictionary2.Add(groupId2, item);
				}
			}
			else
			{
				list2.Add(item);
			}
		}
		foreach (KeyValuePair<int, ILBGamePlayerProcessingMissionBase> item2 in dictionary)
		{
			list.Add(item2.Value);
		}
		foreach (KeyValuePair<int, ILBGamePlayerProcessingMissionBase> item3 in dictionary2)
		{
			list2.Add(item3.Value);
		}
		list.Sort(Compare);
		list2.Sort(Compare);
		p2.AddRange(list);
		p2.AddRange(list2);
		foreach (int item4 in enumerable2)
		{
			ConfigDataMissionInfo configDataMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item4);
			if (configDataMissionInfo2 != null && configDataMissionInfo2.MissionType == p1)
			{
				p3.Add(configDataMissionInfo2);
			}
		}
	}

	public static void GetMissionList(List<int> p1, ref List<ILBGamePlayerProcessingMissionBase> p2, ref List<ConfigDataMissionInfo> p3)
	{
		p2.Clear();
		p3.Clear();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		foreach (int item in p1)
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo == null)
			{
				continue;
			}
			if (projectUPlayerContext.GamePlayer._0024tyD(item))
			{
				p3.Add(configDataMissionInfo);
				continue;
			}
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024oyD(item);
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				p2.Add(iLBGamePlayerProcessingMissionBase);
			}
		}
		p2.Sort((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2, ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase3) =>
		{
			int num = (iLBGamePlayerProcessingMissionBase2._0024ije() ? 1 : 0);
			int num2 = (iLBGamePlayerProcessingMissionBase3._0024ije() ? 1 : 0);
			return (num2 - num != 0) ? (num2 - num) : (iLBGamePlayerProcessingMissionBase2._0024Gje().SortId - iLBGamePlayerProcessingMissionBase3._0024Gje().SortId);
		});
	}

	private static int Compare(ILBGamePlayerProcessingMissionBase p1, ILBGamePlayerProcessingMissionBase p2)
	{
		return p1._0024Gje().SortId - p2._0024Gje().SortId;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
			m_mainCtrl.EventOnGetRewardButtonClick -= OnGetRewardButtonClick;
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CommonActivityAchievementUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_getAllButton", OnGetAllRewardButtonClick);
			m_mainCtrl.EventOnGetRewardButtonClick += OnGetRewardButtonClick;
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (ILBGamePlayerProcessingMissionBase processingMission in m_processingMissions)
		{
			GetMissionRewardIconPath(processingMission._0024Hje(), list);
		}
		foreach (ConfigDataMissionInfo completedMission in m_completedMissionList)
		{
			GetMissionRewardIconPath(completedMission.ID, list);
		}
		return list;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_missionIds == null)
		{
			GetMissionList(m_missionType, ref m_processingMissions, ref m_completedMissionList);
		}
		else
		{
			GetMissionList(m_missionIds, ref m_processingMissions, ref m_completedMissionList);
			m_missionType = ((m_processingMissions.Count > 0) ? m_processingMissions.get_Item(0)._0024Gje().MissionType : ((m_completedMissionList.Count > 0) ? m_completedMissionList.get_Item(0).MissionType : MissionType.MissionType_None));
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			UpdateTabToggleDataCache();
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateInfo(m_processingMissions, m_completedMissionList, m_showGetAll);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			string classParam = (m_currIntent as UIIntentReturnable).GetClassParam<string>("title");
			if (classParam != null)
			{
				m_mainCtrl.SetTitle(classParam);
			}
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				if (m_actionOnPause != null)
				{
					m_actionOnPause();
					m_actionOnPause = null;
				}
				Pause();
			}
		});
	}

	public static void GetMissionReward(int p1, Action<bool> p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ILBGamePlayerProcessingMissionBase p3 = projectUPlayerContext.GamePlayer._0024oyD(p1);
		if (projectUPlayerContext.GamePlayer._0024pYD(p3))
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), () =>
			{
				MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = new MissionCompletedConfirmReqNetTask(p1);
				missionCompletedConfirmReqNetTask2.EventOnStop += (Task p4) =>
				{
					OnMissionCompletedConfirmAck(p4, p2);
				};
				missionCompletedConfirmReqNetTask2.Start();
			}, null);
		}
		else
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(p1);
			missionCompletedConfirmReqNetTask.EventOnStop += (Task p4) =>
			{
				OnMissionCompletedConfirmAck(p4, p2);
			};
			missionCompletedConfirmReqNetTask.Start();
		}
	}

	public static void GetAllMissionReward(MissionType p1, Action<bool> p2)
	{
		MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask = new MissionCompletedAllConfirmReqNetTask(p1);
		missionCompletedAllConfirmReqNetTask.EventOnStop += (Task p3) =>
		{
			OnMissionCompletedAllConfirmAck(p3, p2);
		};
		missionCompletedAllConfirmReqNetTask.Start();
	}

	private static void OnMissionCompletedAllConfirmAck(Task p1, Action<bool> p2)
	{
		if (!(p1 is MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask))
		{
			Debug.LogError("MissionCompletedAllConfirmReqNetTask == null");
			return;
		}
		if (missionCompletedAllConfirmReqNetTask.IsNetworkError)
		{
			Debug.LogError("MissionCompletedAllConfirmReqNetTask.IsNetworkError");
			return;
		}
		List<BagItem> list = new List<BagItem>();
		if (missionCompletedAllConfirmReqNetTask.Result == 0)
		{
			foreach (BagItem reward in missionCompletedAllConfirmReqNetTask.Rewards)
			{
				list.Add(UIUtility.ConvertBagItemToRewardItem(reward, RewardItemWithTagUIController.ERewardState.None));
			}
			if (GameStaticVar.gamePlayer._0024lkD())
			{
				foreach (BagItem noviceSpeedReward in missionCompletedAllConfirmReqNetTask.NoviceSpeedRewards)
				{
					list.Add(UIUtility.ConvertBagItemToRewardItem(noviceSpeedReward, RewardItemWithTagUIController.ERewardState.ExtraReward));
				}
			}
			ShowRewardUITask.StartUITask(list);
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(missionCompletedAllConfirmReqNetTask.Result);
		}
		p2?.Invoke(missionCompletedAllConfirmReqNetTask.Result == 0);
	}

	private static void OnMissionCompletedConfirmAck(Task p1, Action<bool> p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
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
			if (missionCompletedConfirmReqNetTask.Rewards.Count > 0)
			{
				ShowRewardUITask.StartUITask(missionCompletedConfirmReqNetTask.Rewards);
			}
			else if (GameStaticVar.gamePlayer._0024pYD(missionCompletedConfirmReqNetTask.MissionInfo))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(projectUPlayerContext.GamePlayer._0024UYD(missionCompletedConfirmReqNetTask.MissionInfo._0024Hje()), out var p3);
				ShowRewardUITask.StartUITask(p3);
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask.Result);
		}
		p2?.Invoke(missionCompletedConfirmReqNetTask.Result == 0);
	}

	private void OnGetRewardButtonClick(int p1)
	{
		GetMissionReward(p1, (bool flag) =>
		{
			if (flag)
			{
				StartUpdatePipeLine();
			}
			if (m_actionOnGetReward != null)
			{
				m_actionOnGetReward();
			}
		});
	}

	private void OnGetAllRewardButtonClick(UIControllerBase p1)
	{
		GetAllMissionReward(m_missionType, (bool flag) =>
		{
			if (flag)
			{
				StartUpdatePipeLine();
			}
			if (m_actionOnGetReward != null)
			{
				m_actionOnGetReward();
			}
		});
	}

	private void GetMissionRewardIconPath(int p1, List<string> p2)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(GameStaticVar.gamePlayer._0024UYD(p1));
		if (configDataDropGroupInfo == null)
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(configDataDropGroupInfo.ID, out var p3);
		foreach (BagItem item in p3)
		{
			p2.Add(UIUtility.GetItemIcon(item.m_itemId, item.m_type));
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_missionType = uIIntentCustom.GetStructParam<MissionType>("type");
			m_missionIds = uIIntentCustom.GetClassParam<List<int>>("id");
			m_actionOnPause = uIIntentCustom.GetClassParam<Action>("pause");
			m_actionOnGetReward = uIIntentCustom.GetClassParam<Action>("get");
			m_showGetAll = uIIntentCustom.GetStructParam<bool>("all");
			uIIntentCustom.SetParam("pause", null);
			uIIntentCustom.SetParam("get", null);
		}
	}

	private void UpdateTabToggleDataCache()
	{
	}
}
