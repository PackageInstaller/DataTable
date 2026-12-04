using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using UnityEngine;

namespace Model;

public class RedDotNode
{
	private bool _hasActiveBindings;

	private bool _hasActiveParent;

	private bool _isActiveCacheDirty;

	private int _curNodeBindNum;

	private Dictionary<int, Action<int, eRedDotType>> RefreshDelegate_Mul;

	private Dictionary<int, int> RedDotResult_Mul;

	public string Key { get; private set; }

	public RedDotNode Parent { get; private set; }

	public Dictionary<string, RedDotNode> ChildNodesMap { get; private set; }

	public eRedDotType RedDotType { get; private set; }

	public Action<int, eRedDotType> RefreshDelegate { get; private set; }

	public bool IsRoot => Parent == null;

	public bool IsTail { get; set; }

	public eRedDotUnit RedDotUnit { get; private set; }

	public int RedDotResult { get; private set; }

	public int ChildCount
	{
		get
		{
			if (ChildNodesMap == null)
			{
				return 0;
			}
			return ChildNodesMap.Count;
		}
	}

	public bool IsActiveCacheDirty => _isActiveCacheDirty;

	public void Init(string value, RedDotNode parent, bool isTail = false)
	{
		Key = value;
		Parent = parent;
		IsTail = isTail;
		if (!IsTail)
		{
			ChildNodesMap = CollectionPool<Dictionary<string, RedDotNode>, KeyValuePair<string, RedDotNode>>.Get();
		}
	}

	public void SetRedDotType(eRedDotType type)
	{
		RedDotType = type;
	}

	public void SetCalcuUnit(eRedDotUnit unit)
	{
		RedDotUnit = unit;
	}

	public void OnDispose()
	{
		Key = null;
		Parent = null;
		IsTail = false;
		if (ChildNodesMap != null)
		{
			CollectionPool<Dictionary<string, RedDotNode>, KeyValuePair<string, RedDotNode>>.Release(ChildNodesMap);
		}
	}

	public bool Bind(Action<int, eRedDotType> refreshDelegate)
	{
		if (refreshDelegate == null)
		{
			Debug.LogError("红点名:" + Key + "不允许绑定空刷新回调!");
			return false;
		}
		refreshDelegate(RedDotResult, RedDotType);
		RefreshDelegate = (Action<int, eRedDotType>)Delegate.Combine(RefreshDelegate, refreshDelegate);
		_curNodeBindNum++;
		if (_curNodeBindNum == 1)
		{
			MarkActiveCacheDirty();
		}
		return true;
	}

	public void UnBind(Action<int, eRedDotType> refreshDelegate)
	{
		RefreshDelegate = (Action<int, eRedDotType>)Delegate.Remove(RefreshDelegate, refreshDelegate);
		_curNodeBindNum--;
		if (_curNodeBindNum == 0)
		{
			MarkActiveCacheDirty();
		}
	}

	private void AddMulRefreshDelegate(Action<int, eRedDotType> callback, int param)
	{
		if (RefreshDelegate_Mul == null)
		{
			RefreshDelegate_Mul = CollectionPool<Dictionary<int, Action<int, eRedDotType>>, KeyValuePair<int, Action<int, eRedDotType>>>.Get();
		}
		if (RefreshDelegate_Mul.ContainsKey(param))
		{
			Dictionary<int, Action<int, eRedDotType>> refreshDelegate_Mul = RefreshDelegate_Mul;
			refreshDelegate_Mul.set_Item(param, (Action<int, eRedDotType>)Delegate.Combine(refreshDelegate_Mul.get_Item(param), callback));
		}
		else
		{
			RefreshDelegate_Mul.Add(param, callback);
		}
		_curNodeBindNum++;
		if (_curNodeBindNum == 1)
		{
			MarkActiveCacheDirty();
		}
	}

	private void RemoveMulRefreshDelegate(Action<int, eRedDotType> callback, int param)
	{
		if (RefreshDelegate_Mul != null)
		{
			if (RefreshDelegate_Mul.ContainsKey(param))
			{
				Dictionary<int, Action<int, eRedDotType>> refreshDelegate_Mul = RefreshDelegate_Mul;
				refreshDelegate_Mul.set_Item(param, (Action<int, eRedDotType>)Delegate.Remove(refreshDelegate_Mul.get_Item(param), callback));
			}
			_curNodeBindNum--;
			if (_curNodeBindNum == 0)
			{
				MarkActiveCacheDirty();
			}
		}
	}

	public bool Bind_Mul(Action<int, eRedDotType> refreshDelegate, int param)
	{
		if (refreshDelegate == null)
		{
			Debug.LogError("红点名:" + Key + "不允许绑定空刷新回调!");
			return false;
		}
		refreshDelegate(GetMulRes(param), RedDotType);
		AddMulRefreshDelegate(refreshDelegate, param);
		return true;
	}

	public void UnBind_Mul(Action<int, eRedDotType> refreshDelegate, int param)
	{
		if (refreshDelegate != null)
		{
			RemoveMulRefreshDelegate(refreshDelegate, param);
		}
	}

	public void ChangeResult_Mul(int result, int param)
	{
		bool flag = false;
		if (RedDotResult_Mul == null)
		{
			RedDotResult_Mul = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		}
		if (!RedDotResult_Mul.ContainsKey(param))
		{
			RedDotResult_Mul.Add(param, result);
			flag = true;
		}
		else if (RedDotResult_Mul.get_Item(param) != result)
		{
			RedDotResult_Mul.set_Item(param, result);
			flag = true;
		}
		if (flag)
		{
			CalcuMulRes();
			Dispatch_Mul(param);
		}
	}

	private void CalcuMulRes()
	{
		int num = 0;
		foreach (int value in RedDotResult_Mul.Values)
		{
			num += value;
		}
		if (num != RedDotResult)
		{
			RedDotResult = num;
		}
	}

	public int GetMulRes(int param)
	{
		if (RedDotResult_Mul == null)
		{
			return 0;
		}
		if (RedDotResult_Mul.ContainsKey(param))
		{
			return RedDotResult_Mul.get_Item(param);
		}
		return 0;
	}

	private void Dispatch_Mul(int param)
	{
		if (RefreshDelegate_Mul != null && RefreshDelegate_Mul.ContainsKey(param))
		{
			RefreshDelegate_Mul.get_Item(param)?.Invoke(GetMulRes(param), RedDotType);
		}
		if (Parent != null)
		{
			Parent.RefreshResult();
		}
	}

	public void ChangeResult(int result)
	{
		if (RedDotResult != result)
		{
			RedDotResult = result;
			Dispatch();
		}
	}

	protected void RefreshResult()
	{
		if (IsTail)
		{
			return;
		}
		int redDotResult = RedDotResult;
		RedDotResult = 0;
		foreach (KeyValuePair<string, RedDotNode> item in ChildNodesMap)
		{
			RedDotResult += item.Value.RedDotResult;
		}
		if (RedDotResult != redDotResult)
		{
			Dispatch();
		}
	}

	private void Dispatch()
	{
		if (RefreshDelegate != null)
		{
			RefreshDelegate(RedDotResult, RedDotType);
		}
		if (Parent != null)
		{
			Parent.RefreshResult();
		}
	}

	public RedDotNode AddChildNode(string nodeWord, bool isTail, eRedDotType redDotType = eRedDotType.NONE, eRedDotUnit calcuUnit = eRedDotUnit.NONE)
	{
		if (ChildNodesMap == null)
		{
			ChildNodesMap = new Dictionary<string, RedDotNode>();
		}
		if (ChildNodesMap.TryGetValue(nodeWord, out var value))
		{
			if (isTail)
			{
				value.SetRedDotType(redDotType);
				value.SetCalcuUnit(calcuUnit);
			}
			Debug.Log("节点字符串:" + Key + "已存在字符串:" + nodeWord + "的子节点,不重复添加子节点!");
			return value;
		}
		value = new RedDotNode();
		value.Init(nodeWord, this, isTail);
		if (isTail)
		{
			value.SetRedDotType(redDotType);
			value.SetCalcuUnit(calcuUnit);
		}
		ChildNodesMap.Add(nodeWord, value);
		return value;
	}

	public bool RemoveChildNodeByWord(string nodeWord)
	{
		RedDotNode childNode = GetChildNode(nodeWord);
		return RemoveChildNode(childNode);
	}

	public bool RemoveChildNode(RedDotNode childNode)
	{
		if (childNode == null)
		{
			Debug.LogError("无法移除空节点!");
			return false;
		}
		if (GetChildNode(childNode.Key) != childNode)
		{
			Debug.LogError("移除的子节点单词:" + childNode.Key + "对象不是同一个,移除子节点失败!");
			return false;
		}
		ChildNodesMap.Remove(childNode.Key);
		return true;
	}

	public bool RemoveFromParent()
	{
		if (IsRoot)
		{
			Debug.LogError("当前节点是根节点，不允许从父节点移除，从父节点移除当前节点失败!");
			return false;
		}
		return Parent.RemoveChildNode(this);
	}

	public RedDotNode GetChildNode(string nodeWord)
	{
		if (!ChildNodesMap.TryGetValue(nodeWord, out var value))
		{
			Debug.Log("节点字符串:" + Key + "找不到子节点字符串:" + nodeWord + ",获取子节点失败!");
			return null;
		}
		return value;
	}

	public bool ContainWord(string nodeWord)
	{
		if (ChildNodesMap == null)
		{
			return false;
		}
		return ChildNodesMap.ContainsKey(nodeWord);
	}

	private void MarkActiveCacheDirty()
	{
		_isActiveCacheDirty = true;
		if (IsTail)
		{
			return;
		}
		foreach (RedDotNode value in ChildNodesMap.Values)
		{
			value.MarkActiveCacheDirty();
		}
	}

	public bool HasActiveParent()
	{
		if (!_isActiveCacheDirty)
		{
			return _hasActiveParent;
		}
		RecalculateActiveState();
		return _hasActiveParent;
	}

	public bool HasBindings()
	{
		if (!_isActiveCacheDirty)
		{
			return _hasActiveBindings;
		}
		RecalculateActiveState();
		return _hasActiveBindings;
	}

	private void RecalculateActiveState()
	{
		_hasActiveBindings = CalculateHasBindings();
		_hasActiveParent = false;
		if (Parent != null && (Parent.HasBindings() || Parent.HasActiveParent()))
		{
			_hasActiveParent = true;
		}
		_isActiveCacheDirty = false;
	}

	private bool CalculateHasBindings()
	{
		if (RefreshDelegate != null && RefreshDelegate.GetInvocationList().Length != 0)
		{
			return true;
		}
		if (RefreshDelegate_Mul != null && RefreshDelegate_Mul.Values.Any((Action<int, eRedDotType> d) => d != null && d.GetInvocationList().Length != 0))
		{
			return true;
		}
		return false;
	}
}
