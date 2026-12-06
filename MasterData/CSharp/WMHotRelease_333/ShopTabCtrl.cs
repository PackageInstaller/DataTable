using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopTabCtrl : HotBehaviour
{
	public GameObject RpAnchor;

	public GameObject SelectedImg;

	public Image Icon;

	public Text Name;

	public Text SubtitleName;

	public GameObject GiftRedPoint;

	private CallBackobject _callback;

	private ShopType _type;

	private string _name;

	private string _subtitleName;

	private GameObject _redPoint;

	private string _unselectedIconName;

	private string _selectedIconName;

	private bool _hasSelected;

	public static ShopTabCtrl Show(Transform parent, IReadOnlyDictionary<string, string> dic, CallBackobject callback, ToggleGroup group = null)
	{
		ShopTabCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Shop/ShopTab", -1, string.Empty).GetHotComponent<ShopTabCtrl>();
		hotComponent.Init(dic, callback, group);
		return hotComponent;
	}

	private void Init(IReadOnlyDictionary<string, string> dic, CallBackobject callback, ToggleGroup group = null)
	{
		_callback = callback;
		_type = (ShopType)int.Parse(dic.get_Item("id"));
		_name = dic.get_Item("shop_name");
		_unselectedIconName = dic.get_Item("icon_unselected");
		_selectedIconName = dic.get_Item("icon_selected");
		Name.text = _name;
		WMResourcesHelper.LoadSpriteToImage(Icon, "ShopScene", _unselectedIconName);
		Icon.SetNativeSize();
		if (group != null)
		{
			GetComponent<Toggle>().group = group;
		}
		CheckRedPointShow();
		GetComponent<Toggle>().onValueChanged.AddListener(OnValueChanged);
		OnValueChanged(gameObject.GetComponent<Toggle>().isOn);
	}

	private void CheckRedPointShow()
	{
		if (_type == ShopType.GiftBag)
		{
			_redPoint = RedPoint.Show(GiftRedPoint.transform);
			_redPoint.SetActive(bool.Parse(Cookie.GetPrivate("GiftShopBottom", "false")));
		}
		else if (_type == ShopType.Recommend)
		{
			_redPoint = RedPoint.Show(GiftRedPoint.transform);
			_redPoint.SetActive(bool.Parse(Cookie.GetPrivate("TabId5GoodsTab", "false")));
		}
	}

	private void CheckRedPointHide()
	{
		if (_redPoint != null)
		{
			_redPoint.SetActive(value: false);
			if (_type == ShopType.GiftBag)
			{
				Cookie.SetPrivate("GiftShopBottom", "false");
			}
		}
	}

	private void OnValueChanged(bool isOn)
	{
		if (isOn)
		{
			if (_hasSelected)
			{
				return;
			}
			_hasSelected = true;
			Name.text = "<color=#ffdea2><size=40>" + _name + "</size></color>";
			WMResourcesHelper.LoadSpriteToImage(Icon, "ShopScene", _selectedIconName);
			CallBack();
			CheckRedPointHide();
		}
		else
		{
			_hasSelected = false;
			Name.text = "<color=#7c7870><size=36>" + _name + "</size></color>";
			WMResourcesHelper.LoadSpriteToImage(Icon, "ShopScene", _unselectedIconName);
		}
		Icon.SetNativeSize();
	}

	private void CallBack()
	{
		if (_callback != null)
		{
			_callback(_type);
		}
	}
}
