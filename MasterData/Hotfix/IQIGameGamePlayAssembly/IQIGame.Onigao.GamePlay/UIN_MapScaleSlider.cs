using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapScaleSlider : UIBaseNode
{
	protected class UIB_UIN_MapScaleSlider
	{
		public ExSlider slider { get; protected set; }

		public ExButton btnMinus { get; protected set; }

		public ExButton btnAdd { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExSlider>("slider", out var value);
			slider = value;
			__binding.TryGetVariableValue<ExButton>("btnMinus", out var value2);
			btnMinus = value2;
			__binding.TryGetVariableValue<ExButton>("btnAdd", out var value3);
			btnAdd = value3;
		}
	}

	protected UIB_UIN_MapScaleSlider ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public event Action<float> onValueChanged;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapScaleSlider();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.slider.onValueChanged.AddListener(OnSliderValueChanged);
		ui.btnMinus.onClick.AddListener(OnClickBtnMinus);
		ui.btnAdd.onClick.AddListener(OnClickBtnAdd);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		onValueChanged = null;
	}

	public void UpdateScaleValue(float value, bool notifyChange = false)
	{
		float num = MapScale2SliderValue(value);
		if (notifyChange)
		{
			ui.slider.value = num;
		}
		else
		{
			ui.slider.SetValueWithoutNotify(num);
		}
		UpdateButtonState(num);
	}

	private float SliderValue2MapScale(float value)
	{
		return 1.5f * value + 0.5f;
	}

	private float MapScale2SliderValue(float value)
	{
		return (value - 0.5f) / 1.5f;
	}

	private void UpdateButtonState(float sliderValue)
	{
		ui.btnMinus.interactable = sliderValue > 0f;
		ui.btnAdd.interactable = sliderValue < 1f;
	}

	private void OnSliderValueChanged(float value)
	{
		UpdateButtonState(value);
		onValueChanged?.Invoke(SliderValue2MapScale(value));
	}

	private void OnClickBtnMinus()
	{
		ui.slider.value -= 0.2f;
	}

	private void OnClickBtnAdd()
	{
		ui.slider.value += 0.2f;
	}
}
