using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DogFoodItemCtrl : HotBehaviour
{
	public RawImage expIcon;

	public GameObject ResBg;

	public Text ResCountTxt;

	public Text ResConsumeTxt;

	public UIButtonLongPress LongAddBtn;

	public UIButtonLongPress LongSubBtn;

	public GameObject SubGo;

	public GameObject Mask;

	private ResourceModel _resModel;

	private long _count;

	private int _consume;

	private int _perExp;

	private int _perNeedLmb;

	private bool _canAdd;

	private CallBackIntInt _callBackExp;

	private long _canAddLMB;

	public static DogFoodItemCtrl Show(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/CardLevelUp/DogFoodItem", -1, string.Empty).GetHotComponent<DogFoodItemCtrl>();
	}

	public long Init(IReadOnlyDictionary<string, string> config, bool canAdd, CallBackIntInt callBackExp)
	{
		_canAdd = canAdd;
		if (!_canAdd)
		{
			LongAddBtn.gameObject.SetActive(value: false);
			return 0L;
		}
		LongAddBtn.gameObject.SetActive(value: true);
		_callBackExp = callBackExp;
		int num = int.Parse(config.get_Item("r_id"));
		if (num == 3006)
		{
			Mask.transform.GetComponent<Image>().enabled = false;
			WMResourcesHelper.LoadTextureToRawImage(expIcon, "ResTexture/ResRarity132/ui-xl-wp-m.png", (Texture tex) =>
			{
				ResCountTxt.text = "--";
				expIcon.SetNativeSize();
				expIcon.transform.localPosition = Vector2.zero;
				ResBg.SetActive(value: false);
			});
			return 0L;
		}
		string text = LogicCache.DicResInfo.get_Item(num).get_Item("img");
		WMResourcesHelper.LoadTextureToRawImage(expIcon, "ResTexture/Res96/" + text + ".png", (Texture tex) =>
		{
			expIcon.rectTransform.sizeDelta = new Vector2(96f, 96f);
		});
		string text2 = LogicCache.DicResInfo.get_Item(num).get_Item("rarity");
		string[] array = config.get_Item("paras").Split(';');
		_perExp = int.Parse(array[0]);
		_perNeedLmb = int.Parse(array[1]);
		_resModel = ClientCache.GetResourceContainer().GetResById(num);
		_count = _resModel.r_num;
		ResCountTxt.text = _count.ToString();
		LongAddBtn.onClick.AddListener(() =>
		{
			OnClickContinueAdd();
		});
		LongAddBtn.LongPressed = OnClickContinueAdd;
		LongSubBtn.onClick.AddListener(() =>
		{
			OnClickContinueSub();
		});
		LongSubBtn.LongPressed = OnClickContinueSub;
		return _perExp * _resModel.r_num;
	}

	public void NoRes()
	{
		if (_canAdd)
		{
			Mask.SetActive(value: true);
			SubGo.SetActive(value: false);
		}
	}

	public void OnClickContinueAdd(float pressTime = 0f)
	{
		if (_count <= 0 || !_canAdd)
		{
			if (_count <= 0)
			{
				AlertManager.ShowMini(HotBehaviour.LANG("1580"));
			}
		}
		else if (_canAddLMB < _perNeedLmb)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("777"));
		}
		else
		{
			_count--;
			_consume++;
			ShowCountTxt();
			_callBackExp(_perExp, _perNeedLmb);
		}
	}

	public void OnClickContinueSub(float pressTime = 0f)
	{
		if (_consume > 0)
		{
			_count++;
			_consume--;
			ShowCountTxt();
			_callBackExp(-_perExp, -_perNeedLmb);
		}
	}

	private void ShowCountTxt()
	{
		ResCountTxt.text = _count.ToString();
		if (_consume == 0)
		{
			SubGo.SetActive(value: false);
			LongSubBtn.OnPointerUp(null);
			ResConsumeTxt.text = string.Empty;
		}
		else
		{
			SubGo.SetActive(value: true);
			ResConsumeTxt.text = _consume.ToString();
		}
	}

	public void SetCanAddState(bool state)
	{
		_canAdd = state;
	}

	public long[] SetMaxCount(long addAllExp, long canUseLMB)
	{
		long num = _count * _perExp;
		if (addAllExp <= num)
		{
			_consume = Mathf.CeilToInt((float)addAllExp / (float)_perExp);
			float num2 = Mathf.Floor((float)canUseLMB / (float)_perNeedLmb);
			if ((float)_consume > num2)
			{
				_consume = (int)num2;
			}
			_count -= _consume;
			ShowCountTxt();
			_callBackExp(_perExp * _consume, _perNeedLmb * _consume);
			return new long[2]
			{
				addAllExp - _perExp * _consume,
				canUseLMB - (long)_perNeedLmb * (long)_consume
			};
		}
		_consume = (int)_count;
		float num3 = Mathf.Floor((float)canUseLMB / (float)_perNeedLmb);
		if ((float)_consume > num3)
		{
			_consume = (int)num3;
		}
		_callBackExp(_perExp * _consume, _perNeedLmb * _consume);
		_count -= _consume;
		ShowCountTxt();
		return new long[2]
		{
			addAllExp - _perExp * _consume,
			canUseLMB - (long)_perNeedLmb * (long)_consume
		};
	}

	public void ResetCount()
	{
		_count = _resModel.r_num;
		_consume = 0;
		ShowCountTxt();
	}

	public int[] GetSubResParas()
	{
		return new int[2] { _resModel.r_id, _consume };
	}

	public void GetNowResidueLMB(long canUse)
	{
		_canAddLMB = canUse;
	}

	public void Revert()
	{
		LongAddBtn.onClick.RemoveAllListeners();
		LongSubBtn.onClick.RemoveAllListeners();
		SubGo.SetActive(value: false);
		_count = 0L;
		_consume = 0;
	}
}
