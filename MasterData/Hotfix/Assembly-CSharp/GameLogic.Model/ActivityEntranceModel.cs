using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using HttpProto;

namespace GameLogic.Model;

public class ActivityEntranceModel : IDataModel
{
	private List<ProtoData_Activity_DungeonMultip> _activity_DungeonMultips;

	private List<CommonActivityData> _activityDataList;

	public List<CommonActivityData> ActivityDataList => _activityDataList;

	public List<CommonActivityData> ActivatedActivityDataList
	{
		get
		{
			List<CommonActivityData> list = new List<CommonActivityData>();
			for (int i = 0; i < _activityDataList.Count; i++)
			{
				list.Add(_activityDataList.get_Item(i));
			}
			list.Sort((CommonActivityData a, CommonActivityData b) => b.Sort - a.Sort);
			return list;
		}
	}

	public List<CommonActivityData> ActivatedBannerList
	{
		get
		{
			List<CommonActivityData> list = new List<CommonActivityData>();
			for (int i = 0; i < _activityDataList.Count; i++)
			{
				CommonActivityData commonActivityData = _activityDataList.get_Item(i);
				if (commonActivityData.ShowMainBanner && commonActivityData.IsOpen && !commonActivityData.IsRecharge)
				{
					list.Add(commonActivityData);
				}
			}
			return list;
		}
	}

	public List<CommonActivityData> ActivatedRechargeBannerList
	{
		get
		{
			List<CommonActivityData> list = new List<CommonActivityData>();
			for (int i = 0; i < _activityDataList.Count; i++)
			{
				CommonActivityData commonActivityData = _activityDataList.get_Item(i);
				if (commonActivityData.ShowMainBanner && commonActivityData.IsOpen && commonActivityData.IsRecharge)
				{
					list.Add(commonActivityData);
				}
			}
			return list;
		}
	}

	public void Dispose()
	{
		_activityDataList.Clear();
		_activityDataList = null;
	}

	public void Reset()
	{
		InitData();
	}

	private void InitData()
	{
		InitLocalData();
		InitServerData();
	}

	private void InitLocalData()
	{
		_activityDataList = new List<CommonActivityData>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Activity> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			CSV_Activity cSV_Activity = ClientCsvCacheSystem.Get_activity(dataList.get_Item(i).ID);
			if (cSV_Activity != null)
			{
				_activityDataList.Add(new CommonActivityData(dataList.get_Item(i), cSV_Activity));
			}
		}
	}

	private void InitServerData()
	{
		string url = Proto_ActivityInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ActivityInfo proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto.DATA != null && proto.DATA.newUserTask != null)
				{
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>().NewPlayer.UpdateStageRewardInfo(proto.DATA.newUserTask);
					if (proto.DATA.mainLineTasks != null)
					{
						for (int i = 0; i < proto.DATA.mainLineTasks.Length; i++)
						{
							ProtoData_ActivityInfoDataMainLineTask protoData_ActivityInfoDataMainLineTask = proto.DATA.mainLineTasks[i];
							if (protoData_ActivityInfoDataMainLineTask != null)
							{
								GameData_Activity data = Singleton<DataHub>.Get().GetData<GameData_Activity>(protoData_ActivityInfoDataMainLineTask.activity_id);
								if (data == null)
								{
									Debug.LogError("no activity: " + protoData_ActivityInfoDataMainLineTask.activity_id);
								}
								else if (data.subType == 8)
								{
									MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>().MainLine.UpdateStageRewardInfo(protoData_ActivityInfoDataMainLineTask.rewards);
									break;
								}
							}
						}
					}
					if (proto.DATA.dungeonMultipInfos != null)
					{
						_activity_DungeonMultips = new List<ProtoData_Activity_DungeonMultip>(proto.DATA.dungeonMultipInfos);
					}
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
		MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_LevelTask>().RP_Init();
	}

	public void RefreshActivatedDataList()
	{
		bool flag = false;
		for (int i = 0; i < _activityDataList.Count; i++)
		{
			CommonActivityData commonActivityData = _activityDataList.get_Item(i);
			flag |= commonActivityData.RefreshStatus();
		}
		if (flag)
		{
			Singleton<SignalManager>.Get().Find<Signal_ActivityStatusChanged>()?.Invoke();
		}
	}

	public void UpdateActivityDungeonMultip(int activity_id, int count)
	{
		if (_activity_DungeonMultips == null)
		{
			return;
		}
		for (int i = 0; i < _activity_DungeonMultips.Count; i++)
		{
			if (_activity_DungeonMultips.get_Item(i).activity_id == activity_id)
			{
				_activity_DungeonMultips.get_Item(i).count = count;
				break;
			}
		}
	}

	public int GetActivityDungeonMultipCount(int activity_id)
	{
		if (_activity_DungeonMultips != null)
		{
			for (int i = 0; i < _activity_DungeonMultips.Count; i++)
			{
				if (_activity_DungeonMultips.get_Item(i).activity_id == activity_id)
				{
					return _activity_DungeonMultips.get_Item(i).count;
				}
			}
		}
		return 0;
	}
}
