using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BossMapInfoPanelCtrl : HotBehaviour
{
	public WMBaseScene SelectBossMapSceneCtrl;

	public Text MapName;

	public Text MapSecondName;

	public Text StoryDesc;

	public Text Lv;

	public Text MopTimes;

	public Text Cost;

	public GameObject MopMask;

	public GameObject Btns;

	public GameObject EndTip;

	public Text DifficultText;

	public Text AddPercentText;

	public RawImage NotChanllgenImg;

	public RawImage ChanllgenLevelImg;

	public Text HightScore;

	public Text Strength;

	public GameObject ScoreRedPoint;

	public GameObject ScoreRedPoint2;

	public GameObject ClickGetAwardBtn;

	public GameObject ClickGetAwardBtn2;

	private IReadOnlyDictionary<string, string> _mapConfig;

	private MapRecord _serverData;

	private MapData mapData;

	private string _mapId;

	private string colorString = "<color=#dc9321>";

	private int _costStrength;

	private List<int> _getAwardIdList;

	private int _highestScore;

	private int _bossId;

	private int _bossLevel;

	private GameObject _redPoint;

	private int _eliteLvOver;

	private int _lvOver;

	private List<ArmyType> _needArmyType = new List<ArmyType>();

	private List<ArmySoldier> _needArmySolider = new List<ArmySoldier>();

	private void OnEnable()
	{
		ClientCache.GetPlayerDataContainer().OnStrengthChanged += RefreshStrength;
	}

	private void OnDisable()
	{
		ClientCache.GetPlayerDataContainer().OnStrengthChanged -= RefreshStrength;
	}

	private void RefreshStrength(int strength, int maxStrength)
	{
		Strength.text = strength + "/" + LocalPlayer.inst.model.max_strength;
	}

	public void Init(string mapId, MapRecord serverData, int highestScore, List<int> getAwardIdList)
	{
		_mapId = mapId;
		_bossId = int.Parse(LogicCache.DicBossMapsConfig.get_Item(mapId).get_Item("boss_id"));
		_serverData = serverData;
		_mapConfig = LogicCache.GetMapsDicByKey(_mapId);
		mapData = new MapData(mapId);
		_getAwardIdList = getAwardIdList;
		_highestScore = highestScore;
		if (_redPoint == null)
		{
			if (ScoreRedPoint2 != null)
			{
				_redPoint = RedPoint.Show(ScoreRedPoint2.transform);
			}
			else if (ScoreRedPoint != null)
			{
				_redPoint = RedPoint.Show(ScoreRedPoint.transform);
			}
		}
		if (ClickGetAwardBtn2 != null)
		{
			ClickGetAwardBtn2.SetActive(value: true);
			if ((object)ClickGetAwardBtn != null)
			{
				ClickGetAwardBtn.SetActive(value: false);
			}
		}
		else if (ClickGetAwardBtn != null)
		{
			ClickGetAwardBtn.SetActive(value: true);
			if ((object)ClickGetAwardBtn2 != null)
			{
				ClickGetAwardBtn2.SetActive(value: false);
			}
		}
		MapName.text = mapData.mapName;
		MapSecondName.text = mapData.mapSecondName;
		StoryDesc.font = MapSecondName.font;
		StoryDesc.text = mapData.storyDesc;
		CheckCardLvIsWeak();
		if (_mapConfig.get_Item("elite_level") == "0")
		{
			Lv.text = colorString + HotBehaviour.LANG("20") + _mapConfig.get_Item("level") + "</color>";
		}
		else
		{
			Lv.text = colorString + HotBehaviour.LANG("47") + _mapConfig.get_Item("elite_level") + "-" + HotBehaviour.LANG("20") + _mapConfig.get_Item("level") + "</color>";
		}
		Strength.text = LocalPlayer.inst.model.asyn_strength + "/" + LocalPlayer.inst.model.max_strength;
		if (MopTimes != null)
		{
			MopTimes.text = _serverData.MopUpTimes.ToString();
			if (FeatureUnlockManager.FeatureLocked(FeatureType.Sweep) || _serverData.Stars < 3)
			{
				MopMask.SetActive(value: true);
			}
			else
			{
				MopMask.SetActive(value: false);
			}
		}
		_costStrength = int.Parse(_mapConfig.get_Item("strength"));
		Cost.text = _costStrength.ToString();
		_bossLevel = int.Parse(LogicCache.DicBossMapsConfig.get_Item(mapId).get_Item("boss_level"));
		if (WMClientLanguage.CurrentLanguage == Language.en)
		{
			DifficultText.text = "\u00a0\u00a0" + BossMapItemCtrl.BossLevelNameDic.get_Item(_bossLevel);
		}
		else
		{
			DifficultText.text = BossMapItemCtrl.BossLevelNameDic.get_Item(_bossLevel);
		}
		if (WMClientLanguage.CurrentLanguage == Language.en)
		{
			AddPercentText.text = "\u00a0\u00a0" + LogicCache.DicBossMapsConfig.get_Item(mapId).get_Item("damage_score_pecent") + "%";
		}
		else
		{
			AddPercentText.text = LogicCache.DicBossMapsConfig.get_Item(mapId).get_Item("damage_score_pecent") + "%";
		}
		HightScore.text = _highestScore.ToString();
		if (_serverData.LastTime == "0")
		{
			NotChanllgenImg.gameObject.SetActive(value: true);
			ChanllgenLevelImg.gameObject.SetActive(value: false);
		}
		else
		{
			NotChanllgenImg.gameObject.SetActive(value: false);
			WMResourcesHelper.LoadTextureToRawImage(ChanllgenLevelImg, FindBossScoreLevelPath(_bossId, _bossLevel, _highestScore), (Texture tex) =>
			{
				ChanllgenLevelImg.SetNativeSize();
			});
		}
		RefrehDayScoreRedPoint();
	}

	public static string FindBossScoreLevelPath(int bossId, int bossLevel, int bossScore)
	{
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicBossOneceScoreStageListConfig.get_Item(bossId.ToString() + "_" + bossLevel);
		List<int> list2 = new List<int>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (IReadOnlyDictionary<string, string> item in list)
		{
			int num = int.Parse(item.get_Item("need_score"));
			list2.Add(num);
			dictionary.Add(num, int.Parse(item.get_Item("stage")));
		}
		list2.Sort();
		int num2 = 1;
		if (bossScore <= list2.get_Item(0))
		{
			num2 = dictionary.get_Item(list2.get_Item(0));
		}
		else if (bossScore >= list2.get_Item(list2.Count - 1))
		{
			num2 = dictionary.get_Item(list2.get_Item(list2.Count - 1));
		}
		else
		{
			for (int i = 1; i < list2.Count; i++)
			{
				if (bossScore < list2.get_Item(i))
				{
					num2 = dictionary.get_Item(list2.get_Item(i - 1));
					break;
				}
			}
		}
		return "Textures/BossChallenge/" + LogicCache.DicBossOneceScoreStageConfig.get_Item(bossId.ToString() + "_" + bossLevel + "_" + num2).get_Item("stage_img") + ".png";
	}

	public void OnClickChallenge()
	{
		MapData.wzdServerRecord = _serverData.wzdGetRecord;
		MapData.starsRecord.Clear();
		MapData.starsRecord.Add(_serverData.FinishStar1State);
		MapData.starsRecord.Add(_serverData.FinishStar2State);
		MapData.starsRecord.Add(_serverData.FinishStar3State);
		MapData.haveGuide = _serverData.haveGuide;
		mapData.bossId = _serverData.bossId;
		mapData.bossShowCount = _serverData.bossShowCount;
		mapData.bossHighestScore = _serverData.bossHighestScore;
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (LocalPlayer.inst.model.asyn_strength >= _costStrength)
		{
			Cookie.SetPrivate("mapStartTime", RpcClient.inst.ServerTime.ToString());
			CheckEnterCardGroup();
		}
		else
		{
			StrengthPanelContral item = StrengthPanelContral.GetItem();
			item.Show();
		}
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.OnClickChallenge);
	}

	private void CheckEnterCardGroup()
	{
		CardGroupV3Ctrl.Show(mapData, _serverData, () =>
		{
		}, isFromMapEditor: false);
	}

	public void OnClickAddPower()
	{
		StrengthPanelContral item = StrengthPanelContral.GetItem();
		item.Show(() =>
		{
			Strength.text = LocalPlayer.inst.model.asyn_strength + "/" + LocalPlayer.inst.model.max_strength;
		});
	}

	public void OnClickMop()
	{
		if (FeatureUnlockManager.FeatureLocked(FeatureType.Sweep, showTips: true) || (_mapConfig.ContainsKey("forbid_mop_up") && _mapConfig.get_Item("forbid_mop_up") == "1"))
		{
			return;
		}
		if (_serverData.MopUpTimes == 0)
		{
			if (_serverData.Stars < 3)
			{
				AlertManager.ShowMini(HotBehaviour.LANG("794"));
			}
			else
			{
				AlertManager.ShowMini(HotBehaviour.LANG("791"));
			}
		}
		else
		{
			MopUpPanelCtrl.Show(_serverData, _mapConfig, Refresh, null, 0, RefreshWeeklyScoreRedPonit);
		}
	}

	private void Refresh()
	{
		MopTimes.text = _serverData.MopUpTimes.ToString();
	}

	private void RefreshWeeklyScoreRedPonit(Dictionary<string, object> mopUpDic)
	{
		if (SelectBossMapSceneCtrl is SelectBossMapSceneCtrl selectBossMapSceneCtrl)
		{
			selectBossMapSceneCtrl.RefreshWeekOpenBossScore(int.Parse(mopUpDic.get_Item("bossWeekScore").ToString()), int.Parse(mopUpDic.get_Item("mupUpTimes").ToString()));
		}
	}

	private void RefrehDayScoreRedPoint()
	{
		int num = 0;
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicBossOneceScoreStageListConfig.get_Item(_bossId + "_" + _bossLevel);
		foreach (IReadOnlyDictionary<string, string> item in list)
		{
			if (int.Parse(item.get_Item("need_score").ToString()) <= _highestScore)
			{
				num++;
			}
		}
		if ((object)_redPoint != null)
		{
			_redPoint.SetActive(num > _getAwardIdList.Count);
		}
	}

	public void OnClickOnceScore()
	{
		BossChallengeOnceScoreRewardCtrl.GetDialog().Init(_bossId, _highestScore, _bossLevel, _getAwardIdList, (int id) =>
		{
			_getAwardIdList.Add(id);
			RefrehDayScoreRedPoint();
		}, (List<int> stageList) =>
		{
			for (int i = 0; i < stageList.Count; i++)
			{
				if (!_getAwardIdList.Contains(stageList.get_Item(i)))
				{
					_getAwardIdList.Add(stageList.get_Item(i));
				}
			}
			RefrehDayScoreRedPoint();
		});
	}

	public void ChangeRankBtn(bool isEnd)
	{
		Btns.SetActive(!isEnd);
		EndTip.SetActive(isEnd);
	}

	private void CheckCardLvIsWeak()
	{
		_needArmyType.Clear();
		_needArmySolider.Clear();
		if (mapData.isOnlyStory)
		{
			colorString = "<color=#dc9321>";
			return;
		}
		string[] array = _mapConfig.get_Item("limit_soldiers").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			_needArmyType.Add((ArmyType)int.Parse(array[i]));
		}
		if (_mapConfig.ContainsKey("limit_soldier_type") && !string.IsNullOrEmpty(_mapConfig.get_Item("limit_soldier_type")))
		{
			string[] array2 = _mapConfig.get_Item("limit_soldier_type").Split(';');
			for (int j = 0; j < array2.Length; j++)
			{
				_needArmySolider.Add((ArmySoldier)int.Parse(array2[j]));
			}
		}
		int num = int.Parse(_mapConfig.get_Item("elite_level"));
		int num2 = int.Parse(_mapConfig.get_Item("level"));
		IReadOnlyDictionary<int, CardBaseModel> dicCardIdCards = CardManager.Inst.DicCardIdCards;
		foreach (KeyValuePair<int, CardBaseModel> item in dicCardIdCards)
		{
			CardBaseModel value = item.Value;
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardConfig.get_Item(value.CardId);
			if (readOnlyDictionary.get_Item("is_open") == "0" || !CheckCardCanEnterBattle(value.ArmyTypes) || !CheckCardCanEnterBattleBySolider(value.ArmySoldier) || value.Elite + _eliteLvOver < num || (value.Elite + _eliteLvOver == num && value.Level + _lvOver < num2))
			{
				continue;
			}
			colorString = "<color=#dc9321>";
			return;
		}
		colorString = "<color=#e31717>";
	}

	private bool CheckCardCanEnterBattle(List<ArmyType> types)
	{
		for (int i = 0; i < types.Count; i++)
		{
			if (_needArmyType.Contains(types.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckCardCanEnterBattleBySolider(ArmySoldier type)
	{
		if (_needArmySolider.Count == 0)
		{
			return true;
		}
		if (_needArmySolider.Contains(type))
		{
			return true;
		}
		return false;
	}
}
