using Lens.Framework.Core;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Framework.Managers;

public class JoystickManager : SingletonMono<JoystickManager>
{
	[SerializeField]
	private LJoystick m_playerJoystick;

	private bool m_IsBanJoystick;

	private Vector2 editorDirect = Vector2.zero;

	public static void Enable()
	{
		SingletonMono<JoystickManager>.p_instance.enabled = true;
	}

	public static void Disable()
	{
		SingletonMono<JoystickManager>.p_instance.enabled = false;
	}

	public static void EditorSetMoveMent(Vector2 axis)
	{
		SingletonMono<JoystickManager>.p_instance.editorDirect = axis;
	}

	public static void SetPlayerJoystick(LJoystick js)
	{
		if (SingletonMono<JoystickManager>.p_instance.m_playerJoystick != null)
		{
			SingletonMono<JoystickManager>.p_instance.m_playerJoystick.IsValid = false;
		}
		SingletonMono<JoystickManager>.p_instance.m_playerJoystick = js;
		SingletonMono<JoystickManager>.p_instance.m_playerJoystick.IsValid = true;
	}

	public static LJoystick GetPlayerJoystick()
	{
		return SingletonMono<JoystickManager>.p_instance.m_playerJoystick;
	}

	public static bool IsDraggingJoystick()
	{
		if ((bool)SingletonMono<JoystickManager>.p_instance && (bool)SingletonMono<JoystickManager>.p_instance.m_playerJoystick)
		{
			return SingletonMono<JoystickManager>.p_instance.m_playerJoystick.IsDragged;
		}
		return false;
	}

	public static void IsBanJoystick(bool isBan)
	{
		if ((bool)SingletonMono<JoystickManager>.p_instance)
		{
			SingletonMono<JoystickManager>.p_instance.m_IsBanJoystick = isBan;
		}
	}

	public static bool GetIsBanJoystick()
	{
		if ((bool)SingletonMono<JoystickManager>.p_instance)
		{
			return SingletonMono<JoystickManager>.p_instance.m_IsBanJoystick;
		}
		return false;
	}

	public static void ResetJoyState()
	{
		if ((bool)SingletonMono<JoystickManager>.p_instance)
		{
			SingletonMono<JoystickManager>.p_instance.m_playerJoystick.ResetState();
		}
	}

	public static void SetJoystickHandlePosition(LJoystick joystick, Vector2 stickValue)
	{
		if (!(joystick == null) && !(joystick.handle == null) && !(joystick.background == null))
		{
			Vector2 vector = joystick.background.sizeDelta * 0.5f;
			joystick.handle.anchoredPosition = stickValue * vector * joystick.HandleRange;
		}
	}
}
