using System;
using LunarConsolePluginInternal;
using UnityEngine;

namespace LunarConsolePlugin;

public sealed class LunarConsole : MonoBehaviour
{
	[SerializeField]
	private LunarConsoleSettings m_settings = new LunarConsoleSettings();

	[Range(128f, 65536f)]
	[Tooltip("Logs will be trimmed to the capacity")]
	[SerializeField]
	private int m_capacity = 4096;

	[Range(128f, 65536f)]
	[Tooltip("How many logs will be trimmed when console overflows")]
	[SerializeField]
	private int m_trim = 512;

	[Tooltip("Gesture type to open the console")]
	[SerializeField]
	private Gesture m_gesture = Gesture.SwipeDown;

	[Tooltip("If checked - removes <color>, <b> and <i> rich text tags from the output (may cause performance overhead)")]
	[SerializeField]
	private bool m_removeRichTextTags;

	private static LunarConsole s_instance;

	private CRegistry m_registry;

	private bool m_variablesDirty;

	public static Action onConsoleOpened { get; set; }

	public static Action onConsoleClosed { get; set; }

	public static LunarConsole instance => s_instance;

	public CRegistry registry => m_registry;

	public static void Show()
	{
		Log.w("Can't show console: plugin is disabled");
	}

	public static void Hide()
	{
		Log.w("Can't hide console: plugin is disabled");
	}

	public static void Clear()
	{
		Log.w("Can't clear console: plugin is disabled");
	}

	public static void RegisterAction(string name, Action action)
	{
		Log.w("Can't register action: feature is not available in FREE version. Learn more about PRO version: https://goo.gl/TLInmD");
	}

	public static void UnregisterAction(Action action)
	{
	}

	public static void UnregisterAction(string name)
	{
	}

	public static void UnregisterAllActions(object target)
	{
	}

	public static void SetConsoleEnabled(bool enabled)
	{
	}

	public void MarkVariablesDirty()
	{
		m_variablesDirty = true;
	}
}
