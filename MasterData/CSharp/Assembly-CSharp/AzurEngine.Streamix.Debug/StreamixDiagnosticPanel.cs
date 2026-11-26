using System.Collections.Generic;
using System.Text;
using AzurEngine.Streamix.Core;
using UnityEngine;

namespace AzurEngine.Streamix.Debug;

public sealed class StreamixDiagnosticPanel : IStreamixDebugPanel
{
	private struct Row
	{
		public InstanceHandle Handle;

		public string Label;

		public bool Visible;

		public float Distance;

		public Bounds Bounds;
	}

	private const int k_MaxListRows = 200;

	private const int k_ListRefreshInterval = 5;

	private const float k_WideLayoutMinWidth = 720f;

	private const float k_RowHeight = 22f;

	private readonly StreamixDebugWindowHelper m_Window = new StreamixDebugWindowHelper(StreamixDebugWindowHelper.MakeCascaded(1, 780f, 560f));

	private readonly List<DiagnosticInstanceEntry> m_EntryScratch = new List<DiagnosticInstanceEntry>(256);

	private readonly List<Row> m_Rows = new List<Row>();

	private readonly StringBuilder m_LabelSb = new StringBuilder(64);

	private StreamixManager m_Manager;

	private Vector2 m_ListScroll;

	private Vector2 m_ReportScroll;

	private bool m_ShowOnlyVisible = true;

	private bool m_SortByDistance = true;

	private string m_SearchText = string.Empty;

	private int m_SelectedRow = -1;

	private InstanceHandle m_TrackedHandle = InstanceHandle.Invalid;

	private InstanceDiagnosticReport m_Report;

	private bool m_HasReport;

	private bool m_TrackedExpired;

	private string m_StatusLine = "Click an instance to track & diagnose.";

	private int m_LastReportFrame = -1;

	public string PanelId => "diagnostic";

	public string DisplayName => "Diagnostic";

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

	public void Toggle()
	{
		m_Window.Toggle();
	}

	public void Bind(StreamixManager manager)
	{
		m_Manager = manager;
	}

	public void ResetLayout()
	{
		m_Window.ResetLayout(StreamixDebugWindowHelper.MakeCascaded(1, 780f, 560f));
		m_ListScroll = Vector2.zero;
		m_ReportScroll = Vector2.zero;
	}

	public void CollectData()
	{
	}

	public void FocusHandle(StreamixManager manager, in InstanceHandle handle)
	{
		if (manager != null && handle.IsValid)
		{
			m_Manager = manager;
			Visible = true;
			BeginTrack(manager, in handle, selectRow: true);
			RebuildList(manager);
		}
	}

	public void DrawPanel()
	{
		if (m_Manager != null)
		{
			m_Window.DrawWindow(22369, "Diagnostic", DrawContent);
		}
	}

	private void DrawContent(int _)
	{
		StreamixManager manager = m_Manager;
		if (manager != null)
		{
			if (m_Window.ShouldCollect(5))
			{
				RebuildList(manager);
			}
			if (Time.frameCount != m_LastReportFrame)
			{
				m_LastReportFrame = Time.frameCount;
				RefreshTrackedReport(manager);
			}
			GUILayout.Space(4f);
			if (m_Window.WindowRect.width >= 720f)
			{
				GUILayout.BeginHorizontal();
				GUILayout.BeginVertical(GUILayout.Width(m_Window.WindowRect.width * 0.42f));
				DrawListPane(manager);
				GUILayout.EndVertical();
				GUILayout.Space(8f);
				GUILayout.BeginVertical(GUILayout.ExpandWidth(expand: true));
				DrawDetailPane(manager);
				GUILayout.EndVertical();
				GUILayout.EndHorizontal();
			}
			else
			{
				DrawListPane(manager);
				GUILayout.Space(8f);
				DrawDetailPane(manager);
			}
			GUI.DragWindow();
		}
	}

	private void DrawListPane(StreamixManager manager)
	{
		GUILayout.BeginHorizontal();
		bool flag = GUILayout.Toggle(m_ShowOnlyVisible, " Visible only");
		if (flag != m_ShowOnlyVisible)
		{
			m_ShowOnlyVisible = flag;
			RebuildList(manager);
		}
		GUILayout.Space(8f);
		bool flag2 = GUILayout.Toggle(m_SortByDistance, " Sort by distance");
		if (flag2 != m_SortByDistance)
		{
			m_SortByDistance = flag2;
			RebuildList(manager);
		}
		GUILayout.FlexibleSpace();
		GUILayout.Label($"{m_Rows.Count}", StreamixDebugStyles.Label);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("Search", StreamixDebugStyles.Label, GUILayout.Width(48f));
		string text = GUILayout.TextField(m_SearchText ?? string.Empty, GUILayout.ExpandWidth(expand: true));
		if (text != m_SearchText)
		{
			m_SearchText = text;
			RebuildList(manager);
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(4f);
		GUILayout.Label("<b>Instances</b>  <i>click = track</i>", StreamixDebugStyles.Header);
		DrawVirtualList(manager);
	}

	private void DrawVirtualList(StreamixManager manager)
	{
		Rect rect = GUILayoutUtility.GetRect(0f, 120f, GUILayout.ExpandWidth(expand: true), GUILayout.ExpandHeight(expand: true));
		int count = m_Rows.Count;
		if (count == 0)
		{
			GUI.Label(rect, "  <i>No instances</i>", StreamixDebugStyles.Label);
			return;
		}
		float width = Mathf.Max(1f, rect.width - 16f);
		m_ListScroll = GUI.BeginScrollView(viewRect: new Rect(0f, 0f, width, (float)count * 22f), position: rect, scrollPosition: m_ListScroll);
		int num = Mathf.Clamp(Mathf.FloorToInt(m_ListScroll.y / 22f), 0, count - 1);
		int num2 = Mathf.Min(count, num + Mathf.CeilToInt(rect.height / 22f) + 2);
		for (int i = num; i < num2; i++)
		{
			Row row = m_Rows.get_Item(i);
			Rect position = new Rect(0f, (float)i * 22f, width, 22f);
			bool num3 = m_TrackedHandle.IsValid && row.Handle.Equals(m_TrackedHandle);
			Color backgroundColor = GUI.backgroundColor;
			if (num3)
			{
				GUI.backgroundColor = new Color(0.35f, 0.55f, 0.85f, 1f);
			}
			else if (!row.Visible)
			{
				GUI.backgroundColor = new Color(0.45f, 0.45f, 0.45f, 1f);
			}
			if (GUI.Button(position, row.Label))
			{
				BeginTrack(manager, in row.Handle, selectRow: true);
			}
			GUI.backgroundColor = backgroundColor;
		}
		GUI.EndScrollView();
	}

	private void DrawDetailPane(StreamixManager manager)
	{
		if (!m_TrackedHandle.IsValid && !m_HasReport)
		{
			GUILayout.Label("<b>No track</b>", StreamixDebugStyles.Header);
			GUILayout.Label(m_StatusLine, StreamixDebugStyles.StatusBadge);
			GUILayout.FlexibleSpace();
			return;
		}
		string text = (m_HasReport ? m_Report.Name : string.Empty);
		int num = (m_HasReport ? m_Report.ArchetypeId : (-1));
		GUILayout.Label($"<b>{m_TrackedHandle.Index}:{m_TrackedHandle.Generation}</b>  {text}  arch={num}", StreamixDebugStyles.Header);
		if (m_TrackedExpired)
		{
			Color contentColor = GUI.contentColor;
			GUI.contentColor = StreamixDebugStyles.Error;
			GUILayout.Label("Tracked handle expired — showing last report. Pick another instance.", StreamixDebugStyles.StatusBadge);
			GUI.contentColor = contentColor;
		}
		GUILayout.Label(m_StatusLine, StreamixDebugStyles.StatusBadge);
		GUILayout.Space(4f);
		m_ReportScroll = GUILayout.BeginScrollView(m_ReportScroll, GUILayout.ExpandHeight(expand: true));
		if (!m_HasReport)
		{
			GUILayout.Label("  <i>Waiting for first sample…</i>", StreamixDebugStyles.Label);
		}
		else
		{
			DrawReport(in m_Report);
		}
		GUILayout.EndScrollView();
	}

	private void BeginTrack(StreamixManager manager, in InstanceHandle handle, bool selectRow)
	{
		if (!handle.IsValid)
		{
			return;
		}
		m_TrackedHandle = handle;
		m_TrackedExpired = false;
		manager.TrackDiagnosticInstance(in handle);
		RefreshTrackedReport(manager, force: true);
		if (!selectRow)
		{
			return;
		}
		m_SelectedRow = -1;
		for (int i = 0; i < m_Rows.Count; i++)
		{
			if (m_Rows.get_Item(i).Handle.Equals(handle))
			{
				m_SelectedRow = i;
				break;
			}
		}
	}

	private void RefreshTrackedReport(StreamixManager manager, bool force = false)
	{
		if (!m_TrackedHandle.IsValid)
		{
			return;
		}
		if (!manager.IsValidInstance(in m_TrackedHandle))
		{
			if (!m_TrackedExpired)
			{
				m_TrackedExpired = true;
				m_StatusLine = $"Expired idx={m_TrackedHandle.Index} gen={m_TrackedHandle.Generation} — last report kept";
				manager.UntrackDiagnosticInstance(in m_TrackedHandle);
			}
		}
		else
		{
			manager.TrackDiagnosticInstance(in m_TrackedHandle);
			manager.FillDiagnosticReport(in m_TrackedHandle, ref m_Report);
			m_HasReport = true;
			m_TrackedExpired = false;
		}
	}

	private void TryCreateProxy(StreamixManager manager)
	{
		if (m_TrackedHandle.IsValid && !m_TrackedExpired)
		{
			StreamixDebugMono streamixDebugMono = ((manager.Parent != null) ? manager.Parent.GetComponent<StreamixDebugMono>() : null);
			if (streamixDebugMono != null && streamixDebugMono.TryCreateProxyForHandle(in m_TrackedHandle))
			{
				m_StatusLine = "Proxy created / selected";
			}
			else
			{
				m_StatusLine = "Proxy unavailable (DebugMono not ready)";
			}
		}
	}

	private void RebuildList(StreamixManager manager)
	{
		m_Rows.Clear();
		Camera camera = manager.GetMainCamera();
		if (camera == null)
		{
			camera = Camera.main;
		}
		Vector3 cameraPosition = ((camera != null) ? camera.transform.position : Vector3.zero);
		manager.CollectDiagnosticInstances(m_EntryScratch, 200, m_ShowOnlyVisible, m_SearchText, cameraPosition, m_SortByDistance);
		for (int i = 0; i < m_EntryScratch.Count; i++)
		{
			DiagnosticInstanceEntry diagnosticInstanceEntry = m_EntryScratch.get_Item(i);
			m_LabelSb.Clear();
			m_LabelSb.Append(diagnosticInstanceEntry.IsVisibleInViewport ? "[V] " : "[-] ");
			m_LabelSb.Append(diagnosticInstanceEntry.Handle.Index).Append(':').Append(diagnosticInstanceEntry.Handle.Generation);
			m_LabelSb.Append(" Lod=").Append(diagnosticInstanceEntry.LodIndex);
			m_LabelSb.Append(" d=").Append(diagnosticInstanceEntry.DistanceToCamera.ToString("F0"));
			if (!string.IsNullOrEmpty(diagnosticInstanceEntry.Name))
			{
				m_LabelSb.Append(' ').Append(diagnosticInstanceEntry.Name);
			}
			else if (!string.IsNullOrEmpty(diagnosticInstanceEntry.PrefabName))
			{
				m_LabelSb.Append(' ').Append(diagnosticInstanceEntry.PrefabName);
			}
			m_Rows.Add(new Row
			{
				Handle = diagnosticInstanceEntry.Handle,
				Label = m_LabelSb.ToString(),
				Visible = diagnosticInstanceEntry.IsVisibleInViewport,
				Distance = diagnosticInstanceEntry.DistanceToCamera,
				Bounds = diagnosticInstanceEntry.WorldBounds
			});
		}
		m_SelectedRow = -1;
		if (!m_TrackedHandle.IsValid)
		{
			return;
		}
		for (int j = 0; j < m_Rows.Count; j++)
		{
			if (m_Rows.get_Item(j).Handle.Equals(m_TrackedHandle))
			{
				m_SelectedRow = j;
				break;
			}
		}
	}

	private void DrawReport(in InstanceDiagnosticReport report)
	{
		GUILayout.Label("<b>Phases</b>", StreamixDebugStyles.Header);
		if (report.Phases != null)
		{
			for (int i = 0; i < report.Phases.Length; i++)
			{
				PipelineTraceResult pipelineTraceResult = report.Phases[i];
				Color contentColor = GUI.contentColor;
				GUI.contentColor = StatusColor(pipelineTraceResult.Status);
				GUILayout.Label($"[{StatusTag(pipelineTraceResult.Status)}] {pipelineTraceResult.Phase}: {pipelineTraceResult.Detail}", StreamixDebugStyles.Label);
				GUI.contentColor = contentColor;
			}
		}
		GUILayout.Space(4f);
		GUILayout.Label("<b>Culling / History</b>", StreamixDebugStyles.Header);
		if (report.Culling.HasData)
		{
			GUILayout.Label($"flat={report.Culling.FlatVisible} hiz={report.Culling.HizVisible} final={report.Culling.FinalVisible} frame={report.Culling.Frame}", StreamixDebugStyles.Label);
		}
		GUILayout.Space(4f);
		GUILayout.Label("<b>LOD</b>", StreamixDebugStyles.Header);
		GUILayout.Label($"cur={report.Lod.CurrentLod} req={report.Lod.RequiredLod} dist={report.Lod.DistanceToCamera:F1} bias={report.Lod.LodBias:F2}", StreamixDebugStyles.Label);
		if (!string.IsNullOrEmpty(report.Lod.TransitionBlockedReason))
		{
			GUILayout.Label(report.Lod.TransitionBlockedReason, StreamixDebugStyles.Label);
		}
		GUILayout.Space(4f);
		GUILayout.Label("<b>Property</b>", StreamixDebugStyles.Header);
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		PropertyDiagnostic property = report.Property;
		Color contentColor2 = GUI.contentColor;
		if (property.DirtyFlags != DirtyFlags.None)
		{
			GUI.contentColor = StreamixDebugStyles.Warning;
		}
		GUILayout.Label($"  DirtyFlags     : {property.DirtyFlags}", StreamixDebugStyles.Label);
		GUI.contentColor = contentColor2;
		GUILayout.Label($"  DrawRenderInfos: {property.DrawRenderInfoCount}  (hasDraw={property.HasDrawRenderInfos})", StreamixDebugStyles.Label);
		if (!string.IsNullOrEmpty(property.Detail))
		{
			GUILayout.Label("  " + property.Detail, StreamixDebugStyles.Label);
		}
		GUILayout.EndVertical();
		GUILayout.Space(4f);
		GUILayout.Label("<b>Handle</b>", StreamixDebugStyles.Header);
		GUILayout.Label($"idx={report.Handle.Index} gen={report.Handle.HandleGeneration}/{report.Handle.CurrentGeneration} valid={report.Handle.IsValid}", StreamixDebugStyles.Label);
		GUILayout.Label($"name={report.Name} arch={report.ArchetypeId} entry={report.EntryId} shouldDraw={report.ShouldDraw}", StreamixDebugStyles.Label);
		GUILayout.Label(report.Handle.Message, StreamixDebugStyles.Label);
	}

	private static Color StatusColor(DiagnosticStatus status)
	{
		return status switch
		{
			DiagnosticStatus.Ok => StreamixDebugStyles.Success, 
			DiagnosticStatus.Info => StreamixDebugStyles.Accent, 
			DiagnosticStatus.Warn => StreamixDebugStyles.Warning, 
			DiagnosticStatus.Error => StreamixDebugStyles.Error, 
			DiagnosticStatus.Skipped => StreamixDebugStyles.Muted, 
			_ => Color.white, 
		};
	}

	private static string StatusTag(DiagnosticStatus status)
	{
		return status switch
		{
			DiagnosticStatus.Ok => "OK", 
			DiagnosticStatus.Info => "INFO", 
			DiagnosticStatus.Warn => "WARN", 
			DiagnosticStatus.Error => "ERROR", 
			DiagnosticStatus.Skipped => "SKIP", 
			_ => status.ToString(), 
		};
	}
}
