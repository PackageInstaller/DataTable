using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NodeMapInfoPanelCtrl : HotBehaviour
{
	public Text MapName;

	public Text MapSecondName;

	public Text StoryDesc;

	public Image[] Stars;

	public Text Lv;

	public GameObject ResGroup;

	public Text MopTimes;

	public Text Cost;

	public Image MopBtn;

	public GameObject MopMask;

	public GameObject StoryBtn;

	public GameObject Enter;

	public GameObject NoMopEnter;

	public GameObject StoryEnter;

	public GameObject AwardParent;

	public GameObject HideRes;

	public Text Hide;

	private string _mapId;

	public GameObject DoubleTag;

	public Text DoubleTagText;

	public GameObject NoComeplete;

	public GameObject HaveComplete;

	public GameObject ContinueChallenge;

	public GameObject StartChallenge;

	public GameObject RefreshChallenge;

	private string[] _resFirst;

	private string[] _resThree;

	private string[] _resTwo;

	private string[] _resOne;

	private string[] _resArry;

	private int _costStrength;

	private bool _isFirst;

	private bool _mapUnitLock;

	private string _storyTableName;

	private string _beforeBattle;

	private string _afterBattle;

	private string _monsterInfo;

	private bool _beforeBattleNoPass;

	private bool _afterBattleNoPass;

	private CallBackBool _moveEndBack;

	private MapDropSceneCtrl _mapDropPanel;

	private List<CommonResItemCtrl> _itemList = new List<CommonResItemCtrl>();

	private UIItemPoolComponent<CommonResItemCtrl> _NodeMapInfoPamelPool;

	private Transform _parentSceneTransform;

	private bool useNewStarRules;

	private MapData mapData;

	private int _chapterId;

	private CallbackVoid _showStory;

	private List<string> resList = new List<string>();

	private Dictionary<string, int> resPercent = new Dictionary<string, int>();

	private Transform _reviewPlotSceneTransform;

	private bool _canEnter = true;

	private int _eliteLvOver;

	private int _lvOver;

	private List<ArmyType> _needArmyType = new List<ArmyType>();

	private List<ArmySoldier> _needArmySolider = new List<ArmySoldier>();

	private string colorString = "<color=#dc9321>";

	public static MapRecord _serverData { get; private set; }

	public static IReadOnlyDictionary<string, string> _mapConfig { get; private set; }

	private void Start()
	{
	}

	private void OnDestroy()
	{
		if (_NodeMapInfoPamelPool != null)
		{
			_NodeMapInfoPamelPool.Clear();
		}
	}

	private CommonResItemCtrl CreateNodeMapInfoPanelCtrl()
	{
		return CommonResItemCtrl.GetItemParent(ResGroup);
	}

	private void HideNodeMapInfoPanelCtrl(CommonResItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}

	public void Show(string mapId, MapRecord serverData, Transform parentaSceneTransform, CallBackBool moveEndBack, CallbackVoid showStory)
	{
		_parentSceneTransform = parentaSceneTransform;
		_NodeMapInfoPamelPool = new UIItemPoolComponent<CommonResItemCtrl>();
		_NodeMapInfoPamelPool.Init(CreateNodeMapInfoPanelCtrl, HideNodeMapInfoPanelCtrl);
		_mapId = mapId;
		_moveEndBack = moveEndBack;
		_showStory = showStory;
		_serverData = serverData;
		_mapConfig = LogicCache.GetMapsDicByKey(_mapId);
		mapData = new MapData(_mapId);
		int num = int.Parse(_mapConfig.get_Item("nodeid"));
		MapName.text = mapData.mapName;
		MapSecondName.text = mapData.mapSecondName;
		StoryDesc.font = MapSecondName.font;
		StoryDesc.text = mapData.storyDesc;
		if (WMClientLanguage.CurrentLanguage == Language.en)
		{
			StoryDesc.resizeTextForBestFit = true;
		}
		_canEnter = true;
		CheckCardLvIsWeak();
		if (_mapConfig.get_Item("elite_level") == "0")
		{
			Lv.text = colorString + HotBehaviour.LANG("20") + _mapConfig.get_Item("level") + "</color>";
		}
		else
		{
			Lv.text = colorString + HotBehaviour.LANG("47") + _mapConfig.get_Item("elite_level") + "-" + HotBehaviour.LANG("20") + _mapConfig.get_Item("level") + "</color>";
		}
		if (mapData.isOnlyStory)
		{
			colorString = "<color=#dc9321>";
			Enter.SetActive(value: false);
			NoMopEnter.SetActive(value: false);
			StoryEnter.SetActive(value: true);
			StoryBtn.SetActive(value: false);
			AwardParent.SetActive(value: false);
			for (int i = 0; i < Stars.Length; i++)
			{
				Stars[i].gameObject.SetActive(value: false);
			}
			MopMask.SetActive(value: false);
			MopBtn.gameObject.SetActive(value: false);
			MoveDOTween();
			if (HideRes != null && Hide != null)
			{
				HideRes.SetActive(value: false);
			}
			return;
		}
		AwardParent.SetActive(value: true);
		if (_mapConfig.ContainsKey("use_new_star_rules") && !string.IsNullOrEmpty(_mapConfig.get_Item("use_new_star_rules")))
		{
			useNewStarRules = _mapConfig.get_Item("use_new_star_rules") == "1";
		}
		else
		{
			useNewStarRules = false;
		}
		_chapterId = int.Parse(_mapConfig.get_Item("chapterId"));
		int type = int.Parse(_mapConfig.get_Item("type"));
		List<int> list = ActivitySceneCtrl.CheakDoubleActivityTimes(type);
		if (list.Count > 0)
		{
			DoubleTag.SetActive(value: true);
			DoubleTagText.text = HotBehaviour.LANG("2246") + $"({list.get_Item(0)}/{list.get_Item(1)})";
		}
		else
		{
			DoubleTag.SetActive(value: false);
		}
		for (int j = 0; j < Stars.Length; j++)
		{
			if (serverData.Stars > j)
			{
				WMResourcesHelper.LoadSpriteToImage(Stars[j], "ChapterStoryLine", "ui-zy-gk-lb-x-1");
			}
			else
			{
				WMResourcesHelper.LoadSpriteToImage(Stars[j], "ChapterStoryLine", "ui-zy-xx");
			}
			Stars[j].SetNativeSize();
		}
		_mapUnitLock = _mapConfig.get_Item("lock_unit") == "1";
		_storyTableName = _mapConfig.get_Item("story_table_name");
		_beforeBattle = _mapConfig.get_Item("before_battle_story");
		_afterBattle = _mapConfig.get_Item("win_story");
		_monsterInfo = _mapConfig.get_Item("monster_info");
		_beforeBattleNoPass = false;
		_afterBattleNoPass = false;
		if (_beforeBattle == "-1")
		{
			IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicBeginnerGuideStoryConfig = LogicCache.DicBeginnerGuideStoryConfig;
			foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item in dicBeginnerGuideStoryConfig)
			{
				IReadOnlyDictionary<string, string> value = item.Value;
				string text = value.get_Item("map_id");
				if (_mapId == text)
				{
					_beforeBattle = value.get_Item("script_id");
					break;
				}
			}
		}
		if (_serverData.LastTime == "0")
		{
			_isFirst = true;
			if (_beforeBattle != "-1")
			{
				_beforeBattleNoPass = true;
			}
		}
		else
		{
			_isFirst = false;
		}
		if (_serverData.Stars == 0 && _afterBattle != "-1")
		{
			_afterBattleNoPass = true;
		}
		if (_beforeBattle == "-1" && _afterBattle == "-1")
		{
			StoryBtn.SetActive(value: false);
		}
		else
		{
			StoryBtn.SetActive(value: true);
		}
		Enter.SetActive(value: true);
		NoMopEnter.SetActive(value: false);
		StoryEnter.SetActive(value: false);
		if (_mapConfig.ContainsKey("forbid_mop_up") && _mapConfig.get_Item("forbid_mop_up") == "1")
		{
			MopMask.SetActive(value: false);
			MopBtn.gameObject.SetActive(value: false);
		}
		else if (FeatureUnlockManager.FeatureLocked(FeatureType.Sweep))
		{
			MopMask.SetActive(value: true);
			WMResourcesHelper.LoadSpriteToImage(MopBtn, "ChapterStoryLine", "ui-zy-gk-nr-sdan-2");
		}
		else if (_serverData.FinishStar1State && _serverData.FinishStar2State && _serverData.FinishStar3State)
		{
			MopMask.SetActive(value: false);
			WMResourcesHelper.LoadSpriteToImage(MopBtn, "ChapterStoryLine", "ui-zy-gk-nr-sdan");
		}
		else if (_serverData.Stars < 3)
		{
			MopMask.SetActive(value: true);
			WMResourcesHelper.LoadSpriteToImage(MopBtn, "ChapterStoryLine", "ui-zy-gk-nr-sdan-2");
		}
		else
		{
			MopMask.SetActive(value: false);
			WMResourcesHelper.LoadSpriteToImage(MopBtn, "ChapterStoryLine", "ui-zy-gk-nr-sdan");
		}
		if (HideRes != null && Hide != null)
		{
			string text2 = _mapConfig.get_Item("wzd_winReward");
			if (text2 == string.Empty)
			{
				HideRes.SetActive(value: false);
			}
			else
			{
				HideRes.SetActive(value: true);
				string[] array = text2.Split(';');
				int num2 = array.Length;
				Hide.text = serverData.wzdGetRecord.Count + "/" + num2;
			}
		}
		_resFirst = _mapConfig.get_Item("first_winReward").Split(';');
		_resThree = _mapConfig.get_Item("threeStarts_winReward").Split(';');
		_resTwo = _mapConfig.get_Item("twoStarts_winReward").Split(';');
		_resOne = _mapConfig.get_Item("oneStarts_winReward").Split(';');
		_resArry = _mapConfig.get_Item("winReward").Split(';');
		ShowRes(_resFirst, _resThree, _resArry);
		MopTimes.text = _serverData.MopUpTimes.ToString();
		_costStrength = int.Parse(_mapConfig.get_Item("strength"));
		Enter.SetActive(_costStrength != 0);
		NoMopEnter.SetActive(_costStrength == 0);
		Cost.text = _costStrength.ToString();
		MoveDOTween();
	}

	private void MoveDOTween()
	{
		gameObject.SetActive(value: true);
		if (_moveEndBack != null)
		{
			_moveEndBack(value: false);
		}
	}

	private void ShowRes(string[] resFirst, string[] resThree, string[] resArry)
	{
		resList.Clear();
		resPercent.Clear();
		for (int i = 0; i < _itemList.Count; i++)
		{
			_NodeMapInfoPamelPool.HideObject(_itemList.get_Item(i));
		}
		_itemList.Clear();
		int num = 1;
		if (!_serverData.HaveWin)
		{
			for (int j = 0; j < resFirst.Length; j++)
			{
				if (num > 3)
				{
					break;
				}
				if (!string.IsNullOrEmpty(resFirst[j]))
				{
					CommonResItemCtrl ctrl = _NodeMapInfoPamelPool.GetObject();
					ctrl = CommonResItemCtrl.Init(ctrl, (int resId) =>
					{
					});
					ctrl.gameObject.SetActive(value: true);
					_itemList.Add(ctrl);
					ctrl.ShowResUIMapInfo(resFirst[j], HotBehaviour.LANG("384"), useNew: true);
					num++;
					ctrl.transform.SetAsLastSibling();
				}
			}
		}
		else if (mapData.type == MapType.MultiRaid || mapData.type == MapType.MultiRaidHard)
		{
			for (int num2 = 0; num2 < resFirst.Length; num2++)
			{
				if (num > 3)
				{
					break;
				}
				if (!string.IsNullOrEmpty(resFirst[num2]))
				{
					CommonResItemCtrl ctrl2 = _NodeMapInfoPamelPool.GetObject();
					ctrl2 = CommonResItemCtrl.Init(ctrl2, (int resId) =>
					{
					});
					ctrl2.gameObject.SetActive(value: true);
					_itemList.Add(ctrl2);
					ctrl2.ShowResUIMapInfo(resFirst[num2], HotBehaviour.LANG("384"), useNew: true);
					if (_serverData.HaveWin)
					{
						ctrl2.ShowMapInfoHaveGotMask();
					}
					else
					{
						ctrl2.HideMapInfoHaveGotMask();
					}
					num++;
					ctrl2.transform.SetAsLastSibling();
				}
			}
		}
		for (int num3 = 0; num3 < resThree.Length; num3++)
		{
			if (num > 3)
			{
				break;
			}
			if (!string.IsNullOrEmpty(resThree[num3]))
			{
				CommonResItemCtrl commonResItemCtrl = _NodeMapInfoPamelPool.GetObject();
				CommonResItemCtrl.Init(commonResItemCtrl, (int resId) =>
				{
				});
				commonResItemCtrl.gameObject.SetActive(value: true);
				_itemList.Add(commonResItemCtrl);
				commonResItemCtrl.ShowResUIMapInfo(resThree[num3], HotBehaviour.LANG("394"), useNew: true);
				if (_serverData.Stars >= 3 && mapData.type != MapType.Resource)
				{
					commonResItemCtrl.ShowMapInfoHaveGotMask();
				}
				else
				{
					commonResItemCtrl.HideMapInfoHaveGotMask();
				}
				num++;
				commonResItemCtrl.transform.SetAsLastSibling();
			}
		}
		for (int num4 = 0; num4 < resArry.Length; num4++)
		{
			if (!string.IsNullOrEmpty(resArry[num4]))
			{
				resList.Add(resArry[num4].Split(',')[0]);
				resPercent.Add(resArry[num4].Split(',')[0], int.Parse(resArry[num4].Split(',')[1]));
			}
		}
		resList.Sort(SortResRarity);
		for (int num5 = 0; num5 < resList.Count; num5++)
		{
			if (num > 3)
			{
				break;
			}
			if (!string.IsNullOrEmpty(resList.get_Item(num5)))
			{
				CommonResItemCtrl commonResItemCtrl2 = _NodeMapInfoPamelPool.GetObject();
				CommonResItemCtrl.Init(commonResItemCtrl2, (int resId) =>
				{
				});
				commonResItemCtrl2.gameObject.SetActive(value: true);
				_itemList.Add(commonResItemCtrl2);
				string type = ((resPercent.get_Item(resList.get_Item(num5)) != 100) ? HotBehaviour.LANG("386") : HotBehaviour.LANG("1036"));
				commonResItemCtrl2.ShowResUIMapInfo(resList.get_Item(num5), type, useNew: true);
				num++;
				commonResItemCtrl2.transform.SetAsLastSibling();
			}
		}
	}

	private int SortResRarity(string rea_a, string res_b)
	{
		int num = int.Parse(rea_a.Split('-')[1]);
		int num2 = int.Parse(res_b.Split('-')[1]);
		int num3 = int.Parse(LogicCache.DicResInfo.get_Item(num).get_Item("rarity"));
		int num4 = int.Parse(LogicCache.DicResInfo.get_Item(num2).get_Item("rarity"));
		if (num3 != num4)
		{
			return num4 - num3;
		}
		return num2 - num;
	}

	public void HideSelf()
	{
		WMUIAnimationUtil.GetInstance().PlaySceneHideAnimation(gameObject, () =>
		{
			gameObject.SetActive(value: false);
			if (_moveEndBack != null)
			{
				_moveEndBack(value: true);
			}
		});
	}

	public void ShowReview()
	{
		if (_beforeBattle == "-1" && _afterBattle == "-1")
		{
			AlertManager.ShowMini(HotBehaviour.LANG("793"));
		}
		else
		{
			_reviewPlotSceneTransform = ReviewPlotSceneCtrl.Show(_storyTableName, _beforeBattle, _afterBattle, int.Parse(_mapConfig.get_Item("storyLineID")), _mapConfig.get_Item("mapName"), _beforeBattleNoPass, _afterBattleNoPass, _mapId, null, null);
		}
	}

	public void EnterStory()
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicSynopsisConfig.get_Item(_mapConfig.get_Item("before_battle_story"));
		int storyType = 1;
		StoryManager.Inst.ShowStoryDialog(_mapConfig.get_Item("story_table_name"), _mapConfig.get_Item("before_battle_story"), mapData.storyLineID, storyType, _mapConfig.get_Item("mapName"), _mapId, () =>
		{
			if (_showStory != null)
			{
				_showStory();
			}
		}, isOnlyStory: true);
	}

	private void HideOtherScene()
	{
		HideParentScene(hide: true);
		if (_reviewPlotSceneTransform != null)
		{
			_reviewPlotSceneTransform.localScale = Vector3.zero;
		}
	}

	private void HideParentScene(bool hide)
	{
		if (_parentSceneTransform != null)
		{
			_parentSceneTransform.localScale = ((!hide) ? Vector3.one : new Vector3(0f, 1f, 0f));
		}
	}

	public void ShowMonsterInfo()
	{
		if (!string.IsNullOrEmpty(_monsterInfo))
		{
			MonsterInfoSceneCtrl.Show(mapData);
		}
	}

	public void OnClickShowRes()
	{
		_mapDropPanel = MapDropSceneCtrl.Show(_serverData, _resFirst, _resThree, _resTwo, _resOne, _resArry, null);
	}

	public void OnClickChallenge()
	{
		if (mapData.type == MapType.Activity)
		{
			if (!LogicCache.DicActivityMapInfos.ContainsKey(mapData.id))
			{
				AlertManager.ShowMini(HotBehaviour.LANG("1685"));
				return;
			}
			int key = int.Parse(LogicCache.DicActivityMapInfos.get_Item(mapData.id).get_Item("activity_id"));
			if (!LocalPlayer.inst.model.activation_close_activity_ids.ContainsKey(key) || LocalPlayer.inst.model.activation_activity_ids.get_Item(key) > RpcClient.inst.ServerTime || LocalPlayer.inst.model.activation_close_activity_ids.get_Item(key) < RpcClient.inst.ServerTime)
			{
				AlertManager.ShowMini(HotBehaviour.LANG("1685"));
				return;
			}
		}
		if (mapData.type == MapType.Resource)
		{
			bool open = true;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("chapterid", (object)mapData.chapterId);
			RpcClient.inst.RpcWait("main.logic_chapter.on_check_resourse_open", dictionary, (object rst) =>
			{
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				open = (bool)dictionary2.get_Item("open");
				if (!open)
				{
					AlertManager.ShowMini(WMClientLanguage.GetString("Key1302"));
				}
				else
				{
					MapData.wzdServerRecord = _serverData.wzdGetRecord;
					MapData.starsRecord.Clear();
					MapData.starsRecord.Add(_serverData.FinishStar1State);
					MapData.starsRecord.Add(_serverData.FinishStar2State);
					MapData.starsRecord.Add(_serverData.FinishStar3State);
					MapData.haveGuide = _serverData.haveGuide;
					ResourceContainer resourceContainer2 = ClientCache.GetResourceContainer();
					if (LocalPlayer.inst.model.asyn_strength >= _costStrength)
					{
						Cookie.SetPrivate("mapStartTime", RpcClient.inst.ServerTime.ToString());
						CheckEnterCardGroup();
					}
					else
					{
						StrengthPanelContral item2 = StrengthPanelContral.GetItem();
						item2.Show();
					}
				}
			}, (string ex) =>
			{
				AlertManager.ShowMini(ex.ToString());
			});
		}
		else
		{
			MapData.wzdServerRecord = _serverData.wzdGetRecord;
			MapData.starsRecord.Clear();
			MapData.starsRecord.Add(_serverData.FinishStar1State);
			MapData.starsRecord.Add(_serverData.FinishStar2State);
			MapData.starsRecord.Add(_serverData.FinishStar3State);
			MapData.haveGuide = _serverData.haveGuide;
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
		}
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.OnClickChallenge);
	}

	private void CheckEnterCardGroup()
	{
		if (_canEnter)
		{
			HideParentScene(hide: true);
			_canEnter = false;
			CardGroupV3Ctrl.Show(mapData, _serverData, () =>
			{
				HideParentScene(hide: false);
				_canEnter = true;
			}, isFromMapEditor: false);
		}
	}

	public IEnumerator BeginUnloadBattle(CallbackVoid callback = null)
	{
		int scenceCount = SceneManager.sceneCount;
		for (int i = 0; i < scenceCount; i++)
		{
			if (SceneManager.GetSceneAt(i).name == "Area1")
			{
				AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(SceneManager.GetSceneByName("Area1"));
				while (!asyncUnload.isDone)
				{
					yield return 0;
				}
			}
		}
		ChapterMapCamera mapCamera = UIRootCtrl.inst.defaultCamera.gameObject.RequireHotComponent<ChapterMapCamera>();
		mapCamera.StopMap();
		callback?.Invoke();
	}

	public void OnClickMop()
	{
		if (FeatureUnlockManager.FeatureLocked(FeatureType.Sweep, showTips: true) || (_mapConfig.ContainsKey("forbid_mop_up") && _mapConfig.get_Item("forbid_mop_up") == "1"))
		{
			return;
		}
		if (mapData.type == MapType.Activity)
		{
			if (!LogicCache.DicActivityMapInfos.ContainsKey(mapData.id))
			{
				AlertManager.ShowMini(HotBehaviour.LANG("1685"));
				return;
			}
			int key = int.Parse(LogicCache.DicActivityMapInfos.get_Item(mapData.id).get_Item("activity_id"));
			if (!LocalPlayer.inst.model.activation_close_activity_ids.ContainsKey(key) || LocalPlayer.inst.model.activation_activity_ids.get_Item(key) > RpcClient.inst.ServerTime || LocalPlayer.inst.model.activation_close_activity_ids.get_Item(key) < RpcClient.inst.ServerTime)
			{
				AlertManager.ShowMini(HotBehaviour.LANG("1685"));
				return;
			}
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
		else if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.Sweep))
		{
			if (FeatureUnlockManager.FinishFeatureGuide(FeatureType.Sweep))
			{
				FeatureUnlockManager.ShowGuideDictionary(FeatureType.Sweep, () =>
				{
					MopUpPanelCtrl.Show(_serverData, _mapConfig, Refresh);
				});
			}
		}
		else
		{
			MopUpPanelCtrl.Show(_serverData, _mapConfig, Refresh);
		}
	}

	private void Refresh()
	{
		MopTimes.text = _serverData.MopUpTimes.ToString();
		List<int> list = ActivitySceneCtrl.CheakDoubleActivityTimes((int)mapData.type);
		if (list.Count > 0)
		{
			DoubleTagText.text = HotBehaviour.LANG("2246") + $"({list.get_Item(0)}/{list.get_Item(1)})";
		}
	}

	private void OnDisable()
	{
		if (_mapDropPanel != null)
		{
			HotBehaviour.Destroy(_mapDropPanel.gameObject);
		}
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
