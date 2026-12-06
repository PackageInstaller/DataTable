using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectBossMapSceneCtrl : WMBaseScene
{
	public Transform VideoBG;

	public ToggleGroup MapLoadGroup;

	public Text ChapterName;

	public Text BossName;

	public Text LastAddScoreTime;

	public RectTransform FillImg;

	public BossMapInfoPanelCtrl BossMapInfoPanelCtrl;

	public GameObject WeekRedPoint;

	public GameObject AdvanceButtonLeft;

	public GameObject NormalLeft;

	public Text RankScore;

	public int _bossId;

	private int _bossShowCount;

	private int _firstSelectIndex;

	private List<int> _thisBossWeekGetAwardList = new List<int>();

	private int _weekOpenBossScore;

	private int _dailyAddPercentTime;

	private Dictionary<string, List<int>> _mapGetAwardDic = new Dictionary<string, List<int>>();

	private Dictionary<string, int> _mapGetHighestScoreDic = new Dictionary<string, int>();

	private Dictionary<string, MapRecord> _mapInfoDic = new Dictionary<string, MapRecord>();

	private List<string> _thisBossAllMap = new List<string>();

	private List<BossMapItemCtrl> mapItemList = new List<BossMapItemCtrl>();

	private Dictionary<string, int> _mapNowHighestScoreDic = new Dictionary<string, int>();

	private bool _is_advance;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		string[] array = sceneData.objParam.ToString().Split('_');
		if (array.Length != 3)
		{
			Debug.LogError("传入场景参数不正确：" + sceneData.objParam.ToString());
			return;
		}
		_bossId = int.Parse(array[0]);
		_bossShowCount = int.Parse(array[1]);
		_firstSelectIndex = int.Parse(array[2]);
		string text = LogicCache.DicBossChapterInfos.get_Item(_bossId).get_Item("is_advance");
		_is_advance = text == "1";
		IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(11, _bossId, _bossId);
		GameObject gameObject = LogicUtils.AddGameObjectChild(VideoBG, "Effect/UIEffect/" + storyLineConfigByKey.get_Item("bg"), -1, string.Empty);
		gameObject.SetActive(value: true);
		if (storyLineConfigByKey.ContainsKey("left_map_info_1") && !string.IsNullOrEmpty(storyLineConfigByKey.get_Item("left_map_info_1")))
		{
			ChapterName.text = storyLineConfigByKey.get_Item("left_map_info_1");
			BossName.text = storyLineConfigByKey.get_Item("left_map_info_2");
		}
		else
		{
			ChapterName.text = LogicCache.DicBossChapterInfos.get_Item(_bossId).get_Item("chapterNumber");
			BossName.text = LogicCache.DicBossChapterInfos.get_Item(_bossId).get_Item("chapterName");
		}
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicOneBossMapsConfig.get_Item(_bossId.ToString());
		foreach (IReadOnlyDictionary<string, string> item in list)
		{
			_thisBossAllMap.Add(item.get_Item("id"));
		}
		RedPoint.Show(WeekRedPoint.transform);
		WeekRedPoint.SetActive(value: false);
		NormalLeft.SetActive(!_is_advance);
		AdvanceButtonLeft.SetActive(_is_advance);
		if (_is_advance)
		{
			RankTick();
		}
		else
		{
			BossMapInfoPanelCtrl.ChangeRankBtn(isEnd: false);
		}
		ReqBossMapInfo();
	}

	private void ReqBossMapInfo()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("bossId", (object)_bossId);
		RpcClient.inst.RpcWait("main.logic_chapter.on_getOneBossMapsInfo", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			_thisBossWeekGetAwardList.Clear();
			List<object> list = dictionary2.get_Item("thisBossWeekGetAward") as List<object>;
			foreach (object item in list)
			{
				_thisBossWeekGetAwardList.Add(int.Parse(item.ToString()));
			}
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("bossInfo") as Dictionary<string, object>;
			if (dictionary3.Count == 0)
			{
				Debug.LogError("检查当前boss没有解锁关卡");
			}
			else
			{
				foreach (KeyValuePair<string, object> item2 in dictionary3)
				{
					string key = item2.Key;
					Dictionary<string, object> dictionary4 = dictionary3.get_Item(key) as Dictionary<string, object>;
					_mapGetHighestScoreDic.Add(key, int.Parse(dictionary4.get_Item("highestScore").ToString()));
					List<int> list2 = new List<int>();
					foreach (object item3 in dictionary4.get_Item("haveGotAward") as List<object>)
					{
						list2.Add(int.Parse(item3.ToString()));
					}
					_mapGetAwardDic.Add(key, list2);
					if (dictionary4.ContainsKey("nowHighestScore"))
					{
						_mapNowHighestScoreDic.Add(key, int.Parse(dictionary4.get_Item("nowHighestScore").ToString()));
					}
				}
				RefreshDailyAddPercentTime(int.Parse(dictionary2.get_Item("dailyAddPercentTime").ToString()));
				Dictionary<string, object> dictionary5 = dictionary2.get_Item("NomalMapInfo") as Dictionary<string, object>;
				Dictionary<string, object> dictionary6 = dictionary5.get_Item("mapsInfo") as Dictionary<string, object>;
				foreach (KeyValuePair<string, object> item4 in dictionary6)
				{
					string key2 = item4.Key;
					MapRecord value = new MapRecord(key2, item4.Value as Dictionary<string, object>)
					{
						bossId = _bossId,
						bossShowCount = _bossShowCount,
						bossHighestScore = _mapGetHighestScoreDic.get_Item(key2)
					};
					_mapInfoDic.Add(key2, value);
				}
				RefreshWeekOpenBossScore(int.Parse(dictionary2.get_Item("weekOpenBossScore").ToString()));
				foreach (string mapId in _thisBossAllMap)
				{
					BossMapItemCtrl mapItem = BossMapItemCtrl.Show(MapLoadGroup.transform);
					mapItemList.Add(mapItem);
					mapItem.Init(mapId, _mapInfoDic.ContainsKey(mapId), () =>
					{
						sceneData.objParam = _bossId + "_" + _bossShowCount + "_" + mapItemList.IndexOf(mapItem);
						ShowMapPanelInfo(mapId);
					});
				}
				mapItemList.get_Item(_firstSelectIndex).Toggle.isOn = true;
				if (_is_advance)
				{
					RankScore.text = _mapNowHighestScoreDic.get_Item(_thisBossAllMap.get_Item(0)).ToString();
				}
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err.ToString());
		});
	}

	private void ShowMapPanelInfo(string mapId)
	{
		BossMapInfoPanelCtrl.Init(mapId, _mapInfoDic.get_Item(mapId), _mapGetHighestScoreDic.get_Item(mapId), _mapGetAwardDic.get_Item(mapId));
	}

	public void OnClickReturn()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.ReturnScene();
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	public void OnClickCumulativeScore()
	{
		BossChallengeCumulativeScoreCtrl.GetDialog().Init(_bossId, _weekOpenBossScore, _thisBossWeekGetAwardList, (int id) =>
		{
			_thisBossWeekGetAwardList.Add(id);
			RefrehWeekScoreRedPoint();
		}, (List<int> stageList) =>
		{
			for (int i = 0; i < stageList.Count; i++)
			{
				if (!_thisBossWeekGetAwardList.Contains(stageList.get_Item(i)))
				{
					_thisBossWeekGetAwardList.Add(stageList.get_Item(i));
				}
			}
			RefrehWeekScoreRedPoint();
		});
	}

	public void RefreshWeekOpenBossScore(int weekAllScore, int mopUpTime = 0)
	{
		_weekOpenBossScore = weekAllScore;
		RefrehWeekScoreRedPoint();
		if (mopUpTime != 0 && _dailyAddPercentTime > 0)
		{
			_dailyAddPercentTime -= Math.Min(mopUpTime, _dailyAddPercentTime);
			RefreshDailyAddPercentTime(_dailyAddPercentTime);
		}
	}

	public void RefreshDailyAddPercentTime(int addTime)
	{
		_dailyAddPercentTime = addTime;
		int num = int.Parse(LogicCache.DicBossChapterInfos.get_Item(_bossId).get_Item("daily_add_time"));
		LastAddScoreTime.text = "<color=#dc4e07>" + _dailyAddPercentTime + "</color>/" + num;
		FillImg.sizeDelta = new Vector2(354f * (float)_dailyAddPercentTime / (float)num, 6f);
	}

	private void RefrehWeekScoreRedPoint()
	{
		if (_is_advance)
		{
			return;
		}
		int num = 0;
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicBossWeekScoreStageListConfig.get_Item(_bossId.ToString());
		foreach (IReadOnlyDictionary<string, string> item in list)
		{
			if (int.Parse(item.get_Item("need_score").ToString()) <= _weekOpenBossScore)
			{
				num++;
			}
		}
		WeekRedPoint.SetActive(num > _thisBossWeekGetAwardList.Count);
	}

	public void ShowRank()
	{
		RankListPanelCtrl.Show();
	}

	private void RankTick()
	{
		int num = int.Parse(LogicCache.DicBossRefreshCalendar.get_Item(1).get_Item("refresh_space"));
		int num2 = int.Parse(LogicCache.DicBossRefreshCalendar.get_Item(1).get_Item("challenge_time"));
		long past_monday_five_time = LocalPlayer.inst.model.past_monday_five_time;
		long serverTime = RpcClient.inst.ServerTime;
		int num3 = num - 1 - (int)(serverTime - past_monday_five_time) / 86400 % num;
		if (num3 < num - num2)
		{
			BossMapInfoPanelCtrl.ChangeRankBtn(isEnd: true);
		}
		else
		{
			BossMapInfoPanelCtrl.ChangeRankBtn(isEnd: false);
		}
	}
}
