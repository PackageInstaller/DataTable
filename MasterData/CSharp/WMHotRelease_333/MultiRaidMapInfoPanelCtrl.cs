using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MultiRaidMapInfoPanelCtrl : HotBehaviour
{
	public Text MapName;

	public Text MapSecondName;

	public Text StoryDesc;

	public Text Lv;

	public GameObject MapParent;

	private string _mapId;

	private bool _isFirst;

	private CallBackBool _moveEndBack;

	private MapDropSceneCtrl _mapDropPanel;

	private List<MultiRaidMapItemCtrl> _itemList = new List<MultiRaidMapItemCtrl>();

	private UIItemPoolComponent<MultiRaidMapItemCtrl> _NodeMapInfoPamelPool;

	private Transform _parentSceneTransform;

	private MapData mapData;

	private Dictionary<string, MapRecord> _serverDataDic;

	private List<string> _allDic;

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

	private MultiRaidMapItemCtrl CreateNodeMapInfoPanelCtrl()
	{
		return MultiRaidMapItemCtrl.GetItem(MapParent);
	}

	private void HideNodeMapInfoPanelCtrl(MultiRaidMapItemCtrl item)
	{
		item.gameObject.SetActive(value: false);
	}

	public void Show(int nodId, Dictionary<string, MapRecord> serverDatas, List<string> allDic, Transform parentaSceneTransform, CallBackBool moveEndBack)
	{
		_parentSceneTransform = parentaSceneTransform;
		_NodeMapInfoPamelPool = new UIItemPoolComponent<MultiRaidMapItemCtrl>();
		_NodeMapInfoPamelPool.Init(CreateNodeMapInfoPanelCtrl, HideNodeMapInfoPanelCtrl);
		_serverDataDic = serverDatas;
		_allDic = allDic;
		using (Dictionary<string, MapRecord>.Enumerator enumerator = _serverDataDic.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				_serverData = enumerator.Current.Value;
			}
		}
		_mapId = _serverData.MapId;
		_moveEndBack = moveEndBack;
		_mapConfig = LogicCache.GetMapsDicByKey(_mapId);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicNodeInfos.get_Item(nodId);
		mapData = new MapData(_mapId);
		MapName.text = readOnlyDictionary.get_Item("name");
		MapSecondName.text = mapData.mapSecondName;
		StoryDesc.font = MapSecondName.font;
		StoryDesc.text = mapData.storyDesc;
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
		if (_serverData.LastTime == "0")
		{
			_isFirst = true;
		}
		else
		{
			_isFirst = false;
		}
		MoveDOTween();
		ShowMapInfos();
	}

	private void ShowMapInfos()
	{
		for (int i = 0; i < _itemList.Count; i++)
		{
			_NodeMapInfoPamelPool.HideObject(_itemList.get_Item(i));
		}
		_itemList.Clear();
		foreach (string item in _allDic)
		{
			MultiRaidMapItemCtrl multiRaidMapItemCtrl = _NodeMapInfoPamelPool.GetObject();
			if (_serverDataDic.ContainsKey(item))
			{
				multiRaidMapItemCtrl.Show(_serverDataDic.get_Item(item), item);
			}
			else
			{
				multiRaidMapItemCtrl.Show(null, item);
			}
			_itemList.Add(multiRaidMapItemCtrl);
			multiRaidMapItemCtrl.transform.SetAsLastSibling();
		}
	}

	private void MoveDOTween()
	{
		gameObject.SetActive(value: true);
		if (_moveEndBack != null)
		{
			_moveEndBack(value: false);
		}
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

	private void OnDisable()
	{
		if (_mapDropPanel != null)
		{
			HotBehaviour.Destroy(_mapDropPanel.gameObject);
		}
	}

	public void OnClickStartChallenge()
	{
		if (!_canEnter)
		{
			return;
		}
		MultiRaidSceneCtrl.RaidMapList.Clear();
		MultiRaidSceneCtrl.RaidRecordInfo.Clear();
		MultiRaidSceneCtrl.RaidMapRecordDic.Clear();
		MultiRaidSceneCtrl.RaidMapList.AddRange(_allDic);
		foreach (KeyValuePair<string, MapRecord> item in _serverDataDic)
		{
			MultiRaidSceneCtrl.RaidMapRecordDic.Add(item.Key, item.Value);
		}
		HideParentScene(hide: true);
		_canEnter = false;
		MapData.wzdServerRecord = _serverData.wzdGetRecord;
		MapData.starsRecord.Clear();
		MapData.starsRecord.Add(_serverData.FinishStar1State);
		MapData.starsRecord.Add(_serverData.FinishStar2State);
		MapData.starsRecord.Add(_serverData.FinishStar3State);
		MapData.haveGuide = _serverData.haveGuide;
		Cookie.SetPrivate("mapStartTime", RpcClient.inst.ServerTime.ToString());
		CardGroupV3Ctrl.Show(mapData, _serverData, () =>
		{
			HideParentScene(hide: false);
			_canEnter = true;
		}, isFromMapEditor: false);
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
