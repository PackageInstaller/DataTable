using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FWZToXYDPanelCtrl : WMBaseDialog
{
	public RawImage Mask;

	public Text ShowCount;

	public Text ShowTip;

	public WMSliderWithEndDrag CountSlider;

	public UIButtonLongPress LongAddBtn;

	public UIButtonLongPress LongSubBtn;

	private int _exchangeCount;

	private ResourceContainer _resContainer;

	public static FWZToXYDPanelCtrl GetDialog(Transform parent)
	{
		FWZToXYDPanelCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ResInfoTip/FWZToXYDPanel", -1, string.Empty).GetHotComponent<FWZToXYDPanelCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Show()
	{
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		_resContainer = ClientCache.GetResourceContainer();
		ResourceModel resById = _resContainer.GetResById(4003);
		CountSlider.OnEndDragEvent = OnSliderEnd;
		CountSlider.onValueChanged.AddListener(OnChange);
		LongAddBtn.onClick.AddListener(() =>
		{
			OnClickAdd();
		});
		LongAddBtn.LongPressed = OnClickAdd;
		LongSubBtn.onClick.AddListener(() =>
		{
			OnClickSub();
		});
		LongSubBtn.LongPressed = OnClickSub;
		_exchangeCount = 0;
		ChangeSliderShow();
		if (resById.r_num == 0)
		{
			CountSlider.value = 0f;
		}
		OnClickAdd();
	}

	public void OnClickAdd(float pressTime = 0f)
	{
		ResourceModel resById = _resContainer.GetResById(4003);
		if (_exchangeCount < resById.r_num)
		{
			_exchangeCount++;
			CountSlider.value = (float)_exchangeCount / (float)_resContainer.GetResById(4003).r_num;
			ChangeSliderShow();
		}
	}

	public void OnClickSub(float pressTime = 0f)
	{
		if (_exchangeCount > 1)
		{
			_exchangeCount--;
			CountSlider.value = (float)_exchangeCount / (float)_resContainer.GetResById(4003).r_num;
			ChangeSliderShow();
		}
	}

	private void OnChange(float arg0)
	{
		long r_num = _resContainer.GetResById(4003).r_num;
		int num = Mathf.CeilToInt(arg0 * (float)r_num);
		int num2 = Mathf.FloorToInt(arg0 * (float)r_num);
		if (num2 < 1 && r_num != 0)
		{
			CountSlider.value = 1f / (float)r_num;
			num = 1;
		}
		if (num != _exchangeCount)
		{
			_exchangeCount = num;
			ChangeSliderShow();
		}
	}

	private void ChangeSliderShow()
	{
		ShowCount.text = _exchangeCount.ToString();
		ShowTip.text = string.Format(HotBehaviour.LANG("1585"), _exchangeCount, _exchangeCount);
		RectTransform component = ShowTip.GetComponent<RectTransform>();
		Vector2 size = component.rect.size;
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, ShowTip.preferredWidth);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
	}

	public void OnSliderEnd()
	{
		if (_resContainer.GetResById(4003).r_num == 0)
		{
			CountSlider.value = 0f;
			return;
		}
		float num = Mathf.CeilToInt(CountSlider.value * (float)_resContainer.GetResById(4003).r_num);
		CountSlider.value = num / (float)_resContainer.GetResById(4003).r_num;
	}

	public void OnClickExchange()
	{
		long r_num = _resContainer.GetResById(4003).r_num;
		if (r_num == 0)
		{
			AlertManager.ShowModal(HotBehaviour.LANG("1584"), () =>
			{
				GotoManager.CheckGotoCondition(GotoType.Shop, "1", null);
			}, null, string.Empty, string.Empty);
		}
		else if (_exchangeCount > 0 && _exchangeCount <= r_num)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("awz", (object)_exchangeCount);
			RpcClient.inst.RpcWait("main.logic_res.on_awz_dyq", dictionary, (object rst) =>
			{
				OnClickClose();
			}, (string err) =>
			{
				AlertManager.ShowMini(err);
			});
		}
	}

	public void OnClickClose()
	{
		HideDialog();
	}

	private void OnDisable()
	{
		LongAddBtn.onClick.RemoveAllListeners();
		LongSubBtn.onClick.RemoveAllListeners();
	}
}
