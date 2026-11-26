using System;
using UnityEngine;

namespace AzurEngine.Streamix.Debug;

public static class StreamixDebugStyles
{
	public static readonly Color Accent = new Color(0.35f, 0.75f, 1f, 1f);

	public static readonly Color Muted = new Color(0.65f, 0.65f, 0.65f, 1f);

	public static readonly Color Success = new Color(0.5f, 1f, 0.5f, 1f);

	public static readonly Color Warning = new Color(1f, 0.88f, 0.4f, 1f);

	public static readonly Color Error = new Color(1f, 0.4f, 0.4f, 1f);

	public const float SpaceSm = 4f;

	public const float SpaceMd = 8f;

	public const float SpaceLg = 12f;

	private static GUIStyle s_Label;

	private static GUIStyle s_StatusLine;

	private static GUIStyle s_Header;

	private static GUIStyle s_Box;

	private static GUIStyle s_ToolbarButton;

	private static GUIStyle s_StatusBadge;

	public static GUIStyle Label
	{
		get
		{
			if (s_Label == null)
			{
				s_Label = CreateLabel();
			}
			return s_Label;
		}
	}

	public static GUIStyle StatusLine
	{
		get
		{
			if (s_StatusLine == null)
			{
				s_StatusLine = new GUIStyle(Label)
				{
					clipping = TextClipping.Overflow,
					stretchWidth = true
				};
			}
			return s_StatusLine;
		}
	}

	public static GUIStyle Header
	{
		get
		{
			if (s_Header == null)
			{
				s_Header = CreateHeader();
			}
			return s_Header;
		}
	}

	public static GUIStyle Box
	{
		get
		{
			if (s_Box == null)
			{
				s_Box = CreateBox();
			}
			return s_Box;
		}
	}

	public static GUIStyle ToolbarButton
	{
		get
		{
			if (s_ToolbarButton == null)
			{
				s_ToolbarButton = CreateToolbarButton();
			}
			return s_ToolbarButton;
		}
	}

	public static GUIStyle StatusBadge
	{
		get
		{
			if (s_StatusBadge == null)
			{
				s_StatusBadge = CreateStatusBadge();
			}
			return s_StatusBadge;
		}
	}

	public static void Reset()
	{
		s_Label = null;
		s_StatusLine = null;
		s_Header = null;
		s_Box = null;
		s_ToolbarButton = null;
		s_StatusBadge = null;
	}

	private static GUIStyle CreateLabel()
	{
		return new GUIStyle(GUI.skin.label)
		{
			fontSize = 14,
			richText = true,
			wordWrap = false,
			margin = new RectOffset(0, 0, 0, 0),
			padding = new RectOffset(2, 2, 0, 0),
			fixedHeight = 16f,
			clipping = TextClipping.Clip
		};
	}

	private static GUIStyle CreateHeader()
	{
		return new GUIStyle(GUI.skin.label)
		{
			fontSize = 14,
			fontStyle = FontStyle.Bold,
			richText = true,
			margin = new RectOffset(0, 0, 2, 0),
			padding = new RectOffset(2, 2, 1, 0),
			fixedHeight = 16f
		};
	}

	private static GUIStyle CreateBox()
	{
		return new GUIStyle(GUI.skin.box)
		{
			padding = new RectOffset(4, 4, 2, 2),
			margin = new RectOffset(0, 0, 0, 2)
		};
	}

	private static GUIStyle CreateToolbarButton()
	{
		return new GUIStyle(GUI.skin.button)
		{
			fontSize = 12,
			richText = false,
			fixedHeight = 22f,
			margin = new RectOffset(1, 1, 1, 1),
			padding = new RectOffset(4, 4, 2, 2)
		};
	}

	private static GUIStyle CreateStatusBadge()
	{
		return new GUIStyle(GUI.skin.label)
		{
			fontSize = 12,
			richText = true,
			wordWrap = true,
			margin = new RectOffset(0, 0, 0, 0),
			padding = new RectOffset(2, 2, 0, 0)
		};
	}

	public static void DrawTransportToolbar(ref bool paused, Action onClear, Action onCopy, string statusRight = null)
	{
		GUILayout.BeginHorizontal();
		paused = GUILayout.Toggle(paused, " Pause", ToolbarButton, GUILayout.Width(70f));
		if (GUILayout.Button("Clear", ToolbarButton, GUILayout.Width(56f)))
		{
			onClear?.Invoke();
		}
		if (GUILayout.Button("Copy", ToolbarButton, GUILayout.Width(56f)))
		{
			onCopy?.Invoke();
		}
		if (!string.IsNullOrEmpty(statusRight))
		{
			GUILayout.FlexibleSpace();
			GUILayout.Label(statusRight, StatusBadge);
		}
		GUILayout.EndHorizontal();
	}

	public static bool DrawFoldoutHeader(bool open, string title)
	{
		string text = (open ? ("▼ " + title) : ("▶ " + title));
		return GUILayout.Toggle(open, text, Header);
	}
}
