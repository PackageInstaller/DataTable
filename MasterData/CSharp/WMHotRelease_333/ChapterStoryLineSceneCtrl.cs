using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChapterStoryLineSceneCtrl : WMBaseScene
{
	public GameObject content;

	public Text ChapterName;

	public Text ChapterNumber;

	public Text StoryName;

	public GameObject Line;

	public Text StoryNumber;

	public Text Strength;

	public ToggleGroup StoryLineGroup;

	public ScrollRect NodeChoseScroll;

	public ToggleGroup NodeChosePanel;

	public NodeMapInfoPanelCtrl MapInfoPanelCtrl;

	public RectTransform NodesBG;

	public CanvasGroup CanvasSelf;

	public CanvasGroup EnterMask;

	public Toggle Ordinary;

	public Toggle Elite;

	public GameObject OrdinaryHide;

	public GameObject OrdinaryLight;

	public Image OrdinarySlider;

	public Text OrdinaryCount;

	public GameObject EliteHide;

	public GameObject EliteLight;

	public Image EliteSlider;

	public Text EliteCount;

	public GameObject ChangeElitePanel;

	public GameObject EliteLock;

	public GameObject Mask;

	public Transform VideoBG;

	public GameObject WaiteMask;

	public RectTransform MoveGroup;

	public GameObject ToggleChangeShow;

	public Transform EliteRed;

	private int _typeId;

	private int _chapterId;

	private int _selectStoryId;

	private int _selectNodeId = -1;

	private string _selectMapId = "-1";

	private bool _isJump;

	private Vector2 _nodesBGPostion;

	private Vector2 _nodesBGSize;

	private IReadOnlyDictionary<string, string> _chapterConfig;

	private Dictionary<int, Dictionary<int, Dictionary<string, MapRecord>>> _storyNodeMapDic = new Dictionary<int, Dictionary<int, Dictionary<string, MapRecord>>>();

	private Dictionary<int, Dictionary<int, List<string>>> _allStoryNodeMapDic = new Dictionary<int, Dictionary<int, List<string>>>();

	private Dictionary<int, StoryLineItemCtrl> _storyLineItems = new Dictionary<int, StoryLineItemCtrl>();

	public Dictionary<int, NodeListItemCtrl> _nodeListItems = new Dictionary<int, NodeListItemCtrl>();

	private Dictionary<int, int> _ordinaryFinishCount = new Dictionary<int, int>();

	private Dictionary<int, int> _eliteFinishCount = new Dictionary<int, int>();

	private bool isBGShow;

	private bool _jumpIsOrdinary = true;

	private ChapterMapBGCtrl _mapBGCtrl;

	private ChapterMapCamera _mapCamrea;

	private List<int> _haveEliteStorys = new List<int>();

	private string[] lastBattle;

	private float _nodeWaiteTime = 0.35f;

	private float _mapWaiteTime = 0.2f;

	public static string _curChapterMusic;

	private bool _needShowChangeElite = true;

	private ChapterChangeTipsCtrl _changeTip;

	private bool _needShowTip;

	private GameObject _video;

	private Dictionary<int, GameObject> _storyVideoBGDic = new Dictionary<int, GameObject>();

	private GameObject _area1Content;

	private string _choseMapId;

	private bool _isShowMapInfo;

	private bool beforeOrdinary;

	private bool beforeElite;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		Strength.text = LocalPlayer.inst.model.asyn_strength + "/" + LocalPlayer.inst.model.max_strength;
		if (sceneData.objParam != null)
		{
			string[] array = sceneData.objParam.ToString().Split('_');
			_typeId = int.Parse(array[0]);
			_chapterId = int.Parse(array[1]);
			_selectStoryId = int.Parse(array[2]);
			if (_typeId == 6)
			{
				_typeId = 1;
				_jumpIsOrdinary = false;
			}
			else if (_typeId == 9)
			{
				_typeId = 4;
				_jumpIsOrdinary = false;
			}
			else if (_typeId == 15)
			{
				_typeId = 14;
				_jumpIsOrdinary = false;
			}
			lastBattle = Cookie.GetPrivate("LastBattle" + _typeId + "_" + _chapterId + "_" + _selectStoryId, string.Empty).Split('_');
			if (array.Length >= 5)
			{
				_selectNodeId = int.Parse(array[3]);
				_selectMapId = array[4];
				_isJump = true;
			}
			else if (lastBattle.Length >= 5)
			{
				LastBattleCookie();
			}
			else if (lastBattle.Length == 1 && !string.IsNullOrEmpty(lastBattle[0]))
			{
				_isJump = true;
				_jumpIsOrdinary = bool.Parse(lastBattle[0]);
			}
			if (_typeId == 4 && _chapterId == 1 && !LocalPlayer.inst.model.guide_gossip1)
			{
				StoryManager.Inst.ShowStoryDialog("A1", "A10001", 1, 1, LogicCache.DicExtendChapterMapInfos.get_Item("4010000").get_Item("mapName"), "4010000", () =>
				{
					RpcClient.inst.RpcWithoutBack("main.logic_guide.on_finish_gossip1_guide", null);
					_choseMapId = "4010000";
					MapData mapData = new MapData(_choseMapId);
					BattleFinish(mapData);
					LocalPlayer.inst.model.guide_gossip1 = true;
				});
			}
		}
		isBGShow = true;
		Ordinary.onValueChanged.AddListener(ToggleOrdinary);
		Elite.onValueChanged.AddListener(ToggleElite);
		EliteRed.gameObject.SetActive(value: false);
		RedPoint.ShowNew(EliteRed);
		_needShowChangeElite = true;
		if (_typeId == 4)
		{
			_chapterConfig = LogicCache.DicExtendChapterConfigByTypeChapter.get_Item(_typeId + "_" + _chapterId);
			if (_chapterConfig.ContainsKey("is_extra_chapter") && _chapterConfig.get_Item("is_extra_chapter") == "1")
			{
				_needShowChangeElite = false;
			}
		}
		else if (_typeId == 5)
		{
			_chapterConfig = LogicCache.DicResourcesChapterConfigByTypeChapter.get_Item(_typeId + "_" + _chapterId);
			_needShowChangeElite = false;
		}
		else if (_typeId == 7)
		{
			_chapterConfig = LogicCache.DicActivityChapterConfig.get_Item(_typeId + "_" + _chapterId);
			if (_chapterId == 1 || _chapterId == 2 || _chapterId == 16 || _chapterId == 20 || _chapterId == 21 || _chapterId == 39)
			{
				_needShowChangeElite = false;
			}
		}
		else if (_typeId == 11)
		{
			_chapterConfig = LogicCache.DicBossChapterConfigByTypeChapter.get_Item(_typeId + "_" + _chapterId);
			_needShowChangeElite = false;
		}
		else if (_typeId == 14)
		{
			_chapterConfig = LogicCache.DicSecretChapterConfigByTypeChapter.get_Item(_typeId + "_" + _chapterId);
		}
		else if (_typeId == 16)
		{
			_chapterConfig = LogicCache.DicAdvancedWarsChapterConfig.get_Item(_typeId + "_" + _chapterId);
		}
		else
		{
			_chapterConfig = LogicCache.DicChapterConfigByTypeChapter.get_Item(_typeId + "_" + _chapterId);
		}
		_nodesBGPostion = NodesBG.localPosition;
		_nodesBGSize = NodesBG.sizeDelta;
		IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> readOnlyDictionary;
		if (_typeId == 1)
		{
			readOnlyDictionary = LogicCache.DicMapInfos;
			if (_chapterId == 1)
			{
				_needShowChangeElite = false;
			}
		}
		else if (_typeId == 4)
		{
			readOnlyDictionary = LogicCache.DicExtendChapterMapInfos;
		}
		else if (_typeId == 5)
		{
			readOnlyDictionary = LogicCache.DicCollectMapsInfos;
		}
		else if (_typeId == 7)
		{
			readOnlyDictionary = LogicCache.DicActivityMapInfos;
		}
		else
		{
			if (_typeId == 11)
			{
				Debug.LogError("boss挑战不该显示这个页面");
				return;
			}
			readOnlyDictionary = ((_typeId != 14) ? LogicCache.DicMapInfos : LogicCache.DicSecretChapterMapInfos);
		}
		ChangeElitePanel.SetActive(_needShowChangeElite);
		_allStoryNodeMapDic.Clear();
		foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item2 in readOnlyDictionary)
		{
			IReadOnlyDictionary<string, string> value = item2.Value;
			if (!(value.get_Item("type") != _typeId.ToString()) && !(value.get_Item("chapterId") != _chapterId.ToString()))
			{
				int key = int.Parse(value.get_Item("storyLineID"));
				int key2 = int.Parse(value.get_Item("nodeid"));
				string item = value.get_Item("id");
				if (!_allStoryNodeMapDic.ContainsKey(key))
				{
					_allStoryNodeMapDic.Add(key, new Dictionary<int, List<string>>());
				}
				if (!_allStoryNodeMapDic.get_Item(key).ContainsKey(key2))
				{
					_allStoryNodeMapDic.get_Item(key).Add(key2, new List<string>());
				}
				_allStoryNodeMapDic.get_Item(key).get_Item(key2).Add(item);
			}
		}
		ChangeBGVideo();
		WaiteMask.SetActive(value: false);
		Refresh();
		CanvasSelf.alpha = 0f;
		EnterMask.alpha = 1f;
		EnterMask.gameObject.SetActive(value: true);
		CanvasSelf.DOFade(1f, 0.3f);
		_changeTip = ChapterChangeTipsCtrl.Show();
		if (!isBGShow)
		{
			StartCoroutine(LoadScene(() =>
			{
				GetChapInfo();
			}));
		}
		else
		{
			GetChapInfo();
		}
		if (StoryManager.Inst.storyDialogCtrl != null)
		{
			StoryManager.Inst.storyDialogCtrl.OnStoryBegin += HideSelf;
			StoryManager.Inst.storyDialogCtrl.OnStoryEnd += ShowSelf;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(MoveGroup);
	}

	private void LastBattleCookie()
	{
		if (lastBattle.Length >= 5)
		{
			int num = int.Parse(lastBattle[0]);
			int num2 = int.Parse(lastBattle[1]);
			int num3 = int.Parse(lastBattle[2]);
			switch (num)
			{
			case 6:
				num = 1;
				_jumpIsOrdinary = false;
				break;
			case 9:
				num = 4;
				_jumpIsOrdinary = false;
				break;
			case 1:
			case 4:
			case 14:
				_jumpIsOrdinary = true;
				break;
			case 15:
				num = 14;
				_jumpIsOrdinary = false;
				break;
			}
			if (num == _typeId && num2 == _chapterId && num3 == _selectStoryId)
			{
				_selectNodeId = int.Parse(lastBattle[3]);
				_selectMapId = lastBattle[4];
				_isJump = true;
			}
		}
		else if (lastBattle.Length == 1 && !string.IsNullOrEmpty(lastBattle[0]))
		{
			_isJump = true;
			_jumpIsOrdinary = bool.Parse(lastBattle[0]);
		}
		else
		{
			_isJump = false;
			_jumpIsOrdinary = true;
		}
	}

	private void ChangeBGVideo()
	{
		VideoBG.gameObject.SetActive(value: true);
		if (!_storyVideoBGDic.ContainsKey(_selectStoryId))
		{
			IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(_typeId, _chapterId, _selectStoryId);
			GameObject gameObject = LogicUtils.AddGameObjectChild(VideoBG, "Effect/UIEffect/" + storyLineConfigByKey.get_Item("bg"), -1, string.Empty);
			gameObject.SetActive(value: false);
			_storyVideoBGDic.Add(_selectStoryId, gameObject);
		}
		if (_video != null)
		{
			_video.SetActive(value: false);
		}
		_storyVideoBGDic.get_Item(_selectStoryId).SetActive(value: true);
		_video = _storyVideoBGDic.get_Item(_selectStoryId);
	}

	private IEnumerator LoadVideo()
	{
		yield return new WaitForEndOfFrame();
		foreach (KeyValuePair<int, Dictionary<int, Dictionary<string, MapRecord>>> item in _storyNodeMapDic)
		{
			if (!_storyVideoBGDic.ContainsKey(item.Key))
			{
				GameObject video = LogicUtils.AddGameObjectChild(path: "Effect/UIEffect/" + LogicCache.GetStoryLineConfigByKey(_typeId, _chapterId, item.Key).get_Item("bg"), parent: VideoBG, siblingIndex: -1, goName: string.Empty);
				video.SetActive(value: false);
				_storyVideoBGDic.Add(item.Key, video);
				yield return 0;
			}
		}
	}

	private IEnumerator LoadScene(CallbackVoid callback = null)
	{
		string sceneName = "Area1";
		WMResources.LoadSceneAB("Scenes/AreaMap/Area1.unity");
		AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
		if (asyncLoad == null)
		{
			Debug.LogError("not find scene: " + sceneName);
			WMSceneManager.inst.Forward(Scenes.MainScene);
			yield break;
		}
		while (!asyncLoad.isDone)
		{
			yield return 0;
		}
		SceneHelper.ActiveScene(sceneName);
		yield return 0;
		_mapCamrea = UIRootCtrl.inst.defaultCamera.gameObject.RequireHotComponent<ChapterMapCamera>();
		_mapCamrea.Init(OnClickHideMask);
		_mapBGCtrl = GameObject.Find("StagePoint").gameObject.GetHotComponent<ChapterMapBGCtrl>();
		_mapBGCtrl.Init(_typeId, _chapterId);
		_area1Content = GameObject.Find("Area1Content");
		callback?.Invoke();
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
		if (_mapCamrea != null)
		{
			_mapCamrea.HideLight();
		}
		callback?.Invoke();
	}

	public void Refresh()
	{
		IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(_typeId, _chapterId, _selectStoryId);
		string key = _typeId + "_" + _chapterId;
		GameAudioManger.Inst.PlayBGM(ChapterDialogBGM.GetValue(key));
		_curChapterMusic = ChapterDialogBGM.GetValue(key);
		if (storyLineConfigByKey.ContainsKey("left_map_info_1") && !string.IsNullOrEmpty(storyLineConfigByKey.get_Item("left_map_info_1")))
		{
			ChapterNumber.text = storyLineConfigByKey.get_Item("left_map_info_1");
			ChapterName.text = storyLineConfigByKey.get_Item("left_map_info_2");
			StoryName.text = storyLineConfigByKey.get_Item("left_map_info_3");
			StoryName.gameObject.SetActive(value: true);
			return;
		}
		ChapterNumber.text = _chapterConfig.get_Item("chapterNumber");
		ChapterName.text = _chapterConfig.get_Item("chapterName");
		if (storyLineConfigByKey.get_Item("name") == HotBehaviour.LANG("789"))
		{
			StoryName.gameObject.SetActive(value: false);
			Line.SetActive(value: false);
		}
		else if (_typeId == 5 || _typeId == 7 || _typeId == 11)
		{
			StoryName.gameObject.SetActive(value: false);
			Line.SetActive(value: false);
		}
		else
		{
			StoryName.text = storyLineConfigByKey.get_Item("name");
			StoryName.gameObject.SetActive(value: true);
			Line.SetActive(value: true);
		}
		StoryNumber.text = storyLineConfigByKey.get_Item("id");
	}

	private void RefreshStrength(int strength, int maxStrength)
	{
		Strength.text = strength + "/" + LocalPlayer.inst.model.max_strength;
	}

	private void GetChapInfo()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)_typeId);
		dictionary.set_Item("chapterId", (object)_chapterId);
		_needShowTip = false;
		RpcClient.inst.RpcWait("main.logic_chapter.on_getMapsByTypeChapter", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("mapsInfo") as Dictionary<string, object>;
			_storyNodeMapDic.Clear();
			if (dictionary2.ContainsKey("eliteInfo"))
			{
				Dictionary<string, object> dictionary4 = dictionary2.get_Item("eliteInfo") as Dictionary<string, object>;
				foreach (KeyValuePair<string, object> item in dictionary4)
				{
					dictionary3.Add(item.Key, item.Value);
				}
			}
			_haveEliteStorys.Clear();
			_ordinaryFinishCount.Clear();
			_eliteFinishCount.Clear();
			foreach (KeyValuePair<string, object> item2 in dictionary3)
			{
				string key = item2.Key;
				MapRecord mapRecord = new MapRecord(key, item2.Value as Dictionary<string, object>);
				IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(key);
				if (mapsDicByKey.Count != 0)
				{
					int num = int.Parse(mapsDicByKey.get_Item("storyLineID"));
					int key2 = int.Parse(mapsDicByKey.get_Item("nodeid"));
					if (!_storyNodeMapDic.ContainsKey(num))
					{
						_storyNodeMapDic.Add(num, new Dictionary<int, Dictionary<string, MapRecord>>());
					}
					if (!_storyNodeMapDic.get_Item(num).ContainsKey(key2))
					{
						_storyNodeMapDic.get_Item(num).Add(key2, new Dictionary<string, MapRecord>());
					}
					_storyNodeMapDic.get_Item(num).get_Item(key2).Add(key, mapRecord);
					if (mapRecord.IsElite && !_haveEliteStorys.Contains(num))
					{
						_haveEliteStorys.Add(num);
					}
					if (mapRecord.Stars > 0 || mapRecord.HaveWin)
					{
						if (!mapRecord.IsElite)
						{
							if (!_ordinaryFinishCount.ContainsKey(num))
							{
								_ordinaryFinishCount.Add(num, 0);
							}
							_ordinaryFinishCount.get_Item(num)++;
						}
						else
						{
							if (!_eliteFinishCount.ContainsKey(num))
							{
								_eliteFinishCount.Add(num, 0);
							}
							_eliteFinishCount.get_Item(num)++;
						}
					}
				}
			}
			EnterMask.DOFade(0f, 0.6f).OnComplete(() =>
			{
				EnterMask.gameObject.SetActive(value: false);
			});
			InitStoryLine();
			StartCoroutine(LoadVideo());
			_needShowTip = true;
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void InitStoryLine()
	{
		string[] array = _chapterConfig.get_Item("storyLineId").Split(';');
		StoryLineGroup.transform.DestroyAllChildren();
		_storyLineItems.Clear();
		for (int i = 0; i < array.Length; i++)
		{
			int num = int.Parse(array[i]);
			if (_chapterId == 16 && num != _selectStoryId)
			{
				continue;
			}
			if (_storyNodeMapDic.ContainsKey(num) && !ChapterSceneCtrl.CheakLock(_typeId, _chapterId, num, showTip: false))
			{
				StoryLineItemCtrl item = StoryLineItemCtrl.GetItem(StoryLineGroup.gameObject);
				item.Show(_typeId, _chapterId, num, isLock: false, StoryLineGroup, (int id) =>
				{
					if (id != _selectStoryId)
					{
						if ((object)_mapCamrea != null)
						{
							_mapCamrea.MoveOut();
						}
						OnClickHideMask();
						_selectStoryId = id;
						ChangeBGVideo();
						RefreshEliteToggle();
						Refresh();
						lastBattle = Cookie.GetPrivate("LastBattle" + _typeId + "_" + _chapterId + "_" + _selectStoryId, string.Empty).Split('_');
						LastBattleCookie();
						ShowMaps();
					}
				});
				_storyLineItems.Add(num, item);
				item.gameObject.SetActive(HideStoryLineItem());
				continue;
			}
			StoryLineItemCtrl item2 = StoryLineItemCtrl.GetItem(StoryLineGroup.gameObject);
			item2.Show(_typeId, _chapterId, num, isLock: true, StoryLineGroup, null);
			break;
		}
		_storyLineItems.get_Item(_selectStoryId).GetComponent<Toggle>().isOn = true;
		RefreshEliteToggle();
		ShowMaps();
	}

	private void RefreshEliteToggle()
	{
		bool flag = _haveEliteStorys.Contains(_selectStoryId);
		EliteLock.SetActive(!flag);
		bool flag2 = bool.Parse(Cookie.GetPrivate("EliteNeedNew_" + _typeId + "_" + _chapterId + "_" + _selectStoryId, "true"));
		if (!flag)
		{
			EliteRed.gameObject.SetActive(value: false);
		}
		else if (flag2)
		{
			EliteRed.gameObject.SetActive(value: true);
		}
		else
		{
			EliteRed.gameObject.SetActive(value: false);
		}
		IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(_typeId, _chapterId, _selectStoryId);
		int num = int.Parse(storyLineConfigByKey.get_Item("max_count"));
		int num2 = int.Parse(storyLineConfigByKey.get_Item("max_elite_count"));
		int num3 = (_ordinaryFinishCount.ContainsKey(_selectStoryId) ? _ordinaryFinishCount.get_Item(_selectStoryId) : 0);
		int num4 = (_eliteFinishCount.ContainsKey(_selectStoryId) ? _eliteFinishCount.get_Item(_selectStoryId) : 0);
		int num5 = Mathf.CeilToInt((float)num3 / (float)num * 100f);
		int num6 = Mathf.CeilToInt((float)num4 / (float)num2 * 100f);
		OrdinaryCount.text = num5 + "%";
		OrdinarySlider.fillAmount = num5 / 100;
		EliteCount.text = num6 + "%";
		EliteSlider.fillAmount = num6 / 100;
	}

	private void ShowMaps()
	{
		if ((object)_mapBGCtrl != null)
		{
			_mapBGCtrl.ChangeStoryLine(_selectStoryId);
		}
		IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(_typeId, _chapterId, _selectStoryId);
		Dictionary<int, Dictionary<string, MapRecord>> dictionary = _storyNodeMapDic.get_Item(_selectStoryId);
		string[] array = storyLineConfigByKey.get_Item("node_id").Split(';');
		List<int> list = new List<int>();
		if (storyLineConfigByKey.ContainsKey("elite_node_id") && !string.IsNullOrEmpty(storyLineConfigByKey.get_Item("elite_node_id")))
		{
			list = Common.StringToListInt(storyLineConfigByKey.get_Item("elite_node_id"));
		}
		_nodeListItems.Clear();
		Common.ClearChilds(NodeChosePanel.transform);
		int key = int.Parse(array[0]);
		bool flag = false;
		for (int i = 0; i < array.Length; i++)
		{
			int num = int.Parse(array[i]);
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicNodeInfos.get_Item(num);
			NodeListItemCtrl item = NodeListItemCtrl.GetItem(NodeChosePanel.gameObject);
			if (dictionary.ContainsKey(num))
			{
				item.Show(dictionary.get_Item(num), _allStoryNodeMapDic.get_Item(_selectStoryId).get_Item(num), _typeId, _chapterId, num, NodeChoseScroll, isLock: false, NodeChosePanel, ShowMapInfo, MoveNode, () =>
				{
					MapInfoPanelCtrl.HideSelf();
				});
				if (_typeId == 7 && !string.IsNullOrEmpty(readOnlyDictionary.get_Item("unlock_time")) && LocalPlayer.inst.model.activation_activity_ids.ContainsKey(_chapterId))
				{
					long num2 = int.Parse(readOnlyDictionary.get_Item("unlock_time")) * 60 * 60 + LocalPlayer.inst.model.activation_activity_ids.get_Item(_chapterId);
					if (num2 <= RpcClient.inst.ServerTime)
					{
						key = num;
					}
					item.LockTime(num2);
				}
				else
				{
					key = num;
					if (dictionary.Count == 1 && dictionary.get_Item(num).Count == 1 && !_isJump)
					{
						_selectNodeId = num;
						_isJump = true;
					}
				}
			}
			else
			{
				flag = true;
				item.Show(null, _allStoryNodeMapDic.get_Item(_selectStoryId).get_Item(num), _typeId, _chapterId, num, NodeChoseScroll, isLock: true, NodeChosePanel, ShowMapInfo, MoveNode, () =>
				{
					MapInfoPanelCtrl.HideSelf();
				});
			}
			if (list.Count > 0 && !list.Contains(num))
			{
				item.HideInElite();
			}
			_nodeListItems.Add(num, item);
		}
		if (_needShowTip)
		{
			_changeTip.ShowTip(storyLineConfigByKey.get_Item("name"));
		}
		beforeOrdinary = false;
		beforeElite = false;
		if (_isJump)
		{
			Ordinary.isOn = _jumpIsOrdinary;
			Elite.isOn = !_jumpIsOrdinary;
			if (_jumpIsOrdinary)
			{
				ToggleOrdinary(isChange: true);
			}
			else
			{
				ToggleElite(isChange: true);
			}
			if (flag)
			{
				_nodeListItems.get_Item(key).LightRed();
			}
			ShowEliteTips();
			if (_selectNodeId == -1)
			{
				_isJump = false;
				return;
			}
			_nodeListItems.get_Item(_selectNodeId).NodeToggle.isOn = true;
			_nodeListItems.get_Item(_selectNodeId).Jump(_jumpIsOrdinary, _selectMapId);
			_isJump = false;
		}
		else
		{
			ToggleOrdinary(isChange: true);
			Ordinary.isOn = true;
			if (flag)
			{
				_nodeListItems.get_Item(key).LightRed();
			}
			ShowEliteTips();
		}
	}

	private void ShowEliteTips()
	{
		string text = Cookie.GetPrivate("NeedShowEliteTips");
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string[] array = text.Split('_');
		int num = int.Parse(array[0]);
		int num2 = int.Parse(array[1]);
		int storyId = int.Parse(array[2]);
		string text2 = array[4];
		string msg = HotBehaviour.LANG("2175");
		if (num == 1 && num2 == 2 && text2 == "020101")
		{
			msg = HotBehaviour.LANG("2184");
		}
		if (num2 == _chapterId)
		{
			LevelUpTips.ShowMini(msg, () =>
			{
				if (storyId != _selectStoryId && _storyLineItems.ContainsKey(storyId))
				{
					_storyLineItems.get_Item(storyId).GetComponent<Toggle>().isOn = true;
				}
			});
		}
		Cookie.SetPrivate("NeedShowEliteTips", string.Empty);
	}

	private void MoveNode(int nodeId)
	{
		WaiteMask.SetActive(value: true);
		WMTimer.Delay(_nodeWaiteTime, () =>
		{
			WaiteMask.SetActive(value: false);
		});
		if ((object)_mapBGCtrl != null)
		{
			_mapBGCtrl.CancleSelectNode();
		}
		if (_selectNodeId == nodeId && !_isJump)
		{
			_selectNodeId = -1;
			if ((object)_mapCamrea != null)
			{
				_mapCamrea.MoveOut();
			}
			return;
		}
		_selectNodeId = nodeId;
		if (!isBGShow)
		{
			Vector3 nodePostion = _mapBGCtrl.GetNodePostion(_selectStoryId, _selectNodeId);
			Vector3 newStartPos = _mapBGCtrl.ReturnStartPos(_selectStoryId, _selectNodeId);
			_mapCamrea.LookAt(nodePostion, newStartPos, isKillBefore: true, () =>
			{
				int selectStoryId = _selectStoryId;
				int selectNodeId = _selectNodeId;
				_mapBGCtrl.ChangeSelectNode(selectStoryId, selectNodeId);
			});
		}
	}

	private void ShowMapInfo(Dictionary<string, string> backInfo)
	{
		string text = backInfo.get_Item("id");
		_selectNodeId = int.Parse(backInfo.get_Item("_nodeId"));
		_isShowMapInfo = bool.Parse(backInfo.get_Item("isShow"));
		Mask.SetActive(isBGShow);
		WaiteMask.SetActive(value: true);
		WMTimer.Delay(_mapWaiteTime, () =>
		{
			WaiteMask.SetActive(value: false);
		});
		MapData mapData = new MapData(text);
		if (!_isShowMapInfo && !_isJump)
		{
			_choseMapId = string.Empty;
			HidePanel();
			if ((object)_mapBGCtrl != null)
			{
				_mapBGCtrl.HideFlage();
			}
			return;
		}
		_isJump = false;
		_choseMapId = text;
		MapInfoPanelCtrl.Show(text, _storyNodeMapDic.get_Item(_selectStoryId).get_Item(_selectNodeId).get_Item(text), transform, (bool isBool) =>
		{
			if (isBool)
			{
				EliteLock.SetActive(!_haveEliteStorys.Contains(_selectStoryId));
				ChangeElitePanel.SetActive(_needShowChangeElite);
			}
			else
			{
				ChangeElitePanel.SetActive(value: false);
			}
		}, ShowPlot);
		if (!isBGShow)
		{
			MoveMapPostion();
		}
	}

	private void MoveMapPostion()
	{
		Vector3 mapPostion = _mapBGCtrl.GetMapPostion(_selectStoryId, _selectNodeId, _choseMapId);
	}

	private void CancleSelectMap()
	{
		_nodeListItems.get_Item(_selectNodeId).HideMapItem();
	}

	private void ShowPlot()
	{
		MapData mapData = new MapData(_choseMapId);
		MapRecord mapRecord = _storyNodeMapDic.get_Item(_selectStoryId).get_Item(_selectNodeId).get_Item(_choseMapId);
		string key = _typeId + "_" + _chapterId;
		GameAudioManger.Inst.PlayBGM(ChapterDialogBGM.GetValue(key));
		_curChapterMusic = ChapterDialogBGM.GetValue(key);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)(int)mapData.type);
		dictionary.set_Item("mapId", (object)mapData.id);
		dictionary.set_Item("teamId", (object)1);
		RpcClient.inst.RpcWait("main.logic_chapter.on_battle_Map", dictionary, (object rst) =>
		{
			BattleFinish(mapData);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void BattleFinish(MapData mapData)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)(int)mapData.type);
		dictionary.set_Item("chapterId", (object)mapData.chapterId);
		dictionary.set_Item("mapId", (object)mapData.id);
		dictionary.set_Item("useNewStarRules", (object)0);
		dictionary.set_Item("stars", (object)3);
		dictionary.set_Item("result", (object)1);
		int num = int.Parse(Cookie.GetPrivate("mapStartTime", RpcClient.inst.ServerTime.ToString()));
		dictionary.set_Item("beginTime", (object)num);
		dictionary.set_Item("use_time", (object)(RpcClient.inst.ServerTime - num));
		RpcClient.inst.RpcWait("main.logic_chapter.on_settle_Map", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.ContainsKey("guide_stage"))
			{
				PlayerGuideCtrl.RefreshGuideStage(int.Parse(dictionary2.get_Item("guide_stage").ToString()));
			}
			if (dictionary2.ContainsKey("isInGuideBattle"))
			{
				PlayerGuideCtrl.RefreshIsInGuideBattle(bool.Parse(dictionary2.get_Item("isInGuideBattle").ToString()));
			}
			List<string> list = new List<string>();
			if (dictionary2.ContainsKey("unLockMaps"))
			{
				List<object> list2 = dictionary2.get_Item("unLockMaps") as List<object>;
				foreach (object item in list2)
				{
					IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(item.ToString());
					list.Add(item.ToString());
					int num2 = int.Parse(mapsDicByKey.get_Item("type"));
					if (num2 == 6 || num2 == 1)
					{
						num2 = 1;
					}
					else if (num2 == 9 || num2 == 4)
					{
						num2 = 4;
					}
					else
					{
						if (num2 != 15 && num2 != 14)
						{
							continue;
						}
						num2 = 14;
					}
					Cookie.SetPrivate("LastBattle" + num2 + "_" + mapsDicByKey.get_Item("chapterId") + "_" + mapsDicByKey.get_Item("storyLineID"), mapsDicByKey.get_Item("type") + "_" + mapsDicByKey.get_Item("chapterId") + "_" + mapsDicByKey.get_Item("storyLineID") + "_" + mapsDicByKey.get_Item("nodeid") + "_" + mapsDicByKey.get_Item("id"));
				}
			}
			if (dictionary2.ContainsKey("unLockEliteMaps"))
			{
				List<object> list3 = dictionary2.get_Item("unLockEliteMaps") as List<object>;
				string text = list3.get_Item(0).ToString();
				IReadOnlyDictionary<string, string> mapsDicByKey2 = LogicCache.GetMapsDicByKey(text.ToString());
				string text2 = string.Empty;
				if (list.Count > 0)
				{
					foreach (string item2 in list)
					{
						IReadOnlyDictionary<string, string> mapsDicByKey3 = LogicCache.GetMapsDicByKey(item2);
						if (!(mapsDicByKey3.get_Item("chapterId") != mapsDicByKey2.get_Item("chapterId")))
						{
							text2 = mapsDicByKey3.get_Item("type") + "_" + mapsDicByKey3.get_Item("chapterId") + "_" + mapsDicByKey3.get_Item("storyLineID") + "_" + mapsDicByKey3.get_Item("nodeid") + "_" + mapsDicByKey3.get_Item("id");
						}
					}
				}
				if (string.IsNullOrEmpty(text2))
				{
					text2 = mapsDicByKey2.get_Item("type") + "_" + mapsDicByKey2.get_Item("chapterId") + "_" + mapsDicByKey2.get_Item("storyLineID") + "_" + mapsDicByKey2.get_Item("nodeid") + "_" + mapsDicByKey2.get_Item("id");
					int num3 = int.Parse(mapsDicByKey2.get_Item("type"));
					switch (num3)
					{
					case 1:
					case 6:
						num3 = 1;
						break;
					case 4:
					case 9:
						num3 = 4;
						break;
					case 14:
					case 15:
						num3 = 14;
						break;
					}
					Cookie.SetPrivate("LastBattle" + num3 + "_" + mapsDicByKey2.get_Item("chapterId") + "_" + mapsDicByKey2.get_Item("storyLineID"), text2);
				}
				Cookie.SetPrivate("NeedShowEliteTips", text2);
			}
			if (!dictionary2.ContainsKey("unLockEliteMaps") && !dictionary2.ContainsKey("unLockMaps"))
			{
				Cookie.SetPrivate("LastBattle" + _typeId + "_" + _chapterId + "_" + _selectStoryId, _typeId + "_" + _chapterId + "_" + _selectStoryId + "_" + _selectNodeId + "_" + _choseMapId);
			}
			if (dictionary2.ContainsKey("resList"))
			{
				ResFinalData data = new ResFinalData
				{
					ResList = (dictionary2.get_Item("resList") as List<object>)
				};
				CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, data, null, isDrawCard: false);
				if ((object)_mapBGCtrl != null)
				{
					_mapBGCtrl.CancleSelectNode();
				}
				Refresh();
				lastBattle = Cookie.GetPrivate("LastBattle" + _typeId + "_" + _chapterId + "_" + _selectStoryId, string.Empty).Split('_');
				LastBattleCookie();
				GetChapInfo();
				HidePanel();
			}
			else if (_nodeListItems.ContainsKey(_selectNodeId))
			{
				_nodeListItems.get_Item(_selectNodeId).HideStoryNew(mapData.id);
			}
			if (dictionary2.ContainsKey("mainline_progress"))
			{
				LocalPlayer.inst.model.mainline_progress = dictionary2.get_Item("mainline_progress").ToString();
			}
			if (dictionary2.ContainsKey("extend_progress"))
			{
				LocalPlayer.inst.model.RefreshExtendProgress(dictionary2.get_Item("extend_progress"));
			}
			if (dictionary2.ContainsKey("activity_progress"))
			{
				LocalPlayer.inst.model.RefreshActivityProgress(dictionary2.get_Item("activity_progress"));
			}
		}, (string ex) =>
		{
			Debug.LogError("MapInfoPanelCtrl.BattleFinish error: " + ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}

	public void OnClickHideMask()
	{
		if (_nodeListItems.ContainsKey(_selectNodeId))
		{
			_nodeListItems.get_Item(_selectNodeId).NodeToggle.isOn = false;
			_selectNodeId = -1;
			Mask.SetActive(value: false);
		}
	}

	public void HidePanel()
	{
		_isShowMapInfo = false;
		MapInfoPanelCtrl.HideSelf();
		Mask.SetActive(value: false);
	}

	public void ToggleOrdinary(bool isChange)
	{
		OrdinaryLight.SetActive(isChange);
		OrdinaryHide.SetActive(!isChange);
		if (!isChange)
		{
			beforeOrdinary = isChange;
			return;
		}
		if (!beforeOrdinary && isChange)
		{
			Animator component = NodeChoseScroll.GetComponent<Animator>();
			component.enabled = true;
			component.Play("NodChosePanel", 0, 0f);
			if (_needShowTip)
			{
				_changeTip.ShowTip(HotBehaviour.LANG("512"));
			}
		}
		if (ToggleChangeShow != null)
		{
			WMUIAnimationUtil.GetInstance().PlayDialogHideAnimation(ToggleChangeShow, () =>
			{
				ToggleChangeShow.SetActive(value: false);
			});
		}
		foreach (KeyValuePair<int, NodeListItemCtrl> nodeListItem in _nodeListItems)
		{
			nodeListItem.Value.ShowOrdinary(_isJump);
		}
		if (!_isJump)
		{
			_selectNodeId = -1;
			Cookie.SetPrivate("LastBattle" + _typeId + "_" + _chapterId + "_" + _selectStoryId, "true");
		}
		beforeOrdinary = isChange;
	}

	public void ToggleElite(bool isChange)
	{
		EliteLight.SetActive(isChange);
		EliteHide.SetActive(!isChange);
		if (!isChange)
		{
			beforeElite = isChange;
			return;
		}
		Cookie.SetPrivate("EliteNeedNew_" + _typeId + "_" + _chapterId + "_" + _selectStoryId, "false");
		EliteRed.gameObject.SetActive(value: false);
		if (!beforeElite && isChange)
		{
			Animator component = NodeChoseScroll.GetComponent<Animator>();
			component.enabled = true;
			component.Play("NodChosePanel", 0, 0f);
			if (_needShowTip)
			{
				_changeTip.ShowTip(HotBehaviour.LANG("931"));
			}
		}
		if (ToggleChangeShow != null)
		{
			ToggleChangeShow.SetActive(value: true);
		}
		foreach (KeyValuePair<int, NodeListItemCtrl> nodeListItem in _nodeListItems)
		{
			nodeListItem.Value.ShowElite(_isJump);
		}
		if (!_isJump)
		{
			_selectNodeId = -1;
			Cookie.SetPrivate("LastBattle" + _typeId + "_" + _chapterId + "_" + _selectStoryId, "false");
		}
		beforeElite = isChange;
	}

	private Vector2 GetNodePostionByIndex(int index)
	{
		return new Vector2(320 + 598 * index, 86f - 38f * (float)Math.Pow(-1.0, index));
	}

	public void OnClickReturn()
	{
		if (_isShowMapInfo)
		{
		}
		StartCoroutine(BeginUnloadBattle(() =>
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.ReturnScene();
		}));
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			HotBehaviour.DestroyImmediate(gameObject);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	private void OnEnable()
	{
		ClientCache.GetPlayerDataContainer().OnStrengthChanged += RefreshStrength;
	}

	private void OnDisable()
	{
		ClientCache.GetPlayerDataContainer().OnStrengthChanged -= RefreshStrength;
		int sceneCount = SceneManager.sceneCount;
		for (int i = 0; i < sceneCount; i++)
		{
			if (SceneManager.GetSceneAt(i).name == "Area1")
			{
				AsyncOperation asyncOperation = SceneManager.UnloadSceneAsync(SceneManager.GetSceneByName("Area1"));
			}
		}
		if ((object)_mapCamrea != null)
		{
			_mapCamrea.StopMap();
		}
	}

	private void HideSelf()
	{
		content.SetActive(value: false);
		if (_area1Content != null)
		{
			_area1Content.SetActive(value: false);
		}
	}

	private void ShowSelf()
	{
		content.SetActive(value: true);
		if (_area1Content != null)
		{
			_area1Content.SetActive(value: true);
		}
	}

	public void OnClickAddPower()
	{
		StrengthPanelContral item = StrengthPanelContral.GetItem();
		item.Show(() =>
		{
			Strength.text = LocalPlayer.inst.model.asyn_strength + "/" + LocalPlayer.inst.model.max_strength;
		});
	}

	private NodeListItemCtrl CreateItem()
	{
		return NodeListItemCtrl.GetItem(NodeChosePanel.gameObject);
	}

	private void HideItem(NodeListItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}

	private void OnDestroy()
	{
		if (StoryManager.Inst.storyDialogCtrl != null)
		{
			StoryManager.Inst.storyDialogCtrl.OnStoryBegin -= HideSelf;
			StoryManager.Inst.storyDialogCtrl.OnStoryEnd -= ShowSelf;
		}
	}

	public void OnClickLockElite()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("1759"));
	}

	private bool HideStoryLineItem()
	{
		if (_typeId == 1 && _chapterId == 1)
		{
			return false;
		}
		if (_typeId == 5)
		{
			return false;
		}
		if (_typeId == 11)
		{
			return false;
		}
		if (_typeId == 7 && _chapterId == 39)
		{
			return false;
		}
		return true;
	}
}
