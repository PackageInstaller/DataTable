using System;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

namespace BlackJack.ProjectU.WinPlatform;

public class WinLibsWrapper
{
	public enum DwmWindowAttribute : uint
	{
		DWMWA_EXTENDED_FRAME_BOUNDS = 9u
	}

	public delegate bool EnumWindowsProc(IntPtr _1, IntPtr _1);

	public enum SystemMetric
	{
		SM_CXBORDER = 5,
		SM_CYBORDER = 6,
		SM_CXSCREEN = 0,
		SM_CYSCREEN = 1
	}

	public struct Point
	{
		public int X;

		public int Y;

		public static implicit operator Vector2(Point _1)
		{
			return new Vector2(_1.X, _1.Y);
		}

		public override string ToString()
		{
			return $"x:{X} y:{Y}";
		}
	}

	public struct Rect
	{
		public int Left;

		public int Top;

		public int Right;

		public int Bottom;

		public int GetWidth()
		{
			return Right - Left;
		}

		public int GetHeight()
		{
			return Bottom - Top;
		}

		public override bool Equals(object _1)
		{
			if (_1 is Rect)
			{
				return Equals((Rect)_1);
			}
			return false;
		}

		public bool Equals(Rect _1)
		{
			if (Top == _1.Top && Bottom == _1.Bottom && Right == _1.Right)
			{
				return Left == _1.Left;
			}
			return false;
		}

		public static bool operator ==(Rect _1, Rect _1)
		{
			return _1.Equals(_1);
		}

		public static bool operator !=(Rect _1, Rect _1)
		{
			return !_1.Equals(_1);
		}

		public override string ToString()
		{
			return $"left:{Left} top:{Top} right:{Right} bot:{Bottom} width:{Right - Left} height:{Bottom - Top}";
		}
	}

	public delegate IntPtr WndProcDelegate(IntPtr _1, uint _1, IntPtr _1, IntPtr _1);

	public delegate void WinEventDelegate(IntPtr _1, uint _1, IntPtr _1, int _1, int _1, uint _1, uint _1);

	public class WinEventConstants
	{
		public const int EVENT_SYSTEM_MOVESIZESTART = 10;

		public const int EVENT_SYSTEM_MOVESIZEEND = 11;
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern int MessageBox(IntPtr _1, string _1, string _1, uint _1);

	[DllImport("user32.dll")]
	public static extern IntPtr SetWinEventHook(uint _1, uint _1, IntPtr _1, WinEventDelegate _1, uint _1, uint _1, uint _1);

	[DllImport("user32.dll")]
	public static extern bool UnhookWinEvent(IntPtr _1);

	[DllImport("user32.dll")]
	public static extern IntPtr SetWindowLongPtr(IntPtr _1, int _1, IntPtr _1);

	[DllImport("user32.dll")]
	public static extern IntPtr CallWindowProc(IntPtr _1, IntPtr _1, uint _1, IntPtr _1, IntPtr _1);

	[DllImport("user32.dll")]
	public static extern bool GetCursorPos(out Point _1);

	[DllImport("user32.dll")]
	public static extern int GetSystemMetrics(SystemMetric _1);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern int GetClassName(IntPtr _1, StringBuilder _1, int _1);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool EnumThreadWindows(uint _1, EnumWindowsProc _1, IntPtr _1);

	[DllImport("User32.dll")]
	public static extern bool MoveWindow(IntPtr _1, int _1, int _1, int _1, int _1, bool _1);

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(IntPtr _1, int _1, int _1, int _1, int _1, int _1, int _1);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetWindowRect(IntPtr _1, out Rect _1);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetClientRect(IntPtr _1, out Rect _1);

	[DllImport("kernel32.dll")]
	public static extern uint GetCurrentThreadId();

	[DllImport("dwmapi.dll")]
	public static extern int DwmGetWindowAttribute(IntPtr _1, int _1, out Rect _1, int _1);
}
