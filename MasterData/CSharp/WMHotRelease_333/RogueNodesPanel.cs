using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class RogueNodesPanel : WMBaseScene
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

	public GameObject Mask;

	public Transform VideoBG;

	public GameObject WaiteMask;

	private int _typeId;

	private int _chapterId;

	private int _selectStoryId;

	private int _selectNodeId = -1;

	private string _selectMapId = "-1";

	private bool _isJump;

	private Vector2 _nodesBGPostion;

	private Vector2 _nodesBGSize;

	private IReadOnlyDictionary<string, string> _chapterConfig;

	private Dictionary<int, Dictionary<string, MapRecord>> _storyNodeMapDic = new Dictionary<int, Dictionary<string, MapRecord>>();

	private Dictionary<int, List<string>> _allNodeMapDic = new Dictionary<int, List<string>>();

	public Dictionary<int, NodeListItemCtrl> _nodeListItems = new Dictionary<int, NodeListItemCtrl>();

	private bool isBGShow;

	private bool _jumpIsOrdinary = true;

	private string[] lastBattle;

	private float _nodeWaiteTime = 0.35f;

	private float _mapWaiteTime = 0.2f;

	public static string _curChapterMusic;

	private GameObject _area1Content;

	private string _choseMapId;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		Strength.text = LocalPlayer.inst.model.asyn_strength.ToString();
		if (sceneData.objParam != null)
		{
			string[] array = sceneData.objParam.ToString().Split('_');
			_typeId = int.Parse(array[0]);
			_chapterId = int.Parse(array[1]);
			_selectStoryId = int.Parse(array[2]);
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
		}
		WMResources.ClearCache(unloadUnusedAssets: true);
		isBGShow = true;
		VideoBG.gameObject.SetActive(value: true);
		Common.AddChild(VideoBG, "Effect/UIEffect/waizhuan_01");
		WaiteMask.SetActive(value: false);
		Ordinary.onValueChanged.AddListener(ToggleOrdinary);
		_nodesBGPostion = NodesBG.localPosition;
		_nodesBGSize = NodesBG.sizeDelta;
		Refresh();
		CanvasSelf.alpha = 0f;
		EnterMask.alpha = 1f;
		EnterMask.gameObject.SetActive(value: true);
		CanvasSelf.DOFade(1f, 0.3f);
		GetChapInfo();
		if (StoryManager.Inst.storyDialogCtrl != null)
		{
			StoryManager.Inst.storyDialogCtrl.OnStoryBegin += HideSelf;
			StoryManager.Inst.storyDialogCtrl.OnStoryEnd += ShowSelf;
		}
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
				_jumpIsOrdinary = true;
				break;
			}
			if (num == _typeId && num2 == _chapterId && num3 == _selectStoryId)
			{
				_selectNodeId = int.Parse(lastBattle[3]);
				_selectMapId = lastBattle[4];
				_isJump = true;
			}
		}
	}

	public void Refresh()
	{
		IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(_typeId, _chapterId, _selectStoryId);
		if (storyLineConfigByKey.get_Item("name") == HotBehaviour.LANG("789"))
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
		Strength.text = strength.ToString();
	}

	private void GetChapInfo()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("themeId", (object)_chapterId);
		RpcClient.inst.RpcWait("main.logic_rogue.on_getRogueStartInfo", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("rogueInfo") as Dictionary<string, object>;
			_selectStoryId = int.Parse(dictionary3.get_Item("storyLineId").ToString());
			_selectNodeId = int.Parse(dictionary3.get_Item("nowNodeId").ToString());
			Dictionary<string, object> dictionary4 = dictionary3.get_Item("mapsInfo") as Dictionary<string, object>;
			_storyNodeMapDic.Clear();
			_allNodeMapDic.Clear();
			foreach (KeyValuePair<string, object> item in dictionary4)
			{
				string key = item.Key;
				MapRecord value = new MapRecord(key, item.Value as Dictionary<string, object>);
				IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicRogueMapInfos.get_Item(key);
				if (readOnlyDictionary.Count != 0)
				{
					int num = int.Parse(readOnlyDictionary.get_Item("storyLineID"));
					int key2 = int.Parse(readOnlyDictionary.get_Item("nodeid"));
					if (!_storyNodeMapDic.ContainsKey(key2))
					{
						_storyNodeMapDic.Add(key2, new Dictionary<string, MapRecord>());
					}
					if (!_allNodeMapDic.ContainsKey(key2))
					{
						_allNodeMapDic.Add(key2, new List<string>());
					}
					_storyNodeMapDic.get_Item(key2).Add(key, value);
					_allNodeMapDic.get_Item(key2).Add(key);
				}
			}
			EnterMask.DOFade(0f, 0.6f).OnComplete(() =>
			{
				EnterMask.gameObject.SetActive(value: false);
			});
			InitStoryLine();
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void InitStoryLine()
	{
		ShowMaps();
	}

	private void ShowMaps()
	{
		IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(_typeId, _chapterId, _selectStoryId);
		string[] array = storyLineConfigByKey.get_Item("node_id").Split(';');
		_nodeListItems.Clear();
		Common.ClearChilds(NodeChosePanel.transform);
		int num = int.Parse(array[0]);
		foreach (KeyValuePair<int, Dictionary<string, MapRecord>> item2 in _storyNodeMapDic)
		{
			int key = item2.Key;
			NodeListItemCtrl item = NodeListItemCtrl.GetItem(NodeChosePanel.gameObject);
			if (key == _selectNodeId)
			{
				item.Show(item2.Value, _allNodeMapDic.get_Item(key), _typeId, _chapterId, key, NodeChoseScroll, isLock: false, NodeChosePanel, ShowMapInfo, MoveNode, () =>
				{
					MapInfoPanelCtrl.HideSelf();
				});
			}
			else
			{
				item.Show(null, _allNodeMapDic.get_Item(key), _typeId, _chapterId, key, NodeChoseScroll, isLock: true, NodeChosePanel, ShowMapInfo, MoveNode, () =>
				{
					MapInfoPanelCtrl.HideSelf();
				});
			}
			_nodeListItems.Add(key, item);
		}
		_nodeListItems.get_Item(_selectNodeId).LightRed();
		if (_isJump)
		{
			Ordinary.isOn = _jumpIsOrdinary;
			ToggleOrdinary(isChange: true);
			_nodeListItems.get_Item(_selectNodeId).NodeToggle.isOn = true;
			_nodeListItems.get_Item(_selectNodeId).Jump(_jumpIsOrdinary, _selectMapId);
		}
		else
		{
			Ordinary.isOn = true;
			ToggleOrdinary(isChange: true);
		}
	}

	private void MoveNode(int nodeId)
	{
		WaiteMask.SetActive(value: true);
		WMTimer.Delay(_nodeWaiteTime, () =>
		{
			WaiteMask.SetActive(value: false);
		});
		if (_selectNodeId == nodeId && !_isJump)
		{
			_selectNodeId = -1;
		}
		else
		{
			_selectNodeId = nodeId;
		}
	}

	private void ShowMapInfo(Dictionary<string, string> backInfo)
	{
		string text = backInfo.get_Item("id");
		_selectNodeId = int.Parse(backInfo.get_Item("_nodeId"));
		bool flag = bool.Parse(backInfo.get_Item("isShow"));
		Mask.SetActive(isBGShow);
		WaiteMask.SetActive(value: true);
		WMTimer.Delay(_mapWaiteTime, () =>
		{
			WaiteMask.SetActive(value: false);
		});
		MapData mapData = new MapData(text);
		if (!flag && !_isJump)
		{
			_choseMapId = string.Empty;
			HidePanel();
			return;
		}
		_isJump = false;
		_choseMapId = text;
		if (mapData.isOnlyStory)
		{
			MapInfoPanelCtrl.HideSelf();
			IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(text);
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicSynopsisConfig.get_Item(mapsDicByKey.get_Item("before_battle_story"));
			PlotDescDialogCtrl.Show(mapsDicByKey.get_Item("story_table_name"), mapsDicByKey.get_Item("before_battle_story"), "-1", int.Parse(mapsDicByKey.get_Item("storyLineID")), mapsDicByKey.get_Item("mapName"), readOnlyDictionary.get_Item("synopsis"), ShowPlot, CancleSelectMap);
		}
		else
		{
			MapInfoPanelCtrl.Show(text, _storyNodeMapDic.get_Item(_selectNodeId).get_Item(text), transform, null, null);
		}
	}

	private void CancleSelectMap()
	{
		_nodeListItems.get_Item(_selectNodeId).HideMapItem();
	}

	private void ShowPlot()
	{
		MapData mapData = new MapData(_choseMapId);
		MapRecord mapRecord = _storyNodeMapDic.get_Item(_selectNodeId).get_Item(_choseMapId);
		BattleFinish(mapData);
	}

	private void BattleFinish(MapData mapData)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)(int)mapData.type);
		dictionary.set_Item("chapterId", (object)mapData.chapterId);
		dictionary.set_Item("mapId", (object)mapData.id);
		dictionary.set_Item("result", (object)1);
		dictionary.set_Item("useNewStarRules", (object)(mapData.useNewStarRules ? 1 : 0));
		dictionary.set_Item("stars", (object)3);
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
			if (dictionary2.ContainsKey("unLockMaps"))
			{
				List<object> list = dictionary2.get_Item("unLockMaps") as List<object>;
				foreach (object item in list)
				{
					IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(item.ToString());
					int num2 = int.Parse(mapsDicByKey.get_Item("type"));
					if (num2 == 6 || num2 == 1)
					{
						num2 = 1;
					}
					else
					{
						if (num2 != 9 && num2 != 4)
						{
							continue;
						}
						num2 = 4;
					}
					Cookie.SetPrivate("LastBattle" + num2 + "_" + mapsDicByKey.get_Item("chapterId") + "_" + mapsDicByKey.get_Item("storyLineID"), mapsDicByKey.get_Item("type") + "_" + mapsDicByKey.get_Item("chapterId") + "_" + mapsDicByKey.get_Item("storyLineID") + "_" + mapsDicByKey.get_Item("nodeid") + "_" + mapsDicByKey.get_Item("id"));
				}
			}
			if (dictionary2.ContainsKey("resList"))
			{
				ResFinalData data = new ResFinalData
				{
					ResList = (dictionary2.get_Item("resList") as List<object>)
				};
				CommonResScene.Show(UIRootCtrl.inst.defaultPanel.transform, data, null, isDrawCard: false);
				Refresh();
				lastBattle = Cookie.GetPrivate("LastBattle" + _typeId + "_" + _chapterId + "_" + _selectStoryId, string.Empty).Split('_');
				LastBattleCookie();
				GetChapInfo();
				HidePanel();
			}
			if (dictionary2.ContainsKey("resList") || dictionary2.ContainsKey("unLockMaps"))
			{
				Refresh();
				lastBattle = Cookie.GetPrivate("LastBattle" + _typeId + "_" + _chapterId + "_" + _selectStoryId, string.Empty).Split('_');
				LastBattleCookie();
				GetChapInfo();
				HidePanel();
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
		MapInfoPanelCtrl.HideSelf();
		Mask.SetActive(value: false);
	}

	public void ToggleOrdinary(bool isChange)
	{
		Ordinary.transform.GetChild(1).gameObject.SetActive(isChange);
		if (!isChange)
		{
			return;
		}
		foreach (KeyValuePair<int, NodeListItemCtrl> nodeListItem in _nodeListItems)
		{
			nodeListItem.Value.ShowOrdinary(_isJump);
		}
		if (!_isJump)
		{
			_selectNodeId = -1;
		}
	}

	public void OnClickReturn()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.ReturnScene(_typeId + "_" + _chapterId);
		}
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
			Strength.text = LocalPlayer.inst.model.asyn_strength.ToString();
		});
	}

	private void OnDestroy()
	{
		if (StoryManager.Inst.storyDialogCtrl != null)
		{
			StoryManager.Inst.storyDialogCtrl.OnStoryBegin -= HideSelf;
			StoryManager.Inst.storyDialogCtrl.OnStoryEnd -= ShowSelf;
		}
	}

	public void RefreshStart()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("themeId", (object)_chapterId);
		RpcClient.inst.RpcWait("main.logic_rogue.on_RefreshStart", dictionary, (object rst) =>
		{
			GetChapInfo();
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}
}
