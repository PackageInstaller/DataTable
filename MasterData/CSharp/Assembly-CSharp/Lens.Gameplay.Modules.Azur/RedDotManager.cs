using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.UI.Utility;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class RedDotManager : BasePlay
{
	private HashSet<string> m_pendingRefreshNodes = new HashSet<string>();

	private RedDotConditionParser m_codParser = new RedDotConditionParser();

	private Dictionary<string, bool> m_tempNews = new Dictionary<string, bool>();

	private Dictionary<int, HashSet<string>> m_systemId2RedDot = new Dictionary<int, HashSet<string>>();

	private bool refreshDirty;

	private int startRefreshLevel;

	private Dictionary<int, HashSet<string>> level2RefreshNodes = new Dictionary<int, HashSet<string>>();

	private Comparison<RedDotNode> RedDotCmpFunc = (RedDotNode node1, RedDotNode node2) =>
	{
		int depthLevel = node1.GetDepthLevel();
		int depthLevel2 = node2.GetDepthLevel();
		if (depthLevel > depthLevel2)
		{
			return -1;
		}
		return (depthLevel < depthLevel2) ? 1 : 0;
	};

	private bool debugShowRefreshInfo;

	private Dictionary<GameObject, string> bindRenderGO2RedStr = new Dictionary<GameObject, string>();

	private Dictionary<string, GameObject> redStr2BindRenderGO = new Dictionary<string, GameObject>();

	private const string REDDOTKEY = "RedDot_New";

	private Dictionary<string, string> bind2LuaNode = new Dictionary<string, string>();

	private Action<string> luaCallBack;

	public RedDotNode root { get; private set; }

	public Dictionary<string, RedDotNode> nodeMap { get; private set; } = new Dictionary<string, RedDotNode>();

	protected override void OnCreate()
	{
		root = RegistRedDot("root", null, null, false, 0);
		EventAdapter<ESystemUnlockEvent>.GetInstance().Listen(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockChanged);
	}

	public void RegistCheckFunc(string id, Func<RedDotNode, bool> check = null, bool isRefresh = false)
	{
		m_codParser.Register(id, check);
	}

	public RedDotNode RegistRedDot(string id, RedDotNode parent, Func<RedDotNode, bool> check = null, bool isRefresh = false, int systemId = 0)
	{
		if (!nodeMap.TryGetValue(id, out var value))
		{
			value = ClassManager.Get<RedDotNode>();
			nodeMap.set_Item(id, value);
		}
		value.name = id;
		value.checkRule = check ?? m_codParser.GetCheckRule(id);
		SetParentAndMarkDirty(value, parent ?? root);
		BindSystemId(value, systemId);
		if (isRefresh)
		{
			value.RefreshState();
		}
		else
		{
			m_pendingRefreshNodes.Add(id);
		}
		return value;
	}

	public RedDotNode RegistRedDot(string id, Func<RedDotNode, bool> check = null, bool isRefresh = false, int systemId = 0)
	{
		return RegistRedDot(id, root, check, isRefresh, systemId);
	}

	public RedDotNode RegistRedDot(string id, GameObject renderGo, RedDotNode parent = null, Func<RedDotNode, bool> check = null, bool isRefresh = false, int systemId = 0)
	{
		RedDotNode result = RegistRedDot(id, parent, check, isRefresh, systemId);
		BindRedDotRenderer(id, new RedDotRenderConfig(renderGo));
		return result;
	}

	public void BindSystemId(string nodeName, int systemId)
	{
		if (nodeMap.TryGetValue(nodeName, out var value))
		{
			BindSystemId(value, systemId);
		}
	}

	public void BindSystemId(RedDotNode node, int systemId)
	{
		if (systemId != 0)
		{
			node.BindSystemId(systemId);
			if (!m_systemId2RedDot.TryGetValue(systemId, out var value))
			{
				value = new HashSet<string>();
				m_systemId2RedDot.set_Item(systemId, value);
			}
			value.Add(node.name);
		}
	}

	private void OnSystemUnlockChanged(ESystemUnlockEvent evt, VarList args)
	{
		if (args == null)
		{
			return;
		}
		int key = args.GetInt(0);
		if (!m_systemId2RedDot.TryGetValue(key, out var value))
		{
			return;
		}
		foreach (string item in value)
		{
			MarkDirty(item);
		}
	}

	public void RefeshAllSystemRedDots()
	{
		foreach (KeyValuePair<int, HashSet<string>> item in m_systemId2RedDot)
		{
			foreach (string item2 in item.Value)
			{
				AzurWorld.RedDotMgr.RefreshRedDot(item2);
			}
		}
	}

	public RedDotNode BuildRedDotByConfig(string name)
	{
		if (nodeMap.TryGetValue(name, out var value))
		{
			return value;
		}
		RedDotNode result = BuildTreeStructure(name);
		RefreshPendingNodes();
		return result;
	}

	private RedDotNode BuildTreeStructure(string name)
	{
		TDReddot dataByName = TDReddotTable.GetDataByName(name);
		if (dataByName != null)
		{
			TDReddot data = TDBaseTable<TDReddotTable, TDReddot, int>.GetData(dataByName.parentId);
			string name2 = ((data != null) ? data.name : "root");
			RedDotNode redDot = GetRedDot(name2);
			RedDotNode result = RegistRedDot(name, redDot);
			RedDotRenderConfig config = new RedDotRenderConfig(dataByName.path, (ERedDotRenderType)dataByName.type);
			BindRedDotRenderer(name, config);
			List<string> children = TDReddotTable.GetChildren(name);
			if (children != null)
			{
				foreach (string item in children)
				{
					BuildTreeStructure(item);
				}
			}
			return result;
		}
		return null;
	}

	public void RefreshImmediately()
	{
	}

	public void RefreshPendingNodes()
	{
		RefreshPendingNodesOpted();
	}

	public void RefreshPendingNodesOpted()
	{
		try
		{
			if (m_pendingRefreshNodes.Count == 0)
			{
				return;
			}
			List<RedDotNode> list = ListPool2<RedDotNode>.Get();
			foreach (string pendingRefreshNode in m_pendingRefreshNodes)
			{
				if (nodeMap.TryGetValue(pendingRefreshNode, out var value))
				{
					list.Add(value);
				}
			}
			if (list.Count == 0)
			{
				ListPool2<RedDotNode>.Release(list);
				m_pendingRefreshNodes.Clear();
				return;
			}
			list.Sort(RedDotCmpFunc);
			List<RedDotNode> list2 = ListPool2<RedDotNode>.Get();
			int num = 0;
			int num2 = list.get_Item(0).GetDepthLevel();
			int num3 = num2;
			for (int i = 0; i < list.Count; i++)
			{
				RedDotNode redDotNode = list.get_Item(i);
				if (redDotNode.GetDepthLevel() != num2)
				{
					break;
				}
				list2.Add(redDotNode);
				num++;
			}
			int num4 = list2.Count;
			int num5 = 0;
			while (num4 > 0)
			{
				RedDotNode redDotNode2 = list2.get_Item(num5);
				if (redDotNode2.InternalRefreshState() && redDotNode2.parent != null)
				{
					if (!m_pendingRefreshNodes.Contains(redDotNode2.parent.name))
					{
						m_pendingRefreshNodes.Add(redDotNode2.parent.name);
						list2.Add(redDotNode2.parent);
						num4++;
					}
					else
					{
						_ = debugShowRefreshInfo;
					}
				}
				num5++;
				num4--;
				if (num4 != 0 && num2 == redDotNode2.GetDepthLevel())
				{
					continue;
				}
				if (num < list.Count)
				{
					num3 = ((num4 != 0) ? redDotNode2.GetDepthLevel() : list.get_Item(num).GetDepthLevel());
					_ = debugShowRefreshInfo;
					num2 = num3;
					for (int j = num; j < list.Count; j++)
					{
						RedDotNode redDotNode3 = list.get_Item(j);
						if (redDotNode3.GetDepthLevel() != num2)
						{
							break;
						}
						list2.Add(redDotNode3);
						num++;
						num4++;
					}
				}
				else
				{
					num3 = redDotNode2.GetDepthLevel();
					if (debugShowRefreshInfo)
					{
					}
					num2 = num3;
				}
			}
			ListPool2<RedDotNode>.Release(list);
			ListPool2<RedDotNode>.Release(list2);
			m_pendingRefreshNodes.Clear();
		}
		catch (Exception arg)
		{
			MJLog.LogError("RedDot batch aborted: {0}", arg);
			m_pendingRefreshNodes?.Clear();
		}
	}

	public void UnRegistRedDot(string id)
	{
		if (nodeMap.TryGetValue(id, out var value))
		{
			ReleaseRedDot(value);
		}
	}

	private void SetParentAndMarkDirty(RedDotNode node, RedDotNode parent)
	{
		RedDotNode parent2 = node.parent;
		if (node.SetParent(parent))
		{
			if (parent2 != null)
			{
				MarkDirty(parent2.name);
			}
			if (node.parent != null)
			{
				MarkDirty(node.parent.name);
			}
		}
	}

	private void ReleaseRedDot(RedDotNode node, bool isReleaseChildren = false)
	{
		nodeMap.Remove(node.name);
		m_pendingRefreshNodes.Remove(node.name);
		if (node.childCount > 0)
		{
			foreach (RedDotNode child in node.children)
			{
				ReleaseRedDot(child, isReleaseChildren: true);
			}
		}
		RemoveSystemIdBinding(node);
		HandleRedDotRenderUnBinding(node);
		if (!isReleaseChildren)
		{
			SetParentAndMarkDirty(node, null);
		}
		node.onStateChanged = null;
		ClassManager.Free(node);
	}

	private void RemoveSystemIdBinding(RedDotNode node)
	{
		int bindSystemId = node.GetBindSystemId();
		if (bindSystemId != 0 && m_systemId2RedDot.TryGetValue(bindSystemId, out var value))
		{
			value.TryRemove(node.name);
			if (value.Count == 0)
			{
				m_systemId2RedDot.TryRemove(bindSystemId);
			}
		}
	}

	public void RefreshRedDot(string id)
	{
		if (nodeMap.TryGetValue(id, out var value))
		{
			value.RefreshState();
		}
	}

	public void MarkDirty(string id)
	{
		if (id == null)
		{
			LogNullDirtyId("MarkDirty");
		}
		else
		{
			m_pendingRefreshNodes.Add(id);
		}
	}

	public void MarkDirtyTree(string id)
	{
		if (id == null)
		{
			LogNullDirtyId("MarkDirtyTree");
			return;
		}
		m_pendingRefreshNodes.Add(id);
		if (nodeMap.TryGetValue(id, out var value))
		{
			MarkDirtyAllChildren(value);
		}
	}

	private void MarkDirtyAllChildren(RedDotNode node)
	{
		if (node == null || node.childCount == 0)
		{
			return;
		}
		foreach (RedDotNode child in node.children)
		{
			m_pendingRefreshNodes.Add(child.name);
			MarkDirtyAllChildren(child);
		}
	}

	public void RefreshRedDots(IEnumerable<string> ids)
	{
		if (ids == null)
		{
			return;
		}
		foreach (string id in ids)
		{
			if (id == null)
			{
				LogNullDirtyId("RefreshRedDots");
			}
			else
			{
				m_pendingRefreshNodes.Add(id);
			}
		}
	}

	private void LogNullDirtyId(string api)
	{
		MJLog.LogError("RedDot {0} got null id, ignored. Stack:\n{1}", api, Environment.StackTrace);
	}

	public bool ForceSetRedDotState(string name, bool state)
	{
		if (!nodeMap.TryGetValue(name, out var value))
		{
			return false;
		}
		return value.SetState(state);
	}

	public void BindRedDotRenderer(string id, RedDotRenderConfig config)
	{
		RedDotNode redDot = GetRedDot(id);
		if (redDot != null && config.IsValid)
		{
			EnsureNodeRenderer(redDot);
			CheckRedDotRenderBinding(id, config.externalGameObject);
			redDot.renderer.Bind(config);
			redDot.renderer.RefreshState(redDot.state);
		}
	}

	public void BindRedDotRenderer(string id, string rootPath, ERedDotRenderType type = ERedDotRenderType.Normal, ERedDotPosition pos = ERedDotPosition.TopRight)
	{
		RedDotRenderConfig config = new RedDotRenderConfig(rootPath, type, pos);
		BindRedDotRenderer(id, config);
	}

	public void BindRedDotRenderer(string id, GameObject go)
	{
		if (!(go == null))
		{
			RedDotRenderConfig config = new RedDotRenderConfig(go);
			BindRedDotRenderer(id, config);
		}
	}

	public void BindRedDotRenderer(string id, RedDotConfigBuilder builder)
	{
		if (builder != null)
		{
			BindRedDotRenderer(id, builder.Build());
		}
	}

	private void EnsureNodeRenderer(RedDotNode node)
	{
		if (node.renderer == null)
		{
			node.renderer = ClassManager.Get<RedDotRenderer>();
			node.renderer.id = node.name;
		}
	}

	public void UnBindRedDotRenderer(string name)
	{
		RedDotNode redDot = GetRedDot(name);
		if (redDot != null && redDot.renderer != null)
		{
			HandleRedDotRenderUnBinding(redDot);
			redDot.renderer.Release();
			ClassManager.Free(redDot.renderer);
			redDot.renderer = null;
		}
	}

	public void BindRedDotAction(string name, Action<bool> onStateChanged, bool isRefreshImmediately = true)
	{
		RedDotNode redDot = GetRedDot(name);
		if (redDot != null)
		{
			redDot.onStateChanged = (Action<bool>)Delegate.Combine(redDot.onStateChanged, onStateChanged);
			if (isRefreshImmediately)
			{
				onStateChanged?.Invoke(redDot.state);
			}
		}
	}

	public void UnBindRedDotAction(string name, Action<bool> onStateChanged)
	{
		RedDotNode redDot = GetRedDot(name);
		if (redDot != null)
		{
			redDot.onStateChanged = (Action<bool>)Delegate.Remove(redDot.onStateChanged, onStateChanged);
		}
	}

	private void CheckRedDotRenderBinding(string newRedStr, GameObject newBindRedGo)
	{
		if (newBindRedGo == null)
		{
			return;
		}
		if (bindRenderGO2RedStr.TryGetValue(newBindRedGo, out var value))
		{
			if (value == newRedStr)
			{
				return;
			}
			UnBindRedDotRenderer(value);
		}
		if (redStr2BindRenderGO.TryGetValue(newRedStr, out var value2))
		{
			bindRenderGO2RedStr.Remove(value2);
		}
		bindRenderGO2RedStr.set_Item(newBindRedGo, newRedStr);
		redStr2BindRenderGO.set_Item(newRedStr, newBindRedGo);
	}

	private void HandleRedDotRenderUnBinding(RedDotNode node)
	{
		if (node != null && node.renderer != null)
		{
			string name = node.name;
			GameObject renderGO = node.renderer.GetRenderGO();
			if (renderGO != null)
			{
				bindRenderGO2RedStr.Remove(renderGO);
				redStr2BindRenderGO.Remove(name);
			}
		}
	}

	public RedDotNode GetRedDot(string name)
	{
		nodeMap.TryGetValue(name, out var value);
		return value;
	}

	public bool GetRedDotState(string name, bool isRefresh = false)
	{
		if (isRefresh)
		{
			RefreshRedDot(name);
		}
		return GetRedDot(name)?.state ?? false;
	}

	public List<string> GetAllChildrenIds(string name)
	{
		if (!nodeMap.TryGetValue(name, out var value))
		{
			return null;
		}
		return value.GetAllChildrenIds();
	}

	public void MarkNew(string k)
	{
		if (!m_tempNews.TryGetValue(k, out var value))
		{
			value = false;
		}
		if (!value)
		{
			GameUtil.SetLocalValue("RedDot_New_" + k, 1);
			m_tempNews.set_Item(k, true);
		}
	}

	public void ClearNew(string k)
	{
		if (!m_tempNews.TryGetValue(k, out var value))
		{
			value = true;
		}
		if (value)
		{
			GameUtil.ClearLocalValue("RedDot_New_" + k);
			m_tempNews.set_Item(k, false);
		}
	}

	public bool HaveNew(string k)
	{
		if (!m_tempNews.TryGetValue(k, out var value))
		{
			value = GameUtil.GetLocalIntVal("RedDot_New_" + k) == 1;
			m_tempNews.set_Item(k, value);
		}
		return value;
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_pendingRefreshNodes.Count > 0)
		{
			RefreshPendingNodes();
		}
	}

	protected override void OnDispose()
	{
		foreach (KeyValuePair<string, RedDotNode> item in nodeMap)
		{
			ClassManager.Free(item.Value);
		}
		EventAdapter<ESystemUnlockEvent>.GetInstance().Cancel(ESystemUnlockEvent.UpdateSystem, OnSystemUnlockChanged);
		nodeMap.Clear();
		m_pendingRefreshNodes.Clear();
		m_systemId2RedDot.Clear();
		bindRenderGO2RedStr?.Clear();
		redStr2BindRenderGO?.Clear();
		root = null;
		bind2LuaNode.Clear();
		m_tempNews.Clear();
	}

	public void RegistOnStateChanged(Action<string> onChanged)
	{
		luaCallBack = onChanged;
	}

	public void UnRegistOnStateChanged()
	{
		luaCallBack = null;
	}

	public void BindLuaNode(string id, string luaKey)
	{
		bind2LuaNode.TryAdd(id, luaKey);
	}

	public void NotifyToLua(string id)
	{
		if (bind2LuaNode.TryGetValue(id, out var value))
		{
			GetRedDotState(id);
			luaCallBack?.Invoke(value);
		}
	}

	public RedDotNode RegistRedDotWithPrefix(string key, Func<RedDotNode, bool> check = null, bool isRefresh = false, int systemId = 0)
	{
		if (string.IsNullOrEmpty(key))
		{
			return null;
		}
		int num = key.LastIndexOf('_');
		if (num < 0 || num == 0 || num == key.Length - 1)
		{
			return RegistRedDot(key, null, check, isRefresh);
		}
		string text = key.Substring(0, num);
		RedDotNode redDotNode = GetRedDot(text);
		if (redDotNode == null)
		{
			redDotNode = RegistRedDotWithPrefix(text);
		}
		return RegistRedDot(key, redDotNode, check, isRefresh, systemId);
	}
}
