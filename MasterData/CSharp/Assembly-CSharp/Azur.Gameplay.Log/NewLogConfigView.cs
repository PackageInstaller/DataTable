using System;
using System.Collections.Generic;
using Lens.Gameplay.Tools.RuntimeDebug;
using UnityEngine;

namespace Azur.Gameplay.Log;

public sealed class NewLogConfigView
{
	private readonly struct ModuleEntry
	{
		public readonly ELogModule module;

		public readonly string enumName;

		public readonly string displayName;

		public readonly string label;

		public ModuleEntry(ELogModule module)
		{
			this.module = module;
			enumName = module.ToString();
			displayName = LogConfig.GetLogModuleName(module) ?? string.Empty;
			label = enumName + "  " + displayName;
		}
	}

	private readonly struct ModuleOverrideRow(ELogModule module)
	{
		public readonly ELogModule module = module;

		public readonly string label = $"{module}  {LogConfig.GetLogModuleName(module)}";

		public readonly string levelPopupKey = $"NewLog.ModuleLevel.{(int)module}";
	}

	private const string GLOBAL_LEVEL_POPUP_KEY = "NewLog.GlobalLevel";

	private const string TARGET_LEVEL_POPUP_KEY = "NewLog.TargetLevel";

	private const string MODULE_SEARCH_FIELD_KEY = "NewLog.ModuleSearch";

	private const string ERROR_ONLY_MODE_REASON = "日志配置窗口";

	private const int MAX_SEARCH_RESULT_COUNT = 30;

	private static readonly ModuleEntry[] s_allModules = BuildAllModules();

	private ELogLevel m_globalLevel = ELogLevel.Info;

	private bool m_enableConsole = true;

	private bool m_enableFile = true;

	private bool m_enableCleanup = true;

	private bool m_errorOnlyMode;

	private bool m_disableCSharpLogging;

	private ELogModule m_targetModule;

	private ELogLevel m_targetLevel = ELogLevel.Info;

	private string m_targetModuleLabel = "（请通过搜索选择模块）";

	private string m_moduleSearch = string.Empty;

	private Vector2 m_moduleSearchScrollPos;

	private Vector2 m_moduleOverrideScrollPos;

	private string m_statusMessage = string.Empty;

	private Color m_statusMessageColor = Color.green;

	private bool m_searchResultsTruncated;

	private readonly Dictionary<ELogModule, ELogLevel> m_moduleOverrides = new Dictionary<ELogModule, ELogLevel>();

	private readonly List<ModuleEntry> m_searchResults = new List<ModuleEntry>(32);

	private readonly List<ModuleOverrideRow> m_overrideRows = new List<ModuleOverrideRow>(32);

	public ELogLevel globalLevel => m_globalLevel;

	public bool enableConsole => m_enableConsole;

	public bool enableFile => m_enableFile;

	public bool enableCleanup => m_enableCleanup;

	public void Draw(IDebugGui gui)
	{
		if (!string.IsNullOrEmpty(m_statusMessage))
		{
			gui.BeginVertical(box: true);
			gui.Label(m_statusMessage, bold: false, 0f, m_statusMessageColor);
			gui.EndVertical();
			gui.Space(6f);
		}
		gui.Label("日志核心状态", bold: true);
		DrawErrorOnlyModeStatus(gui);
		gui.Separator("高级设置");
		DrawAdvancedSettings(gui);
		gui.Separator("基础设置");
		DrawBaseSettings(gui);
		gui.Separator("模块设置");
		DrawModuleSettings(gui);
	}

	public void RefreshFromRuntime()
	{
		m_globalLevel = NewLogRuntime.GetGlobalLevel();
		m_enableConsole = NewLogRuntime.GetConsoleEnabled();
		m_enableFile = NewLogRuntime.GetFileEnabled();
		m_enableCleanup = NewLogRuntime.GetCleanupEnabled();
		RefreshAdvancedSettingsFromRuntime();
		m_moduleOverrides.Clear();
		List<NewLogModuleLevel> moduleLevelsSnapshot = NewLogRuntime.GetModuleLevelsSnapshot();
		for (int i = 0; i < moduleLevelsSnapshot.Count; i++)
		{
			NewLogModuleLevel newLogModuleLevel = moduleLevelsSnapshot.get_Item(i);
			if (newLogModuleLevel.module != ELogModule.None)
			{
				m_moduleOverrides.set_Item(newLogModuleLevel.module, newLogModuleLevel.minLevel);
			}
		}
		RebuildOverrideRows();
	}

	public void LoadSettings(ELogLevel globalLevel, bool enableConsole, bool enableFile, bool enableCleanup, IReadOnlyList<NewLogModuleLevel> moduleOverrides)
	{
		m_globalLevel = globalLevel;
		m_enableConsole = enableConsole;
		m_enableFile = enableFile;
		m_enableCleanup = enableCleanup;
		RefreshAdvancedSettingsFromRuntime();
		m_moduleOverrides.Clear();
		if (moduleOverrides != null)
		{
			for (int i = 0; i < moduleOverrides.Count; i++)
			{
				NewLogModuleLevel newLogModuleLevel = moduleOverrides.get_Item(i);
				if (newLogModuleLevel.module != ELogModule.None)
				{
					m_moduleOverrides.set_Item(newLogModuleLevel.module, newLogModuleLevel.minLevel);
				}
			}
		}
		RebuildOverrideRows();
	}

	public void ApplyRuntimeSettings()
	{
		NewLogRuntime.SetGlobalLevel(m_globalLevel);
		NewLogRuntime.SetConsoleEnabled(m_enableConsole);
		NewLogRuntime.SetFileEnabled(m_enableFile);
		NewLogRuntime.SetCleanupEnabled(m_enableCleanup);
		if (NewLogRuntime.GetErrorOnlyModeState().enabled != m_errorOnlyMode)
		{
			NewLogRuntime.SetErrorOnlyMode(m_errorOnlyMode, m_errorOnlyMode ? "日志配置窗口" : string.Empty);
		}
		NewLogRuntime.SetCSharpLoggingDisabled(m_disableCSharpLogging);
		RefreshAdvancedSettingsFromRuntime();
		NewLogRuntime.ResetModuleLevels();
		for (int i = 0; i < m_overrideRows.Count; i++)
		{
			ELogModule module = m_overrideRows.get_Item(i).module;
			NewLogRuntime.SetModuleLevel(module, m_moduleOverrides.get_Item(module));
		}
	}

	public void CopyModuleOverrides(List<NewLogModuleLevel> output)
	{
		if (output != null)
		{
			output.Clear();
			for (int i = 0; i < m_overrideRows.Count; i++)
			{
				ELogModule module = m_overrideRows.get_Item(i).module;
				output.Add(new NewLogModuleLevel(module, m_moduleOverrides.get_Item(module)));
			}
		}
	}

	public void ClearModuleOverrides()
	{
		m_moduleOverrides.Clear();
		m_overrideRows.Clear();
		ClearStatusMessage();
	}

	public void SetStatusMessage(string message, bool isError = false)
	{
		m_statusMessage = message ?? string.Empty;
		m_statusMessageColor = (isError ? Color.red : Color.green);
	}

	private void DrawErrorOnlyModeStatus(IDebugGui gui)
	{
		NewLogErrorOnlyModeState errorOnlyModeState = NewLogRuntime.GetErrorOnlyModeState();
		bool isCSharpLoggingDisabled = NewLogRuntime.isCSharpLoggingDisabled;
		gui.BeginVertical(box: true);
		DrawStatusRow(gui, "ErrorOnlyMode", errorOnlyModeState.enabled ? "开启" : "关闭", errorOnlyModeState.enabled ? new Color?(Color.red) : ((Color?)null));
		if (errorOnlyModeState.enabled)
		{
			DrawStatusRow(gui, "原因", FormatReason(errorOnlyModeState.reason));
		}
		DrawStatusRow(gui, "手动禁用C#日志", isCSharpLoggingDisabled ? "开启" : "关闭", isCSharpLoggingDisabled ? new Color?(Color.red) : ((Color?)null));
		DrawStatusRow(gui, "Unity Filter", Debug.unityLogger.filterLogType.ToString());
		DrawStatusRow(gui, "Unity LogEnabled", Debug.unityLogger.logEnabled.ToString());
		if (errorOnlyModeState.enabled)
		{
			gui.Space(4f);
			gui.Label("[提示] 当前配置仍可编辑，但在 ErrorOnlyMode 开启期间不会生效。", bold: false, 0f, Color.green);
		}
		if (!Debug.unityLogger.logEnabled)
		{
			gui.Space(4f);
			gui.Label(isCSharpLoggingDisabled ? "[提示] C#日志已由高级设置临时禁用。" : "[错误] Debug.unityLogger.logEnabled 被关闭，日志可能全部失效。", bold: false, 0f, isCSharpLoggingDisabled ? Color.green : Color.red);
		}
		gui.EndVertical();
	}

	private void DrawAdvancedSettings(IDebugGui gui)
	{
		bool enabled = GUI.enabled;
		try
		{
			GUI.enabled = enabled && Application.isPlaying;
			m_errorOnlyMode = gui.Toggle(m_errorOnlyMode, "ErrorOnlyMode");
			m_disableCSharpLogging = gui.Toggle(m_disableCSharpLogging, "禁用所有C#日志(包括异常)");
		}
		finally
		{
			GUI.enabled = enabled;
		}
		gui.Label(Application.isPlaying ? "点击应用后生效，仅作用于本次运行" : "仅在运行时可修改", bold: false, 0f, Color.green);
	}

	private void DrawBaseSettings(IDebugGui gui)
	{
		gui.BeginHorizontal();
		gui.Label("全局过滤最小级别", bold: false, 180f);
		ELogLevel eLogLevel = gui.EnumPopup("NewLog.GlobalLevel", m_globalLevel, 200f);
		if (eLogLevel != m_globalLevel)
		{
			m_globalLevel = eLogLevel;
			ClearStatusMessage();
		}
		gui.EndHorizontal();
		bool flag = gui.Toggle(m_enableConsole, "控制台输出");
		bool flag2 = gui.Toggle(m_enableFile, "文件输出");
		bool flag3 = gui.Toggle(m_enableCleanup, "日志文件清理（保留10个）");
		if (flag != m_enableConsole || flag2 != m_enableFile || flag3 != m_enableCleanup)
		{
			m_enableConsole = flag;
			m_enableFile = flag2;
			m_enableCleanup = flag3;
			ClearStatusMessage();
		}
	}

	private void DrawModuleSettings(IDebugGui gui)
	{
		gui.BeginHorizontal();
		gui.Label("当前模块", bold: false, 80f);
		gui.Label(m_targetModuleLabel, bold: false, 230f);
		gui.Label("等级", bold: false, 40f);
		ELogLevel eLogLevel = gui.EnumPopup("NewLog.TargetLevel", m_targetLevel, 140f);
		if (eLogLevel != m_targetLevel)
		{
			m_targetLevel = eLogLevel;
			ClearStatusMessage();
		}
		if (gui.Button("添加/更新覆盖", 110f) && m_targetModule != ELogModule.None)
		{
			bool flag = !m_moduleOverrides.ContainsKey(m_targetModule);
			m_moduleOverrides.set_Item(m_targetModule, m_targetLevel);
			if (flag)
			{
				RebuildOverrideRows();
			}
			ClearStatusMessage();
		}
		gui.EndHorizontal();
		gui.BeginHorizontal();
		gui.Label("搜索模块", bold: false, 80f);
		string text = gui.SearchField("NewLog.ModuleSearch", m_moduleSearch);
		gui.EndHorizontal();
		if (!string.Equals(text, m_moduleSearch, StringComparison.Ordinal))
		{
			m_moduleSearch = text;
			RebuildSearchResults();
			ClearStatusMessage();
		}
		DrawSearchResults(gui);
		gui.Space(6f);
		gui.Label("模块覆盖列表（点击 X 移除）", bold: true);
		DrawModuleOverrideList(gui);
	}

	private void DrawSearchResults(IDebugGui gui)
	{
		if (string.IsNullOrWhiteSpace(m_moduleSearch))
		{
			return;
		}
		m_moduleSearchScrollPos = gui.BeginScrollView(m_moduleSearchScrollPos, 110f);
		if (m_searchResults.Count == 0)
		{
			gui.Label("没有匹配模块。");
		}
		else
		{
			for (int i = 0; i < m_searchResults.Count; i++)
			{
				ModuleEntry moduleEntry = m_searchResults.get_Item(i);
				if (gui.Button(moduleEntry.label))
				{
					m_targetModule = moduleEntry.module;
					m_targetModuleLabel = moduleEntry.label;
					ClearStatusMessage();
				}
			}
			if (m_searchResultsTruncated)
			{
				gui.Label($"结果过多，仅显示前 {30} 项，请继续输入缩小范围。", bold: false, 0f, Color.green);
			}
		}
		gui.EndScrollView();
	}

	private void DrawModuleOverrideList(IDebugGui gui)
	{
		m_moduleOverrideScrollPos = gui.BeginScrollView(m_moduleOverrideScrollPos, 150f);
		if (m_overrideRows.Count == 0)
		{
			gui.Label("（无覆盖）");
			gui.EndScrollView();
			return;
		}
		ELogModule eLogModule = ELogModule.None;
		for (int i = 0; i < m_overrideRows.Count; i++)
		{
			ModuleOverrideRow moduleOverrideRow = m_overrideRows.get_Item(i);
			gui.BeginHorizontal();
			gui.Label(moduleOverrideRow.label, bold: false, 360f);
			ELogLevel eLogLevel = m_moduleOverrides.get_Item(moduleOverrideRow.module);
			ELogLevel eLogLevel2 = gui.EnumPopup(moduleOverrideRow.levelPopupKey, eLogLevel, 160f);
			if (eLogLevel2 != eLogLevel)
			{
				m_moduleOverrides.set_Item(moduleOverrideRow.module, eLogLevel2);
				ClearStatusMessage();
			}
			if (gui.Button("X", 24f))
			{
				eLogModule = moduleOverrideRow.module;
			}
			gui.EndHorizontal();
		}
		gui.EndScrollView();
		if (eLogModule != ELogModule.None)
		{
			m_moduleOverrides.Remove(eLogModule);
			RebuildOverrideRows();
			ClearStatusMessage();
		}
	}

	private void RebuildSearchResults()
	{
		m_searchResults.Clear();
		m_searchResultsTruncated = false;
		if (string.IsNullOrWhiteSpace(m_moduleSearch))
		{
			return;
		}
		string value = m_moduleSearch.Trim();
		for (int i = 0; i < s_allModules.Length; i++)
		{
			ModuleEntry item = s_allModules[i];
			if (item.enumName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0 || item.displayName.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (m_searchResults.Count >= 30)
				{
					m_searchResultsTruncated = true;
					break;
				}
				m_searchResults.Add(item);
			}
		}
	}

	private void RebuildOverrideRows()
	{
		m_overrideRows.Clear();
		foreach (KeyValuePair<ELogModule, ELogLevel> moduleOverride in m_moduleOverrides)
		{
			m_overrideRows.Add(new ModuleOverrideRow(moduleOverride.Key));
		}
		m_overrideRows.Sort(CompareOverrideRows);
	}

	private static int CompareOverrideRows(ModuleOverrideRow a, ModuleOverrideRow b)
	{
		int module = (int)a.module;
		return module.CompareTo((int)b.module);
	}

	private static ModuleEntry[] BuildAllModules()
	{
		List<ModuleEntry> list = new List<ModuleEntry>(128);
		foreach (ELogModule value in Enum.GetValues(typeof(ELogModule)))
		{
			if (value != ELogModule.None)
			{
				list.Add(new ModuleEntry(value));
			}
		}
		list.Sort((ModuleEntry a, ModuleEntry b) =>
		{
			int module = (int)a.module;
			return module.CompareTo((int)b.module);
		});
		return list.ToArray();
	}

	private static void DrawStatusRow(IDebugGui gui, string label, string value, Color? valueColor = null)
	{
		gui.BeginHorizontal();
		gui.Label(label, bold: false, 220f);
		gui.Label(value ?? string.Empty, bold: false, 0f, valueColor);
		gui.EndHorizontal();
	}

	private static string FormatReason(string reason)
	{
		if (!string.IsNullOrEmpty(reason))
		{
			return reason;
		}
		return "无";
	}

	private void RefreshAdvancedSettingsFromRuntime()
	{
		m_errorOnlyMode = NewLogRuntime.GetErrorOnlyModeState().enabled;
		m_disableCSharpLogging = NewLogRuntime.isCSharpLoggingDisabled;
	}

	private void ClearStatusMessage()
	{
		m_statusMessage = string.Empty;
	}
}
