using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class RedDotNode : IClass
{
	public string name;

	public Func<RedDotNode, bool> checkRule;

	public Action<bool> onStateChanged;

	private int depthLevel;

	private int bindSystemId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool state { get; private set; }

	public RedDotNode parent { get; private set; }

	public List<RedDotNode> children { get; private set; }

	public int childCount => children?.Count ?? 0;

	public IRedDotRenderer renderer { get; set; }

	public int GetDepthLevel()
	{
		return depthLevel;
	}

	public void RefreshLevel()
	{
		int num = 0;
		if (parent != null)
		{
			num = parent.GetDepthLevel() + 1;
		}
		if (depthLevel == num)
		{
			return;
		}
		depthLevel = num;
		if (childCount <= 0)
		{
			return;
		}
		foreach (RedDotNode child in children)
		{
			child.RefreshLevel();
		}
	}

	public bool SetParent(RedDotNode parent)
	{
		bool flag = this.parent != parent;
		if (flag)
		{
			this.parent?.children?.Remove(this);
			this.parent = parent;
			this.parent?.AddChild(this);
			RefreshLevel();
		}
		return flag;
	}

	public void AddChild(RedDotNode child)
	{
		if (children == null)
		{
			children = new List<RedDotNode>();
		}
		children.Add(child);
	}

	public bool RefreshState()
	{
		bool flag = false;
		try
		{
			if (bindSystemId != 0 && AzurWorld.IntegrateMgr?.SystemUnlockModule?.Check(bindSystemId) != true)
			{
				return SetState(newState: false);
			}
			if (checkRule != null)
			{
				bool childState = HasChildNodeActive();
				flag = InvokeCheckRule(childState);
			}
			else
			{
				flag = childCount > 0 && HasLitChild();
			}
		}
		catch (Exception ex)
		{
			MJLog.LogError(ex.ToString());
		}
		return SetState(flag);
	}

	public bool SetState(bool newState)
	{
		bool flag = newState != state;
		if (flag)
		{
			state = newState;
			UpdateRenderer();
			AzurWorld.RedDotMgr.NotifyToLua(name);
			onStateChanged?.Invoke(state);
			RedDotNode redDotNode = parent;
			if (redDotNode == null)
			{
				return flag;
			}
			redDotNode.RefreshState();
		}
		return flag;
	}

	private void UpdateRenderer()
	{
		if (renderer != null)
		{
			renderer.RefreshState(state);
		}
	}

	private bool InvokeCheckRule(bool childState)
	{
		if (!childState)
		{
			return false;
		}
		return checkRule(this);
	}

	private bool HasLitChild()
	{
		if (childCount <= 0 || children == null)
		{
			return false;
		}
		foreach (RedDotNode child in children)
		{
			if (child.state)
			{
				return true;
			}
		}
		return false;
	}

	public List<string> GetAllChildrenIds()
	{
		List<string> list = new List<string>();
		CollectChildrenIds(list);
		return list;
	}

	private void CollectChildrenIds(List<string> idList)
	{
		idList.Add(name);
		if (childCount <= 0)
		{
			return;
		}
		foreach (RedDotNode child in children)
		{
			child.CollectChildrenIds(idList);
		}
	}

	public void OnReset()
	{
		name = "";
		state = false;
		parent = null;
		children?.Clear();
		checkRule = null;
		depthLevel = 0;
		bindSystemId = 0;
		if (renderer != null)
		{
			renderer.Release();
			ClassManager.Free(renderer);
			renderer = null;
		}
		onStateChanged = null;
	}

	public bool InternalRefreshState()
	{
		if (bindSystemId != 0 && AzurWorld.IntegrateMgr?.SystemUnlockModule?.Check(bindSystemId) != true)
		{
			return InternalSetState(newState: false);
		}
		bool newState;
		if (checkRule != null)
		{
			bool childState = HasChildNodeActive();
			newState = InvokeCheckRule(childState);
		}
		else
		{
			newState = childCount > 0 && HasLitChild();
		}
		return InternalSetState(newState);
	}

	public bool InternalSetState(bool newState)
	{
		bool flag = newState != state;
		if (flag)
		{
			state = newState;
			UpdateRenderer();
			onStateChanged?.Invoke(state);
			AzurWorld.RedDotMgr.NotifyToLua(name);
		}
		return flag;
	}

	public bool HasChildNodeActive()
	{
		if (childCount <= 0)
		{
			return true;
		}
		return HasLitChild();
	}

	public void BindSystemId(int systemId)
	{
		bindSystemId = systemId;
	}

	public int GetBindSystemId()
	{
		return bindSystemId;
	}
}
