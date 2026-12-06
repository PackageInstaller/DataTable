using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ActivityMissionPanelCtrl : WMBaseDialog
{
	public RawImage RoleImage;

	public GameObject NameType1;

	public Text Type1Name1;

	public Text Type1Name2;

	public GameObject NameType2;

	public Text Type2Name1;

	public Text Type2Name2;

	public GameObject NameType39;

	public RawImage BGPanel;

	public GameObject GetAllAward;

	public RectTransform ItemParent;

	public Text ProgressText;

	public Text Title1;

	public Text Title2;

	public Text Title3;

	public Text Time;

	private int _completeCount;

	private int _finishCount;

	private List<IReadOnlyDictionary<string, string>> _activityMissionConfig;

	private Dictionary<int, List<DailyAndWeeklyMissionData>> _dataDic = new Dictionary<int, List<DailyAndWeeklyMissionData>>();

	private Dictionary<int, ActivityMissionNodeItemCtrl> _nodeItems = new Dictionary<int, ActivityMissionNodeItemCtrl>();

	private Dictionary<int, long> _stageTimes = new Dictionary<int, long>();

	private int _chapterId;

	private int _openLastStage;

	private long _endTime;

	private Dictionary<int, long> _openTime = new Dictionary<int, long>();

	private bool _isHaveAwards;

	public static void Show(int chapterId)
	{
		ActivityMissionPanelCtrl activityMissionPanelCtrl = LogicUtils.AddChild<ActivityMissionPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/ActivityScene/ActivityMissionPanel", -1, string.Empty);
		activityMissionPanelCtrl.Init(chapterId);
	}

	private void Init(int chapterId)
	{
		if (chapterId == 2 || chapterId == 1 || chapterId == 39)
		{
			WMResourcesHelper.LoadTextureToRawImage(RoleImage, "Textures/ActivityScene/mission_role_" + chapterId + ".png", (Texture tex) =>
			{
				RoleImage.SetNativeSize();
			});
			switch (chapterId)
			{
			case 1:
				RoleImage.transform.localPosition = new Vector2(-606f, -372f);
				ProgressText.transform.parent.localPosition = new Vector2(-35f, -57f);
				Time.transform.parent.localPosition = new Vector2(-17f, -122.5f);
				break;
			case 2:
				RoleImage.transform.localPosition = new Vector2(-716f, -392f);
				break;
			case 39:
				RoleImage.transform.localPosition = new Vector2(-608f, -474f);
				break;
			}
		}
		WMResourcesHelper.LoadTextureToRawImage(BGPanel, "Textures/ActivityScene/ui-mission-" + chapterId + ".png", (Texture tex) =>
		{
			BGPanel.gameObject.GetHotComponent<BGScaler>().Scaler();
		});
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityChapterConfig.get_Item(7 + "_" + chapterId);
		NameType1.SetActive(chapterId == 1);
		NameType2.SetActive(chapterId == 2);
		NameType39.SetActive(chapterId == 39);
		string[] array = readOnlyDictionary.get_Item("activity_name_2").Split(';');
		string text = ((array.Length != 1) ? array[1] : array[0]);
		switch (chapterId)
		{
		case 1:
			Type1Name2.text = readOnlyDictionary.get_Item("title");
			Type1Name1.text = text;
			break;
		case 2:
			Type2Name2.text = readOnlyDictionary.get_Item("title");
			Type2Name1.text = text;
			break;
		}
		Title1.text = HotBehaviour.LANG("986");
		Title2.text = array[0];
		Title3.text = HotBehaviour.LANG("1381");
		LayoutRebuilder.ForceRebuildLayoutImmediate(Title1.transform.parent.GetComponent<RectTransform>());
		RequestAndInit(chapterId);
		_endTime = LogicUtils.DateTimeToUnixTimeStamp(LogicCache.DicActivityOpenTimeConfig.get_Item(chapterId).get_Item("close_time"));
		StartCoroutine(ShowCD());
	}

	private void RequestAndInit(int chapterId)
	{
		_chapterId = chapterId;
		_dataDic.Clear();
		_isHaveAwards = false;
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> summertrain = LogicCache.DicSummerTrainRoundConfig;
		_activityMissionConfig = LogicCache.DicActivityMissionConfigByChapter.get_Item(_chapterId.ToString());
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("chapterId", (object)_chapterId);
		RpcClient.inst.RpcWait("main.logic_activity.on_getActivityChapterMissionInfo", dictionary, (object rst) =>
		{
			_completeCount = 0;
			_finishCount = 0;
			Dictionary<string, object> dictionary3 = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary4 = dictionary3.get_Item("progressInfo") as Dictionary<string, object>;
			_finishCount = int.Parse(dictionary3.get_Item("completeCount").ToString());
			Dictionary<string, object> dictionary5 = dictionary3.get_Item("openTime") as Dictionary<string, object>;
			_openTime.Clear();
			foreach (KeyValuePair<string, object> item in dictionary5)
			{
				_openTime.Add(int.Parse(item.Key), long.Parse(item.Value.ToString()));
			}
			foreach (IReadOnlyDictionary<string, string> item2 in _activityMissionConfig)
			{
				Dictionary<string, object> severData = null;
				int key = int.Parse(item2.get_Item("stageId"));
				string key2 = item2.get_Item("id");
				if (dictionary4.ContainsKey(key2))
				{
					severData = dictionary4.get_Item(key2) as Dictionary<string, object>;
				}
				DailyAndWeeklyMissionData oneGuideMissionData = GetOneGuideMissionData(item2, severData);
				if (!_dataDic.ContainsKey(key))
				{
					_dataDic.Add(key, new List<DailyAndWeeklyMissionData>());
				}
				_dataDic.get_Item(key).Add(oneGuideMissionData);
				if (!_stageTimes.ContainsKey(key))
				{
					if (summertrain.get_Item(oneGuideMissionData.round).get_Item("time") != "0")
					{
						_stageTimes.Add(key, LogicUtils.DateTimeToUnixTimeStamp(summertrain.get_Item(oneGuideMissionData.round).get_Item("time")));
					}
					else
					{
						_stageTimes.Add(key, 0L);
					}
				}
			}
			RefreshUI();
		}, (string err) =>
		{
			Debug.LogWarning("请求活动通关奖励数据出错: " + err);
		});
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
		dictionary2.set_Item("activityId", (object)_chapterId);
		RpcClient.inst.RpcWithoutBack("main.logic_activity.on_cancelActivityRedPoint", dictionary2);
	}

	private void RefreshUI()
	{
		ProgressText.text = "<color=#dc9321>" + _finishCount + "</color>/" + _activityMissionConfig.Count;
		bool flag = false;
		if (_nodeItems.Count == 0)
		{
			foreach (KeyValuePair<int, List<DailyAndWeeklyMissionData>> item2 in _dataDic)
			{
				int key = item2.Key;
				long num = _stageTimes.get_Item(key);
				bool flag2 = num > RpcClient.inst.ServerTime;
				if (flag)
				{
					flag2 = true;
				}
				foreach (DailyAndWeeklyMissionData item3 in item2.Value)
				{
					if (!item3.IsGotAward)
					{
						flag = true;
					}
					if (!flag2 && item3.Complete && !item3.IsGotAward)
					{
						_completeCount++;
						if (!_isHaveAwards)
						{
							_isHaveAwards = true;
						}
					}
				}
				_openLastStage = ((!flag2) ? key : _openLastStage);
				ActivityMissionNodeItemCtrl item = ActivityMissionNodeItemCtrl.GetItem(ItemParent.gameObject);
				item.Init(item2.Value, _chapterId, key, GetAwardRefresh, RefreshUnLock, flag2, num);
				_nodeItems.Add(key, item);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(ItemParent);
			GetAllAward.SetActive(_isHaveAwards);
			return;
		}
		foreach (KeyValuePair<int, List<DailyAndWeeklyMissionData>> item4 in _dataDic)
		{
			int key2 = item4.Key;
			long num2 = _stageTimes.get_Item(key2);
			bool flag3 = num2 > RpcClient.inst.ServerTime;
			if (flag)
			{
				flag3 = true;
			}
			foreach (DailyAndWeeklyMissionData item5 in item4.Value)
			{
				if (!item5.IsGotAward)
				{
					flag = true;
				}
				if (!flag3 && item5.Complete && !item5.IsGotAward)
				{
					_completeCount++;
					if (!_isHaveAwards)
					{
						_isHaveAwards = true;
					}
				}
			}
			_openLastStage = ((!flag3) ? key2 : _openLastStage);
			ActivityMissionNodeItemCtrl activityMissionNodeItemCtrl = _nodeItems.get_Item(key2);
			activityMissionNodeItemCtrl.Init(item4.Value, _chapterId, key2, GetAwardRefresh, RefreshUnLock, flag3, num2);
		}
		GetAllAward.SetActive(_isHaveAwards);
	}

	private void GetAwardRefresh(string id)
	{
		_finishCount++;
		_completeCount--;
		ProgressText.text = "<color=#dc9321>" + _finishCount + "</color>/" + _activityMissionConfig.Count;
		_isHaveAwards = _completeCount > 0;
		GetAllAward.SetActive(_isHaveAwards);
	}

	private void RefreshUnLock()
	{
		RequestAndInit(_chapterId);
	}

	public void OnClickGetAll()
	{
		if (!_isHaveAwards)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("chapterId", (object)_chapterId);
		dictionary.set_Item("stage", (object)_openLastStage);
		RpcClient.inst.RpcWait("main.logic_activity.on_getActivityChapterAllAward", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			string text = dictionary2.get_Item("missionAwards").ToString();
			if (!string.IsNullOrEmpty(text))
			{
				CommonResSceneCtrl.inst.ShowItems(text, (bool isDrawAgain) =>
				{
					RequestAndInit(_chapterId);
				}, isDrawCard: false);
			}
			else
			{
				AlertManager.ShowMini(HotBehaviour.LANG("431"));
			}
		}, (string err) =>
		{
			Debug.LogError("ActivityMissionItemCtrl.OnClickAwardBtn error: " + err);
			AlertManager.ShowMini("ERROR:RPC_GET_ACTIVITY_CHAPTER_ALL_AWARD");
		});
	}

	public void OnClickClose()
	{
		HideDialog();
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	private DailyAndWeeklyMissionData GetOneGuideMissionData(IReadOnlyDictionary<string, string> staticData, Dictionary<string, object> severData)
	{
		DailyAndWeeklyMissionData dailyAndWeeklyMissionData = new DailyAndWeeklyMissionData();
		dailyAndWeeklyMissionData.Id = staticData.get_Item("id");
		dailyAndWeeklyMissionData.Type = MissionType.Activity;
		dailyAndWeeklyMissionData.ConditionType = (MissionConditionType)int.Parse(staticData.get_Item("condition_type"));
		dailyAndWeeklyMissionData.Desc = staticData.get_Item("desc");
		dailyAndWeeklyMissionData.Award = staticData.get_Item("award");
		dailyAndWeeklyMissionData.GotoType = (GotoType)int.Parse(staticData.get_Item("goto_type"));
		dailyAndWeeklyMissionData.GotoParam = staticData.get_Item("goto_param");
		dailyAndWeeklyMissionData.Param = staticData.get_Item("param");
		dailyAndWeeklyMissionData.round = int.Parse(staticData.get_Item("round_id"));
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

	protected IEnumerator ShowCD()
	{
		while (true)
		{
			int deltaS = (int)(_endTime - RpcClient.inst.ServerTime);
			Time.text = string.Format(HotBehaviour.LANG("1378"), (deltaS / 86400).ToString(), (deltaS % 86400 / 3600).ToString("00"));
			yield return new WaitForSeconds(1f);
		}
	}
}
