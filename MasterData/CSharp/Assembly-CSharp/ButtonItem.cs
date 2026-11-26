using System;
using Lens.Framework.UI;
using Lens.Gameplay.Tools.VisualizeDebugTool;
using UnityEngine;
using UnityEngine.UI;

public class ButtonItem : MonoBehaviour
{
	private Color activeColor = new Color(1f, 1f, 0f);

	public Text buttonText;

	public LButton button;

	public Outline outLine;

	private BaseDebugAction m_action;

	private void Awake()
	{
		button.onClick.AddListener(OnClick);
	}

	public void Init(BaseDebugAction action)
	{
		buttonText.text = action.DisplayName + ":" + GetShortCutText(action);
		action.OnActiveChanged = (Action<bool>)Delegate.Combine(action.OnActiveChanged, new Action<bool>(BuildShortCut));
		m_action = action;
	}

	private void BuildShortCut(bool _active)
	{
		if (_active)
		{
			buttonText.text = BeautifyText(activeColor, buttonText.text);
		}
		else
		{
			buttonText.text = m_action.DisplayName + ":" + GetShortCutText(m_action);
		}
		if (outLine != null)
		{
			outLine.enabled = _active;
		}
	}

	private string GetShortCutText(BaseDebugAction action)
	{
		string text = KeyCodeToString(action.ShortCut);
		if (action.SubShortCut != KeyCode.None)
		{
			text = KeyCodeToString(action.SubShortCut) + "+" + text;
		}
		return text;
	}

	private string KeyCodeToString(KeyCode keyCode)
	{
		return keyCode.ToString();
	}

	private string BeautifyText(Color color, string text)
	{
		string text2 = ColorUtility.ToHtmlStringRGB(color);
		return "<color=#" + text2 + ">" + text + "</color>";
	}

	private void OnClick()
	{
		m_action.ButtonOnclick = true;
	}
}
