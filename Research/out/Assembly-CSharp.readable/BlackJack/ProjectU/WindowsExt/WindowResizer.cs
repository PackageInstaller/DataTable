using System;
using BlackJack.ProjectU.WinPlatform;
using UnityEngine;

namespace BlackJack.ProjectU.WindowsExt;

public class WindowResizer : Singleton<WindowResizer>
{
	private bool m_doRealFullScreen;

	private WinLibsWrapper.Rect m_beginResizeWinRect;

	private WinLibsWrapper.Rect m_beginResizeClientRect;

	private int m_widthOffset;

	private int m_heightOffset;

	private float m_designRatio;

	private float m_threshold4RealFullScreen;

	public bool Init(float p1, float p2)
	{
		if (!Singleton<WinPlatWindow>.Instance.IsInitOk())
		{
			return false;
		}
		m_designRatio = p1;
		m_threshold4RealFullScreen = p2;
		if (Singleton<WinPlatWindow>.Instance.HookWinMoveResize())
		{
			WinPlatWindow.EventOnMoveResizeWindow += OnWindowMoveResize;
		}
		if (Singleton<WinPlatWindow>.Instance.HookWinProc())
		{
			WinPlatWindow.EventOnPostMaxWindow += OnPostMaxWindow;
			WinPlatWindow.EventOnPostRestoreWindow += OnPostRecoverWindow;
			InitFullscreenMode();
		}
		if (!Singleton<WinPlatWindow>.Instance.TryGetWindowRect(out var p3))
		{
			UnityEngine.Debug.LogError("try get win rect failed");
			return false;
		}
		if (!Singleton<WinPlatWindow>.Instance.TryGetClientRect(out var p4))
		{
			UnityEngine.Debug.LogError("try get client rect failed");
			return false;
		}
		m_widthOffset = p3.GetWidth() - p4.GetWidth();
		m_heightOffset = p3.GetHeight() - p4.GetHeight();
		return true;
	}

	protected override void UnInit()
	{
		WinPlatWindow.EventOnMoveResizeWindow -= OnWindowMoveResize;
		WinPlatWindow.EventOnPostMaxWindow -= OnPostMaxWindow;
		WinPlatWindow.EventOnPostRestoreWindow -= OnPostRecoverWindow;
		Singleton<WinPlatWindow>.DestroyInstance();
	}

	private void OnPostMaxWindow()
	{
		if (m_doRealFullScreen)
		{
			Screen.fullScreen = true;
		}
		else
		{
			ResizeWindow();
		}
	}

	private void OnPostRecoverWindow()
	{
		ResizeWindow();
	}

	public void ResizeWindow()
	{
		if (!Singleton<WinPlatWindow>.Instance.TryGetWindowRect(out var p))
		{
			return;
		}
		int left = p.Left;
		int top = p.Top;
		int p2 = p.GetWidth();
		int p3 = p.GetHeight();
		if (Singleton<WinPlatWindow>.Instance.TryGetClientRect(out p))
		{
			int width = p.GetWidth();
			int designHeight = GetDesignHeight(width);
			int height = p.GetHeight();
			if (designHeight > height)
			{
				p2 = GetDesignWidth(height) + m_widthOffset;
			}
			else if (designHeight < height)
			{
				p3 = designHeight + m_heightOffset;
			}
			Singleton<WinPlatWindow>.Instance.MoveResizeWin(left, top, p2, p3);
		}
	}

	private void OnWindowMoveResize(WinPlatWindow.WindowsMoveResizeEventType p1)
	{
		try
		{
			switch (p1)
			{
			case WinPlatWindow.WindowsMoveResizeEventType.BeginMoveResize:
				Singleton<WinPlatWindow>.Instance.TryGetWindowRect(out m_beginResizeWinRect);
				Singleton<WinPlatWindow>.Instance.TryGetClientRect(out m_beginResizeClientRect);
				break;
			case WinPlatWindow.WindowsMoveResizeEventType.EndMoveResize:
			{
				Singleton<WinPlatWindow>.Instance.TryGetClientRect(out var p2);
				if (m_beginResizeClientRect != p2)
				{
					Singleton<WinPlatWindow>.Instance.TryGetWindowRect(out var p3);
					if (m_beginResizeClientRect.GetHeight() == p2.GetHeight())
					{
						int p4 = GetDesignHeight(p2.GetWidth()) + m_heightOffset;
						Singleton<WinPlatWindow>.Instance.MoveResizeWin(p3.Left, p3.Top, p3.GetWidth(), p4);
					}
					else
					{
						int p5 = GetDesignWidth(p2.GetHeight()) + m_widthOffset;
						Singleton<WinPlatWindow>.Instance.MoveResizeWin(p3.Left, p3.Top, p5, p3.GetHeight());
					}
				}
				break;
			}
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError(ex.ToString());
		}
	}

	private int GetDesignWidth(int p1)
	{
		return (int)((float)p1 * m_designRatio);
	}

	private int GetDesignHeight(int p1)
	{
		return (int)((float)p1 / m_designRatio);
	}

	private void InitFullscreenMode()
	{
		if (Mathf.Abs(Singleton<WinPlatWindow>.Instance.GetDesktopResolutionRatio() / m_designRatio - 1f) < m_threshold4RealFullScreen)
		{
			m_doRealFullScreen = true;
		}
	}
}
