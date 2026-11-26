using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeAOIGroupDebugPanel : MonoBehaviour
{
	public enum PanelState
	{
		Normal,
		Minimized,
		Maximized
	}

	private class GroupStats
	{
		public EAOIGroupType GroupType;

		public int TotalCount;

		public int VisibleCount;

		public int MaxTotalCount;

		public float UsagePercent;

		public Dictionary<EAOIEntityType, EntityStats> Entities;

		public GroupStats()
		{
			Entities = new Dictionary<EAOIEntityType, EntityStats>();
		}
	}

	private class EntityStats
	{
		public EAOIEntityType EntityType;

		public int TotalCount;

		public int VisibleCount;

		public int MaxCount;

		public int Priority;

		public float UsagePercent;
	}

	private class AOIGroupStatistics
	{
		public int TotalObjects;

		public int VisibleObjects;

		public float MaxDistance;

		public int CellSize;

		public Dictionary<EAOIGroupType, GroupStats> Groups;

		public Dictionary<EAOILodLevel, int> LodDistribution;

		public float OverallUsagePercent;

		public AOIGroupStatistics()
		{
			Groups = new Dictionary<EAOIGroupType, GroupStats>();
			LodDistribution = new Dictionary<EAOILodLevel, int>();
		}
	}

	[Header("显示设置")]
	[Tooltip("是否显示调试面板")]
	public bool showPanel = true;

	[Tooltip("面板位置（仅用于正常状态）")]
	public Vector2 panelPosition = new Vector2(10f, 10f);

	[Tooltip("面板正常宽度")]
	public float panelWidth = 500f;

	[Tooltip("面板最大化宽度（屏幕的2/3）")]
	public float panelMaxWidthRatio = 0.66f;

	[Tooltip("面板最小化宽度（屏幕的1/3）")]
	public float panelMinWidthRatio = 0.33f;

	[Tooltip("更新间隔（秒）")]
	public float updateInterval = 0.5f;

	[Header("响应式设置")]
	[Tooltip("是否启用响应式布局（根据屏幕尺寸自动调整）")]
	public bool enableResponsiveLayout = true;

	[Tooltip("参考屏幕宽度（用于计算缩放比例，默认1920）")]
	public float referenceScreenWidth = 1920f;

	[Tooltip("最小缩放比例")]
	public float minScale = 0.5f;

	[Tooltip("最大缩放比例")]
	public float maxScale = 1.5f;

	[Header("样式设置")]
	[Tooltip("背景颜色")]
	public Color backgroundColor = new Color(0f, 0f, 0f, 0.8f);

	[Tooltip("文字颜色")]
	public Color textColor = Color.white;

	[Tooltip("警告颜色（配额超限时）")]
	public Color warningColor = Color.yellow;

	[Tooltip("错误颜色（配额严重超限时）")]
	public Color errorColor = Color.red;

	[Tooltip("分组颜色")]
	public Color groupColor = new Color(0.5f, 0.8f, 1f);

	private HomeModule_GroupAOI m_AOIModule;

	private float m_LastUpdateTime;

	private GUIStyle m_LabelStyle;

	private GUIStyle m_BoxStyle;

	private GUIStyle m_TitleStyle;

	private GUIStyle m_SubTitleStyle;

	private GUIStyle m_ButtonStyle;

	private bool m_StylesInitialized;

	private AOIGroupStatistics m_Statistics;

	private PanelState m_CurrentState;

	private float m_CurrentScale = 1f;

	private float m_LastScreenWidth;

	private Vector2 m_ScrollPosition = Vector2.zero;

	private bool m_ShowGMPanel;

	private Dictionary<string, string> m_InputCache;

	private Dictionary<EAOIGroupType, bool> m_GroupFoldStates;

	private void Start()
	{
		m_Statistics = new AOIGroupStatistics();
		m_InputCache = new Dictionary<string, string>();
		m_GroupFoldStates = new Dictionary<EAOIGroupType, bool>();
		foreach (EAOIGroupType value in Enum.GetValues(typeof(EAOIGroupType)))
		{
			m_GroupFoldStates.set_Item(value, true);
		}
	}

	private void Update()
	{
		if (showPanel && Time.time - m_LastUpdateTime >= updateInterval)
		{
			UpdateStatistics();
			m_LastUpdateTime = Time.time;
		}
	}

	private void OnGUI()
	{
		if (showPanel)
		{
			UpdateResponsiveScale();
			if (!m_StylesInitialized || (enableResponsiveLayout && Mathf.Abs(m_LastScreenWidth - (float)Screen.width) > 1f))
			{
				InitializeStyles();
				m_LastScreenWidth = Screen.width;
			}
			DrawDebugPanel();
		}
	}

	private void UpdateResponsiveScale()
	{
		if (enableResponsiveLayout)
		{
			m_CurrentScale = (float)Screen.width / referenceScreenWidth;
			m_CurrentScale = Mathf.Clamp(m_CurrentScale, minScale, maxScale);
		}
		else
		{
			m_CurrentScale = 1f;
		}
	}

	private int ScaleFont(int baseFontSize)
	{
		return Mathf.RoundToInt((float)baseFontSize * m_CurrentScale);
	}

	private float ScaleSize(float baseSize)
	{
		return baseSize * m_CurrentScale;
	}

	private void InitializeStyles()
	{
		m_TitleStyle = new GUIStyle(GUI.skin.label)
		{
			fontSize = ScaleFont(48),
			fontStyle = FontStyle.Bold,
			normal = 
			{
				textColor = textColor
			},
			alignment = TextAnchor.MiddleLeft
		};
		m_SubTitleStyle = new GUIStyle(GUI.skin.label)
		{
			fontSize = ScaleFont(42),
			fontStyle = FontStyle.Bold,
			normal = 
			{
				textColor = groupColor
			},
			alignment = TextAnchor.MiddleLeft
		};
		m_LabelStyle = new GUIStyle(GUI.skin.label)
		{
			fontSize = ScaleFont(36),
			normal = 
			{
				textColor = textColor
			},
			alignment = TextAnchor.MiddleLeft,
			wordWrap = false
		};
		m_ButtonStyle = new GUIStyle(GUI.skin.button)
		{
			fontSize = ScaleFont(36),
			normal = 
			{
				textColor = textColor
			},
			alignment = TextAnchor.MiddleCenter
		};
		m_BoxStyle = new GUIStyle(GUI.skin.box)
		{
			normal = 
			{
				background = MakeTex(2, 2, backgroundColor)
			}
		};
		m_StylesInitialized = true;
	}

	private Texture2D MakeTex(int width, int height, Color col)
	{
		Color[] array = new Color[width * height];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = col;
		}
		Texture2D texture2D = new Texture2D(width, height);
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}

	private void UpdateStatistics()
	{
		if (m_AOIModule == null)
		{
			m_AOIModule = FindAOIModule();
			if (m_AOIModule == null)
			{
				return;
			}
		}
		if (m_Statistics == null)
		{
			return;
		}
		m_Statistics.Groups?.Clear();
		m_Statistics.LodDistribution?.Clear();
		List<IHomeAOI> objectsInAOIRange = m_AOIModule.GetObjectsInAOIRange();
		m_Statistics.VisibleObjects = objectsInAOIRange?.Count ?? 0;
		string detailedAOIInfo = m_AOIModule.GetDetailedAOIInfo();
		ParseDetailedInfo(detailedAOIInfo);
		if (objectsInAOIRange != null)
		{
			foreach (EAOILodLevel value in Enum.GetValues(typeof(EAOILodLevel)))
			{
				m_Statistics.LodDistribution.set_Item(value, 0);
			}
			foreach (IHomeAOI item in objectsInAOIRange)
			{
				if (item != null)
				{
					m_Statistics.LodDistribution.get_Item(item.LodLevel)++;
				}
			}
		}
		m_Statistics.OverallUsagePercent = ((m_Statistics.TotalObjects > 0) ? ((float)m_Statistics.VisibleObjects / (float)m_Statistics.TotalObjects * 100f) : 0f);
	}

	private HomeModule_GroupAOI FindAOIModule()
	{
		return AzurWorld.HomeMgr.GroupAOIModule;
	}

	private void ParseDetailedInfo(string detailedInfo)
	{
		if (string.IsNullOrEmpty(detailedInfo))
		{
			return;
		}
		string[] array = detailedInfo.Split('\n');
		GroupStats groupStats = null;
		EntityStats entityStats = null;
		string[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			string text = array2[i].Trim();
			if (text.StartsWith("总对象:"))
			{
				Match match = Regex.Match(text, "总对象:\\s*(\\d+)");
				if (match.Success)
				{
					m_Statistics.TotalObjects = int.Parse(match.Groups.get_Item(1).Value);
				}
			}
			else if (text.StartsWith("总可见:"))
			{
				Match match2 = Regex.Match(text, "总可见:\\s*(\\d+)");
				if (match2.Success)
				{
					m_Statistics.VisibleObjects = int.Parse(match2.Groups.get_Item(1).Value);
				}
			}
			else if (text.StartsWith("最大距离:"))
			{
				Match match3 = Regex.Match(text, "最大距离:\\s*([\\d.]+)");
				if (match3.Success)
				{
					m_Statistics.MaxDistance = float.Parse(match3.Groups.get_Item(1).Value);
				}
			}
			else if (text.StartsWith("网格大小:"))
			{
				Match match4 = Regex.Match(text, "网格大小:\\s*(\\d+)");
				if (match4.Success)
				{
					m_Statistics.CellSize = int.Parse(match4.Groups.get_Item(1).Value);
				}
			}
			else if (text.StartsWith("【") && text.EndsWith("】"))
			{
				if (Enum.TryParse<EAOIGroupType>(text.Trim('【', '】'), out var result))
				{
					groupStats = new GroupStats
					{
						GroupType = result,
						VisibleCount = 0,
						MaxTotalCount = 0,
						TotalCount = 0
					};
					m_Statistics.Groups.set_Item(result, groupStats);
					entityStats = null;
				}
			}
			else if (text.StartsWith("分组配额:") && groupStats != null)
			{
				Match match5 = Regex.Match(text, "分组配额:\\s*(\\d+)/(\\d+)");
				if (match5.Success)
				{
					groupStats.VisibleCount = int.Parse(match5.Groups.get_Item(1).Value);
					groupStats.MaxTotalCount = int.Parse(match5.Groups.get_Item(2).Value);
				}
			}
			else if (text.StartsWith("注册总数:") && groupStats != null)
			{
				Match match6 = Regex.Match(text, "注册总数:\\s*(\\d+)");
				if (match6.Success)
				{
					groupStats.TotalCount = int.Parse(match6.Groups.get_Item(1).Value);
				}
			}
			else if (text.StartsWith("├") && groupStats != null)
			{
				if (Enum.TryParse<EAOIEntityType>(text.Substring(1).Trim(), out var result2))
				{
					entityStats = new EntityStats
					{
						EntityType = result2,
						TotalCount = 0,
						VisibleCount = 0,
						MaxCount = 0,
						Priority = 0
					};
					groupStats.Entities.set_Item(result2, entityStats);
				}
			}
			else if (text.StartsWith("│") && text.Contains("可见:") && entityStats != null)
			{
				Match match7 = Regex.Match(text, "可见:\\s*(\\d+)/(\\d+)");
				if (match7.Success)
				{
					entityStats.VisibleCount = int.Parse(match7.Groups.get_Item(1).Value);
					entityStats.MaxCount = int.Parse(match7.Groups.get_Item(2).Value);
				}
			}
			else if (text.StartsWith("│") && text.Contains("注册:") && entityStats != null)
			{
				Match match8 = Regex.Match(text, "注册:\\s*(\\d+)");
				if (match8.Success)
				{
					entityStats.TotalCount = int.Parse(match8.Groups.get_Item(1).Value);
				}
			}
			else if (text.StartsWith("│") && text.Contains("优先级:") && entityStats != null)
			{
				Match match9 = Regex.Match(text, "优先级:\\s*(\\d+)");
				if (match9.Success)
				{
					entityStats.Priority = int.Parse(match9.Groups.get_Item(1).Value);
				}
			}
		}
		foreach (GroupStats value in m_Statistics.Groups.Values)
		{
			value.UsagePercent = ((value.MaxTotalCount > 0) ? ((float)value.VisibleCount / (float)value.MaxTotalCount * 100f) : 0f);
			foreach (EntityStats value2 in value.Entities.Values)
			{
				value2.UsagePercent = ((value2.MaxCount > 0) ? ((float)value2.VisibleCount / (float)value2.MaxCount * 100f) : 0f);
			}
		}
	}

	private void DrawDebugPanel()
	{
		if (m_AOIModule == null)
		{
			return;
		}
		float y = 10f;
		float height = Screen.height - 20;
		float num;
		float x;
		switch (m_CurrentState)
		{
		case PanelState.Minimized:
			num = (float)Screen.width * panelMinWidthRatio;
			x = 10f;
			break;
		case PanelState.Maximized:
			num = (float)Screen.width * panelMaxWidthRatio;
			x = ((float)Screen.width - num) / 2f;
			break;
		default:
			num = panelWidth;
			x = panelPosition.x;
			y = panelPosition.y;
			height = (float)Screen.height - panelPosition.y * 2f;
			break;
		}
		GUILayout.BeginArea(new Rect(x, y, num, height), m_BoxStyle);
		DrawTitleBar();
		m_ScrollPosition = GUILayout.BeginScrollView(m_ScrollPosition, false, true, GUILayout.ExpandWidth(expand: true), GUILayout.ExpandHeight(expand: true));
		if (m_CurrentState == PanelState.Minimized)
		{
			DrawMinimizedContent();
		}
		else
		{
			float pixels = ScaleSize(30f);
			GUILayout.Space(pixels);
			DrawBasicInfo();
			GUILayout.Space(pixels);
			DrawGroupStatistics();
			GUILayout.Space(pixels);
			DrawLodDistribution();
			GUILayout.Space(pixels);
			if (m_ShowGMPanel)
			{
				DrawGMControlPanel();
				GUILayout.Space(pixels);
			}
			DrawControlButtons();
			GUILayout.Space(pixels);
		}
		GUILayout.EndScrollView();
		GUILayout.EndArea();
	}

	private float GetCurrentPanelWidth()
	{
		return m_CurrentState switch
		{
			PanelState.Minimized => (float)Screen.width * panelMinWidthRatio, 
			PanelState.Maximized => (float)Screen.width * panelMaxWidthRatio, 
			_ => panelWidth, 
		};
	}

	private void DrawTitleBar()
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label("家园分组AOI调试面板", m_TitleStyle, GUILayout.ExpandWidth(expand: true));
		float width = ScaleSize(75f);
		float height = ScaleSize(60f);
		if (GUILayout.Button((m_CurrentState == PanelState.Minimized) ? "□" : "_", m_ButtonStyle, GUILayout.Width(width), GUILayout.Height(height)))
		{
			ToggleMinimized();
		}
		if (GUILayout.Button((m_CurrentState == PanelState.Maximized) ? "◱" : "□", m_ButtonStyle, GUILayout.Width(width), GUILayout.Height(height)))
		{
			ToggleMaximized();
		}
		GUILayout.EndHorizontal();
	}

	private void DrawMinimizedContent()
	{
		GUILayout.Space(ScaleSize(15f));
		DrawInfoLine($"可视: {m_Statistics.VisibleObjects}/{m_Statistics.TotalObjects}");
		DrawInfoLine($"距离: {m_Statistics.MaxDistance:F0}m");
		Color color = GUI.color;
		List<GroupStats> list = new List<GroupStats>(m_Statistics.Groups.Values);
		list.Sort((GroupStats a, GroupStats b) =>
		{
			int groupType = (int)a.GroupType;
			return groupType.CompareTo((int)b.GroupType);
		});
		foreach (GroupStats item in list)
		{
			GUI.color = GetUsageColor(item.UsagePercent);
			DrawInfoLine($"{GetGroupName(item.GroupType)}: {item.VisibleCount}/{item.MaxTotalCount}");
		}
		GUI.color = color;
	}

	private void ToggleMinimized()
	{
		if (m_CurrentState == PanelState.Minimized)
		{
			m_CurrentState = PanelState.Normal;
		}
		else
		{
			m_CurrentState = PanelState.Minimized;
		}
	}

	private void ToggleMaximized()
	{
		if (m_CurrentState == PanelState.Maximized)
		{
			m_CurrentState = PanelState.Normal;
		}
		else
		{
			m_CurrentState = PanelState.Maximized;
		}
	}

	private void DrawBasicInfo()
	{
		GUILayout.Label("=== 基本信息 ===", m_TitleStyle);
		DrawInfoLine("AOI类型: 固定距离圆形范围");
		DrawInfoLine($"最大距离: {m_Statistics.MaxDistance:F1}m");
		DrawInfoLine($"格子尺寸: {m_Statistics.CellSize}m");
		DrawInfoLine($"总对象数: {m_Statistics.TotalObjects}");
		DrawInfoLine($"可视对象数: {m_Statistics.VisibleObjects}");
		Color color = GUI.color;
		GUI.color = GetUsageColor(m_Statistics.OverallUsagePercent);
		DrawInfoLine($"整体可视率: {m_Statistics.OverallUsagePercent:F1}%");
		GUI.color = color;
	}

	private void DrawGroupStatistics()
	{
		GUILayout.Label("=== 分组统计 ===", m_TitleStyle);
		List<GroupStats> list = new List<GroupStats>(m_Statistics.Groups.Values);
		list.Sort((GroupStats a, GroupStats b) =>
		{
			int groupType = (int)a.GroupType;
			return groupType.CompareTo((int)b.GroupType);
		});
		foreach (GroupStats item in list)
		{
			DrawGroupInfo(item);
			GUILayout.Space(ScaleSize(20f));
		}
		if (list.Count == 0)
		{
			DrawInfoLine("当前无分组数据");
		}
	}

	private void DrawGroupInfo(GroupStats group)
	{
		Color color = GUI.color;
		GUI.color = groupColor;
		GUILayout.Label("▶ " + GetGroupName(group.GroupType), m_SubTitleStyle);
		GUI.color = color;
		Color color2 = (GUI.color = GetUsageColor(group.UsagePercent));
		DrawInfoLine($"  总配额: {group.VisibleCount}/{group.MaxTotalCount} ({group.UsagePercent:F1}%)");
		GUI.color = color;
		DrawInfoLine($"  注册对象: {group.TotalCount}");
		DrawProgressBar(group.UsagePercent / 100f, color2, ScaleSize(10f));
		List<EntityStats> list = new List<EntityStats>(group.Entities.Values);
		list.Sort((EntityStats a, EntityStats b) => b.Priority.CompareTo(a.Priority));
		if (list.Count <= 0)
		{
			return;
		}
		GUILayout.Space(ScaleSize(10f));
		foreach (EntityStats item in list)
		{
			DrawEntityInfo(item);
		}
	}

	private void DrawEntityInfo(EntityStats entity)
	{
		Color color = GUI.color;
		GUI.color = GetUsageColor(entity.UsagePercent);
		DrawInfoLine($"    • {GetEntityName(entity.EntityType)} [P{entity.Priority}]: " + $"{entity.VisibleCount}/{entity.MaxCount} ({entity.UsagePercent:F1}%) " + $"注册:{entity.TotalCount}");
		GUI.color = color;
	}

	private void DrawLodDistribution()
	{
		GUILayout.Label("=== LOD分布 ===", m_TitleStyle);
		int num = 0;
		foreach (int value2 in m_Statistics.LodDistribution.Values)
		{
			num += value2;
		}
		if (num == 0)
		{
			DrawInfoLine("当前无可视对象");
			return;
		}
		List<KeyValuePair<EAOILodLevel, int>> list = new List<KeyValuePair<EAOILodLevel, int>>();
		foreach (KeyValuePair<EAOILodLevel, int> item in m_Statistics.LodDistribution)
		{
			if (item.Value > 0)
			{
				list.Add(item);
			}
		}
		list.Sort((KeyValuePair<EAOILodLevel, int> a, KeyValuePair<EAOILodLevel, int> b) => ((int)b.Key).CompareTo((int)a.Key));
		foreach (KeyValuePair<EAOILodLevel, int> item2 in list)
		{
			EAOILodLevel key = item2.Key;
			int value = item2.Value;
			float num2 = (float)value / (float)num * 100f;
			Color lodColor = GetLodColor(key);
			Color color = GUI.color;
			GUI.color = lodColor;
			DrawInfoLine($"{GetLodName(key)}: {value}个 ({num2:F1}%)");
			GUI.color = color;
		}
	}

	private void DrawControlButtons()
	{
		GUILayout.Label("=== 控制面板 ===", m_TitleStyle);
		float width = ScaleSize(300f);
		float height = ScaleSize(60f);
		float pixels = ScaleSize(15f);
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("立即刷新", m_ButtonStyle, GUILayout.Width(width), GUILayout.Height(height)))
		{
			UpdateStatistics();
		}
		if (GUILayout.Button(m_AOIModule.IsShowAOIRange ? "隐藏范围" : "显示范围", m_ButtonStyle, GUILayout.Width(width), GUILayout.Height(height)))
		{
			m_AOIModule.IsShowAOIRange = !m_AOIModule.IsShowAOIRange;
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(pixels);
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("打印详细报告", m_ButtonStyle, GUILayout.Width(width), GUILayout.Height(height)))
		{
			m_AOIModule.GetPerformanceReport();
		}
		if (GUILayout.Button(m_ShowGMPanel ? "隐藏GM控制" : "显示GM控制", m_ButtonStyle, GUILayout.Width(width), GUILayout.Height(height)))
		{
			m_ShowGMPanel = !m_ShowGMPanel;
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(pixels);
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("刷新所有分组", m_ButtonStyle, GUILayout.Width(width), GUILayout.Height(height)))
		{
			m_AOIModule.RefreshAllGroupsVisibility();
			UpdateStatistics();
		}
		if (GUILayout.Button("关闭面板", m_ButtonStyle, GUILayout.Width(width), GUILayout.Height(height)))
		{
			showPanel = false;
		}
		GUILayout.EndHorizontal();
	}

	private void DrawInfoLine(string text)
	{
		GUILayout.Label(text, m_LabelStyle);
	}

	private void DrawProgressBar(float progress, Color color, float leftMargin = 0f)
	{
		float height = ScaleSize(40f);
		float num = ScaleSize(120f) + leftMargin;
		Rect rect = GUILayoutUtility.GetRect(GetCurrentPanelWidth() - num, height);
		rect.x += leftMargin;
		GUI.color = new Color(0.3f, 0.3f, 0.3f, 1f);
		GUI.DrawTexture(rect, Texture2D.whiteTexture);
		GUI.color = color;
		GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width * Mathf.Clamp01(progress), rect.height), Texture2D.whiteTexture);
		GUI.color = Color.white;
		GUI.Box(rect, "", GUI.skin.box);
		GUI.color = Color.white;
	}

	private void DrawGMControlPanel()
	{
		GUILayout.Label("=== GM参数调整 ===", m_TitleStyle);
		foreach (EAOIGroupType value in Enum.GetValues(typeof(EAOIGroupType)))
		{
			DrawGMGroupSection(value);
			GUILayout.Space(ScaleSize(20f));
		}
		DrawGMQuickActions();
	}

	private void DrawGMGroupSection(EAOIGroupType groupType)
	{
		AOIGroupData aOIGroupData = m_AOIModule.GetCollection()?.GetGroupData(groupType);
		if (aOIGroupData == null)
		{
			return;
		}
		float num = ScaleSize(50f);
		float smallButtonWidth = ScaleSize(80f);
		GUILayout.BeginHorizontal();
		if (GUILayout.Button(m_GroupFoldStates.get_Item(groupType) ? "▼" : "▶", m_ButtonStyle, GUILayout.Width(ScaleSize(60f)), GUILayout.Height(num)))
		{
			m_GroupFoldStates.set_Item(groupType, !m_GroupFoldStates.get_Item(groupType));
		}
		Color color = GUI.color;
		GUI.color = groupColor;
		GUILayout.Label("【" + GetGroupName(groupType) + "】", m_SubTitleStyle);
		GUI.color = color;
		GUILayout.EndHorizontal();
		if (!m_GroupFoldStates.get_Item(groupType))
		{
			return;
		}
		GUILayout.Space(ScaleSize(10f));
		DrawGMGroupQuotaControl(groupType, aOIGroupData, num, smallButtonWidth);
		GUILayout.Space(ScaleSize(15f));
		foreach (AOIEntityData allEntityDatum in aOIGroupData.GetAllEntityData())
		{
			DrawGMEntityQuotaControl(groupType, allEntityDatum, num, smallButtonWidth);
			GUILayout.Space(ScaleSize(10f));
		}
	}

	private void DrawGMGroupQuotaControl(EAOIGroupType groupType, AOIGroupData groupData, float buttonHeight, float smallButtonWidth)
	{
		string key = $"Group_{groupType}";
		GUILayout.BeginHorizontal();
		GUILayout.Label("分组总上限:", m_LabelStyle, GUILayout.Width(ScaleSize(200f)));
		int num = m_AOIModule.GetCollection()?.GetGroupActualVisibleCount(groupType) ?? 0;
		Color usageColor = GetUsageColor((float)num * 100f / (float)Mathf.Max(1, groupData.MaxTotalCount));
		Color color = GUI.color;
		GUI.color = usageColor;
		GUILayout.Label($"{num}/{groupData.MaxTotalCount}", m_LabelStyle, GUILayout.Width(ScaleSize(120f)));
		GUI.color = color;
		if (!m_InputCache.ContainsKey(key))
		{
			m_InputCache.set_Item(key, groupData.MaxTotalCount.ToString());
		}
		GUIStyle style = new GUIStyle(GUI.skin.textField)
		{
			fontSize = ScaleFont(36),
			normal = 
			{
				textColor = Color.white
			},
			alignment = TextAnchor.MiddleCenter
		};
		m_InputCache.set_Item(key, GUILayout.TextField(m_InputCache.get_Item(key), style, GUILayout.Width(ScaleSize(120f)), GUILayout.Height(buttonHeight)));
		if (GUILayout.Button("应用", m_ButtonStyle, GUILayout.Width(ScaleSize(100f)), GUILayout.Height(buttonHeight)) && int.TryParse(m_InputCache.get_Item(key), out var result))
		{
			m_AOIModule.GM_SetGroupMaxCount(groupType, result);
			UpdateStatistics();
		}
		if (GUILayout.Button("-10", m_ButtonStyle, GUILayout.Width(smallButtonWidth), GUILayout.Height(buttonHeight)))
		{
			int maxCount = Mathf.Max(0, groupData.MaxTotalCount - 10);
			m_AOIModule.GM_SetGroupMaxCount(groupType, maxCount);
			m_InputCache.set_Item(key, maxCount.ToString());
			UpdateStatistics();
		}
		if (GUILayout.Button("+10", m_ButtonStyle, GUILayout.Width(smallButtonWidth), GUILayout.Height(buttonHeight)))
		{
			int maxCount2 = groupData.MaxTotalCount + 10;
			m_AOIModule.GM_SetGroupMaxCount(groupType, maxCount2);
			m_InputCache.set_Item(key, maxCount2.ToString());
			UpdateStatistics();
		}
		if (GUILayout.Button("-5", m_ButtonStyle, GUILayout.Width(smallButtonWidth), GUILayout.Height(buttonHeight)))
		{
			int maxCount3 = Mathf.Max(0, groupData.MaxTotalCount - 5);
			m_AOIModule.GM_SetGroupMaxCount(groupType, maxCount3);
			m_InputCache.set_Item(key, maxCount3.ToString());
			UpdateStatistics();
		}
		if (GUILayout.Button("+5", m_ButtonStyle, GUILayout.Width(smallButtonWidth), GUILayout.Height(buttonHeight)))
		{
			int maxCount4 = groupData.MaxTotalCount + 5;
			m_AOIModule.GM_SetGroupMaxCount(groupType, maxCount4);
			m_InputCache.set_Item(key, maxCount4.ToString());
			UpdateStatistics();
		}
		if (GUILayout.Button("-1", m_ButtonStyle, GUILayout.Width(smallButtonWidth), GUILayout.Height(buttonHeight)))
		{
			int maxCount5 = Mathf.Max(0, groupData.MaxTotalCount - 1);
			m_AOIModule.GM_SetGroupMaxCount(groupType, maxCount5);
			m_InputCache.set_Item(key, maxCount5.ToString());
			UpdateStatistics();
		}
		if (GUILayout.Button("+1", m_ButtonStyle, GUILayout.Width(smallButtonWidth), GUILayout.Height(buttonHeight)))
		{
			int maxCount6 = groupData.MaxTotalCount + 1;
			m_AOIModule.GM_SetGroupMaxCount(groupType, maxCount6);
			m_InputCache.set_Item(key, maxCount6.ToString());
			UpdateStatistics();
		}
		GUILayout.EndHorizontal();
	}

	private void DrawGMEntityQuotaControl(EAOIGroupType groupType, AOIEntityData entityData, float buttonHeight, float smallButtonWidth)
	{
		string key = $"Entity_{groupType}_{entityData.EntityType}";
		GUILayout.BeginHorizontal();
		GUILayout.Label("  ├ " + GetEntityName(entityData.EntityType) + ":", m_LabelStyle, GUILayout.Width(ScaleSize(200f)));
		int num = m_AOIModule.GetCollection()?.GetEntityActualVisibleCount(groupType, entityData.EntityType) ?? 0;
		Color usageColor = GetUsageColor((float)num * 100f / (float)Mathf.Max(1, entityData.MaxCount));
		Color color = GUI.color;
		GUI.color = usageColor;
		GUILayout.Label($"{num}/{entityData.MaxCount}", m_LabelStyle, GUILayout.Width(ScaleSize(120f)));
		GUI.color = color;
		GUILayout.Label($"P{entityData.Priority}", m_LabelStyle, GUILayout.Width(ScaleSize(80f)));
		if (!m_InputCache.ContainsKey(key))
		{
			m_InputCache.set_Item(key, entityData.MaxCount.ToString());
		}
		GUIStyle style = new GUIStyle(GUI.skin.textField)
		{
			fontSize = ScaleFont(36),
			normal = 
			{
				textColor = Color.white
			},
			alignment = TextAnchor.MiddleCenter
		};
		m_InputCache.set_Item(key, GUILayout.TextField(m_InputCache.get_Item(key), style, GUILayout.Width(ScaleSize(100f)), GUILayout.Height(buttonHeight)));
		if (GUILayout.Button("应用", m_ButtonStyle, GUILayout.Width(ScaleSize(100f)), GUILayout.Height(buttonHeight)) && int.TryParse(m_InputCache.get_Item(key), out var result))
		{
			m_AOIModule.GM_SetEntityMaxCount(groupType, entityData.EntityType, result);
			UpdateStatistics();
		}
		if (GUILayout.Button("-5", m_ButtonStyle, GUILayout.Width(ScaleSize(70f)), GUILayout.Height(buttonHeight)))
		{
			int maxCount = Mathf.Max(0, entityData.MaxCount - 5);
			m_AOIModule.GM_SetEntityMaxCount(groupType, entityData.EntityType, maxCount);
			m_InputCache.set_Item(key, maxCount.ToString());
			UpdateStatistics();
		}
		if (GUILayout.Button("+5", m_ButtonStyle, GUILayout.Width(ScaleSize(70f)), GUILayout.Height(buttonHeight)))
		{
			int maxCount2 = entityData.MaxCount + 5;
			m_AOIModule.GM_SetEntityMaxCount(groupType, entityData.EntityType, maxCount2);
			m_InputCache.set_Item(key, maxCount2.ToString());
			UpdateStatistics();
		}
		if (GUILayout.Button("-1", m_ButtonStyle, GUILayout.Width(ScaleSize(70f)), GUILayout.Height(buttonHeight)))
		{
			int maxCount3 = Mathf.Max(0, entityData.MaxCount - 1);
			m_AOIModule.GM_SetEntityMaxCount(groupType, entityData.EntityType, maxCount3);
			m_InputCache.set_Item(key, maxCount3.ToString());
			UpdateStatistics();
		}
		if (GUILayout.Button("+1", m_ButtonStyle, GUILayout.Width(ScaleSize(70f)), GUILayout.Height(buttonHeight)))
		{
			int maxCount4 = entityData.MaxCount + 1;
			m_AOIModule.GM_SetEntityMaxCount(groupType, entityData.EntityType, maxCount4);
			m_InputCache.set_Item(key, maxCount4.ToString());
			UpdateStatistics();
		}
		GUILayout.EndHorizontal();
	}

	private void DrawGMQuickActions()
	{
		GUILayout.Label("--- GM快捷操作 ---", m_SubTitleStyle);
		float width = ScaleSize(300f);
		float height = ScaleSize(60f);
		GUILayout.Space(ScaleSize(15f));
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("重置所有配额", m_ButtonStyle, GUILayout.Width(width), GUILayout.Height(height)))
		{
			ResetAllQuotas();
			UpdateStatistics();
		}
		if (GUILayout.Button("打印配额信息", m_ButtonStyle, GUILayout.Width(width), GUILayout.Height(height)))
		{
			m_AOIModule.GM_GetAllQuotaInfo();
		}
		GUILayout.EndHorizontal();
	}

	private void ResetAllQuotas()
	{
		m_AOIModule.GM_SetGroupMaxCount(EAOIGroupType.Building, 60);
		m_AOIModule.GM_SetEntityMaxCount(EAOIGroupType.Building, EAOIEntityType.ProductionBuilding, 40);
		m_AOIModule.GM_SetEntityMaxCount(EAOIGroupType.Building, EAOIEntityType.DecorationBuilding, 20);
		m_AOIModule.GM_SetGroupMaxCount(EAOIGroupType.Crop, 50);
		m_AOIModule.GM_SetEntityMaxCount(EAOIGroupType.Crop, EAOIEntityType.Plant, 50);
		m_AOIModule.GM_SetGroupMaxCount(EAOIGroupType.NPC, 2);
		m_AOIModule.GM_SetEntityMaxCount(EAOIGroupType.NPC, EAOIEntityType.WanderingNPC, 2);
		m_AOIModule.GM_SetEntityMaxCount(EAOIGroupType.NPC, EAOIEntityType.BuildingNPC, 2);
		m_AOIModule.GM_SetGroupMaxCount(EAOIGroupType.Kipo, 25);
		m_AOIModule.GM_SetEntityMaxCount(EAOIGroupType.Kipo, EAOIEntityType.WorkingKipo, 40);
		m_AOIModule.GM_SetEntityMaxCount(EAOIGroupType.Kipo, EAOIEntityType.IdleKipo, 20);
		m_InputCache.Clear();
	}

	private Color GetUsageColor(float usagePercent)
	{
		if (usagePercent > 100f)
		{
			return errorColor;
		}
		if (usagePercent > 90f)
		{
			return warningColor;
		}
		return textColor;
	}

	private Color GetLodColor(EAOILodLevel lod)
	{
		return lod switch
		{
			EAOILodLevel.High => Color.green, 
			EAOILodLevel.Medium => Color.yellow, 
			EAOILodLevel.Low => new Color(1f, 0.5f, 0f), 
			EAOILodLevel.None => Color.gray, 
			_ => textColor, 
		};
	}

	private string GetGroupName(EAOIGroupType groupType)
	{
		return groupType switch
		{
			EAOIGroupType.Building => "建筑", 
			EAOIGroupType.Crop => "作物", 
			EAOIGroupType.NPC => "NPC", 
			EAOIGroupType.Kipo => "基珀", 
			_ => groupType.ToString(), 
		};
	}

	private string GetEntityName(EAOIEntityType entityType)
	{
		return entityType switch
		{
			EAOIEntityType.ProductionBuilding => "生产建筑", 
			EAOIEntityType.DecorationBuilding => "装饰建筑", 
			EAOIEntityType.Plant => "植物", 
			EAOIEntityType.WanderingNPC => "闲逛NPC", 
			EAOIEntityType.BuildingNPC => "驻点NPC", 
			EAOIEntityType.WorkingKipo => "工作基珀", 
			EAOIEntityType.IdleKipo => "空闲基珀", 
			_ => entityType.ToString(), 
		};
	}

	private string GetLodName(EAOILodLevel lod)
	{
		return lod switch
		{
			EAOILodLevel.High => "高LOD(0-30m)", 
			EAOILodLevel.Medium => "中LOD(30-75m)", 
			EAOILodLevel.Low => "低LOD(75-125m)", 
			EAOILodLevel.None => "无LOD(超出范围)", 
			_ => lod.ToString(), 
		};
	}

	public void TogglePanel()
	{
		showPanel = !showPanel;
	}

	public void SetUpdateInterval(float interval)
	{
		updateInterval = Mathf.Max(0.1f, interval);
	}

	public void ForceUpdate()
	{
		UpdateStatistics();
	}

	public void ResetScrollPosition()
	{
		m_ScrollPosition = Vector2.zero;
	}

	public void ScrollToBottom()
	{
		m_ScrollPosition = new Vector2(0f, float.MaxValue);
	}

	public void SetScrollPosition(Vector2 position)
	{
		m_ScrollPosition = position;
	}

	public Vector2 GetScrollPosition()
	{
		return m_ScrollPosition;
	}

	public void SetPanelState(PanelState state)
	{
		m_CurrentState = state;
	}

	public PanelState GetPanelState()
	{
		return m_CurrentState;
	}

	public void Minimize()
	{
		m_CurrentState = PanelState.Minimized;
	}

	public void Maximize()
	{
		m_CurrentState = PanelState.Maximized;
	}

	public void RestoreNormal()
	{
		m_CurrentState = PanelState.Normal;
	}
}
