using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpecificGoodsInfoPanelCtrl : WMBaseDialog
{
	public RawImage Mask;

	public RawImage ResAnchor;

	public Text GetResCountText;

	public Text NameText;

	public Text PriceText;

	public GameObject BuyBtn;

	public Text BuyNumText;

	public Text GoodsDescribe;

	public Text UnitPrice;

	public UIButtonLongPress PlusBtn;

	public UIButtonLongPress MinusBtn;

	public GameObject MaxBtn;

	public Text RemainCanBuy;

	public Image Logo1;

	public Image Logo2;

	public WMSliderWithEndDrag SliderBar;

	private SpecificGoodsItemData _data;

	private CallBackInt _onClickBuyCb;

	private int _buyNum;

	private int _maxBuy;

	private int _pointMove;

	public static SpecificGoodsInfoPanelCtrl Show(SpecificGoodsItemData data, string atlasName, string logoPath, CallBackInt onClickBuyCb)
	{
		SpecificGoodsInfoPanelCtrl specificGoodsInfoPanelCtrl = LogicUtils.AddChild<SpecificGoodsInfoPanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Shop/SpecificGoodsInfoPanel", -1, string.Empty);
		specificGoodsInfoPanelCtrl.InitAndRefreshUI(data, atlasName, logoPath, onClickBuyCb);
		return specificGoodsInfoPanelCtrl;
	}

	private void InitAndRefreshUI(SpecificGoodsItemData data, string atlasName, string logoPath, CallBackInt onClickBuyCb)
	{
		_data = data;
		_onClickBuyCb = onClickBuyCb;
		EffectUtils.ShowBlurEffect(gameObject, Mask, () =>
		{
			_buyNum = 1;
			if (_data.maxTimes == -1)
			{
				_maxBuy = 99;
			}
			else
			{
				_maxBuy = _data.maxTimes - _data.soldTimes;
			}
			_pointMove = 18;
			if (_data.maxTimes == -1)
			{
				RemainCanBuy.text = string.Format(HotBehaviour.LANG("1065"));
			}
			else
			{
				RemainCanBuy.text = string.Format(HotBehaviour.LANG("828"), _data.maxTimes - _data.soldTimes);
			}
			WMResourcesHelper.LoadSpriteToImage(Logo1, atlasName, logoPath);
			Logo1.SetNativeSize();
			if (logoPath == "ui_yzcf_icon1")
			{
				RectTransform component = Logo1.GetComponent<RectTransform>();
				component.anchoredPosition = new Vector2(component.anchoredPosition.x + 17f, component.anchoredPosition.y);
			}
			WMResourcesHelper.LoadSpriteToImage(Logo2, atlasName, logoPath);
			Logo2.SetNativeSize();
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(_data.resourceGet.r_id);
			WMResourcesHelper.LoadTextureToRawImage(ResAnchor, "ResTexture/Res168/" + readOnlyDictionary.get_Item("img") + ".png", (Texture tex) =>
			{
				ResAnchor.SetNativeSize();
			});
			GetResCountText.text = "x" + _data.resourceGet.r_num;
			GoodsDescribe.text = LogicCache.DicResInfo.get_Item(_data.resourceGet.r_id).get_Item("desc");
			UnitPrice.text = _data.resourceSub.r_num.ToString();
			UnitPrice.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, UnitPrice.preferredWidth);
			NameText.text = LogicCache.DicResInfo.get_Item(_data.resourceGet.r_id).get_Item("name");
			BuyBtn.SetActive(!_data.isSoldOut);
			MinusBtn.TriggerTime = 2f;
			MinusBtn.onClick.AddListener(() =>
			{
				OnClickContinueMin();
			});
			MinusBtn.LongPressed = OnClickContinueMin;
			PlusBtn.TriggerTime = 2f;
			PlusBtn.onClick.AddListener(() =>
			{
				OnClickContinueAdd();
			});
			PlusBtn.LongPressed = OnClickContinueAdd;
			SliderBar.onValueChanged.AddListener(OnUIAdaptationSliderChange);
			SliderBar.OnEndDragEvent = EndDrag;
			RefreshLine();
		});
	}

	private void OnUIAdaptationSliderChange(float value)
	{
		_buyNum = Mathf.RoundToInt(value * (float)_maxBuy);
		BuyNumText.text = string.Format(HotBehaviour.LANG("501"), _buyNum.ToString());
		long num = _data.resourceSub.r_num * _buyNum;
		string text = ((!ClientCache.GetResourceContainer().CheckResEnoughById(_data.resourceSub.r_id, (int)num)) ? ("<color=#FF0000>" + num + "</color>") : num.ToString());
		PriceText.text = text;
	}

	private void EndDrag()
	{
		if (_buyNum == 0)
		{
			_buyNum = 1;
			BuyNumText.text = string.Format(HotBehaviour.LANG("501"), _buyNum.ToString());
			long num = _data.resourceSub.r_num * _buyNum;
			string text = ((!ClientCache.GetResourceContainer().CheckResEnoughById(_data.resourceSub.r_id, (int)num)) ? ("<color=#FF0000>" + num + "</color>") : num.ToString());
			PriceText.text = text;
			RefreshLine();
		}
	}

	public void OnClickBuy()
	{
		if (!ClientCache.GetResourceContainer().CheckResEnoughById(_data.resourceSub.r_id, (int)_data.resourceSub.r_num * _buyNum))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("161"));
			return;
		}
		if (_onClickBuyCb != null)
		{
			_onClickBuyCb(_buyNum);
		}
		HideDialog();
	}

	public void OnClickMask()
	{
		HideDialog();
	}

	private void OnClickContinueAdd(float pressTime = 0f)
	{
		if (_buyNum != _maxBuy)
		{
			_buyNum++;
			RefreshLine();
		}
	}

	private void OnClickContinueMin(float pressTime = 0f)
	{
		if (_buyNum != 1)
		{
			_buyNum--;
			RefreshLine();
		}
	}

	private void RefreshLine()
	{
		SliderBar.value = (float)_buyNum / (float)_maxBuy;
	}
}
