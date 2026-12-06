using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StorageResInfoType2DialogCtrl : WMBaseDialog
{
	public RawImage Mask;

	public RawImage ResIcon;

	public Text Name;

	public Text SelfCount;

	public Text Desc;

	public Text NumText;

	public Text TipsText;

	public UIButtonLongPress AddBtn;

	public UIButtonLongPress ReduceBtn;

	public WMSliderWithEndDrag SliderBar;

	private int _resId;

	private int _useNum = 1;

	private long _maxNum;

	private CallBackInt _onClickConfirmCb;

	public static StorageResInfoType2DialogCtrl GetDialog()
	{
		StorageResInfoType2DialogCtrl hotComponent = LogicUtils.AddGameObjectChild(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/Storage/StorageResInfoType2Dialog", -1, string.Empty).GetHotComponent<StorageResInfoType2DialogCtrl>();
		hotComponent.ShowBG();
		return hotComponent;
	}

	private void ShowBG()
	{
		EffectUtils.ShowBlurEffect(gameObject, Mask, () =>
		{
			Mask.gameObject.SetActive(value: true);
		});
	}

	public void Show(int resId, CallBackInt onClickConfirmCb)
	{
		_resId = resId;
		_onClickConfirmCb = onClickConfirmCb;
		_maxNum = ClientCache.GetResourceContainer().GetResById(resId).r_num;
		_useNum = ((_maxNum != 0) ? 1 : 0);
		ShowUI();
	}

	private void ShowUI()
	{
		ShowResInfo();
		RefreshBtnsAndSliderBar();
		RefreshNumText();
		RefreshSliderBar();
	}

	private void ShowResInfo()
	{
		SelfCount.text = string.Format(HotBehaviour.LANG("1918"), _maxNum);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(_resId);
		Name.text = readOnlyDictionary.get_Item("name");
		Desc.text = readOnlyDictionary.get_Item("desc");
		WMResourcesHelper.LoadTextureToRawImage(ResIcon, "Textures/ResTexture/Res168/" + readOnlyDictionary.get_Item("img") + ".png", (Texture tex) =>
		{
			ResIcon.SetNativeSize();
		});
	}

	private void RefreshBtnsAndSliderBar()
	{
		ReduceBtn.TriggerTime = 2f;
		ReduceBtn.onClick.AddListener(() =>
		{
			OnClickReduce();
		});
		ReduceBtn.LongPressed = OnClickReduce;
		AddBtn.TriggerTime = 2f;
		AddBtn.onClick.AddListener(() =>
		{
			OnClickAdd();
		});
		AddBtn.LongPressed = OnClickAdd;
		SliderBar.onValueChanged.AddListener(OnSliderChange);
		SliderBar.OnEndDragEvent = EndDrag;
	}

	private void EndDrag()
	{
		if (_useNum <= 0)
		{
			_useNum = 1;
			RefreshNumText();
		}
	}

	private void OnClickAdd(float pressTime = 0f)
	{
		if (_useNum != _maxNum)
		{
			_useNum++;
			RefreshSliderBar();
		}
	}

	private void OnClickReduce(float pressTime = 0f)
	{
		if (_useNum > 1)
		{
			_useNum--;
			RefreshSliderBar();
		}
	}

	private void RefreshSliderBar()
	{
		SliderBar.value = (float)_useNum / (float)_maxNum;
	}

	private void OnSliderChange(float value)
	{
		_useNum = Mathf.RoundToInt(value * (float)_maxNum);
		if (_maxNum == 0)
		{
			SliderBar.value = 0f;
		}
		else if (value * (float)_maxNum < 1f)
		{
			_useNum = 1;
			RefreshSliderBar();
		}
		RefreshNumText();
	}

	private void RefreshNumText()
	{
		if (_useNum >= _maxNum)
		{
			_useNum = (int)_maxNum;
		}
		NumText.text = string.Format(HotBehaviour.LANG("1919"), _useNum.ToString());
		TipsText.text = string.Format(HotBehaviour.LANG("1920"), _useNum.ToString());
	}

	private void OnClickConfirm()
	{
		if (_maxNum != 0 && _onClickConfirmCb != null)
		{
			_onClickConfirmCb(_useNum);
		}
	}

	private void OnClickCancel()
	{
		HideDialog();
	}

	public void OnClickMask()
	{
		HideDialog();
	}
}
