using System;
using UnityEngine;

namespace Lens.Gameplay.Tools.RuntimeDebug;

public abstract class DebugGuiBase : IDebugGui
{
	private GUIStyle m_button;

	private GUIStyle m_coloredButton;

	private TextAnchor m_buttonAlignment;

	private TextAnchor m_coloredButtonAlignment;

	private Color m_coloredButtonTextColor;

	protected virtual GUIStyle defaultButtonStyle => GUI.skin.button;

	public abstract void Label(string text, bool bold = false, float width = 0f, Color? textColor = null);

	public virtual bool Button(string text, float width = 0f, float height = 0f, TextAnchor alignment = TextAnchor.MiddleCenter, Color? textColor = null, bool enabled = true)
	{
		bool enabled2 = GUI.enabled;
		try
		{
			GUI.enabled = enabled2 & enabled;
			return DrawButton(text ?? string.Empty, GetButton(alignment, textColor), width, height);
		}
		finally
		{
			GUI.enabled = enabled2;
		}
	}

	public abstract bool Toggle(bool value, string text, float width = 0f);

	public abstract string TextField(string value, float width = 0f);

	public abstract string SearchField(string key, string value, float width = 0f);

	public abstract T EnumPopup<T>(string key, T value, float width = 0f) where T : struct, Enum;

	public abstract bool Foldout(bool expanded, string title);

	public abstract void Separator(string title);

	public abstract void BeginHorizontal();

	public abstract void EndHorizontal();

	public abstract void BeginVertical(bool box = false, float width = 0f);

	public abstract void EndVertical();

	public abstract Vector2 BeginScrollView(Vector2 scroll, float height = 0f);

	public abstract void EndScrollView();

	public abstract void Space(float pixels);

	protected abstract bool DrawButton(string text, GUIStyle style, float width, float height);

	protected virtual GUIStyle GetButton(TextAnchor alignment, Color? textColor)
	{
		if (!textColor.HasValue && alignment == TextAnchor.MiddleCenter)
		{
			return defaultButtonStyle;
		}
		if (!textColor.HasValue)
		{
			if (m_button == null || m_buttonAlignment != alignment)
			{
				m_button = CreateButtonStyle(alignment);
				m_buttonAlignment = alignment;
			}
			return m_button;
		}
		Color value = textColor.Value;
		if (m_coloredButton == null || m_coloredButtonAlignment != alignment || m_coloredButtonTextColor != value)
		{
			m_coloredButton = CreateButtonStyle(alignment);
			SetButtonTextColor(m_coloredButton, value);
			m_coloredButtonAlignment = alignment;
			m_coloredButtonTextColor = value;
		}
		return m_coloredButton;
	}

	protected virtual GUIStyle CreateButtonStyle(TextAnchor alignment)
	{
		GUIStyle gUIStyle = new GUIStyle(defaultButtonStyle)
		{
			alignment = alignment
		};
		if (alignment != TextAnchor.MiddleCenter)
		{
			gUIStyle.margin = new RectOffset(0, 0, 0, 0);
		}
		return gUIStyle;
	}

	protected static void SetButtonTextColor(GUIStyle style, Color color)
	{
		style.normal.textColor = color;
		style.hover.textColor = color;
		style.active.textColor = color;
		style.focused.textColor = color;
		style.onNormal.textColor = color;
		style.onHover.textColor = color;
		style.onActive.textColor = color;
		style.onFocused.textColor = color;
	}
}
