using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Tools.RuntimeDebug;
using UnityEngine;

namespace Lens.Framework.Avatar;

public sealed class AvatarSetterDebugView
{
	private const string AvatarSearchFieldKey = "AvatarSearch";

	private const float ListItemHeight = 24f;

	private const float AvatarItemWidth = 252f;

	private const int AvatarListDrawCount = 64;

	private const int AvatarListOverscanCount = 4;

	private static readonly Color s_selectedItemTextColor = new Color(0.35f, 1f, 0.2f, 1f);

	private static readonly Comparison<AvatarBehaviour> s_avatarComparison = CompareAvatar;

	private static readonly Comparison<Renderer> s_rendererComparison = CompareRenderer;

	private readonly List<AvatarBehaviour> m_avatars = new List<AvatarBehaviour>(64);

	private readonly List<Renderer> m_renderers = new List<Renderer>(128);

	private readonly List<ITokenSetter> m_setters = new List<ITokenSetter>(32);

	private readonly List<SetterDebugSnapshot> m_avatarSetterSnapshots = new List<SetterDebugSnapshot>(16);

	private readonly List<SetterDebugSnapshot> m_rendererSetterSnapshots = new List<SetterDebugSnapshot>(32);

	private readonly Dictionary<int, bool> m_foldStates = new Dictionary<int, bool>();

	private Vector2 m_avatarScroll;

	private Vector2 m_rendererScroll;

	private Vector2 m_setterScroll;

	private string m_avatarSearch = string.Empty;

	private bool m_singleTargetMode;

	private AvatarBehaviour m_singleTarget;

	private AvatarBehaviour m_selectedAvatar;

	private Renderer m_selectedRenderer;

	private bool m_setterSnapshotsDirty = true;

	public bool showActions { get; set; }

	public Action onSetterChanged { get; set; }

	public Action<Renderer> onOpenRendererDebugger { get; set; }

	public void OpenGlobal()
	{
		m_singleTargetMode = false;
		m_singleTarget = null;
		m_selectedAvatar = null;
		m_selectedRenderer = null;
		m_renderers.Clear();
		MarkSetterSnapshotsDirty();
		RefreshAvatarList();
	}

	public void OpenTarget(AvatarBehaviour avatar)
	{
		m_singleTargetMode = true;
		m_singleTarget = avatar;
		m_selectedAvatar = null;
		m_selectedRenderer = null;
		m_renderers.Clear();
		MarkSetterSnapshotsDirty();
		RefreshAvatarList();
		if ((bool)avatar)
		{
			SelectAvatar(avatar);
		}
	}

	public void RefreshSetterSnapshots()
	{
		m_avatarSetterSnapshots.Clear();
		m_rendererSetterSnapshots.Clear();
		m_setters.Clear();
		m_setterSnapshotsDirty = false;
		if ((bool)m_selectedAvatar)
		{
			BuildAvatarSetterSnapshots();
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
		DrawAvatarList(gui);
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
		gui.Label($"Avatars: {m_avatars.Count}", bold: false, 100f);
		if ((bool)m_selectedAvatar)
		{
			gui.Label("Selected: " + GetAvatarDisplayName(m_selectedAvatar));
		}
		else
		{
			gui.Label("Selected: (none)");
		}
		gui.EndHorizontal();
		gui.Space(4f);
	}

	private void DrawAvatarList(IDebugGui gui)
	{
		gui.BeginVertical(box: true, 280f);
		int visibleAvatarCount = GetVisibleAvatarCount();
		gui.BeginHorizontal();
		gui.Label($"AvatarBehaviour ({visibleAvatarCount}/{m_avatars.Count})", bold: true, 190f);
		if (gui.Button("Refresh", 70f))
		{
			RefreshAllAvatarList();
		}
		gui.EndHorizontal();
		gui.BeginHorizontal();
		gui.Label("Search", bold: false, 48f);
		string text = gui.SearchField("AvatarSearch", m_avatarSearch, 204f);
		if (!string.Equals(text, m_avatarSearch, StringComparison.Ordinal))
		{
			m_avatarSearch = text ?? string.Empty;
			m_avatarScroll = Vector2.zero;
		}
		gui.EndHorizontal();
		m_avatarScroll = gui.BeginScrollView(m_avatarScroll);
		DrawVisibleAvatarItems(gui, visibleAvatarCount);
		gui.EndScrollView();
		gui.EndVertical();
	}

	private void DrawVisibleAvatarItems(IDebugGui gui, int visibleCount)
	{
		if (visibleCount <= 0)
		{
			return;
		}
		int max = Mathf.Max(0, visibleCount - 1);
		int num = Mathf.Clamp(Mathf.FloorToInt(m_avatarScroll.y / 24f) - 4, 0, max);
		int num2 = Mathf.Min(visibleCount, num + 64);
		if (num > 0)
		{
			gui.Space((float)num * 24f);
		}
		int num3 = 0;
		for (int i = 0; i < m_avatars.Count; i++)
		{
			AvatarBehaviour avatarBehaviour = m_avatars.get_Item(i);
			if (!avatarBehaviour || !IsAvatarMatchSearch(avatarBehaviour))
			{
				continue;
			}
			if (num3 >= num && num3 < num2)
			{
				bool flag = (object)avatarBehaviour == m_selectedAvatar;
				string text = (flag ? ("> " + GetAvatarLabel(avatarBehaviour)) : GetAvatarLabel(avatarBehaviour));
				Color? textColor = null;
				if (flag)
				{
					textColor = s_selectedItemTextColor;
				}
				if (gui.Button(text, 252f, 24f, TextAnchor.MiddleLeft, textColor))
				{
					SelectAvatar(avatarBehaviour);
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
		if (!m_selectedAvatar)
		{
			gui.Label("Select an AvatarBehaviour");
			gui.EndVertical();
			return;
		}
		if (m_setterSnapshotsDirty)
		{
			RefreshSetterSnapshots();
		}
		m_setterScroll = gui.BeginScrollView(m_setterScroll);
		gui.Separator("Avatar Setters");
		DrawAvatarSetterList(gui);
		gui.Space(6f);
		gui.Separator("Renderer Setters");
		DrawRendererSetterList(gui);
		gui.EndScrollView();
		gui.EndVertical();
	}

	private void DrawAvatarSetterList(IDebugGui gui)
	{
		gui.Label("Avatar RenderBev Setters", bold: true);
		if (m_avatarSetterSnapshots.Count == 0)
		{
			gui.Label("No active avatar setters");
			return;
		}
		for (int i = 0; i < m_avatarSetterSnapshots.Count; i++)
		{
			SetterDebugGuiDrawer.DrawSetter(gui, m_avatarSetterSnapshots.get_Item(i), m_foldStates, showActions, OnSetterChanged);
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

	private void RefreshAvatarList()
	{
		m_avatars.Clear();
		if (m_singleTargetMode)
		{
			if ((bool)m_singleTarget)
			{
				m_avatars.Add(m_singleTarget);
			}
		}
		else
		{
			AvatarBehaviour[] array = UnityEngine.Object.FindObjectsOfType<AvatarBehaviour>(includeInactive: false);
			for (int i = 0; i < array.Length; i++)
			{
				if ((bool)array[i])
				{
					m_avatars.Add(array[i]);
				}
			}
			m_avatars.Sort(s_avatarComparison);
		}
		if (!ContainsAvatar(m_selectedAvatar))
		{
			m_selectedAvatar = null;
			m_selectedRenderer = null;
			m_renderers.Clear();
			MarkSetterSnapshotsDirty();
		}
	}

	private void RefreshAllAvatarList()
	{
		m_singleTargetMode = false;
		m_singleTarget = null;
		RefreshAvatarList();
	}

	private void SelectAvatar(AvatarBehaviour avatar)
	{
		if ((bool)avatar)
		{
			m_selectedAvatar = avatar;
			RefreshRendererList();
			MarkSetterSnapshotsDirty();
		}
	}

	private void RefreshRendererList()
	{
		m_renderers.Clear();
		m_selectedRenderer = null;
		if ((bool)m_selectedAvatar)
		{
			m_selectedAvatar.GetComponentsInChildren(includeInactive: false, m_renderers);
			m_renderers.Sort(s_rendererComparison);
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

	private void BuildAvatarSetterSnapshots()
	{
		Dictionary<ERenderId, ISetter> dictionary = m_selectedAvatar.agentProxy.Get<RenderBevAgent>()?.map;
		if (dictionary == null || dictionary.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<ERenderId, ISetter> item in dictionary)
		{
			ISetter value = item.Value;
			int foldKey = ((int)item.Key * 397) ^ SetterDebugSnapshotBuilder.GetFoldKey(value, (int)item.Key);
			m_avatarSetterSnapshots.Add(SetterDebugSnapshotBuilder.CreateSnapshot(item.Key.ToString(), value, foldKey));
		}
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

	private bool ContainsAvatar(AvatarBehaviour avatar)
	{
		if (!avatar)
		{
			return false;
		}
		for (int i = 0; i < m_avatars.Count; i++)
		{
			if ((object)m_avatars.get_Item(i) == avatar)
			{
				return true;
			}
		}
		return false;
	}

	private int GetVisibleAvatarCount()
	{
		int num = 0;
		for (int i = 0; i < m_avatars.Count; i++)
		{
			if ((bool)m_avatars.get_Item(i) && IsAvatarMatchSearch(m_avatars.get_Item(i)))
			{
				num++;
			}
		}
		return num;
	}

	private bool IsAvatarMatchSearch(AvatarBehaviour avatar)
	{
		if (string.IsNullOrEmpty(m_avatarSearch))
		{
			return true;
		}
		string avatarSearch = m_avatarSearch;
		if (GetAvatarDisplayName(avatar).IndexOf(avatarSearch, StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return avatar.GetInstanceID().ToString().IndexOf(avatarSearch, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private static int CompareAvatar(AvatarBehaviour left, AvatarBehaviour right)
	{
		int num = string.CompareOrdinal(GetAvatarDisplayName(left), GetAvatarDisplayName(right));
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

	private static string GetAvatarLabel(AvatarBehaviour avatar)
	{
		if (!avatar)
		{
			return "(null)";
		}
		return $"{GetAvatarDisplayName(avatar)} ({avatar.GetInstanceID()})";
	}

	private static string GetAvatarDisplayName(AvatarBehaviour avatar)
	{
		if (!avatar)
		{
			return "(null)";
		}
		string name = avatar.name;
		if (!string.IsNullOrWhiteSpace(name))
		{
			return name;
		}
		return avatar.GetType().Name;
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
