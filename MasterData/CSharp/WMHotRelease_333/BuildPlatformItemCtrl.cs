using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BuildPlatformItemCtrl : HotBehaviour
{
	public Text Lvtext;

	public Text Name;

	public Image PlatformImage;

	public UIMoveLongPress ButtonLongPress;

	public GameObject BuildMask;

	public Text Time;

	public GameObject Slider;

	public Image SliderImage;

	public Toggle ErroMask;

	public GameObject BuildTip;

	public Toggle SaveToggle;

	public Toggle CancleToggle;

	private CallbackString _callback;

	private CallBackVoid _callbackRefresh;

	private int _id;

	private int _lv;

	private string _uuid;

	private int _productionTime;

	private int _startTime;

	private Coroutine _coroutine;

	private ScrollRect _scroll;

	private Transform _parent;

	private Canvas _canvas;

	private bool _isNewBuild;

	private CallBackDic _newCallBack;

	private CallBackBool _callbackMove;

	private bool _canMove;

	private bool _isDrag;

	public bool OtherisMoving;

	private float _waitTime = 1.5f;

	private string _pos;

	public static BuildPlatformItemCtrl GetItem(GameObject parent)
	{
		BuildPlatformItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/BuildBase/BuildPlatformItem", -1, string.Empty).GetHotComponent<BuildPlatformItemCtrl>();
		hotComponent._parent = parent.transform;
		return hotComponent;
	}

	public void Show(Dictionary<string, object> info, ScrollRect scroll, CallbackString callback, CallBackVoid callbackRefresh, CallBackBool callbackMove)
	{
		_callback = callback;
		_callbackRefresh = callbackRefresh;
		_callbackMove = callbackMove;
		Refresh(info);
		_scroll = scroll;
		ButtonLongPress.SetScrollUI(scroll);
		ButtonLongPress.onClick.AddListener(OnClickInfoPanel);
		ButtonLongPress.LongPressedUpCB = MoveItem2;
		ButtonLongPress.LongPressed = MoveItem;
		SaveToggle.onValueChanged.AddListener(SavePostion);
		CancleToggle.onValueChanged.AddListener(CancleMovePostion);
		ErroMask.onValueChanged.AddListener(CancleMovePostion);
		GetConfigById(_id, _lv);
		_canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
	}

	public void ShowNewBuild(int id, string pos, CallBackDic callback, CallBackBool callbackMove)
	{
		_id = id;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicPlatformConfig.get_Item(id);
		Name.text = readOnlyDictionary.get_Item("name");
		Lvtext.text = "1";
		_canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
		_isNewBuild = true;
		SaveToggle.onValueChanged.AddListener(OnClickOk);
		CancleToggle.onValueChanged.AddListener(OnClickCancle);
		ErroMask.onValueChanged.AddListener(OnClickCancle);
		BuildTip.SetActive(value: true);
		_newCallBack = callback;
		_callbackMove = callbackMove;
		_pos = pos;
	}

	public void Refresh(Dictionary<string, object> info)
	{
		_id = int.Parse(info.get_Item("id").ToString());
		_lv = int.Parse(info.get_Item("level").ToString());
		_uuid = info.get_Item("uuid").ToString();
		List<object> list = info.get_Item("productionTime") as List<object>;
		_startTime = int.Parse(list.get_Item(0).ToString());
		_productionTime = int.Parse(info.get_Item("spendTime").ToString());
		Lvtext.text = _lv.ToString();
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicPlatformConfig.get_Item(_id);
		Name.text = readOnlyDictionary.get_Item("name");
		IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicPlatformConfig.get_Item(_id);
		if (readOnlyDictionary2.get_Item("move") == "0")
		{
			_canMove = false;
		}
		else
		{
			_canMove = true;
		}
	}

	private void GetConfigById(int id, int lv)
	{
		string text = id + "_" + lv;
		switch (id)
		{
		case 1:
			break;
		case 2:
			Slider.SetActive(value: true);
			if (_coroutine != null)
			{
				StopCoroutine(_coroutine);
			}
			if (_startTime != 0)
			{
				_coroutine = StartCoroutine(ShowDailyCD(_productionTime));
			}
			break;
		case 3:
			Slider.SetActive(value: true);
			if (_coroutine != null)
			{
				StopCoroutine(_coroutine);
			}
			_coroutine = StartCoroutine(ShowDailyCD(_productionTime));
			break;
		case 4:
			break;
		}
	}

	private IEnumerator ShowDailyCD(int costTime)
	{
		long serveTime = RpcClient.inst.ServerTime;
		int dis = (int)(serveTime - _startTime);
		while (costTime - dis >= 0)
		{
			SliderImage.fillAmount = (float)dis / (float)costTime;
			yield return new WaitForSeconds(1f);
			dis = (int)(RpcClient.inst.ServerTime - _startTime);
			if (costTime - dis < 0)
			{
				if (_callbackRefresh != null)
				{
					_callbackRefresh();
				}
				_startTime += costTime;
				dis = (int)(RpcClient.inst.ServerTime - _startTime);
			}
		}
	}

	private void MoveItem(float time)
	{
		if (time > _waitTime && _canMove && !OtherisMoving)
		{
			ButtonLongPress.SetScrollUI(null);
			_isDrag = true;
			if (_callbackMove != null)
			{
				_callbackMove(value: true);
			}
		}
	}

	private void MoveItem2()
	{
	}

	public void OnDrag(PointerEventData data)
	{
		if (_isDrag)
		{
			transform.SetParent(_scroll.transform);
			Vector2 sizeDelta = _canvas.GetComponent<RectTransform>().sizeDelta;
			Vector2 vector = Input.mousePosition;
			Vector2 vector2 = default;
			vector2.x = vector.x - (float)(Screen.width / 2);
			vector2.y = vector.y - (float)(Screen.height / 2);
			Vector2 vector3 = default;
			vector3.x = vector2.x * (sizeDelta.x / (float)Screen.width);
			vector3.y = vector2.y * (sizeDelta.y / (float)Screen.height);
			transform.localPosition = vector3;
			if (transform.GetComponent<Image>().raycastTarget)
			{
				transform.GetComponent<Image>().raycastTarget = false;
			}
			GameObject gameObject = data.pointerCurrentRaycast.gameObject;
		}
	}

	public void OnEndDrag(PointerEventData data)
	{
		if (_isDrag)
		{
			GameObject gameObject = data.pointerCurrentRaycast.gameObject;
			_isDrag = false;
			_waitTime = 1.5f;
			if (gameObject != null && gameObject.CompareTag("Grid"))
			{
				BuildEmptyPlatformItemCtrl hotComponent = gameObject.GetHotComponent<BuildEmptyPlatformItemCtrl>();
				_pos = hotComponent.ReturnPos();
				SetPosAndParent(transform, gameObject.transform);
				ButtonLongPress.SetScrollUI(_scroll);
				BuildTip.SetActive(value: true);
			}
			else if (gameObject != null && gameObject.CompareTag("Platform"))
			{
				SetPosAndParent(transform, gameObject.transform.parent.transform);
				ButtonLongPress.SetScrollUI(_scroll);
				ErroMask.gameObject.SetActive(value: true);
			}
			else if (_isNewBuild)
			{
				HotBehaviour.Destroy(base.gameObject);
			}
			else
			{
				SetPosAndParent(transform, _parent);
				ButtonLongPress.SetScrollUI(_scroll);
				transform.GetComponent<Image>().raycastTarget = true;
			}
		}
	}

	public void SavePostion(bool isChang)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("uuid", (object)_uuid);
		dictionary.set_Item("pos", (object)_pos);
		RpcClient.inst.RpcWithoutBack("main.logic_infrastructure.on_savePlatformPos", dictionary);
		BuildTip.SetActive(value: false);
		_parent = transform.parent;
		transform.GetComponent<Image>().raycastTarget = true;
		if (_callbackMove != null)
		{
			_callbackMove(value: false);
		}
	}

	public void CancleMovePostion(bool isChang)
	{
		BuildTip.SetActive(value: false);
		SetPosAndParent(transform, _parent);
		ButtonLongPress.SetScrollUI(_scroll);
		transform.GetComponent<Image>().raycastTarget = true;
		if (_callbackMove != null)
		{
			_callbackMove(value: false);
		}
	}

	private void SetPosAndParent(Transform t, Transform parent)
	{
		ErroMask.gameObject.SetActive(value: false);
		t.SetParent(parent);
		t.localPosition = Vector3.zero;
	}

	private void RefreshProduction()
	{
	}

	public void OnClickOk(bool isChang)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("id", (object)_id);
		dictionary.set_Item("pos", (object)_pos);
		RpcClient.inst.RpcWait("main.logic_infrastructure.on_addPlatform", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> dic = dictionary2.get_Item("platformItem") as Dictionary<string, object>;
			if (_newCallBack != null)
			{
				_newCallBack(dic);
			}
			if (_callbackMove != null)
			{
				_callbackMove(value: false);
			}
			HotBehaviour.Destroy(gameObject);
		}, (string err) =>
		{
			OnClickCancle(isChang: true);
			AlertManager.ShowMini(err);
		});
	}

	public void OnClickCancle(bool isChang)
	{
		if (_callbackMove != null)
		{
			_callbackMove(value: false);
		}
		HotBehaviour.Destroy(gameObject);
	}

	public void OnClickInfoPanel()
	{
		if (_callback != null)
		{
			_callback(_uuid);
		}
	}

	public void RefreshInfo(Dictionary<string, object> newInfo)
	{
		Refresh(newInfo);
		GetConfigById(_id, _lv);
	}
}
