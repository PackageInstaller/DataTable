using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.GameModules.MessageModule;

public class ActivityManager : IDisposable
{
	private List<ProtoData_Activity_SignInfo> _activity_SignInfos;

	private List<ProtoData_Activity_CollectionInfo> _activity_CollectionInfos;

	private ProtoData_ActivityCircuit_Info _activity_circuitInfo;

	private Dictionary<int, List<int>> _dictCombinationActitity = new Dictionary<int, List<int>>();

	private ActivityManager()
	{
	}

	public void Dispose()
	{
	}

	public void UpdateCombinationActitity()
	{
		_dictCombinationActitity.Clear();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Activity> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (!dataList.get_Item(i).subActivitys.IsNullOrEmpty())
			{
				List<int> value = dataList.get_Item(i).subActivitys.ParseIntFromStr_noCache();
				_dictCombinationActitity.Add(dataList.get_Item(i).ID, value);
			}
		}
	}

	public void UpdateServerActivityInfo(Action success, Action<Proto_ActivityInfo, string> fail)
	{
		string url = Proto_ActivityInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ActivityInfo proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto.DATA != null && proto.DATA.newUserTask != null)
				{
					if (proto.DATA.signInfos != null)
					{
						_activity_SignInfos = new List<ProtoData_Activity_SignInfo>(proto.DATA.signInfos);
					}
					if (proto.DATA.collectionInfos != null)
					{
						_activity_CollectionInfos = new List<ProtoData_Activity_CollectionInfo>(proto.DATA.collectionInfos);
					}
					success?.Invoke();
				}
			}
			else
			{
				fail?.Invoke(proto, errorOrText);
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	public bool CheckIsSubActivity(int activity_id)
	{
		foreach (KeyValuePair<int, List<int>> item in _dictCombinationActitity)
		{
			if (item.Value.Contains(activity_id))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckActivitySignRewardCanGet(int activity_id)
	{
		ProtoData_Activity_SignInfo activitySignInInfo = GetActivitySignInInfo(activity_id);
		int count = activitySignInInfo.count;
		int num = (Misc.CheckIsNextDay(activitySignInInfo.updatedAt) ? (count + 1) : 0);
		List<CSV_ActivitySignIn> list = ClientCsvCacheSystem.Get_activitySignList(activity_id);
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				int num2 = i + 1;
				if (count < num2 && num == num2)
				{
					return true;
				}
			}
		}
		return false;
	}

	public ProtoData_Activity_SignInfo GetActivitySignInInfo(int activity_id)
	{
		if (_activity_SignInfos != null)
		{
			for (int i = 0; i < _activity_SignInfos.Count; i++)
			{
				if (_activity_SignInfos.get_Item(i).activity_id == activity_id)
				{
					return _activity_SignInfos.get_Item(i);
				}
			}
		}
		return new ProtoData_Activity_SignInfo
		{
			activity_id = activity_id,
			count = 0,
			updatedAt = 0L
		};
	}

	public void UpdateActivitySignInInfo(ProtoData_Activity_SignInfo signInfo, int activity_id)
	{
		if (signInfo == null)
		{
			return;
		}
		signInfo.activity_id = activity_id;
		if (_activity_SignInfos != null)
		{
			for (int i = 0; i < _activity_SignInfos.Count; i++)
			{
				if (_activity_SignInfos.get_Item(i).activity_id == signInfo.activity_id)
				{
					_activity_SignInfos.get_Item(i).count = signInfo.count;
					_activity_SignInfos.get_Item(i).updatedAt = signInfo.updatedAt;
					return;
				}
			}
			_activity_SignInfos.Add(signInfo);
		}
		else
		{
			_activity_SignInfos = new List<ProtoData_Activity_SignInfo> { signInfo };
		}
	}

	public void proto_ActivitySignIn_SignInReward(int rewardId, int activity_id)
	{
		string url = Proto_ActivitySignIn_SignInReward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ActivitySignIn_SignInReward proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.addItemList);
				CommonUI.ShowRewardList(proto.DATA.addItemList);
				UpdateActivitySignInInfo(proto.DATA.signInfo, activity_id);
				Singleton<RedManager>.Get().UpdateActivityMaiQiSignRed();
				Singleton<SignalManager>.Get().Find<Signal_Flush_ActivitySignIn_ShowPanel>()?.Invoke(activity_id);
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, rewardId);
	}

	public void CheckShowActivitySign()
	{
		List<CommonActivityData> activatedDatas = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetActivatedDatas(EnumActivitySubType.MaiQiSign);
		for (int i = 0; i < activatedDatas.Count; i++)
		{
			if (!activatedDatas.get_Item(i).IsOpen)
			{
				continue;
			}
			int activity_id = activatedDatas.get_Item(i).csvData.ID;
			if (Singleton<ActivityManager>.Get().CheckActivitySignRewardCanGet(activity_id))
			{
				if (GLMisc.CheckTodayNotTip("MaiQiSignShowPopup" + activity_id))
				{
					break;
				}
				GLMisc.SetTodayNotTip("MaiQiSignShowPopup" + activity_id);
				MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, Name_UI.UI_ActivitySign + activity_id, WaitActionSort.ActivitySign, () =>
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivitySign + activity_id });
					Singleton<SignalManager>.Get().Find<Signal_Flush_ActivitySignIn_ShowPanel>()?.Invoke(activity_id);
				});
			}
		}
	}

	public bool CheckActivityCollectionUnlock(string lockStr)
	{
		if (lockStr.IsNullOrEmpty())
		{
			return true;
		}
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(lockStr);
		for (int i = 0; i < list.Count; i++)
		{
			VecInt2 vecInt = list.get_Item(i);
			if (vecInt.x == 1)
			{
				if (Singleton<PlayerManager>.Get().Master.Level < vecInt.y)
				{
					return false;
				}
				continue;
			}
			if (vecInt.x == 2)
			{
				if (!Singleton<DungeonDataManager>.Get().IsDungeonPassed(vecInt.y))
				{
					return false;
				}
				continue;
			}
			return false;
		}
		return true;
	}

	public bool IsActivityCollectionGetted(int activity_id, int collectId)
	{
		if (_activity_CollectionInfos != null)
		{
			for (int i = 0; i < _activity_CollectionInfos.Count; i++)
			{
				ProtoData_Activity_CollectionInfo protoData_Activity_CollectionInfo = _activity_CollectionInfos.get_Item(i);
				if (protoData_Activity_CollectionInfo.activity_id == activity_id && protoData_Activity_CollectionInfo.rewards != null)
				{
					return protoData_Activity_CollectionInfo.rewards.Contains(collectId);
				}
			}
		}
		return false;
	}

	public void proto_Activity_Collection_Reward(int activity_id, int collectId)
	{
		string url = Proto_Activity_Collection_Reward.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Activity_Collection_Reward proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				UpdateActivityCollectInfo(activity_id, collectId);
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
				CommonUI.ShowRewardList(proto.DATA);
				Singleton<SignalManager>.Get().Find<Signal_Flush_ActivityCollect_RewardGet>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, collectId);
	}

	public void UpdateActivityCollectInfo(int activity_id, int collectId)
	{
		if (_activity_CollectionInfos == null)
		{
			_activity_CollectionInfos = new List<ProtoData_Activity_CollectionInfo>();
		}
		for (int i = 0; i < _activity_CollectionInfos.Count; i++)
		{
			ProtoData_Activity_CollectionInfo protoData_Activity_CollectionInfo = _activity_CollectionInfos.get_Item(i);
			if (protoData_Activity_CollectionInfo.activity_id == activity_id)
			{
				if (protoData_Activity_CollectionInfo.rewards != null)
				{
					List<int> list = new List<int>(protoData_Activity_CollectionInfo.rewards);
					list.Add(collectId);
					protoData_Activity_CollectionInfo.rewards = list.ToArray();
				}
				else
				{
					List<int> list2 = new List<int>();
					list2.Add(collectId);
					protoData_Activity_CollectionInfo.rewards = list2.ToArray();
				}
				return;
			}
		}
		ProtoData_Activity_CollectionInfo protoData_Activity_CollectionInfo2 = new ProtoData_Activity_CollectionInfo();
		protoData_Activity_CollectionInfo2.activity_id = activity_id;
		List<int> list3 = new List<int>();
		list3.Add(collectId);
		protoData_Activity_CollectionInfo2.rewards = list3.ToArray();
		_activity_CollectionInfos.Add(protoData_Activity_CollectionInfo2);
	}

	public bool CheckCircuitChapterFinish(int chapterId)
	{
		List<GameData_CircuitDungeon> circuitDungeons = DataMisc.GetCircuitDungeons(chapterId);
		for (int i = 0; i < circuitDungeons.Count; i++)
		{
			if (!CheckCircuitDungeonRewardGot(circuitDungeons.get_Item(i).ID))
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckCircuitChapterAllFinish(int actId)
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Circuit> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).ActivityId == actId && dataList.get_Item(i).Type == 0 && !CheckCircuitChapterRewardGot(dataList.get_Item(i).ID))
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckCircuitChapterRewardGot(int chapterId)
	{
		if (_activity_circuitInfo != null && _activity_circuitInfo.chapterList != null)
		{
			return _activity_circuitInfo.chapterList.Contains(chapterId);
		}
		return false;
	}

	public bool CheckCircuitDungeonRewardGot(int dungeonId)
	{
		if (_activity_circuitInfo != null && _activity_circuitInfo.dungeonList != null)
		{
			return _activity_circuitInfo.dungeonList.Contains(dungeonId);
		}
		return false;
	}

	public void proto_ActivityCircuit_Info(int actId, Action finalCallback)
	{
		string url = Proto_ActivityCircuit_Info.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ActivityCircuit_Info proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				_activity_circuitInfo = proto.DATA;
				finalCallback?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, actId);
	}

	public void proto_ActivityCircuit_DungeonReawrd(int dungeonId, Action finalCallback)
	{
		string url = Proto_ActivityCircuit_DungeonReawrd.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ActivityCircuit_DungeonReawrd proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				UpdateCircuitDungeonInfo(dungeonId);
				Singleton<RedManager>.Get().UpdateCircuitActivityRewardRed();
				Singleton<RedManager>.Get().UpdateCircuitActivityRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_CircuitActivity_RewardCanGetRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Activity_RewardGet>()?.Invoke();
				if (proto.DATA.Length != 0)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
					CommonUI.ShowRewardList(proto.DATA, null, null, finalCallback);
				}
				else
				{
					finalCallback?.Invoke();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, dungeonId);
	}

	public void proto_ActivityCircuit_ChapterReawrd(List<int> list, Action finalCallback)
	{
		string url = Proto_ActivityCircuit_ChapterReawrd.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ActivityCircuit_ChapterReawrd proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				UpdateCircuitChapterInfo(list);
				if (proto.DATA.Length != 0)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
					CommonUI.ShowRewardList(proto.DATA);
				}
				Singleton<RedManager>.Get().UpdateCircuitActivityRewardRed();
				Singleton<RedManager>.Get().UpdateCircuitActivityRed();
				Singleton<SignalManager>.Get().Find<RedUpdate_CircuitActivity_RewardCanGetRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Activity_RewardGet>()?.Invoke();
				finalCallback?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, list);
	}

	private void UpdateCircuitDungeonInfo(int dungeonId)
	{
		if (_activity_circuitInfo == null)
		{
			_activity_circuitInfo = new ProtoData_ActivityCircuit_Info();
		}
		if (_activity_circuitInfo.dungeonList == null)
		{
			_activity_circuitInfo.dungeonList = new int[1] { dungeonId };
		}
		if (!_activity_circuitInfo.dungeonList.Contains(dungeonId))
		{
			List<int> list = new List<int>(_activity_circuitInfo.dungeonList);
			list.Add(dungeonId);
			_activity_circuitInfo.dungeonList = list.ToArray();
		}
	}

	private void UpdateCircuitChapterInfo(List<int> list)
	{
		if (_activity_circuitInfo == null)
		{
			_activity_circuitInfo = new ProtoData_ActivityCircuit_Info();
		}
		if (_activity_circuitInfo.chapterList == null)
		{
			_activity_circuitInfo.chapterList = list.ToArray();
		}
		List<int> list2 = new List<int>(_activity_circuitInfo.chapterList);
		for (int i = 0; i < list.Count; i++)
		{
			if (!list2.Contains(list.get_Item(i)))
			{
				list2.Add(list.get_Item(i));
			}
		}
		_activity_circuitInfo.chapterList = list2.ToArray();
	}
}
