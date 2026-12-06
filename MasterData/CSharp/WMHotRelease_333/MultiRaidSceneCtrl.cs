using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class MultiRaidSceneCtrl : WMBaseScene
{
	public GameObject content;

	public Text ChapterName;

	public Text ChapterNumber;

	public Text StoryName;

	public GameObject Line;

	public Text StoryNumber;

	public ScrollRect NodeChoseScroll;

	public RectTransform NodeChosePanel;

	public MultiRaidMapInfoPanelCtrl MapInfoPanelCtrl;

	public CanvasGroup CanvasSelf;

	public CanvasGroup EnterMask;

	public GameObject Mask;

	public Transform VideoBG;

	public GameObject WaiteMask;

	public RectTransform MoveGroup;

	public Text CompleteStarts;

	public Text MaxStars;

	public GameObject Buffers;

	public GameObject StarsRed;

	public GameObject CoinsParent;

	public Text ConisYZ;

	public Text ConisJZ;

	private int _typeId;

	private int _chapterId;

	private int _selectStoryId;

	private int _selectNodeId = -1;

	private string _selectMapId = "-1";

	private bool _isJump;

	private IReadOnlyDictionary<string, string> _chapterConfig;

	private Dictionary<int, Dictionary<int, Dictionary<string, MapRecord>>> _storyNodeMapDic = new Dictionary<int, Dictionary<int, Dictionary<string, MapRecord>>>();

	private Dictionary<int, Dictionary<int, List<string>>> _allStoryNodeMapDic = new Dictionary<int, Dictionary<int, List<string>>>();

	public Dictionary<int, MultiRaidNodeItemCtrl> _nodeListItems = new Dictionary<int, MultiRaidNodeItemCtrl>();

	private Dictionary<int, int> _ordinaryFinishCount = new Dictionary<int, int>();

	private string[] lastBattle;

	private float _mapWaiteTime = 0.2f;

	public static List<string> RaidMapList = new List<string>();

	public static Dictionary<string, MapRecord> RaidMapRecordDic = new Dictionary<string, MapRecord>();

	public static Dictionary<int, List<int>> RaidRecordInfo = new Dictionary<int, List<int>>();

	private int _finishStarsCount;

	private int _maxStarsCount;

	private float _scrollSize;

	private GameObject _video;

	private Dictionary<int, GameObject> _storyVideoBGDic = new Dictionary<int, GameObject>();

	private GameObject _area1Content;

	private bool _isShowMapInfo;

	private ChapterStarsAwardPanelCtrl _startPanel;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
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
			else if (lastBattle.Length == 1 && !string.IsNullOrEmpty(lastBattle[0]))
			{
				_isJump = true;
			}
			CoinsParent.SetActive(_chapterId == 1);
		}
		_scrollSize = NodeChoseScroll.GetComponent<RectTransform>().rect.size.y;
		Buffers.SetActive(_typeId == 13);
		RedPoint.Show(StarsRed.transform);
		StarsRed.SetActive(value: false);
		_chapterConfig = LogicCache.DicMultiRaidConfigByType.get_Item(_typeId.ToString() + "_" + _chapterId);
		IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicMultiRaidMapConfig = LogicCache.DicMultiRaidMapConfig;
		_allStoryNodeMapDic.Clear();
		foreach (KeyValuePair<string, IReadOnlyDictionary<string, string>> item2 in dicMultiRaidMapConfig)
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
		GetChapInfo();
		LayoutRebuilder.ForceRebuildLayoutImmediate(MoveGroup);
	}

	private void LastBattleCookie()
	{
		if (lastBattle.Length >= 5)
		{
			int num = int.Parse(lastBattle[0]);
			int num2 = int.Parse(lastBattle[1]);
			int num3 = int.Parse(lastBattle[2]);
			if (num == _typeId && num2 == _chapterId && num3 == _selectStoryId)
			{
				_selectNodeId = int.Parse(lastBattle[3]);
				_selectMapId = lastBattle[4];
				_isJump = true;
			}
		}
		else
		{
			_isJump = false;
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

	public void Refresh()
	{
		IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(_typeId, _chapterId, _selectStoryId);
		string key = _typeId + "_" + _chapterId;
		GameAudioManger.Inst.PlayBGM(ChapterDialogBGM.GetValue(key));
		Line.SetActive(value: false);
		_maxStarsCount = int.Parse(storyLineConfigByKey.get_Item("max_count")) * 3;
		if (storyLineConfigByKey.ContainsKey("left_map_info_1") && !string.IsNullOrEmpty(storyLineConfigByKey.get_Item("left_map_info_1")))
		{
			ChapterNumber.text = storyLineConfigByKey.get_Item("left_map_info_1");
			ChapterName.text = storyLineConfigByKey.get_Item("left_map_info_2");
			StoryName.text = storyLineConfigByKey.get_Item("left_map_info_3");
			StoryName.gameObject.SetActive(value: true);
		}
		else
		{
			ChapterNumber.text = _chapterConfig.get_Item("chapterNumber");
			ChapterName.text = _chapterConfig.get_Item("chapterName");
		}
	}

	private void GetChapInfo()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("typeId", (object)_typeId);
		dictionary.set_Item("chapterId", (object)_chapterId);
		RpcClient.inst.RpcWait("main.logic_chapter.on_getRaidChapters", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("mapsInfo") as Dictionary<string, object>;
			_storyNodeMapDic.Clear();
			_ordinaryFinishCount.Clear();
			_finishStarsCount = 0;
			foreach (KeyValuePair<string, object> item in dictionary3)
			{
				string key = item.Key;
				MapRecord mapRecord = new MapRecord(key, item.Value as Dictionary<string, object>);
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
						if (_selectStoryId == num)
						{
							_finishStarsCount += mapRecord.Stars;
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
			ChangeStarAwardsInfo();
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void InitStoryLine()
	{
		OnClickHideMask();
		ChangeBGVideo();
		Refresh();
		lastBattle = Cookie.GetPrivate("LastBattle" + _typeId + "_" + _chapterId + "_" + _selectStoryId, string.Empty).Split('_');
		LastBattleCookie();
		ShowMaps();
	}

	private void ShowMaps()
	{
		IReadOnlyDictionary<string, string> storyLineConfigByKey = LogicCache.GetStoryLineConfigByKey(_typeId, _chapterId, _selectStoryId);
		Dictionary<int, Dictionary<string, MapRecord>> dictionary = _storyNodeMapDic.get_Item(_selectStoryId);
		string[] array = storyLineConfigByKey.get_Item("node_id").Split(';');
		_nodeListItems.Clear();
		Common.ClearChilds(NodeChosePanel.transform);
		int num = int.Parse(array[0]);
		for (int i = 0; i < array.Length; i++)
		{
			int num2 = int.Parse(array[i]);
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicNodeInfos.get_Item(num2);
			MultiRaidNodeItemCtrl item = MultiRaidNodeItemCtrl.GetItem(NodeChosePanel.gameObject);
			if (dictionary.ContainsKey(num2))
			{
				item.Show(dictionary.get_Item(num2), _allStoryNodeMapDic.get_Item(_selectStoryId).get_Item(num2), num2, isLock: false, NodeChoseScroll, ShowMapInfo, OnClickHideMask);
				num = num2;
				if (dictionary.Count == 1 && dictionary.get_Item(num2).Count == 1 && !_isJump)
				{
					_selectNodeId = num2;
					_isJump = true;
				}
			}
			else
			{
				item.Show(null, _allStoryNodeMapDic.get_Item(_selectStoryId).get_Item(num2), num2, isLock: true, NodeChoseScroll, ShowMapInfo, () =>
				{
					MapInfoPanelCtrl.HideSelf();
				});
			}
			_nodeListItems.Add(num2, item);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(NodeChosePanel);
		if (_isJump)
		{
			if (_selectNodeId == -1)
			{
				_isJump = false;
				return;
			}
			_nodeListItems.get_Item(_selectNodeId).SelectItem();
			MoveNode(_selectNodeId);
			_isJump = false;
		}
	}

	private void MoveNode(int nodeId)
	{
		float y = NodeChosePanel.rect.size.y;
		float num = UIRootCtrl.inst.uiCamera.WorldToScreenPoint(_nodeListItems.get_Item(nodeId).transform.position).y - UIRootCtrl.inst.uiCamera.WorldToScreenPoint(NodeChoseScroll.transform.position).y;
		float num2 = NodeChosePanel.localPosition.y - num;
		float num3 = _scrollSize / 2f;
		float num4 = y - _scrollSize / 2f;
		if (!(num4 <= num3))
		{
			if (num2 > num4)
			{
				num2 = num4;
			}
			else
			{
				num2 = ((!(num2 < num3)) ? num2 : num3);
			}
			NodeChosePanel.DOLocalMoveY(num2, 0.15f);
		}
	}

	private void ShowMapInfo(int nodId)
	{
		if (_selectNodeId != -1 && _selectNodeId != nodId)
		{
			_nodeListItems.get_Item(_selectNodeId).HideItem();
		}
		_selectNodeId = nodId;
		_isShowMapInfo = true;
		Mask.SetActive(value: true);
		WaiteMask.SetActive(value: true);
		WMTimer.Delay(_mapWaiteTime, () =>
		{
			WaiteMask.SetActive(value: false);
		});
		_isJump = false;
		MapInfoPanelCtrl.Show(_selectNodeId, _storyNodeMapDic.get_Item(_selectStoryId).get_Item(_selectNodeId), _allStoryNodeMapDic.get_Item(_selectStoryId).get_Item(_selectNodeId), transform, (bool isBool) =>
		{
		});
	}

	public void OnClickHideMask()
	{
		if (_nodeListItems.ContainsKey(_selectNodeId))
		{
			_isShowMapInfo = false;
			HidePanel();
			_selectNodeId = -1;
		}
	}

	public void HidePanel()
	{
		MapInfoPanelCtrl.HideSelf();
		Mask.SetActive(value: false);
	}

	private void CancleSelectMap()
	{
		_nodeListItems.get_Item(_selectNodeId).HideItemAndCallback();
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
			HotBehaviour.DestroyImmediate(gameObject);
			WMSceneManager.inst.Forward(Scenes.MainScene);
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

	public void OnClickStartAward()
	{
		if (_startPanel == null)
		{
			_startPanel = ChapterStarsAwardPanelCtrl.Show(_typeId, _chapterId, _finishStarsCount, ChangeStarAwardsInfo);
		}
		else
		{
			_startPanel.Init(_typeId, _chapterId, _finishStarsCount, ChangeStarAwardsInfo);
		}
	}

	private void ChangeStarAwardsInfo()
	{
		CompleteStarts.text = _finishStarsCount.ToString();
		RectTransform component = CompleteStarts.GetComponent<RectTransform>();
		Vector2 size = component.rect.size;
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, CompleteStarts.preferredWidth);
		MaxStars.text = "/" + _maxStarsCount;
		if (!LogicCache.DicStarAwardsConfig.ContainsKey(_typeId + "_" + _chapterId))
		{
			return;
		}
		List<IReadOnlyDictionary<string, string>> list = LogicCache.DicStarAwardsConfig.get_Item(_typeId + "_" + _chapterId);
		List<int> list2 = ((_typeId != 13) ? LocalPlayer.inst.model.get_star_awards : LocalPlayer.inst.model.get_hard_raid_star_awards);
		StarsRed.SetActive(value: false);
		for (int i = 0; i < list.Count; i++)
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = list.get_Item(i);
			int item = int.Parse(readOnlyDictionary.get_Item("id"));
			if (!list2.Contains(item))
			{
				int num = int.Parse(readOnlyDictionary.get_Item("star_count"));
				if (_finishStarsCount >= num)
				{
					StarsRed.SetActive(value: true);
					break;
				}
			}
		}
	}

	public void OnClickBuffs()
	{
		MultiRaidBuffsPanelCtrl.GetPanel().Init();
	}

	public static IReadOnlyDictionary<string, string> GetMultiRaidAddBuff(string mapId)
	{
		if (!LogicCache.DicMultiRaidMapConfig.get_Item(mapId).ContainsKey("add_buff_group") || string.IsNullOrEmpty(LogicCache.DicMultiRaidMapConfig.get_Item(mapId).get_Item("add_buff_group")))
		{
			return new Dictionary<string, string>(0);
		}
		string[] array = LogicCache.DicMultiRaidMapConfig.get_Item(mapId).get_Item("add_buff_group").Split(';');
		int key = int.Parse(array[0]);
		return LogicCache.DicBossChanllengeAddBuff.get_Item(key);
	}
}
