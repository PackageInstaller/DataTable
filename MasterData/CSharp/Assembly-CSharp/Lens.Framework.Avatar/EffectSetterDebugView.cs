using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.RuntimeDebug;
using UnityEngine;

namespace Lens.Framework.Avatar;

public sealed class EffectSetterDebugView
{
	private const string EffectSearchFieldKey = "EffectSearch";

	private const float ListItemHeight = 24f;

	private const float EffectItemWidth = 252f;

	private const int EffectListDrawCount = 64;

	private const int EffectListOverscanCount = 4;

	private static readonly Color s_selectedItemTextColor = new Color(0.35f, 1f, 0.2f, 1f);

	private static readonly Comparison<EffectControl> s_effectComparison = CompareEffect;

	private static readonly Comparison<Renderer> s_rendererComparison = CompareRenderer;

	private readonly List<EffectControl> m_effects = new List<EffectControl>(64);

	private readonly List<Renderer> m_renderers = new List<Renderer>(128);

	private readonly List<ITokenSetter> m_setters = new List<ITokenSetter>(32);

	private readonly List<SetterDebugSnapshot> m_effectSetterSnapshots = new List<SetterDebugSnapshot>(16);

	private readonly List<SetterDebugSnapshot> m_rendererSetterSnapshots = new List<SetterDebugSnapshot>(32);

	private readonly Dictionary<int, bool> m_foldStates = new Dictionary<int, bool>();

	private Vector2 m_effectScroll;

	private Vector2 m_rendererScroll;

	private Vector2 m_setterScroll;

	private string m_effectSearch = string.Empty;

	private bool m_singleTargetMode;

	private EffectControl m_singleTarget;

	private EffectControl m_selectedEffect;

	private Renderer m_selectedRenderer;

	private bool m_setterSnapshotsDirty = true;

	public bool showActions { get; set; }

	public Action onSetterChanged { get; set; }

	public Action<Renderer> onOpenRendererDebugger { get; set; }

	public void OpenGlobal()
	{
		m_singleTargetMode = false;
		m_singleTarget = null;
		m_selectedEffect = null;
		m_selectedRenderer = null;
		m_renderers.Clear();
		MarkSetterSnapshotsDirty();
		RefreshEffectList();
	}

	public void OpenTarget(EffectControl effect)
	{
		m_singleTargetMode = true;
		m_singleTarget = effect;
		m_selectedEffect = null;
		m_selectedRenderer = null;
		m_renderers.Clear();
		MarkSetterSnapshotsDirty();
		RefreshEffectList();
		if ((bool)effect)
		{
			SelectEffect(effect);
		}
	}

	public void RefreshSetterSnapshots()
	{
		m_effectSetterSnapshots.Clear();
		m_rendererSetterSnapshots.Clear();
		m_setters.Clear();
		m_setterSnapshotsDirty = false;
		if ((bool)m_selectedEffect)
		{
			BuildEffectSetterSnapshots();
		}
		if ((bool)m_selectedRenderer)
		{
			BuildRendererSetterSnapshots();
		}
	}

	public void Draw(IDebugGui gui)
	{
		DrawToolbar(gui);
		gui.BeginHorizontal();
		DrawEffectList(gui);
		DrawRendererList(gui);
		DrawSetterPanel(gui);
		gui.EndHorizontal();
	}

	private void DrawToolbar(IDebugGui gui)
	{
		gui.BeginHorizontal();
		showActions = gui.Toggle(showActions, "Enable Actions", 140f);
		bool enabled = (bool)m_selectedRenderer && onOpenRendererDebugger != null;
		if (gui.Button("Renderer Debugger", 150f, 0f, TextAnchor.MiddleCenter, null, enabled))
		{
			onOpenRendererDebugger(m_selectedRenderer);
		}
		string text = (m_singleTargetMode ? "Mode: Target" : "Mode: Global");
		gui.Label(text, bold: false, 110f);
		gui.Label($"Effects: {m_effects.Count}", bold: false, 100f);
		if ((bool)m_selectedEffect)
		{
			gui.Label("Selected: " + GetEffectDisplayName(m_selectedEffect));
		}
		else
		{
			gui.Label("Selected: (none)");
		}
		gui.EndHorizontal();
		gui.Space(4f);
	}

	private void DrawEffectList(IDebugGui gui)
	{
		gui.BeginVertical(box: true, 280f);
		int visibleEffectCount = GetVisibleEffectCount();
		gui.BeginHorizontal();
		gui.Label($"EffectControl ({visibleEffectCount}/{m_effects.Count})", bold: true, 190f);
		if (gui.Button("Refresh", 70f))
		{
			RefreshAllEffectList();
		}
		gui.EndHorizontal();
		gui.BeginHorizontal();
		gui.Label("Search", bold: false, 48f);
		string text = gui.SearchField("EffectSearch", m_effectSearch, 204f);
		if (!string.Equals(text, m_effectSearch, StringComparison.Ordinal))
		{
			m_effectSearch = text ?? string.Empty;
			m_effectScroll = Vector2.zero;
		}
		gui.EndHorizontal();
		m_effectScroll = gui.BeginScrollView(m_effectScroll);
		DrawVisibleEffectItems(gui, visibleEffectCount);
		gui.EndScrollView();
		gui.EndVertical();
	}

	private void DrawVisibleEffectItems(IDebugGui gui, int visibleCount)
	{
		if (visibleCount <= 0)
		{
			return;
		}
		int max = Mathf.Max(0, visibleCount - 1);
		int num = Mathf.Clamp(Mathf.FloorToInt(m_effectScroll.y / 24f) - 4, 0, max);
		int num2 = Mathf.Min(visibleCount, num + 64);
		if (num > 0)
		{
			gui.Space((float)num * 24f);
		}
		int num3 = 0;
		for (int i = 0; i < m_effects.Count; i++)
		{
			EffectControl effectControl = m_effects.get_Item(i);
			if (!effectControl || !IsEffectMatchSearch(effectControl))
			{
				continue;
			}
			if (num3 >= num && num3 < num2)
			{
				bool flag = (object)effectControl == m_selectedEffect;
				string text = (flag ? ("> " + GetEffectLabel(effectControl)) : GetEffectLabel(effectControl));
				Color? textColor = null;
				if (flag)
				{
					textColor = s_selectedItemTextColor;
				}
				if (gui.Button(text, 252f, 24f, TextAnchor.MiddleLeft, textColor))
				{
					SelectEffect(effectControl);
				}
			}
			num3++;
			if (num3 >= num2)
			{
				break;
			}
		}
		if (visibleCount > num2)
		{
			gui.Space((float)(visibleCount - num2) * 24f);
		}
	}

	private void DrawRendererList(IDebugGui gui)
	{
		gui.BeginVertical(box: true, 300f);
		gui.Label($"Renderers ({m_renderers.Count})", bold: true);
		m_rendererScroll = gui.BeginScrollView(m_rendererScroll);
		for (int i = 0; i < m_renderers.Count; i++)
		{
			Renderer renderer = m_renderers.get_Item(i);
			if ((bool)renderer)
			{
				bool flag = (object)renderer == m_selectedRenderer;
				string text = (flag ? ("> " + GetRendererLabel(renderer)) : GetRendererLabel(renderer));
				Color? textColor = null;
				if (flag)
				{
					textColor = s_selectedItemTextColor;
				}
				if (gui.Button(text, 0f, 24f, TextAnchor.MiddleLeft, textColor))
				{
					m_selectedRenderer = renderer;
					MarkSetterSnapshotsDirty();
				}
			}
		}
		gui.EndScrollView();
		gui.EndVertical();
	}

	private void DrawSetterPanel(IDebugGui gui)
	{
		gui.BeginVertical(box: true);
		if (!m_selectedEffect)
		{
			gui.Label("Select an EffectControl");
			gui.EndVertical();
			return;
		}
		if (m_setterSnapshotsDirty)
		{
			RefreshSetterSnapshots();
		}
		m_setterScroll = gui.BeginScrollView(m_setterScroll);
		gui.Separator("EffectAgent Properties");
		DrawEffectSetterList(gui);
		gui.Space(6f);
		gui.Separator("Renderer Setters");
		DrawRendererSetterList(gui);
		gui.EndScrollView();
		gui.EndVertical();
	}

	private void DrawEffectSetterList(IDebugGui gui)
	{
		if (m_effectSetterSnapshots.Count == 0)
		{
			gui.Label("No active effect property setters");
			return;
		}
		for (int i = 0; i < m_effectSetterSnapshots.Count; i++)
		{
			SetterDebugGuiDrawer.DrawSetter(gui, m_effectSetterSnapshots.get_Item(i), m_foldStates);
		}
	}

	private void DrawRendererSetterList(IDebugGui gui)
	{
		if (!m_selectedRenderer)
		{
			gui.Label("Select a Renderer", bold: true);
			return;
		}
		gui.Label("Renderer Setters: " + GetRendererLabel(m_selectedRenderer), bold: true);
		if (m_rendererSetterSnapshots.Count == 0)
		{
			gui.Label("No active renderer setters");
			return;
		}
		for (int i = 0; i < m_rendererSetterSnapshots.Count; i++)
		{
			SetterDebugGuiDrawer.DrawSetter(gui, m_rendererSetterSnapshots.get_Item(i), m_foldStates, showActions, OnSetterChanged);
		}
	}

	private void RefreshEffectList()
	{
		m_effects.Clear();
		if (m_singleTargetMode)
		{
			if ((bool)m_singleTarget)
			{
				m_effects.Add(m_singleTarget);
			}
		}
		else
		{
			EffectControl[] array = UnityEngine.Object.FindObjectsOfType<EffectControl>(includeInactive: false);
			for (int i = 0; i < array.Length; i++)
			{
				if ((bool)array[i])
				{
					m_effects.Add(array[i]);
				}
			}
			m_effects.Sort(s_effectComparison);
		}
		if (!ContainsEffect(m_selectedEffect))
		{
			m_selectedEffect = null;
			m_selectedRenderer = null;
			m_renderers.Clear();
			MarkSetterSnapshotsDirty();
		}
	}

	private void RefreshAllEffectList()
	{
		m_singleTargetMode = false;
		m_singleTarget = null;
		RefreshEffectList();
	}

	private void SelectEffect(EffectControl effect)
	{
		if ((bool)effect)
		{
			m_selectedEffect = effect;
			RefreshRendererList();
			MarkSetterSnapshotsDirty();
		}
	}

	private void RefreshRendererList()
	{
		m_renderers.Clear();
		m_selectedRenderer = null;
		if ((bool)m_selectedEffect)
		{
			m_selectedEffect.CollectRenderers(m_renderers);
			RemoveNullRenderers();
			m_renderers.Sort(s_rendererComparison);
		}
	}

	private void RemoveNullRenderers()
	{
		for (int num = m_renderers.Count - 1; num >= 0; num--)
		{
			if (!m_renderers.get_Item(num))
			{
				m_renderers.RemoveAt(num);
			}
		}
	}

	private void MarkSetterSnapshotsDirty()
	{
		m_setterSnapshotsDirty = true;
	}

	private void OnSetterChanged()
	{
		MarkSetterSnapshotsDirty();
		onSetterChanged?.Invoke();
	}

	private void BuildEffectSetterSnapshots()
	{
		m_selectedEffect.Agent.CollectDebugSetterSnapshots(m_effectSetterSnapshots);
	}

	private void BuildRendererSetterSnapshots()
	{
		m_setters.Clear();
		SetterStorage.GetAllSetterNoAlloc(m_selectedRenderer, m_setters);
		if (m_setters.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_setters.Count; i++)
		{
			ITokenSetter tokenSetter = m_setters.get_Item(i);
			if (tokenSetter != null)
			{
				m_rendererSetterSnapshots.Add(SetterDebugSnapshotBuilder.CreateSnapshot(SetterDebugSnapshotBuilder.GetSetterDisplayName(tokenSetter), tokenSetter, SetterDebugSnapshotBuilder.GetFoldKey(tokenSetter, i)));
			}
		}
	}

	private bool ContainsEffect(EffectControl effect)
	{
		if (!effect)
		{
			return false;
		}
		for (int i = 0; i < m_effects.Count; i++)
		{
			if ((object)m_effects.get_Item(i) == effect)
			{
				return true;
			}
		}
		return false;
	}

	private int GetVisibleEffectCount()
	{
		int num = 0;
		for (int i = 0; i < m_effects.Count; i++)
		{
			if ((bool)m_effects.get_Item(i) && IsEffectMatchSearch(m_effects.get_Item(i)))
			{
				num++;
			}
		}
		return num;
	}

	private bool IsEffectMatchSearch(EffectControl effect)
	{
		if (string.IsNullOrEmpty(m_effectSearch))
		{
			return true;
		}
		string effectSearch = m_effectSearch;
		if (GetEffectDisplayName(effect).IndexOf(effectSearch, StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return effect.GetInstanceID().ToString().IndexOf(effectSearch, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private static int CompareEffect(EffectControl left, EffectControl right)
	{
		int num = string.CompareOrdinal(GetEffectDisplayName(left), GetEffectDisplayName(right));
		if (num != 0)
		{
			return num;
		}
		int num2 = (left ? left.GetInstanceID() : 0);
		int value = (right ? right.GetInstanceID() : 0);
		return num2.CompareTo(value);
	}

	private static int CompareRenderer(Renderer left, Renderer right)
	{
		int num = string.CompareOrdinal(left ? left.name : string.Empty, right ? right.name : string.Empty);
		if (num != 0)
		{
			return num;
		}
		int num2 = (left ? left.GetInstanceID() : 0);
		int value = (right ? right.GetInstanceID() : 0);
		return num2.CompareTo(value);
	}

	private static string GetEffectLabel(EffectControl effect)
	{
		if (!effect)
		{
			return "(null)";
		}
		return $"{GetEffectDisplayName(effect)} ({effect.GetInstanceID()})";
	}

	private static string GetEffectDisplayName(EffectControl effect)
	{
		if (!effect)
		{
			return "(null)";
		}
		string name = effect.name;
		if (!string.IsNullOrWhiteSpace(name))
		{
			return name;
		}
		return effect.GetType().Name;
	}

	private static string GetRendererLabel(Renderer renderer)
	{
		if (!renderer)
		{
			return "(null)";
		}
		return renderer.name + " (" + renderer.GetType().Name + ")";
	}
}
