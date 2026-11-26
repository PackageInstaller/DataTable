using UnityEngine;

namespace AzurEngine.Streamix.Debug;

public sealed class StreamixControlPanel : IStreamixDebugPanel
{
	private static readonly string[] s_LogLevelLabels = new string[5] { "Debug", "Info", "Warning", "Error", "None" };

	private static readonly IStreamixLogger sLog = StreamixLogger.Register("ControlPanel");

	private readonly StreamixDebugWindowHelper m_Window = new StreamixDebugWindowHelper(StreamixDebugWindowHelper.MakeCascaded(0, 360f, 420f));

	private StreamixManager m_Manager;

	private bool m_ShadowFoldout;

	public string PanelId => "control";

	public string DisplayName => "Control";

	public bool Visible
	{
		get
		{
			return m_Window.Visible;
		}
		set
		{
			m_Window.Visible = value;
		}
	}

	public void Bind(StreamixManager manager)
	{
		m_Manager = manager;
	}

	public void ResetLayout()
	{
		m_Window.ResetLayout(StreamixDebugWindowHelper.MakeCascaded(0, 360f, 420f));
	}

	public void CollectData()
	{
	}

	public void DrawPanel()
	{
		if (m_Manager != null)
		{
			m_Window.DrawWindow(22352, "Control", DrawContent);
		}
	}

	private void DrawContent(int _)
	{
		m_Window.BeginScroll();
		GUILayout.Space(4f);
		DrawPipeline();
		GUILayout.Space(8f);
		DrawDebugDraws();
		GUILayout.Space(8f);
		DrawLogEmit();
		GUILayout.Space(8f);
		DrawShadowOrtho();
		GUILayout.Space(4f);
		m_Window.EndScrollAndDrag();
	}

	private void DrawPipeline()
	{
		GUILayout.Label("<b>Pipeline</b>", StreamixDebugStyles.Header);
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		bool flag = m_Manager.IsDisabled();
		bool flag2 = GUILayout.Toggle(flag, " Disable");
		if (flag2 != flag)
		{
			m_Manager.SetDisabled(flag2);
		}
		bool enableJob = m_Manager.GetEnableJob();
		bool flag3 = GUILayout.Toggle(enableJob, " Enable Job");
		if (flag3 != enableJob)
		{
			m_Manager.SetEnableJob(flag3);
		}
		bool enableCulling = m_Manager.GetEnableCulling();
		bool flag4 = GUILayout.Toggle(enableCulling, " Enable Culling");
		if (flag4 != enableCulling)
		{
			m_Manager.SetEnableCulling(flag4);
		}
		bool hizEnabled = m_Manager.GetHizEnabled();
		bool flag5 = GUILayout.Toggle(hizEnabled, " Enable HiZ");
		if (flag5 != hizEnabled)
		{
			m_Manager.SetHizEnabled(flag5);
		}
		GUILayout.EndVertical();
	}

	private void DrawDebugDraws()
	{
		GUILayout.Label("<b>Debug Draws</b>", StreamixDebugStyles.Header);
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		GUILayout.Label("  <i>Editor only</i>", StreamixDebugStyles.Label);
		GUILayout.EndVertical();
	}

	private void DrawLogEmit()
	{
		GUILayout.Label("<b>Log Emit</b>", StreamixDebugStyles.Header);
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		int level = (int)StreamixLogger.Level;
		int num = GUILayout.SelectionGrid(level, s_LogLevelLabels, 5, StreamixDebugStyles.ToolbarButton);
		if (num != level && num >= 0 && num < s_LogLevelLabels.Length)
		{
			sLog.Warn("Log level from {0}:{1} changed to {2}:{3}", StreamixLogger.Level, level, (StreamixLogLevel)num, num);
			StreamixLogger.Level = (StreamixLogLevel)num;
		}
		GUILayout.EndVertical();
	}

	private void DrawShadowOrtho()
	{
		string text = (m_ShadowFoldout ? "▼ Shadow Ortho (Advanced)" : "▶ Shadow Ortho (Advanced)");
		m_ShadowFoldout = GUILayout.Toggle(m_ShadowFoldout, text, StreamixDebugStyles.Header);
		if (m_ShadowFoldout)
		{
			GUILayout.BeginVertical(StreamixDebugStyles.Box);
			GUILayout.BeginHorizontal();
			GUILayout.Label($"{m_Manager.ShadowOrthoSize}", StreamixDebugStyles.Label, GUILayout.Width(36f));
			int num = (int)GUILayout.HorizontalSlider(m_Manager.ShadowOrthoSize, 0f, 200f);
			if (num != m_Manager.ShadowOrthoSize)
			{
				m_Manager.ShadowOrthoSize = num;
			}
			GUILayout.EndHorizontal();
			GUILayout.EndVertical();
		}
	}
}
