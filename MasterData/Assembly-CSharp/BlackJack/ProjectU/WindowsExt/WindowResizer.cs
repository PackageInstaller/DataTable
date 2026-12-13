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

	public bool Init(float _1, float _1)
	{
		if (!Singleton<WinPlatWindow>.Instance.IsInitOk())
		{
			return false;
		}
		m_designRatio = _1;
		m_threshold4RealFullScreen = _1;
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
		if (!Singleton<WinPlatWindow>.Instance.TryGetWindowRect(out var _2))
		{
			UnityEngine.Debug.LogError("try get win rect failed");
			return false;
		}
		if (!Singleton<WinPlatWindow>.Instance.TryGetClientRect(out var _3))
		{
			UnityEngine.Debug.LogError("try get client rect failed");
			return false;
		}
		m_widthOffset = _2.GetWidth() - _3.GetWidth();
		m_heightOffset = _2.GetHeight() - _3.GetHeight();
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
		if (!Singleton<WinPlatWindow>.Instance.TryGetWindowRect(out var ))
		{
			return;
		}
		int left = .Left;
		int top = .Top;
		int num = .GetWidth();
		int num2 = .GetHeight();
		if (Singleton<WinPlatWindow>.Instance.TryGetClientRect(out ))
		{
			int width = .GetWidth();
			int designHeight = GetDesignHeight(width);
			int height = .GetHeight();
			if (designHeight > height)
			{
				num = GetDesignWidth(height) + m_widthOffset;
			}
			else if (designHeight < height)
			{
				num2 = designHeight + m_heightOffset;
			}
			Singleton<WinPlatWindow>.Instance.MoveResizeWin(left, top, num, num2);
		}
	}

	private void OnWindowMoveResize(WinPlatWindow.WindowsMoveResizeEventType _1)
	{
		try
		{
			switch (_1)
			{
			case WinPlatWindow.WindowsMoveResizeEventType.BeginMoveResize:
				Singleton<WinPlatWindow>.Instance.TryGetWindowRect(out m_beginResizeWinRect);
				Singleton<WinPlatWindow>.Instance.TryGetClientRect(out m_beginResizeClientRect);
				break;
			case WinPlatWindow.WindowsMoveResizeEventType.EndMoveResize:
			{
				Singleton<WinPlatWindow>.Instance.TryGetClientRect(out var _2);
				if (m_beginResizeClientRect != _2)
				{
					Singleton<WinPlatWindow>.Instance.TryGetWindowRect(out var _3);
					if (m_beginResizeClientRect.GetHeight() == _2.GetHeight())
					{
						int num = GetDesignHeight(_2.GetWidth()) + m_heightOffset;
						Singleton<WinPlatWindow>.Instance.MoveResizeWin(_3.Left, _3.Top, _3.GetWidth(), num);
					}
					else
					{
						int num2 = GetDesignWidth(_2.GetHeight()) + m_widthOffset;
						Singleton<WinPlatWindow>.Instance.MoveResizeWin(_3.Left, _3.Top, num2, _3.GetHeight());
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

	private int GetDesignWidth(int _1)
	{
		return (int)((float)_1 * m_designRatio);
	}

	private int GetDesignHeight(int _1)
	{
		return (int)((float)_1 / m_designRatio);
	}

	private void InitFullscreenMode()
	{
		if (Mathf.Abs(Singleton<WinPlatWindow>.Instance.GetDesktopResolutionRatio() / m_designRatio - 1f) < m_threshold4RealFullScreen)
		{
			m_doRealFullScreen = true;
		}
	}
}
