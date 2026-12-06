using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MissionSceneV2 : WMBaseScene
{
	public Transform MissionTypeGroup;

	public Transform MissionPageGroup;

	public GameObject ClickMask;

	private Dictionary<MissionType, List<DailyAndWeeklyMissionData>> _AllMissionListDic = new Dictionary<MissionType, List<DailyAndWeeklyMissionData>>();

	private Dictionary<MissionType, string> _missionNameDic = new Dictionary<MissionType, string>
	{
		{
			MissionType.Trunk,
			HotBehaviour.LANG("1589")
		},
		{
			MissionType.Daily,
			HotBehaviour.LANG("1590")
		},
		{
			MissionType.Weekly,
			HotBehaviour.LANG("1591")
		}
	};

	private Dictionary<MissionType, MissionTypeItemCtrl> _missionTypeDic = new Dictionary<MissionType, MissionTypeItemCtrl>();

	private Dictionary<MissionType, TDWMissionPageCtrl> _missionPageDic = new Dictionary<MissionType, TDWMissionPageCtrl>();

	private Dictionary<MissionType, bool> _missionTypeRedpointDic = new Dictionary<MissionType, bool>();

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		MissionType missionType = MissionType.Trunk;
		if (sceneData.objParam != null)
		{
			missionType = (MissionType)int.Parse(sceneData.objParam.ToString());
		}
		InitScene(missionType);
	}

	private void InitScene(MissionType missionType)
	{
		ToggleGroup component = MissionTypeGroup.GetComponent<ToggleGroup>();
		foreach (KeyValuePair<MissionType, string> missionNameData in _missionNameDic)
		{
			MissionTypeItemCtrl item = MissionTypeItemCtrl.GetItem(MissionTypeGroup);
			item.Init(missionNameData.Key.ToString(), missionNameData.Value, () =>
			{
				RefreshTypeMission(missionNameData.Key);
			});
			item.GetComponent<Toggle>().group = component;
			_missionTypeDic.Add(missionNameData.Key, item);
		}
		_missionTypeDic.get_Item(missionType).gameObject.GetComponent<Toggle>().isOn = true;
	}

	private void RefreshTypeMission(MissionType missionType)
	{
		if (!_AllMissionListDic.ContainsKey(missionType))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("missionType", (object)(int)missionType);
			RpcClient.inst.RpcWait("main.logic_mission.on_getPlayerMissionInfo", dictionary, (object rst) =>
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				LoadRedPointInfo(dictionary2);
				GetMissionData(dictionary2.get_Item("progressInfo") as Dictionary<string, object>, missionType);
				int dailyGetAwardCount = 0;
				if (dictionary2.ContainsKey("DailyGetAwardCount"))
				{
					dailyGetAwardCount = int.Parse(dictionary2.get_Item("DailyGetAwardCount").ToString());
				}
				TDWMissionPageCtrl item = TDWMissionPageCtrl.GetItem(MissionPageGroup);
				item.Init(missionType, _AllMissionListDic.get_Item(missionType), ClickMask, dailyGetAwardCount, (bool redBool) =>
				{
					if (_missionTypeRedpointDic.ContainsKey(missionType))
					{
						_missionTypeRedpointDic.set_Item(missionType, redBool);
					}
					else
					{
						_missionTypeRedpointDic.Add(missionType, redBool);
					}
					LoadRedPoint();
				});
				_missionPageDic.Add(missionType, item);
				ChooseMissionType(missionType);
			}, (string err) =>
			{
				Debug.LogWarning("获取玩家任务信息出错");
			});
		}
		else
		{
			ChooseMissionType(missionType);
		}
	}

	private void LoadRedPointInfo(Dictionary<string, object> _rstDic)
	{
		if (_rstDic.ContainsKey("TrunkRedPoint"))
		{
			bool value = bool.Parse(_rstDic.get_Item("TrunkRedPoint").ToString());
			if (_missionTypeRedpointDic.ContainsKey(MissionType.Trunk))
			{
				_missionTypeRedpointDic.set_Item(MissionType.Trunk, value);
			}
			else
			{
				_missionTypeRedpointDic.Add(MissionType.Trunk, value);
			}
		}
		if (_rstDic.ContainsKey("DailyRedPoint"))
		{
			bool value = bool.Parse(_rstDic.get_Item("DailyRedPoint").ToString());
			if (_missionTypeRedpointDic.ContainsKey(MissionType.Daily))
			{
				_missionTypeRedpointDic.set_Item(MissionType.Daily, value);
			}
			else
			{
				_missionTypeRedpointDic.Add(MissionType.Daily, value);
			}
		}
		if (_rstDic.ContainsKey("WeeklyRedPoint"))
		{
			bool value = bool.Parse(_rstDic.get_Item("WeeklyRedPoint").ToString());
			if (_missionTypeRedpointDic.ContainsKey(MissionType.Weekly))
			{
				_missionTypeRedpointDic.set_Item(MissionType.Weekly, value);
			}
			else
			{
				_missionTypeRedpointDic.Add(MissionType.Weekly, value);
			}
		}
	}

	private void LoadRedPoint()
	{
		foreach (KeyValuePair<MissionType, MissionTypeItemCtrl> item in _missionTypeDic)
		{
			item.Value.ShowRedPoint(_missionTypeRedpointDic.get_Item(item.Key));
		}
	}

	private void ChooseMissionType(MissionType missionType)
	{
		foreach (KeyValuePair<MissionType, TDWMissionPageCtrl> item in _missionPageDic)
		{
			if (item.Key == missionType)
			{
				_missionPageDic.get_Item(item.Key).gameObject.SetActive(value: true);
			}
			else
			{
				_missionPageDic.get_Item(item.Key).gameObject.SetActive(value: false);
			}
		}
	}

	private void GetMissionData(Dictionary<string, object> rst, MissionType missionType)
	{
		if (!_AllMissionListDic.ContainsKey(missionType))
		{
			_AllMissionListDic.Add(missionType, new List<DailyAndWeeklyMissionData>());
		}
		GetMissionTypeData(missionType, rst);
	}

	private void GetMissionTypeData(MissionType type, Dictionary<string, object> missionDic)
	{
		switch (type)
		{
		case MissionType.Trunk:
		case MissionType.Branch:
			GetTypeMissionData(type, missionDic);
			break;
		case MissionType.Daily:
			GetTypeMissionData(type, missionDic);
			break;
		case MissionType.Weekly:
			GetTypeMissionData(type, missionDic);
			break;
		case MissionType.Guide:
		case MissionType.Extra:
			break;
		default:
			Debug.LogWarning(type.ToString() + "任务类型未处理");
			break;
		}
	}

	private void GetTypeMissionData(MissionType type, Dictionary<string, object> missionDic)
	{
		if (missionDic.Count == 0)
		{
			return;
		}
		List<DailyAndWeeklyMissionData> list = new List<DailyAndWeeklyMissionData>();
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dic = type switch
		{
			MissionType.Trunk => LogicCache.DicNormalMissionByIdConfig, 
			MissionType.Daily => LogicCache.DicDailyMissionConfig, 
			MissionType.Weekly => LogicCache.DicWeeklyMissionConfig, 
			_ => LogicCache.DicNormalMissionByIdConfig, 
		};
		foreach (KeyValuePair<string, object> item in missionDic)
		{
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(int.Parse(item.Key), dic);
			Dictionary<string, object> severData = missionDic.get_Item(dicByKey.get_Item("id")) as Dictionary<string, object>;
			DailyAndWeeklyMissionData oneMissionData = GetOneMissionData(type, dicByKey, severData);
			list.Add(oneMissionData);
		}
		MissionSort(type, list);
		_AllMissionListDic.get_Item(type).AddRange(list);
	}

	private void MissionSort(MissionType type, List<DailyAndWeeklyMissionData> tempList)
	{
		if (type != MissionType.Trunk)
		{
			return;
		}
		DailyAndWeeklyMissionData[] array = new DailyAndWeeklyMissionData[tempList.Count];
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(0, LogicCache.DicMissionConfig);
		string[] array2 = dicByKey.get_Item("normal_mission").Split(';');
		foreach (DailyAndWeeklyMissionData temp in tempList)
		{
			int num = Array.IndexOf(array2, temp.Id);
			if (num == -1)
			{
				num = tempList.Count - 1;
				Debug.LogError("检查任务id" + temp.Id + "不存在t_mission_config主线配置中");
			}
			array[num] = temp;
		}
		tempList.Clear();
		tempList.AddRange(array);
	}

	public static DailyAndWeeklyMissionData GetOneMissionData(MissionType type, IReadOnlyDictionary<string, string> staticData, Dictionary<string, object> severData)
	{
		DailyAndWeeklyMissionData dailyAndWeeklyMissionData = new DailyAndWeeklyMissionData();
		dailyAndWeeklyMissionData.Id = staticData.get_Item("id");
		dailyAndWeeklyMissionData.Name = staticData.get_Item("name");
		dailyAndWeeklyMissionData.Type = type;
		dailyAndWeeklyMissionData.ConditionType = (MissionConditionType)int.Parse(staticData.get_Item("condition_type"));
		dailyAndWeeklyMissionData.Desc = staticData.get_Item("desc");
		dailyAndWeeklyMissionData.Award = staticData.get_Item("award");
		dailyAndWeeklyMissionData.GotoType = (GotoType)int.Parse(staticData.get_Item("goto_type"));
		dailyAndWeeklyMissionData.GotoParam = staticData.get_Item("goto_param");
		dailyAndWeeklyMissionData.Param = staticData.get_Item("param");
		if (severData != null)
		{
			dailyAndWeeklyMissionData.Complete = bool.Parse(severData.get_Item("complete").ToString());
			dailyAndWeeklyMissionData.Progress = new List<int>();
			List<object> list = severData.get_Item("progress") as List<object>;
			for (int i = 0; i < list.Count; i++)
			{
				dailyAndWeeklyMissionData.Progress.Add(int.Parse(list.get_Item(i).ToString()));
			}
			dailyAndWeeklyMissionData.GetTime = long.Parse(severData.get_Item("getTime").ToString());
			dailyAndWeeklyMissionData.IsGotAward = bool.Parse(severData.get_Item("haveGet").ToString());
		}
		else
		{
			Debug.LogError("存在为空，默认设置为了已完成");
			dailyAndWeeklyMissionData.Complete = true;
			dailyAndWeeklyMissionData.IsGotAward = true;
		}
		return dailyAndWeeklyMissionData;
	}

	public void OnClickClose()
	{
		WMSceneManager.inst.ReturnScene();
	}

	public void OnClickReturnMainscene()
	{
		if (WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene)
		{
			OnClickClose();
			return;
		}
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.Forward(Scenes.MainScene);
	}
}
