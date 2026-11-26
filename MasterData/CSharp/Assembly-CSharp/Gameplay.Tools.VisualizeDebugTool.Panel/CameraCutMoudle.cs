using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.VisualizeDebugTool.Utility;
using UnityEngine;

namespace Gameplay.Tools.VisualizeDebugTool.Panel;

public class CameraCutMoudle : MonoBehaviour
{
	public LToggle enableCut;

	public LInputField inputNear;

	public LInputField inputFar;

	private bool isCutControl;

	private bool isUpdating;

	private CaptureCameraTacticsManager m_cameraTacticsManager;

	private void Start()
	{
		if (m_cameraTacticsManager == null)
		{
			m_cameraTacticsManager = CameraManager.CreateTactics<CaptureCameraTacticsManager>(ECameraType.Capture);
		}
		enableCut.isOn = isCutControl;
		inputNear.text = CameraSetUtility.defaultClipPlane.x.ToString();
		inputFar.text = CameraSetUtility.defaultClipPlane.y.ToString();
		enableCut.onValueChanged.AddListener(OnEnableFovValueChanged);
		inputNear.onValueChanged.AddListener(OnInputNearValueChanged);
		inputFar.onValueChanged.AddListener(OnInputFarValueChanged);
	}

	private char ValidateNumericInput(string text, int charIndex, char addedChar)
	{
		if (!char.IsDigit(addedChar))
		{
			return '\0';
		}
		return addedChar;
	}

	private void OnEnableFovValueChanged(bool isOn)
	{
		isCutControl = isOn;
		CameraSetUtility.EnableCustomClipPlane(isOn);
		if (!isOn)
		{
			CameraSetUtility.ResetCustomClipPlane();
		}
	}

	private void OnInputNearValueChanged(string valueStr)
	{
		if (isCutControl && !isUpdating && !string.IsNullOrEmpty(valueStr))
		{
			isUpdating = true;
			if (int.TryParse(valueStr, out var result))
			{
				CameraSetUtility.SetCameraNear(result);
				inputNear.SetTextWithoutNotify(result.ToString());
			}
			isUpdating = false;
		}
	}

	private void OnInputFarValueChanged(string valueStr)
	{
		if (isCutControl && !isUpdating && !string.IsNullOrEmpty(valueStr))
		{
			isUpdating = true;
			if (int.TryParse(valueStr, out var result))
			{
				CameraSetUtility.SetCameraFar(result);
				inputFar.SetTextWithoutNotify(result.ToString());
			}
			isUpdating = false;
		}
	}
}
