using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RhineTigerShopTabItemCtrl : HotBehaviour
{
	public GameObject RpAnchor;

	public Toggle ToggleBtn;

	public Text Name;

	public Image IconImg;

	public RectTransform IconTrans;

	private string _selectedIconName;

	private string _unselectedIconName;

	private int _id;

	private string _name;

	private CallBackInt _onSelectedCb;

	private bool _hasSelected;

	public static RhineTigerShopTabItemCtrl Show(Transform parent, IReadOnlyDictionary<string, string> dic, CallBackInt onSelectedCb, ToggleGroup group = null)
	{
		RhineTigerShopTabItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Shop/RhineTigerShop/RhineTigerShopTab", -1, string.Empty).GetHotComponent<RhineTigerShopTabItemCtrl>();
		hotComponent.Init(dic, onSelectedCb, group);
		return hotComponent;
	}

	private void Init(IReadOnlyDictionary<string, string> dic, CallBackInt onSelectedCb, ToggleGroup group = null)
	{
		_onSelectedCb = onSelectedCb;
		_id = int.Parse(dic.get_Item("id"));
		_name = dic.get_Item("name");
		_selectedIconName = "ui-lyzh-jys-btn1";
		_unselectedIconName = "ui-lyzh-jys-btn2";
		Name.text = _name;
		ToggleBtn.group = group;
		ToggleBtn.onValueChanged.AddListener(OnValueChanged);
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
				Name.text = "<color=#3d3b33>" + _name + "</color>";
				LoadIconImg(isSelected: true);
				SelectCallBack();
				CheckRedPointHide();
			}
		}
		else
		{
			_hasSelected = false;
			Name.text = "<color=#b9b4ae>" + _name + "</color>";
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
	}

	private void CheckRedPointHide()
	{
	}
}
