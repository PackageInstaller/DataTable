using System;
using UnityEngine;
using UnityEngine.Events;

public abstract class JoystickBase : MonoBehaviour
{
	[Serializable]
	public class JoystickEvent : UnityEvent<Vector2>
	{
		public JoystickEvent()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEE*/;
		}
	}

	public JoystickEvent OnValueChanged = new JoystickEvent();

	public JoystickEvent OnPointerDown = new JoystickEvent();

	public JoystickEvent OnPointerUp = new JoystickEvent();
}
