using System;
using System.Runtime.InteropServices;
using System.Text;
using AOT;
using UnityEngine;

namespace BlackJack.ProjectU.WinPlatform;

public class WinPlatWindow : Singleton<WinPlatWindow>
{
	public enum WindowsMoveResizeEventType
	{
		BeginMoveResize,
		EndMoveResize
	}

	public enum WinProcEventType
	{

	}

	private static IntPtr m_oldWinProcHandle = IntPtr.Zero;

	private static IntPtr m_newWinProcHandle = IntPtr.Zero;

	private static WinLibsWrapper.WndProcDelegate m_winProcCallback;

	private IntPtr m_moveResizeHookHandle = IntPtr.Zero;

	private WinLibsWrapper.WinEventDelegate m_winEventCallback;

	private const string UnityWindowClassName = "UnityWndClass";

	private static IntPtr m_windowHandle = IntPtr.Zero;

	public IntPtr WindowHandle => m_windowHandle;

	public static event Action EventOnCloseWindow;

	public static event Action EventOnPostMaxWindow;

	public static event Action EventOnPostRestoreWindow;

	public static event Action<WindowsMoveResizeEventType> EventOnMoveResizeWindow;

	public bool IsInitOk()
	{
		return m_windowHandle != IntPtr.Zero;
	}

	public bool HookWinMoveResize()
	{
		if (m_moveResizeHookHandle != IntPtr.Zero)
		{
			Debug.LogError("WinLibsWrapper.SetWinEventHook HookWinMoveResize already hooked!!");
			return false;
		}
		m_winEventCallback = WinEventCallback;
		m_moveResizeHookHandle = WinLibsWrapper.SetWinEventHook(10u, 11u, IntPtr.Zero, m_winEventCallback, 0u, 0u, 0u);
		if (m_moveResizeHookHandle == IntPtr.Zero)
		{
			Debug.LogError("WinLibsWrapper.SetWinEventHook HookWinMoveResize failed!");
			return false;
		}
		return true;
	}

	public bool UnhookWinMoveResize()
	{
		if (m_moveResizeHookHandle == IntPtr.Zero)
		{
			return true;
		}
		if (WinLibsWrapper.UnhookWinEvent(m_moveResizeHookHandle))
		{
			m_moveResizeHookHandle = IntPtr.Zero;
			m_winEventCallback = null;
			EventOnMoveResizeWindow = null;
			return true;
		}
		return false;
	}

	public bool ShowMsgBox(string _1, string _1)
	{
		if (WinLibsWrapper.MessageBox(m_windowHandle, _1, _1, 1u) == 2)
		{
			return false;
		}
		return true;
	}

	public bool HookWinProc()
	{
		if (m_oldWinProcHandle != IntPtr.Zero)
		{
			return true;
		}
		m_winProcCallback = WinProc;
		m_newWinProcHandle = Marshal.GetFunctionPointerForDelegate(m_winProcCallback);
		m_oldWinProcHandle = WinLibsWrapper.SetWindowLongPtr(m_windowHandle, -4, m_newWinProcHandle);
		return m_oldWinProcHandle != IntPtr.Zero;
	}

	public static bool UnhookWinProc()
	{
		if (m_oldWinProcHandle == IntPtr.Zero)
		{
			return true;
		}
		if (WinLibsWrapper.SetWindowLongPtr(m_windowHandle, -4, m_oldWinProcHandle) == IntPtr.Zero)
		{
			return false;
		}
		m_oldWinProcHandle = IntPtr.Zero;
		m_newWinProcHandle = IntPtr.Zero;
		m_winProcCallback = null;
		return true;
	}

	public bool MoveResizeWin(int _1, int _1, int _1, int _1)
	{
		return WinLibsWrapper.MoveWindow(m_windowHandle, _1, _1, _1, _1, _1: true);
	}

	public bool TryGetWindowRect(out WinLibsWrapper.Rect _1)
	{
		if (WinLibsWrapper.GetWindowRect(m_windowHandle, out _1))
		{
			return true;
		}
		return false;
	}

	public bool TryGetClientRect(out WinLibsWrapper.Rect _1)
	{
		if (WinLibsWrapper.GetClientRect(m_windowHandle, out _1))
		{
			return true;
		}
		return false;
	}

	public float GetDesktopResolutionRatio()
	{
		Vector2Int desktopResolution = GetDesktopResolution();
		if (desktopResolution.y == 0)
		{
			return 0f;
		}
		return (float)desktopResolution.x / (float)desktopResolution.y;
	}

	public Vector2Int GetDesktopResolution()
	{
		Vector2Int zero = Vector2Int.zero;
		zero.x = WinLibsWrapper.GetSystemMetrics(WinLibsWrapper.SystemMetric.SM_CXSCREEN);
		zero.y = WinLibsWrapper.GetSystemMetrics(WinLibsWrapper.SystemMetric.SM_CYSCREEN);
		return zero;
	}

	private Vector2Int GetWindowBorder()
	{
		Vector2Int zero = Vector2Int.zero;
		zero.x = WinLibsWrapper.GetSystemMetrics(WinLibsWrapper.SystemMetric.SM_CXBORDER);
		zero.y = WinLibsWrapper.GetSystemMetrics(WinLibsWrapper.SystemMetric.SM_CYBORDER);
		return zero;
	}

	public WinLibsWrapper.Rect GetWindowRectEx()
	{
		int num = Marshal.SizeOf(typeof(Rect));
		WinLibsWrapper.DwmGetWindowAttribute(m_windowHandle, 9, out var , num);
		return ;
	}

	public override string ToString()
	{
		return string.Empty;
	}

	protected override void Init()
	{
		InitCurrentWindowHandle();
		if (m_windowHandle == IntPtr.Zero)
		{
			Debug.LogError("cannot find window handle");
		}
	}

	protected override void UnInit()
	{
		UnhookWinMoveResize();
		UnhookWinProc();
	}

	[MonoPInvokeCallback(typeof(WinLibsWrapper.WndProcDelegate))]
	private static IntPtr WinProc(IntPtr _1, uint _1, IntPtr _1, IntPtr _1)
	{
		IntPtr zero = IntPtr.Zero;
		int num = 0;
		if (_1 == 274)
		{
			num = _1.ToInt32() & 0xFFF0;
			if (num == 61536)
			{
				if (EventOnCloseWindow != null)
				{
					EventOnCloseWindow();
					return zero;
				}
				UnhookWinProc();
				Application.Quit();
				return zero;
			}
		}
		zero = WinLibsWrapper.CallWindowProc(m_oldWinProcHandle, _1, _1, _1, _1);
		if (_1 == 274)
		{
			switch (num)
			{
			case 61488:
				if (EventOnPostMaxWindow != null)
				{
					EventOnPostMaxWindow();
				}
				break;
			case 61728:
				if (EventOnPostRestoreWindow != null)
				{
					EventOnPostRestoreWindow();
				}
				break;
			}
		}
		return zero;
	}

	[MonoPInvokeCallback(typeof(WinLibsWrapper.WinEventDelegate))]
	private static void WinEventCallback(IntPtr _1, uint _1, IntPtr _1, int _1, int _1, uint _1, uint _1)
	{
		switch (_1)
		{
		case 10u:
			if (EventOnMoveResizeWindow != null)
			{
				EventOnMoveResizeWindow(WindowsMoveResizeEventType.BeginMoveResize);
			}
			break;
		case 11u:
			if (EventOnMoveResizeWindow != null)
			{
				EventOnMoveResizeWindow(WindowsMoveResizeEventType.EndMoveResize);
			}
			break;
		}
	}

	private static void InitCurrentWindowHandle()
	{
		WinLibsWrapper.EnumThreadWindows(WinLibsWrapper.GetCurrentThreadId(), EnumProc, IntPtr.Zero);
	}

	[MonoPInvokeCallback(typeof(WinLibsWrapper.EnumWindowsProc))]
	private static bool EnumProc(IntPtr _1, IntPtr _1)
	{
		StringBuilder stringBuilder = new StringBuilder("UnityWndClass".Length + 1);
		WinLibsWrapper.GetClassName(_1, stringBuilder, stringBuilder.Capacity);
		if (stringBuilder.ToString() == "UnityWndClass")
		{
			m_windowHandle = _1;
			return false;
		}
		return true;
	}
}
