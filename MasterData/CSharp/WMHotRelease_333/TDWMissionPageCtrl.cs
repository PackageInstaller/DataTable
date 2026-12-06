using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class TDWMissionPageCtrl : BaseMissionCtrl
{
	public GameObject MissionPannel;

	public ItemWaitLayoutGroup MissionItemGroup;

	public GameObject AllGetMask;

	public Text RefreshCDTimeText;

	public Text HaveFinishTitle;

	public Text RefreshTips;

	public Text ProgressTitle;

	public Text NowProgress;

	public Text AllProgress;

	public Image ProgrossYelowLine;

	public GameObject CanGetBtn;

	public GameObject AllHaveGetBtn;

	public GameObject CanNotGetBtn;

	private MissionType _missionType;

	private List<DailyAndWeeklyMissionData> _thisTypeMissionData;

	private List<string> _needHideMission;

	private int _haveHideCount;

	private Dictionary<string, TDWMissionItemCtrl> _haveLoadMissionDic = new Dictionary<string, TDWMissionItemCtrl>();

	private IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> _dicData;

	private Coroutine _cdCoroutine;

	private GameObject _clickMask;

	private bool _notNeedLoadItem = true;

	private int _dailyGetAwardCount;

	private CallBackBool _redPointBack;

	private void OnEnable()
	{
		if (_cdCoroutine != null)
		{
			ShowTimeCd();
		}
	}

	public static TDWMissionPageCtrl GetItem(Transform parent)
	{
		TDWMissionPageCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Mission/TDWMissionPage.prefab", -1, string.Empty).GetHotComponent<TDWMissionPageCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Init(MissionType missionType, List<DailyAndWeeklyMissionData> thisTypeMissionData, GameObject clickMask, int dailyGetAwardCount, CallBackBool redPointBack)
	{
		_redPointBack = redPointBack;
		_dailyGetAwardCount = dailyGetAwardCount;
		_clickMask = clickMask;
		_needHideMission = new List<string>();
		_thisTypeMissionData = thisTypeMissionData;
		_missionType = missionType;
		ShowRefreshTip();
		if (_missionType == MissionType.Daily)
		{
			_dicData = LogicCache.DicDailyMissionConfig;
		}
		else if (_missionType == MissionType.Weekly)
		{
			_dicData = LogicCache.DicWeeklyMissionConfig;
		}
		else
		{
			if (_missionType != MissionType.Trunk)
			{
				Debug.LogError("该页面missionType尚未赋值");
				return;
			}
			_dicData = LogicCache.DicNormalMissionByIdConfig;
		}
		foreach (DailyAndWeeklyMissionData thisTypeMissionDatum in _thisTypeMissionData)
		{
			if (!thisTypeMissionDatum.IsGotAward)
			{
				string text = _dicData.get_Item(int.Parse(thisTypeMissionDatum.Id)).get_Item("active_mission");
				if (text != "-1")
				{
					_needHideMission.AddRange(text.Split(';'));
				}
			}
		}
		SortMission();
		RefreshProgressUI();
		if (!_notNeedLoadItem)
		{
			LoadMissionItem();
		}
		else
		{
			_clickMask.SetActive(value: false);
		}
	}

	public void OnClickGetAllAward()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < _thisTypeMissionData.Count; i++)
		{
			DailyAndWeeklyMissionData dailyAndWeeklyMissionData = _thisTypeMissionData.get_Item(i);
			if (dailyAndWeeklyMissionData.Complete && !dailyAndWeeklyMissionData.IsGotAward)
			{
				list.Add(dailyAndWeeklyMissionData.Id);
			}
		}
		if (list.Count == 0)
		{
			Debug.LogError("当前没有任务可以领取");
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("missionType", (object)(int)_missionType);
		RpcClient.inst.RpcWait("main.logic_mission.on_getTrunkDailyWeeklyAllAward", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			string text = dictionary2.get_Item("missionIdArr").ToString();
			if (!string.IsNullOrEmpty(text))
			{
				string[] array = text.Split(',');
				if (_missionType == MissionType.Daily)
				{
					_dailyGetAwardCount += array.Length;
				}
				for (int j = 0; j < _thisTypeMissionData.Count; j++)
				{
					if (array.Contains(_thisTypeMissionData.get_Item(j).Id))
					{
						_thisTypeMissionData.get_Item(j).IsGotAward = true;
						if (_haveLoadMissionDic.ContainsKey(_thisTypeMissionData.get_Item(j).Id))
						{
							_haveLoadMissionDic.get_Item(_thisTypeMissionData.get_Item(j).Id).RefreshUIOnGetAward();
						}
					}
				}
				string text2 = dictionary2.get_Item("awardArr").ToString();
				if (!string.IsNullOrEmpty(text2))
				{
					CommonResSceneCtrl.inst.ShowItems(text2, null, isDrawCard: false);
				}
				else
				{
					Debug.LogError("检查本次所有领取没有奖励获得");
				}
				if (dictionary2.ContainsKey("activeMission"))
				{
					ActiveMission(dictionary2.get_Item("activeMission"));
				}
			}
			else
			{
				AlertManager.ShowMini(HotBehaviour.LANG("431"));
			}
		}, (string err) =>
		{
			AlertManager.ShowMini("ERROR: MISSION_GET_ALL_TRUNK_DAILY_WEEKLY_AWARD");
		});
	}

	private void ActiveMission(object missionObj)
	{
		List<object> list = missionObj as List<object>;
		foreach (object item in list)
		{
			string text = item.ToString();
			if (_needHideMission.Contains(text))
			{
				_needHideMission.Remove(text);
			}
			else
			{
				Debug.LogError("激活任务不在隐藏列表之中：" + text);
			}
		}
		SortMission();
		RefreshProgressUI();
		if (!_notNeedLoadItem)
		{
			LoadMissionItem();
		}
		else
		{
			_clickMask.SetActive(value: false);
		}
	}

	private void SortMission()
	{
		int num = 0;
		int num2 = 0;
		foreach (DailyAndWeeklyMissionData thisTypeMissionDatum in _thisTypeMissionData)
		{
			if (thisTypeMissionDatum.IsGotAward)
			{
				num2++;
			}
			else if (thisTypeMissionDatum.Complete)
			{
				num++;
			}
		}
		DailyAndWeeklyMissionData[] array = new DailyAndWeeklyMissionData[_thisTypeMissionData.Count];
		int num3 = 0;
		int num4 = num;
		int num5 = _thisTypeMissionData.Count - num2;
		for (int i = 0; i < _thisTypeMissionData.Count; i++)
		{
			int num6;
			if (_thisTypeMissionData.get_Item(i).IsGotAward)
			{
				num6 = num5;
				num5++;
			}
			else if (_thisTypeMissionData.get_Item(i).Complete)
			{
				num6 = num3;
				num3++;
			}
			else
			{
				num6 = num4;
				num4++;
			}
			array[num6] = _thisTypeMissionData.get_Item(i);
		}
		_thisTypeMissionData.Clear();
		_thisTypeMissionData.AddRange(array);
	}

	private void LoadMissionItem()
	{
		_clickMask.SetActive(value: true);
		_haveHideCount = 0;
		for (int i = 0; i < _thisTypeMissionData.Count; i++)
		{
			string id = _thisTypeMissionData.get_Item(i).Id;
			if (_needHideMission.Contains(id))
			{
				_haveHideCount++;
				continue;
			}
			TDWMissionItemCtrl tDWMissionItemCtrl;
			if (!_haveLoadMissionDic.ContainsKey(id))
			{
				tDWMissionItemCtrl = TDWMissionItemCtrl.GetItem(MissionItemGroup.transform);
				tDWMissionItemCtrl.Init(_thisTypeMissionData.get_Item(i), (object callbackObj) =>
				{
					if (_missionType == MissionType.Daily)
					{
						_dailyGetAwardCount++;
					}
					ActiveMission(callbackObj);
				});
				_haveLoadMissionDic.Add(id, tDWMissionItemCtrl);
			}
			else
			{
				tDWMissionItemCtrl = _haveLoadMissionDic.get_Item(id);
			}
			tDWMissionItemCtrl.transform.SetSiblingIndex(i);
		}
		SetContentSize();
		MissionItemGroup.RefreshItemPos();
		_clickMask.SetActive(value: false);
	}

	private void RefreshProgressUI()
	{
		bool flag = false;
		int num = 0;
		foreach (DailyAndWeeklyMissionData thisTypeMissionDatum in _thisTypeMissionData)
		{
			if (thisTypeMissionDatum.Complete)
			{
				num++;
				if (!thisTypeMissionDatum.IsGotAward)
				{
					flag = true;
				}
			}
		}
		if (_missionType == MissionType.Daily)
		{
			int num2 = int.Parse(LogicCache.DicMissionConfig.get_Item(0).get_Item("daily_get_award_count"));
			NowProgress.text = _dailyGetAwardCount.ToString();
			AllProgress.text = "/" + num2;
			ProgrossYelowLine.fillAmount = (float)_dailyGetAwardCount / (float)num2;
			_notNeedLoadItem = _dailyGetAwardCount == num2;
		}
		else
		{
			NowProgress.text = num.ToString();
			AllProgress.text = "/" + _thisTypeMissionData.Count;
			ProgrossYelowLine.fillAmount = (float)num / (float)_thisTypeMissionData.Count;
			_notNeedLoadItem = !flag && num == _thisTypeMissionData.Count;
		}
		if (_notNeedLoadItem)
		{
			CanGetBtn.SetActive(value: false);
			AllHaveGetBtn.SetActive(value: true);
			CanNotGetBtn.SetActive(value: false);
			ShowTimeCd();
		}
		else if (flag)
		{
			CanGetBtn.SetActive(value: true);
			AllHaveGetBtn.SetActive(value: false);
			CanNotGetBtn.SetActive(value: false);
		}
		else if (num == _thisTypeMissionData.Count)
		{
			CanGetBtn.SetActive(value: false);
			AllHaveGetBtn.SetActive(value: true);
			CanNotGetBtn.SetActive(value: false);
		}
		else
		{
			CanGetBtn.SetActive(value: false);
			AllHaveGetBtn.SetActive(value: false);
			CanNotGetBtn.SetActive(value: true);
		}
		if (_redPointBack != null)
		{
			_redPointBack(CanGetBtn.activeSelf);
		}
		MissionPannel.SetActive(!_notNeedLoadItem);
		AllGetMask.SetActive(_notNeedLoadItem);
		AllProgress.transform.parent.gameObject.SetActive(value: true);
	}

	private void SetContentSize()
	{
		MissionPannel.GetComponent<ScrollRect>().verticalScrollbar.transform.parent.gameObject.SetActive(value: true);
	}

	private void ShowRefreshTip()
	{
		if (_missionType == MissionType.Daily)
		{
			ProgressTitle.text = HotBehaviour.LANG("1664");
			RefreshTips.transform.parent.gameObject.SetActive(value: true);
			RefreshTips.text = HotBehaviour.LANG("1247");
			HaveFinishTitle.text = HotBehaviour.LANG("991");
		}
		else if (_missionType == MissionType.Weekly)
		{
			ProgressTitle.text = HotBehaviour.LANG("1619");
			RefreshTips.transform.parent.gameObject.SetActive(value: true);
			RefreshTips.text = HotBehaviour.LANG("1592");
			HaveFinishTitle.text = HotBehaviour.LANG("994");
		}
		else
		{
			ProgressTitle.text = HotBehaviour.LANG("1619");
			RefreshTips.transform.parent.gameObject.SetActive(value: false);
			HaveFinishTitle.text = HotBehaviour.LANG("989");
		}
	}

	private void ShowTimeCd()
	{
		switch (_missionType)
		{
		case MissionType.Daily:
			RefreshCDTimeText.gameObject.SetActive(value: true);
			_cdCoroutine = StartCoroutine(ShowDailyCD());
			break;
		case MissionType.Weekly:
			RefreshCDTimeText.gameObject.SetActive(value: true);
			_cdCoroutine = StartCoroutine(ShowWeeklyCD());
			break;
		case MissionType.Trunk:
			RefreshCDTimeText.gameObject.SetActive(value: false);
			break;
		}
	}

	private IEnumerator ShowDailyCD()
	{
		long serverTime = RpcClient.inst.ServerTime;
		for (int lastTime = (int)(LogicUtils.GetNextDayTime(5) - serverTime); lastTime >= 0; lastTime--)
		{
			RefreshCDTimeText.text = HotBehaviour.LANG("992") + LogicUtils.TimeTo_HHMMSS_Str(lastTime);
			yield return new WaitForSecondsRealtime(1f);
		}
	}

	private IEnumerator ShowWeeklyCD()
	{
		long serverTime = RpcClient.inst.ServerTime;
		for (int lastTime = (int)(LogicUtils.GetNextMondayTime(5) - serverTime); lastTime >= 0; lastTime--)
		{
			int day = lastTime / 86400 % 7;
			RefreshCDTimeText.text = HotBehaviour.LANG("995") + day + HotBehaviour.LANG("556") + LogicUtils.TimeTo_HHMMSS_Str(lastTime);
			yield return new WaitForSecondsRealtime(1f);
		}
	}
}
