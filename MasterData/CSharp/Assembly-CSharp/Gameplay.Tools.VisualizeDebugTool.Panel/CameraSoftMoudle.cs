using Lens.Framework.UI;
using Lens.Gameplay.Tools.VisualizeDebugTool.Utility;
using UnityEngine;

namespace Gameplay.Tools.VisualizeDebugTool.Panel;

public class CameraSoftMoudle : MonoBehaviour
{
	public LToggle enableSoft;

	public LInputField inputX;

	public LInputField inputY;

	public LInputField inputZ;

	public LInputField inputW;

	private bool isSoftControl;

	private bool isUpdating;

	private void Start()
	{
		enableSoft.isOn = isSoftControl;
		enableSoft.onValueChanged.AddListener(OnEnableSoftValueChanged);
		inputX.text = CameraSetUtility.accelTime.x.ToString();
		inputY.text = CameraSetUtility.accelTime.y.ToString();
		inputZ.text = CameraSetUtility.accelTime.z.ToString();
		inputW.text = CameraSetUtility.accelTime.w.ToString();
		inputX.onEndEdit.AddListener(OnInputXValueChanged);
		inputY.onEndEdit.AddListener(OnInputYValueChanged);
		inputZ.onEndEdit.AddListener(OnInputZValueChanged);
		inputW.onEndEdit.AddListener(OnInputWValueChanged);
	}

	private char ValidateNumericInput(string text, int charIndex, char addedChar)
	{
		if (!char.IsDigit(addedChar))
		{
			return '\0';
		}
		return addedChar;
	}

	private void OnEnableSoftValueChanged(bool isOn)
	{
		isSoftControl = isOn;
		CameraSetUtility.EnableCustomAccelTime(isOn);
		if (!isOn)
		{
			CameraSetUtility.ResetCustomAccelTime();
		}
	}

	private void OnInputXValueChanged(string valueStr)
	{
		if (isSoftControl && !isUpdating && !string.IsNullOrEmpty(valueStr))
		{
			isUpdating = true;
			if (float.TryParse(valueStr, out var result))
			{
				Vector4 accelTime = CameraSetUtility.accelTime;
				accelTime.x = result;
				CameraSetUtility.SetCameraAccelTime(accelTime);
				inputX.SetTextWithoutNotify(result.ToString());
			}
			isUpdating = false;
		}
	}

	private void OnInputYValueChanged(string valueStr)
	{
		if (isSoftControl && !isUpdating && !string.IsNullOrEmpty(valueStr))
		{
			isUpdating = true;
			if (float.TryParse(valueStr, out var result))
			{
				Vector4 accelTime = CameraSetUtility.accelTime;
				accelTime.y = result;
				CameraSetUtility.SetCameraAccelTime(accelTime);
				inputY.SetTextWithoutNotify(result.ToString());
			}
			isUpdating = false;
		}
	}

	private void OnInputZValueChanged(string valueStr)
	{
		if (isSoftControl && !isUpdating && !string.IsNullOrEmpty(valueStr))
		{
			isUpdating = true;
			if (float.TryParse(valueStr, out var result))
			{
				Vector4 accelTime = CameraSetUtility.accelTime;
				accelTime.z = result;
				CameraSetUtility.SetCameraAccelTime(accelTime);
				inputZ.SetTextWithoutNotify(result.ToString());
			}
			isUpdating = false;
		}
	}

	private void OnInputWValueChanged(string valueStr)
	{
		if (isSoftControl && !isUpdating && !string.IsNullOrEmpty(valueStr))
		{
			isUpdating = true;
			if (float.TryParse(valueStr, out var result))
			{
				Vector4 accelTime = CameraSetUtility.accelTime;
				accelTime.w = result;
				CameraSetUtility.SetCameraAccelTime(accelTime);
				inputW.SetTextWithoutNotify(result.ToString());
			}
			isUpdating = false;
		}
	}
}
