using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageBottomGamepadCuts")]
public class PageBottomGamepadCuts : Page
{
	protected const string LEFT_MODULE = "leftModule";

	protected const string CENTER_MODULE = "centerModule";

	protected const string RIGHT_MODULE = "rightModule";

	protected const string RIGHT_VERTICAL_MODULE = "rightVerticalModule";

	protected const string ACTIVE_CONTENT = "active_content";

	protected UIBindingBinderWrap<ModuleBottomGamepadCut> m_leftModule;

	protected UIBindingBinderWrap<ModuleBottomGamepadCut> m_centerModule;

	protected UIBindingBinderWrap<ModuleBottomGamepadCut> m_rightModule;

	protected UIBindingBinderWrap<ModuleBottomGamepadCut> m_rightVerticalModule;

	protected GameObjectBinderWrapBool m_activeContent;

	public const string NAME = "pageBottomGamepadCuts";

	private Dictionary<string, List<ModuleBottomGamepadCutParam>> m_data;

	private string m_groupName;

	private Dictionary<string, BottonGamepadCutsGroup> m_nameDict = new Dictionary<string, BottonGamepadCutsGroup>(StringComparer.OrdinalIgnoreCase);

	private const string CTB_CURRENCY = "commonTopBar.Currency";

	private readonly HashSet<string> m_keepLastOffsetGroup = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "commonTopBar.Currency" };

	private string m_cacheGroupName;

	private bool m_pendingClearShow;

	private static readonly HashSet<object> s_contentForceHiddenOwners = new HashSet<object>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_leftModule = new UIBindingBinderWrap<ModuleBottomGamepadCut>("leftModule", bind, this);
		m_centerModule = new UIBindingBinderWrap<ModuleBottomGamepadCut>("centerModule", bind, this);
		m_rightModule = new UIBindingBinderWrap<ModuleBottomGamepadCut>("rightModule", bind, this);
		m_rightVerticalModule = new UIBindingBinderWrap<ModuleBottomGamepadCut>("rightVerticalModule", bind, this);
		m_activeContent = new GameObjectBinderWrapBool("active_content", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_leftModule.Dispose();
		m_centerModule.Dispose();
		m_rightModule.Dispose();
		m_rightVerticalModule.Dispose();
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		base.OnOpen();
		RefreshData();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		ExternalManager.AddEvent(EExternalEventType.BottomGamepadCutsGroupChange, OnBottomGamepadCutsGroupChange);
		if (canvas != null)
		{
			canvas.sortingOrder = 1000;
		}
	}

	public override void OnClose()
	{
		CancelPendingClearShow();
		base.OnClose();
		ExternalManager.RemoveEvent(EExternalEventType.BottomGamepadCutsGroupChange, OnBottomGamepadCutsGroupChange);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void Destroy()
	{
		CancelPendingClearShow();
		base.Destroy();
	}

	public void RefreshData()
	{
		if (!(options is PageBottonGamepadCutsOptions { paramDic: { Count: >0 } } pageBottonGamepadCutsOptions))
		{
			return;
		}
		string text = string.Empty;
		using (Dictionary<string, List<ModuleBottomGamepadCutParam>>.Enumerator enumerator = pageBottonGamepadCutsOptions.paramDic.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				text = enumerator.Current.Key;
			}
		}
		string[] array = text.Split('.', 2);
		if (array == null || array.Length != 2 || m_nameDict.ContainsKey(array[0]))
		{
			return;
		}
		BottonGamepadCutsGroup value = new BottonGamepadCutsGroup
		{
			suffixName = array[1],
			isNoListenControlChange = pageBottonGamepadCutsOptions.isNoListenControlChange
		};
		m_nameDict.Add(array[0], value);
		if (m_data == null)
		{
			m_data = pageBottonGamepadCutsOptions.paramDic;
		}
		else
		{
			foreach (KeyValuePair<string, List<ModuleBottomGamepadCutParam>> item in pageBottonGamepadCutsOptions.paramDic)
			{
				if (!m_data.ContainsKey(item.Key))
				{
					m_data.Add(item.Key, item.Value);
				}
			}
		}
		if ((pageBottonGamepadCutsOptions.isNoListenControlChange || pageBottonGamepadCutsOptions.initNoShow) && string.IsNullOrEmpty(m_cacheGroupName))
		{
			return;
		}
		string groupName;
		if (string.IsNullOrEmpty(m_cacheGroupName))
		{
			groupName = text;
		}
		else
		{
			if (!m_cacheGroupName.Contains(array[0], StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			groupName = m_cacheGroupName;
		}
		RefreshShow(groupName);
	}

	public void ClearData(string moduleOrPageName, string changeModuleOrPageName = null)
	{
		if (m_data == null || moduleOrPageName == null || !m_nameDict.Remove(moduleOrPageName))
		{
			return;
		}
		if (IsOwnedCutsGroupKey(m_cacheGroupName, moduleOrPageName))
		{
			m_cacheGroupName = null;
		}
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, List<ModuleBottomGamepadCutParam>> datum in m_data)
		{
			if (IsOwnedCutsGroupKey(datum.Key, moduleOrPageName))
			{
				list.Add(datum.Key);
			}
		}
		foreach (string item in list)
		{
			m_data.Remove(item);
		}
		if (m_data.Count <= 0)
		{
			CancelPendingClearShow();
			m_groupName = null;
			m_leftModule.Value.Clear();
			m_centerModule.Value.Clear();
			m_rightModule.Value.Clear();
			m_rightVerticalModule.Value.Clear();
			SetSelfActive(isActive: false);
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		if (!string.IsNullOrEmpty(m_groupName))
		{
			string[] array = m_groupName.Split('.', 2);
			if (array.Length == 2 && m_nameDict.TryGetValue(array[0], out var value) && value.isNoListenControlChange)
			{
				return;
			}
		}
		bool selfActive = InputManager.IsEnableGamePad && !string.IsNullOrEmpty(m_groupName);
		SetSelfActive(selfActive);
	}

	private void OnBottomGamepadCutsGroupChange(BaseEventArgs args)
	{
		if (args == null)
		{
			RequestClearShow();
		}
		if (!(args is BottomGamepadCutsEventArgs e))
		{
			return;
		}
		string text = ((!e.isLuaEvent) ? e.moduleOrPageName : e.luaTable?.SafeGet<string>("moduleOrPageName"));
		string text2 = ((!e.isLuaEvent) ? e.changeGroupName : e.luaTable?.SafeGet<string>("changeGroupName"));
		if (!string.IsNullOrEmpty(text))
		{
			string text3 = null;
			BottonGamepadCutsGroup value;
			if (!string.IsNullOrEmpty(text2))
			{
				text3 = $"{text}.{text2}";
			}
			else if (m_nameDict.TryGetValue(text, out value))
			{
				text3 = $"{text}.{value.suffixName}";
			}
			if (!string.IsNullOrEmpty(text3))
			{
				m_cacheGroupName = text3;
				RefreshShow(text3);
			}
		}
		bool num;
		if (!e.isLuaEvent)
		{
			num = e.forceShow;
		}
		else
		{
			LuaTable luaTable = e.luaTable;
			if (luaTable == null)
			{
				return;
			}
			num = luaTable.SafeGet<bool>("forceShow");
		}
		if (num)
		{
			SetSelfActive(isActive: true);
		}
	}

	private void RequestClearShow()
	{
		if (!m_pendingClearShow)
		{
			m_pendingClearShow = true;
			UpdateSource.AddAfterLateUpdateEventHandler(ApplyPendingClearShow, "PageBottomGamepadCuts.ClearShow");
		}
	}

	private void CancelPendingClearShow()
	{
		if (m_pendingClearShow)
		{
			m_pendingClearShow = false;
			UpdateSource.RemoveAfterLateUpdateEventHandler(ApplyPendingClearShow);
		}
	}

	private void ApplyPendingClearShow()
	{
		if (m_pendingClearShow)
		{
			RefreshShow(null);
		}
	}

	private static bool IsOwnedCutsGroupKey(string groupKey, string moduleOrPageName)
	{
		if (string.IsNullOrEmpty(groupKey) || string.IsNullOrEmpty(moduleOrPageName))
		{
			return false;
		}
		if (groupKey.Equals(moduleOrPageName, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return groupKey.StartsWith(moduleOrPageName + ".", StringComparison.OrdinalIgnoreCase);
	}

	private bool FindCutsParamList(out List<ModuleBottomGamepadCutParam> paramList)
	{
		paramList = null;
		Dictionary<string, List<ModuleBottomGamepadCutParam>> data = m_data;
		if (data == null || data.Count <= 0)
		{
			return false;
		}
		if (string.IsNullOrEmpty(m_groupName))
		{
			using Dictionary<string, List<ModuleBottomGamepadCutParam>>.Enumerator enumerator = m_data.GetEnumerator();
			if (enumerator.MoveNext())
			{
				KeyValuePair<string, List<ModuleBottomGamepadCutParam>> current = enumerator.Current;
				paramList = current.Value;
				m_groupName = current.Key;
			}
		}
		else
		{
			m_data.TryGetValue(m_groupName, out paramList);
		}
		return paramList != null;
	}

	private void RefreshShow(string groupName)
	{
		CancelPendingClearShow();
		if (string.IsNullOrEmpty(groupName))
		{
			m_cacheGroupName = null;
			m_groupName = null;
			m_leftModule.Value.Clear();
			m_centerModule.Value.Clear();
			m_rightModule.Value.Clear();
			m_rightVerticalModule.Value.Clear();
			if (gameObject.activeSelf)
			{
				SetSelfActive(isActive: false);
			}
			return;
		}
		if (string.Equals(m_groupName, groupName, StringComparison.OrdinalIgnoreCase))
		{
			m_cacheGroupName = null;
			if (!gameObject.activeSelf && InputManager.IsEnableGamePad)
			{
				SetSelfActive(isActive: true);
			}
			return;
		}
		m_groupName = groupName;
		if (!FindCutsParamList(out var paramList))
		{
			m_groupName = null;
		}
		else
		{
			if (string.IsNullOrEmpty(m_groupName))
			{
				return;
			}
			SetSelfActive(InputManager.IsEnableGamePad && !string.IsNullOrEmpty(m_groupName));
			bool flag = m_keepLastOffsetGroup.Contains(groupName);
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			foreach (ModuleBottomGamepadCutParam item in paramList)
			{
				if (flag)
				{
					item.keepLastOffset = true;
				}
				switch (item.cutPos)
				{
				case EPageBottomGamepadCutsPos.Left:
					flag2 = true;
					m_leftModule.Value.Refresh(item);
					break;
				case EPageBottomGamepadCutsPos.Center:
					flag3 = true;
					m_centerModule.Value.Refresh(item);
					break;
				case EPageBottomGamepadCutsPos.Right:
					flag4 = true;
					m_rightModule.Value.Refresh(item);
					break;
				case EPageBottomGamepadCutsPos.RightVertical:
					flag5 = true;
					m_rightVerticalModule.Value.Refresh(item);
					break;
				}
			}
			if (!flag2)
			{
				m_leftModule.Value.Clear();
			}
			if (!flag3)
			{
				m_centerModule.Value.Clear();
			}
			if (!flag4)
			{
				m_rightModule.Value.Clear();
			}
			if (!flag5)
			{
				m_rightVerticalModule.Value.Clear();
			}
			m_cacheGroupName = null;
			string[] array = groupName.Split('.', 2);
			if (array.Length == 2 && m_nameDict.TryGetValue(array[0], out var value))
			{
				value.suffixName = array[1];
			}
		}
	}

	private void SetSelfActive(bool isActive)
	{
		isActive &= s_contentForceHiddenOwners.Count == 0;
		m_activeContent.Value = isActive;
	}

	public static void SetContentForceHidden(object owner, bool isHidden)
	{
		if (owner != null)
		{
			if (isHidden)
			{
				s_contentForceHiddenOwners.Add(owner);
			}
			else
			{
				s_contentForceHiddenOwners.Remove(owner);
			}
			PageBottomGamepadCuts page = UIManager.GetPage<PageBottomGamepadCuts>("pageBottomGamepadCuts");
			if (page != null && page.bOpen)
			{
				page.SetSelfActive(InputManager.IsEnableGamePad && !string.IsNullOrEmpty(page.m_groupName));
			}
		}
	}
}
