using UnityEngine;
using UnityEngine.UI;

public class KitSellCountPanelCtrl : HotBehaviour
{
	public RawImage BG;

	public RawImage Icon;

	public Text KitType;

	public Text FitType;

	public Text Name;

	public Text Count;

	public Text Desc;

	public Text SecelctCountText;

	public WMSliderWithEndDrag CountSlider;

	private int _sellCount;

	private KitData _data;

	private int _maxCount;

	private CallBackStringInt _callBack;

	public void Show(KitData data, int count, CallBackStringInt callBack)
	{
		_data = data;
		_maxCount = count;
		_callBack = callBack;
		EffectUtils.ShowBlurEffect(gameObject, BG);
		LogicUtils.LoadTextureToRawImageSync(Icon, _data.IconPath);
		Count.text = count.ToString();
		KitType.text = Define.GetKitTypeNameLong(data.Type);
		Name.text = "[" + _data.Name + "]";
		Desc.text = _data.KitDesc;
		_sellCount = 1;
		CountSlider.OnEndDragEvent = OnSliderEnd;
		CountSlider.onValueChanged.AddListener(OnChange);
		ChangeSlider();
		gameObject.SetActive(value: true);
	}

	public void OnClickAdd()
	{
		if (_sellCount < _maxCount)
		{
			_sellCount++;
			ChangeSlider();
		}
	}

	public void OnClickSub()
	{
		if (_sellCount > 1)
		{
			_sellCount--;
			ChangeSlider();
		}
	}

	private void OnChange(float arg0)
	{
		int num = Mathf.CeilToInt(arg0 * (float)_maxCount);
		if (num >= _maxCount)
		{
			CountSlider.value = 1f;
			num = _maxCount;
		}
		else if (num <= 0)
		{
			num = 1;
			CountSlider.value = 0f;
		}
		if (num != _sellCount)
		{
			_sellCount = num;
			SecelctCountText.text = _sellCount.ToString();
		}
	}

	private void ChangeSlider()
	{
		CountSlider.value = (float)_sellCount / (float)_maxCount;
		SecelctCountText.text = _sellCount.ToString();
	}

	public void OnSliderEnd()
	{
		float num = Mathf.CeilToInt(CountSlider.value * (float)_maxCount);
		CountSlider.value = num / (float)_maxCount;
	}

	public void OnClickCancle()
	{
		if (_callBack != null)
		{
			_callBack(_data.KitId.ToString(), 0);
		}
		gameObject.SetActive(value: false);
	}

	public void OnClickOk()
	{
		if (_callBack != null)
		{
			_callBack(_data.KitId.ToString(), _sellCount);
		}
		gameObject.SetActive(value: false);
	}
}
