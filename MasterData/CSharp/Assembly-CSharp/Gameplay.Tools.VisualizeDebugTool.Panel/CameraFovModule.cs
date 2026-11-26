using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.VisualizeDebugTool.Utility;
using UnityEngine;

namespace Gameplay.Tools.VisualizeDebugTool.Panel;

public class CameraFovModule : MonoBehaviour
{
	public LToggle enableFov;

	public LSlider fovSlider;

	public LInputField inputFov;

	private bool isFovControl;

	private bool isUpdating;

	private CaptureCameraTacticsManager m_cameraTacticsManager;

	private void Start()
	{
		if (m_cameraTacticsManager == null)
		{
			m_cameraTacticsManager = CameraManager.CreateTactics<CaptureCameraTacticsManager>(ECameraType.Capture);
		}
		enableFov.isOn = isFovControl;
		inputFov.text = ((int)CameraSetUtility.defalutfov).ToString();
		fovSlider.SetValueWithoutNotify(CameraSetUtility.defalutfov);
		fovSlider.maxValue = 150f;
		fovSlider.minValue = 1f;
		fovSlider.onValueChanged.AddListener(OnFovSliderValueChanged);
		enableFov.onValueChanged.AddListener(OnEnableFovValueChanged);
		inputFov.onEndEdit.AddListener(OnInputFovValueChanged);
	}

	private void OnEnableFovValueChanged(bool isOn)
	{
		isFovControl = isOn;
		CameraSetUtility.EnableCustomFov(isOn);
		if (!isOn)
		{
			CameraSetUtility.ResetCustomFov();
		}
	}

	private void OnFovSliderValueChanged(float value)
	{
		if (isFovControl && !isUpdating)
		{
			isUpdating = true;
			int num = Mathf.RoundToInt(value);
			inputFov.SetTextWithoutNotify(num.ToString());
			CameraSetUtility.SetCameraFov(num);
			isUpdating = false;
		}
	}

	private void OnInputFovValueChanged(string valueStr)
	{
		if (isFovControl && !isUpdating && !string.IsNullOrEmpty(valueStr))
		{
			isUpdating = true;
			if (int.TryParse(valueStr, out var result))
			{
				result = Mathf.Clamp(result, (int)fovSlider.minValue, (int)fovSlider.maxValue);
				fovSlider.SetValueWithoutNotify(result);
				CameraSetUtility.SetCameraFov(result);
				inputFov.SetTextWithoutNotify(result.ToString());
			}
			isUpdating = false;
		}
	}
}
