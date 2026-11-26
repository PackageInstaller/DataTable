using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Tools.VisualizeDebugTool.Utility;
using UnityEngine;

namespace Gameplay.Tools.VisualizeDebugTool.Panel;

public class WeatherControlDebugModule : MonoBehaviour
{
	public LToggle enableDay;

	public LSlider daySlider;

	private int dayOfTime;

	private bool isTimeControl;

	private bool isUpdating;

	private void Start()
	{
		enableDay.isOn = isTimeControl;
		daySlider.SetValueWithoutNotify(CameraSetUtility.defalutfov);
		daySlider.maxValue = 2400f;
		daySlider.minValue = 0f;
		daySlider.value = (int)GameTime.GetSceneTimeOfDay();
		daySlider.onValueChanged.AddListener(OnFovSliderValueChanged);
		enableDay.onValueChanged.AddListener(OnEnableFovValueChanged);
	}

	private void OnEnableFovValueChanged(bool isOn)
	{
		isTimeControl = isOn;
		if (isOn)
		{
			dayOfTime = (int)GameTime.GetSceneTimeOfDay();
			GameTime.SetTimeOfDay(daySlider.value);
		}
		else
		{
			GameTime.SetTimeOfDay(dayOfTime);
		}
	}

	private void OnFovSliderValueChanged(float value)
	{
		if (isTimeControl && !isUpdating)
		{
			isUpdating = true;
			GameTime.SetTimeOfDay(Mathf.RoundToInt(value));
			isUpdating = false;
		}
	}
}
