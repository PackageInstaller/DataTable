using System;
using System.Collections.Generic;
using UnityEngine;

namespace AzurEngine.Streamix.Debug;

public sealed class StreamixDebugHubCore
{
	private readonly struct PanelEntry(IStreamixDebugPanel panel, StreamixPanelGroup group, int order)
	{
		public readonly IStreamixDebugPanel Panel = panel;

		public readonly StreamixPanelGroup Group = group;

		public readonly int Order = order;
	}

	private static readonly Rect s_DefaultRect = new Rect(10f, 10f, 460f, 480f);

	private static readonly (StreamixPanelGroup Group, string Title)[] s_GroupOrder = new (StreamixPanelGroup, string)[4]
	{
		(StreamixPanelGroup.Control, "Control"),
		(StreamixPanelGroup.Develop, "Develop"),
		(StreamixPanelGroup.Pipeline, "Pipeline"),
		(StreamixPanelGroup.Advanced, "Advanced")
	};

	private readonly List<PanelEntry> m_PanelEntries = new List<PanelEntry>(16);

	private readonly Dictionary<string, IStreamixDebugPanel> m_PanelById = new Dictionary<string, IStreamixDebugPanel>();

	private readonly bool[] m_GroupExpanded = new bool[4] { true, true, true, false };

	private readonly StreamixDebugWindowHelper m_Window = new StreamixDebugWindowHelper(s_DefaultRect);

	private Vector2 m_Scroll;

	private StreamixStatusSnapshot m_Status;

	private CollectStatusDelegate m_CollectDelegate;

	private int m_LastStatusFrame = -1;

	private StreamixManager m_Manager;

	private Action m_ResetLayouts;

	public bool Visible { get; set; } = true;

	public int PanelCount => m_PanelEntries.Count;

	public void Bind(StreamixManager manager, CollectStatusDelegate collectDelegate, Action resetLayouts = null)
	{
		m_Manager = manager;
		m_CollectDelegate = collectDelegate;
		m_ResetLayouts = resetLayouts;
	}

	public void RegisterPanel(IStreamixDebugPanel panel, StreamixPanelGroup group = StreamixPanelGroup.Advanced, int order = 100)
	{
		if (panel == null || string.IsNullOrEmpty(panel.PanelId) || m_PanelById.ContainsKey(panel.PanelId))
		{
			return;
		}
		m_PanelById.Add(panel.PanelId, panel);
		m_PanelEntries.Add(new PanelEntry(panel, group, order));
		m_PanelEntries.Sort((PanelEntry a, PanelEntry b) =>
		{
			int num = a.Group.CompareTo(b.Group);
			if (num == 0)
			{
				int order2 = a.Order;
				return order2.CompareTo(b.Order);
			}
			return num;
		});
	}

	public void ClearPanels()
	{
		m_PanelEntries.Clear();
		m_PanelById.Clear();
	}

	public bool TryGetPanel(string panelId, out IStreamixDebugPanel panel)
	{
		return m_PanelById.TryGetValue(panelId, out panel);
	}

	public void SetPanelVisible(string panelId, bool visible)
	{
		if (m_PanelById.TryGetValue(panelId, out var value))
		{
			value.Visible = visible;
		}
	}

	public void CloseAllTools(string keepPanelId = null)
	{
		for (int i = 0; i < m_PanelEntries.Count; i++)
		{
			IStreamixDebugPanel panel = m_PanelEntries.get_Item(i).Panel;
			if (string.IsNullOrEmpty(keepPanelId) || !(panel.PanelId == keepPanelId))
			{
				panel.Visible = false;
			}
		}
	}

	public void ResetLayout()
	{
		m_Window.ResetLayout(s_DefaultRect);
		m_Scroll = Vector2.zero;
		m_ResetLayouts?.Invoke();
	}

	public void Shutdown()
	{
		ClearPanels();
		Visible = false;
		m_Window.Visible = false;
		m_Manager = null;
		m_CollectDelegate = null;
		m_ResetLayouts = null;
	}

	public void Draw()
	{
		if (!Visible || m_Manager == null)
		{
			return;
		}
		RefreshStatus();
		for (int i = 0; i < m_PanelEntries.Count; i++)
		{
			IStreamixDebugPanel panel = m_PanelEntries.get_Item(i).Panel;
			if (panel.Visible)
			{
				panel.CollectData();
			}
		}
		m_Window.Visible = true;
		m_Window.DrawWindow(22368, "Streamix Debug Hub", DrawHubWindow);
		for (int j = 0; j < m_PanelEntries.Count; j++)
		{
			m_PanelEntries.get_Item(j).Panel.DrawPanel();
		}
	}

	private void RefreshStatus()
	{
		int frameCount = Time.frameCount;
		if (m_LastStatusFrame != frameCount)
		{
			m_LastStatusFrame = frameCount;
			if (m_CollectDelegate != null)
			{
				m_CollectDelegate(ref m_Status);
			}
		}
	}

	private void DrawHubWindow(int _)
	{
		GUILayout.Space(4f);
		m_Scroll = GUILayout.BeginScrollView(m_Scroll, false, false, GUIStyle.none, GUI.skin.verticalScrollbar);
		DrawStatusBox();
		GUILayout.Space(8f);
		for (int i = 0; i < s_GroupOrder.Length; i++)
		{
			DrawGroupFoldout(s_GroupOrder[i].Group, s_GroupOrder[i].Title, i);
		}
		GUILayout.Space(8f);
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Close All Tools", StreamixDebugStyles.ToolbarButton))
		{
			CloseAllTools();
		}
		if (GUILayout.Button("Reset Layout", StreamixDebugStyles.ToolbarButton))
		{
			ResetLayout();
		}
		GUILayout.EndHorizontal();
		GUILayout.EndScrollView();
		GUILayout.Space(4f);
		GUI.DragWindow();
	}

	private void DrawStatusBox()
	{
		StreamixStatusSnapshot status = m_Status;
		string text = ((status.CapUsagePct > 80f) ? ColorUtility.ToHtmlStringRGB(StreamixDebugStyles.Error) : ColorUtility.ToHtmlStringRGB(StreamixDebugStyles.Success));
		GUIStyle statusLine = StreamixDebugStyles.StatusLine;
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		GUILayout.Label($"Frame:{status.Frame} | FPS:{status.Fps:F0} | DC:{status.DrawCalls}", statusLine);
		GUILayout.Label($"Arch:{status.Arch} | Inst:{status.Inst} | Entry:{status.Entry} | Cap:<color=#{text}>{status.CapUsagePct:F0}%</color> ({status.Inst}/{status.InstCapacity})", statusLine);
		GUILayout.Label($"Init:{m_Manager?.IsInitialized()} | Disabled:{m_Manager?.IsDisabled()} | Disposed:{m_Manager?.IsDisposed()}", statusLine);
		if (status.HasTracePos)
		{
			Vector3 tracePosition = status.TracePosition;
			GUILayout.Label($"Trace:({tracePosition.x:F1}, {tracePosition.y:F1}, {tracePosition.z:F1}) | src:{status.TraceSource}", statusLine);
		}
		else
		{
			GUILayout.Label("Trace:<i>none</i>", statusLine);
		}
		GUILayout.Label("Light:" + (status.MainLightName ?? "None"), statusLine);
		GUILayout.EndVertical();
	}

	private void DrawGroupFoldout(StreamixPanelGroup group, string title, int foldIndex)
	{
		bool flag = false;
		for (int i = 0; i < m_PanelEntries.Count; i++)
		{
			if (m_PanelEntries.get_Item(i).Group == group)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return;
		}
		bool flag2 = m_GroupExpanded[foldIndex];
		string text = (flag2 ? ("▼ " + title) : ("▶ " + title));
		m_GroupExpanded[foldIndex] = GUILayout.Toggle(flag2, text, StreamixDebugStyles.Header);
		if (!m_GroupExpanded[foldIndex])
		{
			return;
		}
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		for (int j = 0; j < m_PanelEntries.Count; j++)
		{
			PanelEntry panelEntry = m_PanelEntries.get_Item(j);
			if (panelEntry.Group == group)
			{
				IStreamixDebugPanel panel = panelEntry.Panel;
				bool visible = panel.Visible;
				bool flag3 = GUILayout.Toggle(visible, " " + panel.DisplayName);
				if (flag3 != visible)
				{
					panel.Visible = flag3;
				}
			}
		}
		GUILayout.EndVertical();
	}
}
