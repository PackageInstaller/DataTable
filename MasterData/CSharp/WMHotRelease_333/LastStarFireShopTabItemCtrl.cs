using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LastStarFireShopTabItemCtrl : HotBehaviour
{
	public GameObject RpAnchor;

	public Toggle ToggleBtn;

	public Text Name;

	public Image IconImg;

	public RectTransform IconTrans;

	public GameObject Lock;

	private string _selectedIconName;

	private string _unselectedIconName;

	private int _id;

	private string _name;

	private CallBackInt _onSelectedCb;

	private bool _hasSelected;

	public static LastStarFireShopTabItemCtrl Show(Transform parent, IReadOnlyDictionary<string, string> dic, CallBackInt onSelectedCb, ToggleGroup group = null)
	{
		LastStarFireShopTabItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/Shop/LastStarFireShop/LastStarFireShopTab", -1, string.Empty).GetHotComponent<LastStarFireShopTabItemCtrl>();
		hotComponent.Init(dic, onSelectedCb, group);
		return hotComponent;
	}

	private void Init(IReadOnlyDictionary<string, string> dic, CallBackInt onSelectedCb, ToggleGroup group = null)
	{
		_onSelectedCb = onSelectedCb;
		_id = int.Parse(dic.get_Item("id"));
		_name = dic.get_Item("name");
		_selectedIconName = "ui_yzcf_btn1";
		_unselectedIconName = "ui_yzcf_btn2";
		Name.text = _name;
		ToggleBtn.group = group;
		ToggleBtn.onValueChanged.AddListener(OnValueChanged);
		if (dic.get_Item("is_open") != "1" && FeatureUnlockManager.FeatureLocked((FeatureType)int.Parse(dic.get_Item("feature_unlock_id"))))
		{
			Lock.SetActive(value: true);
		}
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
				Name.text = "<color=#f2ecd9>" + _name + "</color>";
				LoadIconImg(isSelected: true);
				SelectCallBack();
				CheckRedPointHide();
			}
		}
		else
		{
			_hasSelected = false;
			Name.text = "<color=#b0ac9f>" + _name + "</color>";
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
