using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Tools.RuntimeDebug;

public sealed class RuntimeDebugOverlay : MonoBehaviour
{
	private struct RectCommand
	{
		public Rect Rect;

		public Color Color;

		public string Label;
	}

	private static RuntimeDebugOverlay s_instance;

	private readonly List<RectCommand> m_rectCommands = new List<RectCommand>();

	private GUIStyle m_labelStyle;

	public static void BeginFrame()
	{
		GetInstance().m_rectCommands.Clear();
	}

	public static void DrawScreenRect(float xMin, float yMin, float xMax, float yMax, float r, float g, float b, float a, string label)
	{
		GetInstance().m_rectCommands.Add(new RectCommand
		{
			Rect = Rect.MinMaxRect(Mathf.Min(xMin, xMax), Mathf.Min(yMin, yMax), Mathf.Max(xMin, xMax), Mathf.Max(yMin, yMax)),
			Color = new Color(r, g, b, a),
			Label = label
		});
	}

	public static void Clear()
	{
		if (s_instance != null)
		{
			s_instance.m_rectCommands.Clear();
		}
	}

	public static void Release()
	{
		if (!(s_instance == null))
		{
			Object.Destroy(s_instance.gameObject);
			s_instance = null;
		}
	}

	private static RuntimeDebugOverlay GetInstance()
	{
		if (s_instance != null)
		{
			return s_instance;
		}
		s_instance = new GameObject("RuntimeDebugOverlay").AddComponent<RuntimeDebugOverlay>();
		return s_instance;
	}

	private void OnGUI()
	{
		if (Event.current.type != EventType.Repaint)
		{
			return;
		}
		if (m_labelStyle == null)
		{
			m_labelStyle = new GUIStyle(GUI.skin.label)
			{
				fontSize = 16,
				fontStyle = FontStyle.Bold
			};
			m_labelStyle.normal.textColor = Color.white;
		}
		foreach (RectCommand rectCommand in m_rectCommands)
		{
			DrawCommand(rectCommand);
		}
	}

	private void DrawCommand(RectCommand command)
	{
		Rect rect = command.Rect;
		Rect rect2 = new Rect(rect.xMin, (float)Screen.height - rect.yMax, rect.width, rect.height);
		Color color = GUI.color;
		GUI.color = command.Color;
		GUI.DrawTexture(rect2, Texture2D.whiteTexture);
		GUI.color = new Color(command.Color.r, command.Color.g, command.Color.b, 1f);
		DrawBorder(rect2, 2f);
		GUI.color = color;
		if (!string.IsNullOrEmpty(command.Label))
		{
			GUI.Label(new Rect(rect2.xMin + 4f, rect2.yMin + 2f, 400f, 24f), command.Label, m_labelStyle);
		}
	}

	private static void DrawBorder(Rect rect, float thickness)
	{
		GUI.DrawTexture(new Rect(rect.xMin, rect.yMin, rect.width, thickness), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(rect.xMin, rect.yMax - thickness, rect.width, thickness), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(rect.xMin, rect.yMin, thickness, rect.height), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(rect.xMax - thickness, rect.yMin, thickness, rect.height), Texture2D.whiteTexture);
	}
}
