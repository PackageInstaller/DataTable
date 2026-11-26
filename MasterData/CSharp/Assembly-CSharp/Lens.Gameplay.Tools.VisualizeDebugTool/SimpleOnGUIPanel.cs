using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class SimpleOnGUIPanel : MonoBehaviour
{
	private Rect m_WindowRect = new Rect(20f, 40f, 320f, 400f);

	private string m_WindowTitle = "Debug Panel";

	private Vector2 m_DragOffset;

	private bool m_IsDragging;

	private GUIStyle m_LabelStyle;

	private GUIStyle m_KeyStyle;

	private GUIStyle m_BtnStyle;

	private bool m_Init;

	private bool m_ShowPanel = true;

	private bool m_ShouldDestroy;

	private Dictionary<string, string> m_TextEntries = new Dictionary<string, string>();

	private List<(string buttonText, Action callback)> m_Buttons = new List<(string, Action)>();

	private void Init()
	{
		if (!m_Init)
		{
			m_Init = true;
			m_KeyStyle = new GUIStyle(GUI.skin.label)
			{
				fontStyle = FontStyle.Bold,
				fontSize = 22,
				normal = 
				{
					textColor = new Color(1f, 0.9f, 0.6f)
				}
			};
			m_LabelStyle = new GUIStyle(GUI.skin.label)
			{
				fontStyle = FontStyle.Bold,
				fontSize = 22,
				normal = 
				{
					textColor = new Color(0.9f, 0.9f, 1f)
				}
			};
			m_BtnStyle = new GUIStyle(GUI.skin.button)
			{
				fontStyle = FontStyle.Bold,
				fontSize = 20,
				normal = 
				{
					textColor = Color.white * 1.1f
				}
			};
		}
	}

	private void OnGUI()
	{
		if (m_ShowPanel)
		{
			Init();
			m_WindowRect = GUI.Window(0, m_WindowRect, DrawWindow, m_WindowTitle);
			if (m_ShouldDestroy)
			{
				m_ShouldDestroy = false;
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}

	private void OnDestroy()
	{
		m_ShowPanel = false;
		m_TextEntries.Clear();
		m_Buttons.Clear();
	}

	private void DrawWindow(int id)
	{
		Rect rect = new Rect(0f, 0f, m_WindowRect.width, 24f);
		if (Event.current.type == EventType.MouseDown && rect.Contains(Event.current.mousePosition))
		{
			m_IsDragging = true;
			m_DragOffset = Event.current.mousePosition;
		}
		else if (Event.current.type == EventType.MouseUp)
		{
			m_IsDragging = false;
		}
		if (m_IsDragging && Event.current.type == EventType.MouseDrag)
		{
			Vector2 vector = Event.current.mousePosition - m_DragOffset;
			m_WindowRect.position += vector;
			m_DragOffset = Event.current.mousePosition;
			m_WindowRect.x = Mathf.Clamp(m_WindowRect.x, 0f, (float)Screen.width - m_WindowRect.width);
			m_WindowRect.y = Mathf.Clamp(m_WindowRect.y, 0f, (float)Screen.height - m_WindowRect.height);
		}
		GUILayout.Space(28f);
		foreach (KeyValuePair<string, string> textEntry in m_TextEntries)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Label(textEntry.Key + ": ", m_KeyStyle, GUILayout.Width(140f));
			GUILayout.Label(textEntry.Value ?? "<无>", m_LabelStyle, GUILayout.ExpandWidth(expand: true));
			GUILayout.EndHorizontal();
		}
		GUILayout.Space(16f);
		if (m_Buttons.Count > 0)
		{
			foreach (var (text, action) in m_Buttons)
			{
				if (GUILayout.Button(text, m_BtnStyle, GUILayout.Height(50f)))
				{
					action?.Invoke();
				}
			}
		}
		GUI.DragWindow();
	}

	public void SetText(string key, string value)
	{
		m_TextEntries.set_Item(key, value);
	}

	public void SetTextFormat(string key, string format, params object[] args)
	{
		SetText(key, string.Format(format, args));
	}

	public void AddButton(string buttonText, Action onClick = null)
	{
		if (!string.IsNullOrWhiteSpace(buttonText))
		{
			m_Buttons.Add((buttonText, onClick));
		}
	}

	public void AddCloseButton(string buttonText = "关闭窗口")
	{
		AddButton(buttonText, () =>
		{
			m_ShouldDestroy = false;
		});
	}

	public void RemoveText(string key)
	{
		m_TextEntries.Remove(key);
	}

	public void ClearText()
	{
		m_TextEntries.Clear();
	}

	public void ClearButtons()
	{
		m_Buttons.Clear();
	}

	public static SimpleOnGUIPanel Create(Transform attachTo = null, string title = "Debug Panel")
	{
		GameObject gameObject = ((!(attachTo != null)) ? new GameObject("Runtime-Debug-Panel") : attachTo.gameObject);
		SimpleOnGUIPanel simpleOnGUIPanel = gameObject.GetComponent<SimpleOnGUIPanel>();
		if (simpleOnGUIPanel == null)
		{
			simpleOnGUIPanel = gameObject.AddComponent<SimpleOnGUIPanel>();
		}
		simpleOnGUIPanel.m_WindowTitle = title;
		simpleOnGUIPanel.m_ShowPanel = true;
		return simpleOnGUIPanel;
	}
}
