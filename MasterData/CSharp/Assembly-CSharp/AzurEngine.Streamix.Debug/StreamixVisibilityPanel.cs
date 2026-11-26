using AzurEngine.Streamix.Render;
using UnityEngine;

namespace AzurEngine.Streamix.Debug;

public sealed class StreamixVisibilityPanel : IStreamixDebugPanel
{
	private readonly StreamixDebugWindowHelper m_Window = new StreamixDebugWindowHelper(new Rect(340f, 240f, 320f, 180f));

	private VisibilityResolver m_Resolver;

	public string PanelId => "visibility";

	public string DisplayName => "VisibilityResolver";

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

	public void Bind(VisibilityResolver resolver)
	{
		m_Resolver = resolver;
	}

	public void ResetLayout()
	{
		m_Window.ResetLayout(new Rect(340f, 240f, 320f, 180f));
	}

	public void CollectData()
	{
	}

	public void DrawPanel()
	{
		if (m_Resolver != null)
		{
			m_Window.DrawWindow(22358, "VisibilityResolver Stats", DrawContent);
		}
	}

	private void DrawContent(int _)
	{
		VisibilityResolver.VisResolverDebugStats lastDebugStats = m_Resolver.LastDebugStats;
		m_Window.BeginScroll();
		GUILayout.Space(2f);
		GUILayout.Label("<b>Commands (this frame)</b>", StreamixDebugStyles.Header);
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		GUILayout.Label($"  Total          : <color=#FF8866>{lastDebugStats.TotalCommands}</color>", StreamixDebugStyles.Label);
		if (lastDebugStats.TotalCommands > 0)
		{
			float num = (float)lastDebugStats.AddToPassCount / (float)lastDebugStats.TotalCommands * 100f;
			float num2 = (float)lastDebugStats.RemoveFromPassCount / (float)lastDebugStats.TotalCommands * 100f;
			float num3 = (float)lastDebugStats.ReassignLodCount / (float)lastDebugStats.TotalCommands * 100f;
			GUILayout.Label($"  AddToPass      : {lastDebugStats.AddToPassCount}  ({num:F1}%)", StreamixDebugStyles.Label);
			GUILayout.Label($"  RemoveFromPass : {lastDebugStats.RemoveFromPassCount}  ({num2:F1}%)", StreamixDebugStyles.Label);
			GUILayout.Label($"  ReassignLod    : {lastDebugStats.ReassignLodCount}  ({num3:F1}%)", StreamixDebugStyles.Label);
		}
		else
		{
			GUILayout.Label($"  AddToPass      : {lastDebugStats.AddToPassCount}  (0%)", StreamixDebugStyles.Label);
			GUILayout.Label($"  RemoveFromPass : {lastDebugStats.RemoveFromPassCount}  (0%)", StreamixDebugStyles.Label);
			GUILayout.Label($"  ReassignLod    : {lastDebugStats.ReassignLodCount}  (0%)", StreamixDebugStyles.Label);
		}
		GUILayout.EndVertical();
		GUILayout.Space(4f);
		GUILayout.Label("<b>Pending (async LOD load)</b>", StreamixDebugStyles.Header);
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		GUILayout.Label($"  Pending Total  : {lastDebugStats.PendingTotal}", StreamixDebugStyles.Label);
		GUILayout.EndVertical();
		GUILayout.Space(2f);
		m_Window.EndScrollAndDrag();
	}
}
