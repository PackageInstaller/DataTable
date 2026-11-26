using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI;

[DisallowMultipleComponent]
public class GamepadKeyToIcon : MonoBehaviour
{
	[SerializeField]
	[EnumString(typeof(EInputKeyType))]
	private string m_KeyTypeName = string.Empty;

	[SerializeField]
	private LImage m_Icon;

	[SerializeField]
	private bool m_UseFilled = true;

	[SerializeField]
	private bool m_HideWhenNoIcon = true;

	[SerializeField]
	private bool m_RefreshOnEnable = true;

	[SerializeField]
	private bool m_RefreshOnControlSchemeChange = true;

	private bool m_IsListeningControlSchemeChange;

	public EInputKeyType keyType
	{
		get
		{
			return GetKeyType();
		}
		set
		{
			SetKeyType(value);
		}
	}

	public LImage icon
	{
		get
		{
			return m_Icon;
		}
		set
		{
			m_Icon = value;
			Refresh();
		}
	}

	private void OnEnable()
	{
		if (m_RefreshOnControlSchemeChange && !m_IsListeningControlSchemeChange)
		{
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			m_IsListeningControlSchemeChange = true;
		}
		if (m_RefreshOnEnable)
		{
			Refresh();
		}
	}

	private void OnDisable()
	{
		if (m_IsListeningControlSchemeChange)
		{
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			m_IsListeningControlSchemeChange = false;
		}
	}

	public void SetKeyType(EInputKeyType keyType)
	{
		m_KeyTypeName = keyType.ToString();
		Refresh();
	}

	public void Refresh()
	{
		CacheIcon();
		if (!(m_Icon == null))
		{
			if (!TryGetIconPath(GetKeyType(), m_UseFilled, out var iconPath))
			{
				ClearIcon();
				return;
			}
			m_Icon.enabled = true;
			m_Icon.spriteName = iconPath;
			m_Icon.LoadSprite(iconPath, isAtlas: true, ELImageLoadType.ForceAsync);
		}
	}

	public bool TryGetIconPath(out string iconPath)
	{
		return TryGetIconPath(GetKeyType(), m_UseFilled, out iconPath);
	}

	private EInputKeyType GetKeyType()
	{
		EnumTools.TryParseEnum<EInputKeyType>(m_KeyTypeName, out var result);
		return result;
	}

	private static bool TryGetIconPath(EInputKeyType keyType, bool useFilled, out string iconPath)
	{
		iconPath = null;
		if (keyType == EInputKeyType.None)
		{
			return false;
		}
		if (!InputManager.TryGetActionName(keyType, out var actionName))
		{
			return false;
		}
		InputAction action = InputManager.GetAction(actionName);
		if (action == null)
		{
			return false;
		}
		string actionName2 = InputManager.GetActionName(action);
		if (string.IsNullOrEmpty(actionName2))
		{
			return false;
		}
		string[] array = actionName2.Split('|');
		return InputManager.TryGetKeyImagePath((array.Length != 0) ? array[0] : actionName2, out iconPath, useFilled);
	}

	private void ClearIcon()
	{
		m_Icon.spriteName = null;
		m_Icon.SetSprite(null);
		if (m_HideWhenNoIcon)
		{
			m_Icon.enabled = false;
		}
	}

	private void CacheIcon()
	{
		if (m_Icon == null)
		{
			m_Icon = GetComponent<LImage>();
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		Refresh();
	}
}
