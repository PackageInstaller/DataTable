using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DrawCardScene : WMBaseScene
{
	public Text FwzCountTxt;

	public Text XydCountTxt;

	public Text DrawCardNormalTxt;

	public Text DrawCardCommonTxt;

	public RectTransform PoolUIParent;

	public CanvasGroup BlackMask;

	public Transform content;

	public RectTransform PoolArea;

	public ToggleGroup PoolListParent;

	public GameObject PoolItemMask;

	private List<int> TypeList = new List<int>();

	private bool _isInChange;

	private int _currentScene;

	private int _lastType;

	private Dictionary<int, CanvasGroup> _sceneDic = new Dictionary<int, CanvasGroup>();

	private Dictionary<int, CallbackVoid> _sceneCreateDic = new Dictionary<int, CallbackVoid>();

	private Dictionary<int, CallBackVoid> _sceneRefreshDic = new Dictionary<int, CallBackVoid>();

	private Dictionary<int, PoolItemCtrl> _poolItemDic = new Dictionary<int, PoolItemCtrl>();

	private RectTransform _poolParentRect;

	private float _startX;

	public string PoolNo5starMax { get; private set; }

	public int Rate { get; private set; } = 1;

	public int Draw10CostXyd { get; private set; }

	public int Draw1CostXyd { get; private set; }

	public bool IsInDrawCard { get; set; }

	public string TargetPoolNo5starMax { get; private set; }

	public string TargetPoolSelectTimesMax { get; private set; }

	private void OnEnable()
	{
		ClientCache.GetPlayerDataContainer().OnFWZNumGhanged += RefreshCurrencyText;
	}

	private void OnDisable()
	{
		ClientCache.GetPlayerDataContainer().OnFWZNumGhanged -= RefreshCurrencyText;
	}

	public override void OnSceneForwarded()
	{
		int type = int.Parse(sceneData.objParam.ToString());
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(0, LogicCache.DicDrawCardConfig);
		Draw10CostXyd = int.Parse(dicByKey.get_Item("draw_10_dyq_cost"));
		Draw1CostXyd = int.Parse(dicByKey.get_Item("draw_1_dyq_cost"));
		PoolNo5starMax = dicByKey.get_Item("pool_no_5star_max").ToString();
		Rate = int.Parse(dicByKey.get_Item("awz_to_dyq_rate"));
		TargetPoolNo5starMax = dicByKey.get_Item("target_pool_no_5star_max").ToString();
		TargetPoolSelectTimesMax = dicByKey.get_Item("target_pool_select_time").ToString();
		InitDrawCardTime();
		Show(type);
	}

	public void Show(int type)
	{
		RefreshCurrencyText();
		string[] array = LogicCache.GetDicByKey(0, LogicCache.DicDrawCardConfig).get_Item("draw_card_scene_order").Split(';');
		string[] array2 = array;
		foreach (string s in array2)
		{
			int typeId = int.Parse(s);
			if ((LocalPlayer.inst.model.had_new_player_draw || typeId != 1) && (!LocalPlayer.inst.model.drawCardStartTimeDic.ContainsKey(typeId) || MainSceneNoticeUICtrl.CheckDrawCardPool(typeId)) && (!LocalPlayer.inst.model.target_pool_left_count.ContainsKey(typeId) || LocalPlayer.inst.model.target_pool_left_count.get_Item(typeId) > 0))
			{
				_sceneCreateDic.Add(typeId, () =>
				{
					GetDrawCardScene(typeId);
				});
				TypeList.Add(typeId);
			}
		}
		for (int num = 0; num < TypeList.Count; num++)
		{
			int poolId = TypeList.get_Item(num);
			PoolItemCtrl item = PoolItemCtrl.GetItem(PoolListParent.transform);
			item.Init(poolId, PoolListParent, ShowPoolItem);
			_poolItemDic.Add(TypeList.get_Item(num), item);
		}
		_poolParentRect = PoolListParent.GetComponent<RectTransform>();
		LayoutRebuilder.ForceRebuildLayoutImmediate(_poolParentRect);
		if (_poolItemDic.ContainsKey(type))
		{
			_poolItemDic.get_Item(type).ToggleItem.isOn = true;
		}
		else if (_poolItemDic.Count > 0)
		{
			_poolItemDic.get_Item(TypeList.get_Item(0)).ToggleItem.isOn = true;
		}
	}

	private void ShowPoolItem(int typeId)
	{
		if (_lastType != typeId)
		{
			ShowScene(typeId);
		}
	}

	private void ShowScene(int type)
	{
		if (_sceneDic.ContainsKey(_lastType))
		{
			_sceneDic.get_Item(_lastType).blocksRaycasts = false;
		}
		if (!_sceneDic.ContainsKey(type))
		{
			_sceneCreateDic.get_Item(type)?.Invoke();
		}
		JumpIndexPos(type);
		_currentScene = type;
		_sceneDic.get_Item(type).alpha = 0f;
		_sceneDic.get_Item(type).blocksRaycasts = true;
		_sceneDic.get_Item(type).transform.SetAsLastSibling();
		_sceneDic.get_Item(type).gameObject.SetActive(value: true);
		_isInChange = true;
		PoolItemMask.SetActive(value: true);
		_sceneDic.get_Item(type).DOFade(1f, 0.5f).OnComplete(() =>
		{
			_isInChange = false;
			PoolItemMask.SetActive(value: false);
			if (_sceneDic.ContainsKey(_lastType))
			{
				_sceneDic.get_Item(_lastType).alpha = 0f;
				_sceneDic.get_Item(_lastType).gameObject.SetActive(value: false);
			}
			_lastType = type;
		});
		DrawCardNormalTxt.transform.parent.parent.gameObject.SetActive(_currentScene != 2);
		DrawCardCommonTxt.transform.parent.parent.gameObject.SetActive(_currentScene == 2);
	}

	private void ChangeSceneIndex(int typeIndex)
	{
		int key = TypeList.get_Item(typeIndex);
		_poolItemDic.get_Item(key).ToggleItem.isOn = true;
	}

	private void GetDrawCardScene(int type)
	{
		BaseDrawCardSceneCtrl panel = BaseDrawCardSceneCtrl.GetPanel(PoolUIParent, type);
		if (!_sceneRefreshDic.ContainsKey(type))
		{
			_sceneRefreshDic.Add(type, panel.RefreshUI);
		}
		panel.Show(this, type);
		CanvasGroup component = panel.GetComponent<CanvasGroup>();
		_sceneDic.Add(type, component);
	}

	public void AfterDrawCardRefresh(int poolId, bool needDestory = false)
	{
		if (needDestory)
		{
			PoolEndDestory(poolId);
		}
		RefreshCurrencyText();
		RefreshAllScenes();
	}

	private void OnNewPlayerDrawCardFinish()
	{
		int num = 1;
		TypeList.Remove(num);
		HotBehaviour.Destroy(_poolItemDic.get_Item(num).gameObject);
		_poolItemDic.Remove(num);
		if (TypeList.Count > 0)
		{
			_poolItemDic.get_Item(TypeList.get_Item(0)).ToggleItem.isOn = true;
		}
		_sceneRefreshDic.Remove(num);
		HotBehaviour.Destroy(_sceneDic.get_Item(num).gameObject);
		_sceneDic.Remove(num);
	}

	private void RefreshCurrencyText()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		ResourceModel resById = resourceContainer.GetResById(4003);
		ResourceModel resById2 = resourceContainer.GetResById(4002);
		ResourceModel resById3 = resourceContainer.GetResById(9002);
		ResourceModel resById4 = resourceContainer.GetResById(9001);
		FwzCountTxt.text = LogicUtils.ConvertResNumToString(resById.r_num);
		XydCountTxt.text = LogicUtils.ConvertResNumToString(resById2.r_num);
		DrawCardNormalTxt.text = LogicUtils.ConvertResNumToString(resById3.r_num);
		DrawCardCommonTxt.text = LogicUtils.ConvertResNumToString(resById4.r_num);
	}

	private void PoolEndDestory(int poolId)
	{
		TypeList.Remove(poolId);
		ClickToRight();
		HotBehaviour.Destroy(_poolItemDic.get_Item(poolId).gameObject);
		_poolItemDic.Remove(poolId);
		_sceneRefreshDic.Remove(poolId);
		HotBehaviour.Destroy(_sceneDic.get_Item(poolId).gameObject);
		_sceneDic.Remove(poolId);
	}

	private void RefreshAllScenes()
	{
		foreach (CallBackVoid value in _sceneRefreshDic.Values)
		{
			value();
		}
	}

	public void ClickToLeft()
	{
		if (!_isInChange)
		{
			int num = TypeList.IndexOf(_currentScene);
			int num2 = num - 1;
			if (num2 < 0)
			{
				num2 = TypeList.Count - 1;
			}
			ChangeSceneIndex(num2);
		}
	}

	public void ClickToRight()
	{
		if (!_isInChange)
		{
			int num = TypeList.IndexOf(_currentScene);
			int num2 = num + 1;
			if (num2 >= TypeList.Count)
			{
				num2 = 0;
			}
			ChangeSceneIndex(num2);
		}
	}

	public void OnClose()
	{
		WMSceneManager.inst.ReturnScene();
	}

	public void OnClickReturnMainscene()
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.Forward(Scenes.MainScene);
	}

	private void OnBeginDrag(PointerEventData eventData)
	{
		_startX = eventData.position.x;
	}

	private void OnEndDrag(PointerEventData eventData)
	{
		if (Mathf.Abs(eventData.delta.x) >= Mathf.Abs(eventData.delta.y))
		{
			if (eventData.position.x > _startX)
			{
				ClickToLeft();
			}
			else
			{
				ClickToRight();
			}
		}
	}

	public void InitDrawCardTime()
	{
		RpcClient.inst.RpcWait("main.logic_draw_card.init_common_cardTimes", null, null, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	public void OnClickFWZFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4003, FwzCountTxt.transform.parent.position);
	}

	public void OnClickXYDFrom()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(4002, XydCountTxt.transform.parent.position);
	}

	public void OnClickSeniorDdq()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(9002, DrawCardNormalTxt.transform.parent.position);
	}

	public void OnClickCommonDdq()
	{
		FWZJPTipsCtrl.GetDialog(UIRootCtrl.inst.defaultPanel.transform).Show(9001, DrawCardCommonTxt.transform.parent.position);
	}

	public static void ForwardToTestMap(string mapId, Dictionary<string, object> mapDic)
	{
		MapRecord mapRecord = new MapRecord(mapId, mapDic);
		FinallyDialogManagerV2.EnterNoCardGroupBattle(mapRecord, MapType.Branch);
	}

	public void JumpIndexPos(int cardSceneType)
	{
		if (_poolItemDic.ContainsKey(cardSceneType))
		{
			Vector3[] array = new Vector3[4];
			PoolArea.GetWorldCorners(array);
			float y = array[1].y;
			float y2 = array[0].y;
			_poolItemDic.get_Item(cardSceneType).GetComponent<RectTransform>().GetWorldCorners(array);
			float y3 = array[1].y;
			float y4 = array[0].y;
			if (!(y3 <= y) || !(y4 >= y2))
			{
				float y5 = ((!(y3 > y)) ? (y4 - y2) : (y3 - y));
				Vector2 endValue = _poolParentRect.anchoredPosition - new Vector2(0f, y5);
				_poolParentRect.DOAnchorPos(endValue, 0.2f);
			}
		}
	}
}
