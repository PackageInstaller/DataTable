using UnityEngine;
using UnityEngine.UI;

public class CardFilterItemCtrl : HotBehaviour
{
	public GameObject SelectUI;

	public GameObject DeselectUI;

	public Text SelectItemName;

	public Text DeselectItemName;

	public Button Button;

	private int _nodeIndex;

	private bool _onShowSelectUI;

	private bool _isResponseDeselect;

	private CallBackInt _onSelectCallBack;

	private CallBackInt _onDeselectCallBack;

	private bool _available = true;

	private string _alertString;

	public static CardFilterItemCtrl GetItem(Transform parent, string path)
	{
		return LogicUtils.AddGameObjectChild(parent, path, -1, string.Empty).GetHotComponent<CardFilterItemCtrl>();
	}

	private void Awake()
	{
		Button.onClick.AddListener(OnSelect);
	}

	private void OnDestroy()
	{
		Button.onClick.RemoveAllListeners();
	}

	public virtual void Init(int nodeIndex, bool isInitSelect, string name, bool isResponseDeselect, CallBackInt onSelectCallBack, CallBackInt onDeselectCallBack)
	{
		_nodeIndex = nodeIndex;
		_isResponseDeselect = isResponseDeselect;
		_onSelectCallBack = onSelectCallBack;
		_onDeselectCallBack = onDeselectCallBack;
		SelectItemName.text = name;
		DeselectItemName.text = name;
		_onShowSelectUI = isInitSelect;
		SelectUI.SetActive(isInitSelect);
		DeselectUI.SetActive(!isInitSelect);
	}

	public void InitWithOutText(int nodeIndex, bool isInitSelect, bool isResponseDeselect, CallBackInt onSelectCallBack, CallBackInt onDeselectCallBack)
	{
		_nodeIndex = nodeIndex;
		_isResponseDeselect = isResponseDeselect;
		_onSelectCallBack = onSelectCallBack;
		_onDeselectCallBack = onDeselectCallBack;
		_onShowSelectUI = isInitSelect;
		SelectUI.SetActive(isInitSelect);
		DeselectUI.SetActive(!isInitSelect);
	}

	public void InitWithSolider(int nodeIndex, bool isInitSelect, bool isResponseDeselect, CallBackInt onSelectCallBack, CallBackInt onDeselectCallBack)
	{
		_nodeIndex = nodeIndex;
		_isResponseDeselect = isResponseDeselect;
		_onSelectCallBack = onSelectCallBack;
		_onDeselectCallBack = onDeselectCallBack;
		_onShowSelectUI = isInitSelect;
		Image component = SelectUI.GetComponent<Image>();
		Image component2 = DeselectUI.GetComponent<Image>();
		WMResourcesHelper.LoadSpriteToImage(component, "SoldierType", "group_light_" + nodeIndex);
		component.SetNativeSize();
		WMResourcesHelper.LoadSpriteToImage(component2, "SoldierType", "group_hide_" + nodeIndex);
		component2.SetNativeSize();
		SelectUI.SetActive(isInitSelect);
		DeselectUI.SetActive(!isInitSelect);
	}

	public void SetAvailable(bool available, string alertString)
	{
		_available = available;
		_alertString = alertString;
		if (!_available && DeselectItemName != null)
		{
			DeselectItemName.text = "<color=#72726e>" + DeselectItemName.text + "</color>";
		}
	}

	public void OnSelect()
	{
		if (!_available)
		{
			AlertManager.ShowMini(_alertString);
		}
		else if (_isResponseDeselect)
		{
			if (_onShowSelectUI)
			{
				ShowDeselectUI();
				if (_onDeselectCallBack != null)
				{
					_onDeselectCallBack(_nodeIndex);
				}
			}
			else
			{
				ShowSelectUI();
				if (_onSelectCallBack != null)
				{
					_onSelectCallBack(_nodeIndex);
				}
			}
		}
		else if (!_onShowSelectUI)
		{
			ShowSelectUI();
			if (_onSelectCallBack != null)
			{
				_onSelectCallBack(_nodeIndex);
			}
		}
	}

	public void ShowSelectUI()
	{
		_onShowSelectUI = true;
		SelectUI.SetActive(value: true);
		DeselectUI.SetActive(value: false);
	}

	public void ShowDeselectUI()
	{
		_onShowSelectUI = false;
		SelectUI.SetActive(value: false);
		DeselectUI.SetActive(value: true);
	}
}
