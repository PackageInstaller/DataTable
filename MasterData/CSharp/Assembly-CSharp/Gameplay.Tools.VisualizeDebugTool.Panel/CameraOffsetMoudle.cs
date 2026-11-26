using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.VisualizeDebugTool.Utility;
using UnityEngine;

namespace Gameplay.Tools.VisualizeDebugTool.Panel;

public class CameraOffsetMoudle : MonoBehaviour
{
	public LToggle enableOffset;

	public LInputField inputOffsetX;

	public LInputField inputOffsetY;

	public LInputField inputOffsetZ;

	private bool isOffsetControl;

	private CaptureCameraTacticsManager m_cameraTacticsManager;

	private void Start()
	{
		if (m_cameraTacticsManager == null)
		{
			m_cameraTacticsManager = CameraManager.CreateTactics<CaptureCameraTacticsManager>(ECameraType.Capture);
		}
		enableOffset.isOn = isOffsetControl;
		inputOffsetX.text = CameraSetUtility.defalutoffset.x.ToString();
		inputOffsetY.text = CameraSetUtility.defalutoffset.y.ToString();
		inputOffsetZ.text = CameraSetUtility.defalutoffset.z.ToString();
		enableOffset.onValueChanged.AddListener(OnEnableOffsetValueChanged);
		inputOffsetX.onEndEdit.AddListener(OnInputXValueChanged);
		inputOffsetY.onEndEdit.AddListener(OnInputYValueChanged);
		inputOffsetZ.onEndEdit.AddListener(OnInputZValueChanged);
	}

	private char ValidateNumericInput(string text, int charIndex, char addedChar)
	{
		if (!char.IsDigit(addedChar) && addedChar != '.' && addedChar != '-')
		{
			return '\0';
		}
		return addedChar;
	}

	private void OnEnableOffsetValueChanged(bool isOn)
	{
		isOffsetControl = isOn;
		CameraSetUtility.EnableCustomOffset(isOn);
		if (!isOn)
		{
			CameraSetUtility.ResetCustomOffset();
		}
	}

	private void OnInputXValueChanged(string valueStr)
	{
		if (isOffsetControl && !string.IsNullOrEmpty(valueStr) && float.TryParse(valueStr, out var result))
		{
			Vector3 offset = CameraSetUtility.offset;
			offset.x = result;
			CameraSetUtility.SetCameraOffset(offset);
			inputOffsetX.SetTextWithoutNotify(result.ToString());
		}
	}

	private void OnInputYValueChanged(string valueStr)
	{
		if (isOffsetControl && !string.IsNullOrEmpty(valueStr) && float.TryParse(valueStr, out var result))
		{
			Vector3 offset = CameraSetUtility.offset;
			offset.y = result;
			CameraSetUtility.SetCameraOffset(offset);
			inputOffsetY.SetTextWithoutNotify(result.ToString());
		}
	}

	private void OnInputZValueChanged(string valueStr)
	{
		if (isOffsetControl && !string.IsNullOrEmpty(valueStr) && float.TryParse(valueStr, out var result))
		{
			Vector3 offset = CameraSetUtility.offset;
			offset.z = result;
			CameraSetUtility.SetCameraOffset(offset);
			inputOffsetZ.SetTextWithoutNotify(result.ToString());
		}
	}
}
