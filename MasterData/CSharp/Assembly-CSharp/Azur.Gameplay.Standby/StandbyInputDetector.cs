using System;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Azur.Gameplay.Standby;

public class StandbyInputDetector : IDisposable
{
	private bool m_HasInput;

	public void Initialize()
	{
		m_HasInput = false;
		InputSystem.onEvent += new Action<InputEventPtr, InputDevice>(OnInputEvent);
	}

	public void Dispose()
	{
		InputSystem.onEvent -= new Action<InputEventPtr, InputDevice>(OnInputEvent);
	}

	public bool HasRecentInput()
	{
		bool hasInput = m_HasInput;
		m_HasInput = false;
		return hasInput;
	}

	private void OnInputEvent(InputEventPtr eventPtr, InputDevice device)
	{
		if (eventPtr.valid && (!(eventPtr.type != 1398030676) || !(eventPtr.type != 1145852993)) && (device is Keyboard || device is Mouse || device is Gamepad))
		{
			m_HasInput = true;
		}
	}
}
