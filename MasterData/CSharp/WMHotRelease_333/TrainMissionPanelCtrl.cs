using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TrainMissionPanelCtrl : WMBaseDialog
{
	public Text Name1;

	public Text Name2;

	public GameObject GetAllAward;

	public Transform ItemParent;

	public Text ProgressText;

	public RectTransform TitleGroup;

	private int _finishCount;

	private int _completeCount;

	private List<DailyAndWeeklyMissionData> _dataList = new List<DailyAndWeeklyMissionData>();

	private List<TrainMissionItemCtrl> _itemList = new List<TrainMissionItemCtrl>();

	private IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> _trainMissionConfig;

	private UIItemPoolComponent<TrainMissionItemCtrl> _missionPool;

	private CallbackVoid _callback;

	private bool _isHaveAwards;

	public static void Show(int activityId, CallbackVoid callback)
	{
		TrainMissionPanelCtrl trainMissionPanelCtrl = LogicUtils.AddChild<TrainMissionPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/ActivityScene/TrainMissionPanel", -1, string.Empty);
		trainMissionPanelCtrl.Init(activityId, callback);
	}

	private new void OnDestroy()
	{
		base.OnDestroy();
		_missionPool.Clear();
	}

	private new void Awake()
	{
		base.Awake();
		_missionPool = new UIItemPoolComponent<TrainMissionItemCtrl>();
		_missionPool.Init(CreateMission, HideMission);
	}

	private void Init(int activityId, CallbackVoid callback)
	{
		LayoutRebuilder.ForceRebuildLayoutImmediate(TitleGroup);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityChapterConfig.get_Item(8 + "_" + activityId);
		Name1.text = readOnlyDictionary.get_Item("title");
		string[] array = readOnlyDictionary.get_Item("activity_name_2").Split(';');
		Name2.text = array[0];
		RequestAndInit(callback);
	}

	private void RequestAndInit(CallbackVoid callback)
	{
		_callback = callback;
		_dataList.Clear();
		_isHaveAwards = false;
		_trainMissionConfig = LogicCache.DicTrainMissionConfig;
		RpcClient.inst.RpcWait("main.logic_guide.on_getPlayerTrainMissionInfo", null, (object rst) =>
		{
			_finishCount = 0;
			_completeCount = 0;
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			foreach (KeyValuePair<string, object> item in dictionary)
			{
				Dictionary<string, object> dictionary2 = item.Value as Dictionary<string, object>;
				IReadOnlyDictionary<string, string> readOnlyDictionary = _trainMissionConfig.get_Item(item.Key);
				DailyAndWeeklyMissionData dailyAndWeeklyMissionData = new DailyAndWeeklyMissionData
				{
					Id = item.Key,
					Type = MissionType.Train,
					ConditionType = (MissionConditionType)int.Parse(readOnlyDictionary.get_Item("condition_type")),
					Desc = readOnlyDictionary.get_Item("desc"),
					Award = readOnlyDictionary.get_Item("award"),
					Complete = bool.Parse(dictionary2.get_Item("complete").ToString()),
					Param = readOnlyDictionary.get_Item("param"),
					Progress = new List<int>()
				};
				List<object> list = dictionary2.get_Item("progress") as List<object>;
				for (int i = 0; i < list.Count; i++)
				{
					dailyAndWeeklyMissionData.Progress.Add(int.Parse(list.get_Item(i).ToString()));
				}
				dailyAndWeeklyMissionData.GetTime = long.Parse(dictionary2.get_Item("getTime").ToString());
				dailyAndWeeklyMissionData.ActiveMissionOnGetAward = readOnlyDictionary.get_Item("active_mission").Split(';');
				dailyAndWeeklyMissionData.GotoType = GotoType.Train;
				dailyAndWeeklyMissionData.GotoParam = readOnlyDictionary.get_Item("goto_param");
				if (dailyAndWeeklyMissionData.GetTime == 0)
				{
					dailyAndWeeklyMissionData.IsGotAward = false;
					if (dailyAndWeeklyMissionData.Complete)
					{
						_completeCount++;
					}
				}
				else
				{
					dailyAndWeeklyMissionData.IsGotAward = true;
					_finishCount++;
				}
				_dataList.Add(dailyAndWeeklyMissionData);
				if (!_isHaveAwards && dailyAndWeeklyMissionData.Complete && dailyAndWeeklyMissionData.GetTime == 0)
				{
					_isHaveAwards = true;
				}
			}
			RefreshUI();
		}, (string err) =>
		{
			Debug.LogWarning("请求新手训练通关奖励数据出错: " + err);
		});
	}

	private void RefreshUI()
	{
		GetAllAward.SetActive(_isHaveAwards);
		if (_dataList.Count == 0)
		{
			ProgressText.text = "<color=#dc9321>" + 0 + "</color>/" + 0;
			return;
		}
		ProgressText.text = "<color=#dc9321>" + _finishCount + "</color>/" + _dataList.Count;
		_dataList.Sort(Sort);
		for (int i = 0; i < _itemList.Count; i++)
		{
			_missionPool.HideObject(_itemList.get_Item(i));
		}
		_itemList.Clear();
		for (int j = 0; j < _dataList.Count; j++)
		{
			TrainMissionItemCtrl trainMissionItemCtrl = _missionPool.GetObject();
			trainMissionItemCtrl.gameObject.SetActive(value: true);
			trainMissionItemCtrl.transform.SetAsLastSibling();
			trainMissionItemCtrl.Init(_dataList.get_Item(j), () =>
			{
				_finishCount++;
				ProgressText.text = "<color=#dc9321>" + _finishCount + "</color>/" + _dataList.Count;
				_completeCount--;
				_isHaveAwards = _completeCount > 0;
				GetAllAward.SetActive(_isHaveAwards);
				if (!_isHaveAwards && _callback != null)
				{
					_callback();
				}
			});
			_itemList.Add(trainMissionItemCtrl);
		}
	}

	private int Sort(DailyAndWeeklyMissionData a, DailyAndWeeklyMissionData b)
	{
		if (!a.IsGotAward && b.IsGotAward)
		{
			return -1;
		}
		if (a.IsGotAward && !b.IsGotAward)
		{
			return 1;
		}
		if (a.IsGotAward && b.IsGotAward)
		{
			return (int.Parse(a.Id) > int.Parse(b.Id)) ? 1 : (-1);
		}
		if (a.Complete && !b.Complete)
		{
			return -1;
		}
		if (!a.Complete && b.Complete)
		{
			return 1;
		}
		return (int.Parse(a.Id) > int.Parse(b.Id)) ? 1 : (-1);
	}

	public void OnClickGetAll()
	{
		if (!_isHaveAwards)
		{
			return;
		}
		RpcClient.inst.RpcWait("main.logic_guide.on_get_all_new_trainer_awards", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			string data = dictionary.get_Item("totalAwards").ToString();
			if (int.Parse(dictionary.get_Item("code").ToString()) != 0)
			{
				AlertManager.ShowMini(HotBehaviour.LANG("431"));
			}
			else
			{
				RequestAndInit(_callback);
				CommonResSceneCtrl.inst.ShowItems(data, (bool isDrawAgain) =>
				{
				}, isDrawCard: false);
				if (dictionary.ContainsKey("trainLastTime"))
				{
					long num = int.Parse(dictionary.get_Item("trainLastTime").ToString());
					if (num != 0)
					{
						LocalPlayer.inst.model.RefreshTrainLastTime(num);
					}
				}
				if (_callback != null)
				{
					_callback();
				}
			}
		}, (string err) =>
		{
			Debug.LogError("TrainMissionScene.OnClickGetAll error: " + err);
		});
	}

	public void OnClickClose()
	{
		HideDialog();
	}

	private TrainMissionItemCtrl CreateMission()
	{
		return TrainMissionItemCtrl.GetItem(ItemParent);
	}

	private void HideMission(TrainMissionItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}
}
