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

	public delegate bool EnumWindowsProc(IntPtr p1, IntPtr p2);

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

		public static implicit operator Vector2(Point p1)
		{
			return new Vector2(p1.X, p1.Y);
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

		public override bool Equals(object p1)
		{
			if (p1 is Rect)
			{
				return Equals((Rect)p1);
			}
			return false;
		}

		public bool Equals(Rect p1)
		{
			if (Top == p1.Top && Bottom == p1.Bottom && Right == p1.Right)
			{
				return Left == p1.Left;
			}
			return false;
		}

		public static bool operator ==(Rect p1, Rect p2)
		{
			return p1.Equals(p2);
		}

		public static bool operator !=(Rect p1, Rect p2)
		{
			return !p1.Equals(p2);
		}

		public override string ToString()
		{
			return $"left:{Left} top:{Top} right:{Right} bot:{Bottom} width:{Right - Left} height:{Bottom - Top}";
		}
	}

	public delegate IntPtr WndProcDelegate(IntPtr p1, uint p2, IntPtr p3, IntPtr p4);

	public delegate void WinEventDelegate(IntPtr p1, uint p2, IntPtr p3, int p4, int p5, uint p6, uint p7);

	public class WinEventConstants
	{
		public const int EVENT_SYSTEM_MOVESIZESTART = 10;

		public const int EVENT_SYSTEM_MOVESIZEEND = 11;
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern int MessageBox(IntPtr p1, string p2, string p3, uint p4);

	[DllImport("user32.dll")]
	public static extern IntPtr SetWinEventHook(uint p1, uint p2, IntPtr p3, WinEventDelegate p4, uint p5, uint p6, uint p7);

	[DllImport("user32.dll")]
	public static extern bool UnhookWinEvent(IntPtr p1);

	[DllImport("user32.dll")]
	public static extern IntPtr SetWindowLongPtr(IntPtr p1, int p2, IntPtr p3);

	[DllImport("user32.dll")]
	public static extern IntPtr CallWindowProc(IntPtr p1, IntPtr p2, uint p3, IntPtr p4, IntPtr p5);

	[DllImport("user32.dll")]
	public static extern bool GetCursorPos(out Point p1);

	[DllImport("user32.dll")]
	public static extern int GetSystemMetrics(SystemMetric p1);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	public static extern int GetClassName(IntPtr p1, StringBuilder p2, int p3);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool EnumThreadWindows(uint p1, EnumWindowsProc p2, IntPtr p3);

	[DllImport("User32.dll")]
	public static extern bool MoveWindow(IntPtr p1, int p2, int p3, int p4, int p5, bool p6);

	[DllImport("user32.dll")]
	private static extern bool SetWindowPos(IntPtr p1, int p2, int p3, int p4, int p5, int p6, int p7);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetWindowRect(IntPtr p1, out Rect p2);

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	public static extern bool GetClientRect(IntPtr p1, out Rect p2);

	[DllImport("kernel32.dll")]
	public static extern uint GetCurrentThreadId();

	[DllImport("dwmapi.dll")]
	public static extern int DwmGetWindowAttribute(IntPtr p1, int p2, out Rect p3, int p4);
}
