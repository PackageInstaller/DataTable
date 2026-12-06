using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopSecondaryTabCtrl : HotBehaviour
{
	public GameObject RpAnchor;

	public GameObject SelectedImg;

	public Text Name;

	public Image IconImg;

	public RectTransform IconTrans;

	private string _selectedIconName;

	private string _unselectedIconName;

	private int _id;

	private string _name;

	private CallBackInt _onSelectedCb;

	private bool _hasSelected;

	public static ShopSecondaryTabCtrl Show(Transform parent, IReadOnlyDictionary<string, string> dic, CallBackInt onSelectedCb, ToggleGroup group = null)
	{
		ShopSecondaryTabCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Shop/ShopSecondaryTab", -1, string.Empty).GetHotComponent<ShopSecondaryTabCtrl>();
		hotComponent.Init(dic, onSelectedCb, group);
		return hotComponent;
	}

	private void Init(IReadOnlyDictionary<string, string> dic, CallBackInt onSelectedCb, ToggleGroup group = null)
	{
		_onSelectedCb = onSelectedCb;
		_id = int.Parse(dic.get_Item("id"));
		_name = dic.get_Item("name");
		_selectedIconName = dic.get_Item("selected_icon_name");
		_unselectedIconName = dic.get_Item("unseleced_icon_name");
		Name.text = _name;
		if (group != null)
		{
			GetComponent<Toggle>().group = group;
		}
		GetComponent<Toggle>().onValueChanged.AddListener(OnValueChanged);
		OnValueChanged(gameObject.GetComponent<Toggle>().isOn);
		CheckRedPointShow();
	}

	private void OnValueChanged(bool isOn)
	{
		if (isOn)
		{
			if (!_hasSelected)
			{
				_hasSelected = true;
				Name.text = "<color=#ffdea2>" + _name + "</color>";
				LoadIconImg(isSelected: true);
				SelectCallBack();
				CheckRedPointHide();
			}
		}
		else
		{
			_hasSelected = false;
			Name.text = "<color=#b8ac98>" + _name + "</color>";
			if (string.IsNullOrEmpty(_unselectedIconName))
			{
				IconTrans.gameObject.SetActive(value: false);
			}
			else
			{
				LoadIconImg(isSelected: false);
			}
		}
	}

	private void LoadIconImg(bool isSelected)
	{
		if (WMClientLanguage.CurrentLanguage != Language.en)
		{
			Name.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Name.preferredWidth);
		}
		WMResourcesHelper.LoadSpriteToImage(IconImg, "ShopScene", (!isSelected) ? _unselectedIconName : _selectedIconName);
		IconImg.SetNativeSize();
	}

	private void SelectCallBack()
	{
		if (_onSelectedCb != null)
		{
			_onSelectedCb(_id);
		}
	}

	private void CheckRedPointShow()
	{
		if (_id == 5 && bool.Parse(Cookie.GetPrivate("TabId5GoodsTab", "false")))
		{
			RedPoint.Show(RpAnchor.transform);
			RpAnchor.SetActive(value: true);
		}
	}

	private void CheckRedPointHide()
	{
		RpAnchor.SetActive(value: false);
		if (_id == 5)
		{
			Cookie.SetPrivate("TabId5GoodsTab", "false");
		}
	}
}
