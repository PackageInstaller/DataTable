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

public class CommonActivityAchievementUITask(string _1) : UITask(_1)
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

	public static void StartUITask(UIIntent _1, MissionType _1, Action _1 = null, Action _1 = null, string _1 = null, bool _1 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam("type", _1);
		uIIntentReturnable.SetParam("pause", _1);
		uIIntentReturnable.SetParam("get", _1);
		uIIntentReturnable.SetParam("title", _1);
		uIIntentReturnable.SetParam("all", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is CommonActivityAchievementUITask))
		{
			Debug.LogError("CommonActivityAchievementUITask.StartUITask start fail");
		}
	}

	public static void StartUITask(UIIntent _1, List<int> _1, Action _1 = null, Action _1 = null, string _1 = null, bool _1 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam("id", _1);
		uIIntentReturnable.SetParam("pause", _1);
		uIIntentReturnable.SetParam("get", _1);
		uIIntentReturnable.SetParam("title", _1);
		uIIntentReturnable.SetParam("all", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable) is CommonActivityAchievementUITask))
		{
			Debug.LogError("CommonActivityAchievementUITask.StartUITask start fail");
		}
	}

	public static bool HasReadPoint(MissionType _1)
	{
		foreach (ILBGamePlayerProcessingMissionBase item in (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024lxD(_1))
		{
			if (item._0024tHe())
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasRedPoint(List<int> _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) || _1 == null || _1.Count < 1)
		{
			return false;
		}
		foreach (int item in _1)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024mxD(item);
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024tHe())
			{
				return true;
			}
		}
		return false;
	}

	public static void GetMissionList(MissionType _1, ref List<ILBGamePlayerProcessingMissionBase> _1, ref List<ConfigDataMissionInfo> _1)
	{
		IEnumerable<ILBGamePlayerProcessingMissionBase> enumerable = GameStaticVar.gamePlayer._0024lxD(_1);
		IEnumerable<int> enumerable2 = GameStaticVar.gamePlayer._0024LxD();
		List<ILBGamePlayerProcessingMissionBase> list = new List<ILBGamePlayerProcessingMissionBase>();
		List<ILBGamePlayerProcessingMissionBase> list2 = new List<ILBGamePlayerProcessingMissionBase>();
		Dictionary<int, ILBGamePlayerProcessingMissionBase> dictionary = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();
		Dictionary<int, ILBGamePlayerProcessingMissionBase> dictionary2 = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();
		_1.Clear();
		_1.Clear();
		foreach (ILBGamePlayerProcessingMissionBase item in enumerable)
		{
			ConfigDataMissionInfo configDataMissionInfo = item._0024RHe();
			if (configDataMissionInfo == null || (!item._0024tHe() && configDataMissionInfo.IsClientHide))
			{
				continue;
			}
			if (item._0024tHe())
			{
				int groupId = configDataMissionInfo.GroupId;
				if (groupId != 0)
				{
					if (dictionary.ContainsKey(groupId))
					{
						if (dictionary.TryGetValue(groupId, out var value) && value._0024SHe() > configDataMissionInfo.ID)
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
					if (dictionary2.TryGetValue(groupId2, out var value2) && value2._0024SHe() > configDataMissionInfo.ID)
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
		_1.AddRange(list);
		_1.AddRange(list2);
		foreach (int item4 in enumerable2)
		{
			ConfigDataMissionInfo configDataMissionInfo2 = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item4);
			if (configDataMissionInfo2 != null && configDataMissionInfo2.MissionType == _1)
			{
				_1.Add(configDataMissionInfo2);
			}
		}
	}

	public static void GetMissionList(List<int> _1, ref List<ILBGamePlayerProcessingMissionBase> _1, ref List<ConfigDataMissionInfo> _1)
	{
		_1.Clear();
		_1.Clear();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		foreach (int item in _1)
		{
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(item);
			if (configDataMissionInfo == null)
			{
				continue;
			}
			if (projectUPlayerContext.GamePlayer._0024rxD(item))
			{
				_1.Add(configDataMissionInfo);
				continue;
			}
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024mxD(item);
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				_1.Add(iLBGamePlayerProcessingMissionBase);
			}
		}
		_1.Sort((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2, ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase3) =>
		{
			int num = (iLBGamePlayerProcessingMissionBase2._0024tHe() ? 1 : 0);
			int num2 = (iLBGamePlayerProcessingMissionBase3._0024tHe() ? 1 : 0);
			return (num2 - num != 0) ? (num2 - num) : (iLBGamePlayerProcessingMissionBase2._0024RHe().SortId - iLBGamePlayerProcessingMissionBase3._0024RHe().SortId);
		});
	}

	private static int Compare(ILBGamePlayerProcessingMissionBase _1, ILBGamePlayerProcessingMissionBase _1)
	{
		return _1._0024RHe().SortId - _1._0024RHe().SortId;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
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

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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
			GetMissionRewardIconPath(processingMission._0024SHe(), list);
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
			m_missionType = ((m_processingMissions.Count > 0) ? m_processingMissions.get_Item(0)._0024RHe().MissionType : ((m_completedMissionList.Count > 0) ? m_completedMissionList.get_Item(0).MissionType : MissionType.MissionType_None));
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			string classParam = (m_currIntent as UIIntentReturnable).GetClassParam<string>("title");
			if (classParam != null)
			{
				m_mainCtrl.SetTitle(classParam);
			}
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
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

	public static void GetMissionReward(int _1, Action<bool> _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = projectUPlayerContext.GamePlayer._0024mxD(_1);
		if (projectUPlayerContext.GamePlayer._0024nXD(iLBGamePlayerProcessingMissionBase))
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_DailyMissionGetReward_ArrestWarrantTicketFullTip), () =>
			{
				MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask2 = new MissionCompletedConfirmReqNetTask(_1);
				missionCompletedConfirmReqNetTask2.EventOnStop += (Task task) =>
				{
					OnMissionCompletedConfirmAck(task, _1);
				};
				missionCompletedConfirmReqNetTask2.Start();
			}, null);
		}
		else
		{
			MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask = new MissionCompletedConfirmReqNetTask(_1);
			missionCompletedConfirmReqNetTask.EventOnStop += (Task task) =>
			{
				OnMissionCompletedConfirmAck(task, _1);
			};
			missionCompletedConfirmReqNetTask.Start();
		}
	}

	public static void GetAllMissionReward(MissionType _1, Action<bool> _1)
	{
		MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask = new MissionCompletedAllConfirmReqNetTask(_1);
		missionCompletedAllConfirmReqNetTask.EventOnStop += (Task task) =>
		{
			OnMissionCompletedAllConfirmAck(task, _1);
		};
		missionCompletedAllConfirmReqNetTask.Start();
	}

	private static void OnMissionCompletedAllConfirmAck(Task _1, Action<bool> _1)
	{
		if (!(_1 is MissionCompletedAllConfirmReqNetTask missionCompletedAllConfirmReqNetTask))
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
			if (GameStaticVar.gamePlayer._0024jjD())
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
		_1?.Invoke(missionCompletedAllConfirmReqNetTask.Result == 0);
	}

	private static void OnMissionCompletedConfirmAck(Task _1, Action<bool> _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		if (!(_1 is MissionCompletedConfirmReqNetTask missionCompletedConfirmReqNetTask))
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
			else if (GameStaticVar.gamePlayer._0024nXD(missionCompletedConfirmReqNetTask.MissionInfo))
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(projectUPlayerContext.GamePlayer._0024SXD(missionCompletedConfirmReqNetTask.MissionInfo._0024SHe()), out var _2);
				ShowRewardUITask.StartUITask(_2);
			}
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(missionCompletedConfirmReqNetTask.Result);
		}
		_1?.Invoke(missionCompletedConfirmReqNetTask.Result == 0);
	}

	private void OnGetRewardButtonClick(int _1)
	{
		GetMissionReward(_1, (bool flag) =>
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

	private void OnGetAllRewardButtonClick(UIControllerBase _1)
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

	private void GetMissionRewardIconPath(int _1, List<string> _1)
	{
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(GameStaticVar.gamePlayer._0024SXD(_1));
		if (configDataDropGroupInfo == null)
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(configDataDropGroupInfo.ID, out var _2);
		foreach (BagItem item in _2)
		{
			_1.Add(UIUtility.GetItemIcon(item.m_itemId, item.m_type));
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
