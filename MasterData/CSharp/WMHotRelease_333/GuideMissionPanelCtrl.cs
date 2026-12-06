using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GuideMissionPanelCtrl : ActivityBaseCtrl
{
	public GameObject StageResGroup;

	public RectTransform StageProgress;

	public Text NowStage;

	public Text MaxStage;

	public ToggleGroup StagesGroup;

	public GameObject MissionGroup;

	public GameObject StageFinfishBtn;

	public GameObject StageNotFinfishBtn;

	public GameObject StageHadGetBtn;

	public GameObject MissionPanel;

	public GameObject GuideFinishPanel;

	public GameObject FinishResGroup;

	public GameObject Mask;

	public GameObject HidePanel;

	private List<string> _missionIds = new List<string>();

	private Dictionary<string, DailyAndWeeklyMissionData> _dataDic = new Dictionary<string, DailyAndWeeklyMissionData>();

	private Dictionary<int, List<string>> _stageMissions = new Dictionary<int, List<string>>();

	private Dictionary<string, GuideMissionItem> _missionItemDic = new Dictionary<string, GuideMissionItem>();

	private List<string> _completeMissions = new List<string>();

	private List<DailyAndWeeklyMissionData> _gotAwardMission = new List<DailyAndWeeklyMissionData>();

	private List<DailyAndWeeklyMissionData> _noCompleteAwardMission = new List<DailyAndWeeklyMissionData>();

	private int _nowStage = -1;

	private int _openStage;

	private List<StageItemCtrl> _stageList = new List<StageItemCtrl>();

	private bool _isFinish;

	private const int _tigerCardId = 1001;

	private ActivitySceneCtrl _activitySceneCtrl;

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activitySceneCtrl = activitySceneCtrl;
		_activityId = activityId;
		RefreshMissionInfo();
	}

	private void RefreshMissionInfo()
	{
		RpcClient.inst.RpcWait("main.logic_activity.on_guide_mission", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			GetGuideMissionData(dictionary.get_Item("progressInfo") as Dictionary<string, object>);
			_nowStage = -1;
			_openStage = int.Parse(dictionary.get_Item("nowStage").ToString());
			_isFinish = bool.Parse(dictionary.get_Item("isFinish").ToString());
			IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicGuideMissionInfos = LogicCache.DicGuideMissionInfos;
			_stageMissions.Clear();
			foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item2 in dicGuideMissionInfos)
			{
				IReadOnlyDictionary<string, string> value = item2.Value;
				int num = int.Parse(value.get_Item("stage"));
				if (num != -1)
				{
					string item = value.get_Item("id");
					if (!_stageMissions.ContainsKey(num))
					{
						List<string> value2 = new List<string> { item };
						_stageMissions.Add(num, value2);
					}
					_stageMissions.get_Item(num).Add(item);
				}
			}
			MaxStage.text = _stageMissions.Count.ToString("00");
			if (_openStage > _stageMissions.Count)
			{
				ShowFinishPanel();
			}
			else
			{
				MissionPanel.SetActive(value: true);
				GuideFinishPanel.SetActive(value: false);
				GetAllMission();
				GetAllStage();
			}
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void GetAllStage()
	{
		_stageList.Clear();
		StagesGroup.transform.DestroyAllChildren();
		for (int i = 0; i < _stageMissions.Count; i++)
		{
			StageItemCtrl item = StageItemCtrl.GetItem(StagesGroup.gameObject);
			bool isLock = i >= _openStage;
			item.Init(i + 1, isLock, StagesGroup, ShowMission);
			_stageList.Add(item);
		}
		_stageList.get_Item(_openStage - 1).ToggleStage.isOn = true;
	}

	private void ShowMission(bool _isLock, object stage)
	{
		int num = int.Parse(stage.ToString());
		if (num != _nowStage)
		{
			_nowStage = num;
			if (_isLock)
			{
				HidePanel.SetActive(value: true);
			}
			else
			{
				HidePanel.SetActive(value: false);
			}
			ChangeStageAwardShow();
			List<string> list = _stageMissions.get_Item(_nowStage);
			for (int i = 0; i < _missionIds.Count; i++)
			{
				string text = _missionIds.get_Item(i);
				bool active = list.Contains(text);
				_missionItemDic.get_Item(text).gameObject.SetActive(active);
				_missionItemDic.get_Item(text).ShowMask(_isLock);
			}
		}
	}

	private void ChangeStageAwardShow()
	{
		NowStage.text = _nowStage.ToString("00");
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(_nowStage, LogicCache.DicGuideMissionStageInfos);
		string[] array = dicByKey.get_Item("award").Split(';');
		StageResGroup.transform.DestroyAllChildren();
		for (int i = 0; i < array.Length; i++)
		{
			MissionResItemCtrl item = MissionResItemCtrl.GetItem(StageResGroup, null);
			string[] array2 = array[i].Split('-');
			item.ShowResUIInMission(int.Parse(array2[1]), array2[2]);
		}
		if (_nowStage < _openStage)
		{
			StageFinfishBtn.SetActive(value: false);
			StageNotFinfishBtn.SetActive(value: false);
			StageHadGetBtn.SetActive(value: true);
			Mask.SetActive(value: true);
		}
		else if (_nowStage == _openStage)
		{
			StageFinfishBtn.SetActive(_isFinish);
			StageNotFinfishBtn.SetActive(!_isFinish);
			StageHadGetBtn.SetActive(value: false);
			Mask.SetActive(value: false);
		}
		else
		{
			StageFinfishBtn.SetActive(value: false);
			StageNotFinfishBtn.SetActive(value: true);
			StageHadGetBtn.SetActive(value: false);
			Mask.SetActive(value: false);
		}
		StageProgress.sizeDelta = new Vector2(280f * ((float)_nowStage / (float)_stageMissions.Count), StageProgress.sizeDelta.y);
	}

	private void GetAllMission()
	{
		_missionItemDic.Clear();
		_gotAwardMission.Clear();
		_noCompleteAwardMission.Clear();
		_completeMissions.Clear();
		MissionGroup.transform.DestroyAllChildren();
		for (int i = 0; i < _missionIds.Count; i++)
		{
			DailyAndWeeklyMissionData dailyAndWeeklyMissionData = _dataDic.get_Item(_missionIds.get_Item(i));
			if (dailyAndWeeklyMissionData.IsGotAward)
			{
				_gotAwardMission.Add(dailyAndWeeklyMissionData);
			}
			else if (dailyAndWeeklyMissionData.Complete)
			{
				GuideMissionItem guideMissionItem = GuideMissionItem.GetGuideMissionItem(MissionGroup.transform);
				guideMissionItem.InitShow(dailyAndWeeklyMissionData, FinishNowStageMission, CheckAllAward);
				_missionItemDic.Add(dailyAndWeeklyMissionData.Id, guideMissionItem);
				_completeMissions.Add(dailyAndWeeklyMissionData.Id);
			}
			else
			{
				_noCompleteAwardMission.Add(dailyAndWeeklyMissionData);
			}
		}
		for (int j = 0; j < _noCompleteAwardMission.Count; j++)
		{
			GuideMissionItem guideMissionItem2 = GuideMissionItem.GetGuideMissionItem(MissionGroup.transform);
			guideMissionItem2.InitShow(_noCompleteAwardMission.get_Item(j), FinishNowStageMission, CheckAllAward, RefreshMissionInfo);
			_missionItemDic.Add(_noCompleteAwardMission.get_Item(j).Id, guideMissionItem2);
		}
		for (int k = 0; k < _gotAwardMission.Count; k++)
		{
			GuideMissionItem guideMissionItem3 = GuideMissionItem.GetGuideMissionItem(MissionGroup.transform);
			guideMissionItem3.InitShow(_gotAwardMission.get_Item(k), FinishNowStageMission, CheckAllAward);
			_missionItemDic.Add(_gotAwardMission.get_Item(k).Id, guideMissionItem3);
		}
	}

	private void FinishNowStageMission(bool isFinish)
	{
		if (isFinish)
		{
			_isFinish = isFinish;
			StageFinfishBtn.SetActive(_isFinish);
			StageNotFinfishBtn.SetActive(!_isFinish);
		}
	}

	private void CheckAllAward(string Id)
	{
		if (_completeMissions.Contains(Id))
		{
			_completeMissions.Remove(Id);
		}
		List<string> list = _stageMissions.get_Item(_nowStage);
		bool flag = true;
		for (int i = 0; i < list.Count; i++)
		{
			if (_completeMissions.Contains(list.get_Item(i)))
			{
				flag = false;
			}
		}
		if (!flag)
		{
		}
	}

	public void OnClickGetAllAward()
	{
		List<string> list = _stageMissions.get_Item(_nowStage);
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			DailyAndWeeklyMissionData dailyAndWeeklyMissionData = _dataDic.get_Item(list.get_Item(i));
			if (!dailyAndWeeklyMissionData.IsGotAward && dailyAndWeeklyMissionData.Complete)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		RpcClient.inst.RpcWait("main.logic_mission.on_getGuideAllAward", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			string text = dictionary.get_Item("missionIdArr").ToString();
			bool isFinish = bool.Parse(dictionary.get_Item("isFinish").ToString());
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(',');
				List<string> list2 = new List<string>();
				foreach (string text2 in array)
				{
					if (_missionIds.Contains(text2))
					{
						list2.Add(_dataDic.get_Item(text2).Award);
						_missionItemDic.get_Item(text2).RefreshUIOnGetAward();
					}
				}
				CommonResSceneCtrl.inst.ShowItems(string.Join(";", list2), null, isDrawCard: false);
				FinishNowStageMission(isFinish);
			}
			else
			{
				AlertManager.ShowMini(HotBehaviour.LANG("431"));
			}
		}, (string err) =>
		{
			AlertManager.ShowMini("ERROR: RPC_MISSION_GET_ALL_NORMAL_AWARD");
		});
	}

	public void OnClickGetStageAward()
	{
		RpcClient.inst.RpcWait("main.logic_mission.on_getGuideStageAward", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			string text = dictionary.get_Item("stageAward").ToString();
			_openStage = int.Parse(dictionary.get_Item("nowStage").ToString());
			_isFinish = bool.Parse(dictionary.get_Item("isFinish").ToString());
			if (!string.IsNullOrEmpty(text))
			{
				CommonResSceneCtrl.inst.ShowItems(text, (bool isClose) =>
				{
					if (_openStage > _stageMissions.Count)
					{
						ShowFinishPanel();
					}
				}, isDrawCard: false);
				if (_openStage <= _stageMissions.Count)
				{
					RefreshPanel();
				}
			}
			else
			{
				AlertManager.ShowMini(HotBehaviour.LANG("431"));
			}
		}, (string err) =>
		{
			Debug.LogError("DailyAndWeeklyItemCtrl.OnClickAwardBtn error: " + err);
			AlertManager.ShowMini(err);
		});
	}

	private void RefreshPanel()
	{
		GetAllStage();
	}

	private void ShowFinishPanel()
	{
		MissionPanel.SetActive(value: false);
		GuideFinishPanel.SetActive(value: true);
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(_openStage, LogicCache.DicGuideMissionStageInfos);
		string[] array = dicByKey.get_Item("award").Split(';');
		FinishResGroup.transform.DestroyAllChildren();
		string textPram = "<color=#e8e4dd><size=40>{0}</size></color>";
		for (int i = 0; i < array.Length; i++)
		{
			CommonResItemCtrl item = CommonResItemCtrl.GetItem(FinishResGroup, null);
			item.Show168ResUI(array[i], textPram);
		}
	}

	public void OnClickGetFinishAward()
	{
		RpcClient.inst.RpcWait("main.logic_mission.on_getGuideStageAward", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			string text = dictionary.get_Item("stageAward").ToString();
			_openStage = int.Parse(dictionary.get_Item("nowStage").ToString());
			if (!string.IsNullOrEmpty(text))
			{
				CommonResSceneCtrl.inst.ShowItems(text, (bool isClose) =>
				{
					_activitySceneCtrl.CompleteActivityDelete(_activityId);
				}, isDrawCard: false);
			}
			else
			{
				AlertManager.ShowMini(HotBehaviour.LANG("431"));
			}
		}, (string err) =>
		{
			Debug.LogError("DailyAndWeeklyItemCtrl.OnClickAwardBtn error: " + err);
			AlertManager.ShowMini(err);
		});
	}

	private void GetGuideMissionData(Dictionary<string, object> missionDic)
	{
		if (missionDic.Count == 0)
		{
			return;
		}
		IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicGuideMissionInfos = LogicCache.DicGuideMissionInfos;
		_missionIds.Clear();
		_dataDic.Clear();
		foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item in dicGuideMissionInfos)
		{
			IReadOnlyDictionary<string, string> value = item.Value;
			Dictionary<string, object> severData = null;
			if (missionDic.TryGetValue(value.get_Item("id"), out var value2))
			{
				severData = value2 as Dictionary<string, object>;
			}
			DailyAndWeeklyMissionData oneGuideMissionData = GetOneGuideMissionData(value, severData);
			_missionIds.Add(oneGuideMissionData.Id);
			_dataDic.Add(oneGuideMissionData.Id, oneGuideMissionData);
		}
	}

	private DailyAndWeeklyMissionData GetOneGuideMissionData(IReadOnlyDictionary<string, string> staticData, Dictionary<string, object> severData)
	{
		DailyAndWeeklyMissionData dailyAndWeeklyMissionData = new DailyAndWeeklyMissionData();
		dailyAndWeeklyMissionData.Id = staticData.get_Item("id");
		dailyAndWeeklyMissionData.Name = staticData.get_Item("name");
		dailyAndWeeklyMissionData.Type = MissionType.Guide;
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
			dailyAndWeeklyMissionData.IsGotAward = false;
		}
		else
		{
			dailyAndWeeklyMissionData.Complete = true;
			dailyAndWeeklyMissionData.IsGotAward = true;
		}
		return dailyAndWeeklyMissionData;
	}

	public void OnClickPreview()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(1001);
	}
}
