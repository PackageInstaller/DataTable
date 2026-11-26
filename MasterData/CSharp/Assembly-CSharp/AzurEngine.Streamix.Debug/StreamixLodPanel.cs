using AzurEngine.Streamix.Lod;
using UnityEngine;

namespace AzurEngine.Streamix.Debug;

public sealed class StreamixLodPanel : IStreamixDebugPanel
{
	private readonly StreamixDebugWindowHelper m_Window = new StreamixDebugWindowHelper(new Rect(340f, 10f, 320f, 320f));

	private LodEvaluator m_Lod;

	private StreamixManager m_Manager;

	public string PanelId => "lod";

	public string DisplayName => "LodEvaluator";

	public bool Visible
	{
		get
		{
			return m_Window.Visible;
		}
		set
		{
			if (m_Window.Visible != value)
			{
				m_Window.Visible = value;
				if (m_Lod != null)
				{
					m_Lod.DebugUiVisible = value;
				}
			}
		}
	}

	public void Bind(LodEvaluator lod, StreamixManager manager)
	{
		m_Lod = lod;
		m_Manager = manager;
		if (m_Lod != null)
		{
			m_Lod.DebugUiVisible = m_Window.Visible;
		}
	}

	public void ResetLayout()
	{
		m_Window.ResetLayout(new Rect(340f, 10f, 320f, 320f));
	}

	public void CollectData()
	{
	}

	public void DrawPanel()
	{
		if (m_Lod != null)
		{
			m_Window.DrawWindow(22359, "LodEvaluator Stats", DrawContent);
		}
	}

	private void DrawContent(int _)
	{
		LodEvaluator.LodDebugStats s = m_Lod.LastDebugStats;
		m_Window.BeginScroll();
		GUILayout.Space(2f);
		GUILayout.Space(4f);
		GUILayout.Label("<b>Overview</b>", StreamixDebugStyles.Header);
		GUILayout.Space(4f);
		bool flag = GUILayout.Toggle(m_Lod.DebugShowAllEntries, " Show All Entries");
		if (flag != m_Lod.DebugShowAllEntries)
		{
			m_Lod.DebugShowAllEntries = flag;
		}
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		if (m_Lod.DebugShowAllEntries)
		{
			GUILayout.Label($"  Total Entries   : <color=#7FFF7F>{s.TotalCount}</color>  (visible: {s.VisibleCount})", StreamixDebugStyles.Label);
		}
		GUILayout.Label($"  Visible Entries : <color=#7FFF7F>{s.VisibleCount}</color>", StreamixDebugStyles.Label);
		GUILayout.Label($"  Transitions     : <color=#FFE066>{s.TransitionCount}</color>  (this frame)", StreamixDebugStyles.Label);
		GUILayout.Label($"  Check Progress  : {s.CheckProgress} / {s.MaxEntryId}", StreamixDebugStyles.Label);
		GUILayout.EndVertical();
		GUILayout.Space(4f);
		GUILayout.Label("<b>LOD Distribution</b>", StreamixDebugStyles.Header);
		GUILayout.BeginVertical(StreamixDebugStyles.Box);
		DrawLodBar("LOD0", s.Lod0, LodEvaluator.LodColor(0), in s);
		DrawLodBar("LOD1", s.Lod1, LodEvaluator.LodColor(1), in s);
		DrawLodBar("LOD2", s.Lod2, LodEvaluator.LodColor(2), in s);
		DrawLodBar("LOD3", s.Lod3, LodEvaluator.LodColor(3), in s);
		DrawLodBar("LOD4", s.Lod4, LodEvaluator.LodColor(4), in s);
		DrawLodBar("LOD5", s.Lod5, LodEvaluator.LodColor(5), in s);
		GUILayout.EndVertical();
		GUILayout.Space(2f);
		m_Window.EndScrollAndDrag();
	}

	private void DrawLodBar(string label, int count, Color color, in LodEvaluator.LodDebugStats s)
	{
		int num = (m_Lod.DebugShowAllEntries ? s.TotalCount : s.VisibleCount);
		float num2 = ((num > 0) ? ((float)count / (float)num * 100f) : 0f);
		float num3 = ((num > 0) ? ((float)count / (float)num) : 0f);
		GUILayout.BeginHorizontal();
		GUILayout.Label("  " + label, StreamixDebugStyles.Label, GUILayout.Width(50f));
		Rect rect = GUILayoutUtility.GetRect(140f, 14f);
		Color color2 = GUI.color;
		GUI.color = new Color(color.r, color.g, color.b, 0.7f);
		float num4 = rect.width * num3;
		if (num4 > 0f)
		{
			GUI.DrawTexture(new Rect(rect.x, rect.y, num4, rect.height), Texture2D.whiteTexture);
		}
		GUI.color = color2;
		GUILayout.Label($"{count,5} ({num2,5:F1}%)", StreamixDebugStyles.Label, GUILayout.Width(100f));
		GUILayout.EndHorizontal();
	}
}
