using UnityEngine;

namespace AzurEngine.Streamix.Debug;

public sealed class StreamixDebugWindowHelper
{
	public const float MinWidth = 220f;

	public const float MinHeight = 140f;

	public const float CollapsedWidth = 160f;

	public const float CollapsedHeight = 52f;

	private const float ChromeRowHeight = 20f;

	private static GUIStyle s_ChromeButton;

	public bool Visible;

	public Rect WindowRect;

	public Vector2 ScrollPos;

	private float m_ExpandedWidth;

	private float m_ExpandedHeight;

	private bool m_HasExpandedSize;

	public Color? UnderlayColor;

	public float UnderlayCornerPad = 1f;

	private int m_LastCollectFrame = -1;

	private static readonly Vector2 s_CascadeOrigin = new Vector2(360f, 20f);

	private static readonly float s_CascadeStep = 28f;

	public bool Minimized { get; private set; }

	public StreamixDebugWindowHelper(Rect initialRect)
	{
		WindowRect = ClampToScreen(initialRect);
	}

	public void Toggle()
	{
		Visible = !Visible;
	}

	public void ToggleMinimized()
	{
		SetMinimized(!Minimized);
	}

	public void SetMinimized(bool minimized)
	{
		if (Minimized == minimized)
		{
			return;
		}
		if (minimized)
		{
			m_ExpandedWidth = Mathf.Max(WindowRect.width, 220f);
			m_ExpandedHeight = Mathf.Max(WindowRect.height, 140f);
			m_HasExpandedSize = true;
			Minimized = true;
			WindowRect.width = 160f;
			WindowRect.height = 52f;
		}
		else
		{
			Minimized = false;
			if (m_HasExpandedSize)
			{
				WindowRect.width = m_ExpandedWidth;
				WindowRect.height = m_ExpandedHeight;
			}
		}
		WindowRect = (Minimized ? ClampToScreen(WindowRect, 160f, 52f) : ClampToScreen(WindowRect));
	}

	public void ResetLayout(Rect initialRect)
	{
		Minimized = false;
		m_HasExpandedSize = false;
		WindowRect = ClampToScreen(initialRect);
		ScrollPos = Vector2.zero;
		ResetCollectFrame();
	}

	public bool ShouldCollect(int intervalFrames = 1)
	{
		if (!Visible || Minimized || intervalFrames <= 0)
		{
			return false;
		}
		int frameCount = Time.frameCount;
		if (m_LastCollectFrame >= 0 && frameCount - m_LastCollectFrame < intervalFrames)
		{
			return false;
		}
		m_LastCollectFrame = frameCount;
		return true;
	}

	public void ResetCollectFrame()
	{
		m_LastCollectFrame = -1;
	}

	public void DrawWindow(int windowId, string title, GUI.WindowFunction content)
	{
		if (!Visible)
		{
			return;
		}
		bool minimized = Minimized;
		if (Minimized)
		{
			WindowRect.width = 160f;
			WindowRect.height = 52f;
		}
		Rect rect = GUI.Window(windowId, WindowRect, (int id) =>
		{
			DrawMinimizeChrome();
			if (Minimized)
			{
				GUI.DragWindow();
			}
			else
			{
				DrawUnderlayInWindow();
				content(id);
			}
		}, "Streamix — " + title);
		if (Minimized)
		{
			rect.width = 160f;
			rect.height = 52f;
			WindowRect = ClampToScreen(rect, 160f, 52f);
		}
		else if (minimized)
		{
			rect.width = (m_HasExpandedSize ? m_ExpandedWidth : Mathf.Max(rect.width, 220f));
			rect.height = (m_HasExpandedSize ? m_ExpandedHeight : Mathf.Max(rect.height, 140f));
			WindowRect = ClampToScreen(rect);
		}
		else
		{
			WindowRect = ClampToScreen(rect);
			m_ExpandedWidth = WindowRect.width;
			m_ExpandedHeight = WindowRect.height;
			m_HasExpandedSize = true;
		}
	}

	private void DrawMinimizeChrome()
	{
		if (s_ChromeButton == null)
		{
			s_ChromeButton = new GUIStyle(StreamixDebugStyles.ToolbarButton)
			{
				alignment = TextAnchor.MiddleCenter,
				fixedHeight = 0f
			};
		}
		if (GUILayout.Button(Minimized ? "恢复窗口" : "最小化窗口", s_ChromeButton, GUILayout.ExpandWidth(expand: true), GUILayout.Height(20f)))
		{
			ToggleMinimized();
		}
	}

	private void DrawUnderlayInWindow()
	{
		if (UnderlayColor.HasValue && Event.current.type == EventType.Repaint)
		{
			float num = Mathf.Max(0f, UnderlayCornerPad);
			float width = WindowRect.width;
			float height = WindowRect.height;
			if (!(width <= num * 2f) && !(height <= num * 2f))
			{
				Rect position = new Rect(num, num, width - num * 2f, height - num * 2f);
				Color color = GUI.color;
				GUI.color = UnderlayColor.Value;
				GUI.DrawTexture(position, Texture2D.whiteTexture, ScaleMode.StretchToFill, alphaBlend: true);
				GUI.color = color;
			}
		}
	}

	public Vector2 BeginScroll()
	{
		ScrollPos = GUILayout.BeginScrollView(ScrollPos);
		return ScrollPos;
	}

	public void EndScrollAndDrag()
	{
		GUILayout.EndScrollView();
		GUI.DragWindow();
	}

	public static Rect ClampToScreen(Rect rect, float minWidth = 220f, float minHeight = 140f)
	{
		float num = ((Screen.width > 0) ? ((float)Screen.width) : 1920f);
		float num2 = ((Screen.height > 0) ? ((float)Screen.height) : 1080f);
		float num3 = Mathf.Clamp(rect.width, minWidth, num);
		float num4 = Mathf.Clamp(rect.height, minHeight, num2);
		float x = Mathf.Clamp(rect.x, 0f, Mathf.Max(0f, num - num3));
		float y = Mathf.Clamp(rect.y, 0f, Mathf.Max(0f, num2 - num4));
		return new Rect(x, y, num3, num4);
	}

	public static Rect MakeCascaded(int slot, float width, float height)
	{
		int num = Mathf.Max(0, slot);
		return ClampToScreen(new Rect(s_CascadeOrigin.x + (float)num * s_CascadeStep, s_CascadeOrigin.y + (float)num * s_CascadeStep, width, height));
	}
}
