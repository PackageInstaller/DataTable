using UnityEngine.UI;

public class GameSettingAudioUICtrl : HotBehaviour
{
	public BattleSettingBtnCtrl Btn;

	public WMSliderWithEndDrag SliderBar;

	public Text SliderText;

	private string _valueName;

	private CallBackFloat _onSliderChange;

	public void Init(CallBackBool onBtnChange, CallBackFloat onSliderChange, string settingName, string valueName)
	{
		Btn.Init(bool.Parse(Cookie.GetPublic(settingName, "true")));
		_valueName = valueName;
		_onSliderChange = onSliderChange;
		Btn.SetClickCallBack(onBtnChange);
		SliderBar.OnEndDragEvent = OnSliderEnd;
		SliderBar.onValueChanged.AddListener(OnChange);
		float num = float.Parse(Cookie.GetPublic(_valueName, "1"));
		SliderBar.value = num;
		SliderText.text = ((int)(num * 100f)/*cast due to constrained. prefix*/).ToString();
	}

	private void OnChange(float arg0)
	{
		SliderText.text = ((int)(arg0 * 100f)/*cast due to constrained. prefix*/).ToString();
		if (_onSliderChange != null)
		{
			_onSliderChange(SliderBar.value);
		}
	}

	public void SetSliderValue(float value)
	{
		SliderBar.value = value;
	}

	public void OnSliderEnd()
	{
		Cookie.SetPublic(_valueName, SliderBar.value.ToString());
	}
}
