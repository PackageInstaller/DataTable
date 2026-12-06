using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using UnityEngine;
using XNode;

[CreateAssetMenu(menuName = "VR/Dungeon Design Graph")]
public class DungeonDesignGraph : NodeGraph, IDisposable
{
	private BoxCollider _baseCollider;

	private List<DDGN> _listCurrentNode = new List<DDGN>();

	private List<DDGN> _listRemoveTemp = new List<DDGN>();

	private int _waveCounter;

	public BoxCollider BaseCollider => _baseCollider;

	public List<DDGN> ListCurrentNode => _listCurrentNode;

	public int WaveCounter
	{
		get
		{
			return _waveCounter;
		}
		set
		{
			if (value > _waveCounter)
			{
				Singleton<SignalManager>.Get().Find<Signal_DungeonDesignGraph__waveCounter>()?.Invoke(value - _waveCounter);
			}
			_waveCounter = value;
		}
	}

	public void InitMe()
	{
		_baseCollider = null;
		for (int i = 0; i < nodes.Count; i++)
		{
			DDGN_start dDGN_start = nodes.get_Item(i) as DDGN_start;
			if (dDGN_start != null)
			{
				currentNode_addNew(dDGN_start);
				if (dDGN_start.Collider != null && dDGN_start.Collider.Value != null)
				{
					_baseCollider = dDGN_start.Collider.Value.GetComponent<BoxCollider>();
				}
			}
		}
		WaveCounter = 0;
	}

	public void Dispose()
	{
		for (int num = _listCurrentNode.Count - 1; num >= 0; num--)
		{
			currentNode_remove(_listCurrentNode.get_Item(num));
		}
	}

	public bool UpdateMe()
	{
		if (_listCurrentNode.Count > 0)
		{
			_listRemoveTemp.Clear();
			for (int i = 0; i < _listCurrentNode.Count; i++)
			{
				if (_listCurrentNode.get_Item(i).MyType == EnumDDGN.Start || _listCurrentNode.get_Item(i).MyType == EnumDDGN.Do || _listCurrentNode.get_Item(i).MyType == EnumDDGN.Choice)
				{
					_listCurrentNode.get_Item(i).ExecuteMe();
					_listRemoveTemp.Add(_listCurrentNode.get_Item(i));
				}
				else if (_listCurrentNode.get_Item(i).MyType == EnumDDGN.Wait)
				{
					if (!_listCurrentNode.get_Item(i).UpdateMe())
					{
						_listRemoveTemp.Add(_listCurrentNode.get_Item(i));
					}
				}
				else if (_listCurrentNode.get_Item(i).MyType == EnumDDGN.EndDungeon)
				{
					_listCurrentNode.get_Item(i).ExecuteMe();
					_listCurrentNode.Clear();
					return false;
				}
			}
			if (_listRemoveTemp.Count > 0)
			{
				for (int j = 0; j < _listRemoveTemp.Count; j++)
				{
					nodeToNext(_listRemoveTemp.get_Item(j));
				}
				UpdateMe();
			}
			return true;
		}
		return false;
	}

	public int GetMyCount(DDGN in_node)
	{
		if (in_node != null)
		{
			for (int i = 0; i < nodes.Count; i++)
			{
				if (nodes.get_Item(i) == in_node)
				{
					return i;
				}
			}
		}
		return -1;
	}

	private void currentNode_addNew(DDGN in_ggdn)
	{
		if (!(in_ggdn == null))
		{
			int nodeIndex = GetNodeIndex(in_ggdn);
			if (!_listCurrentNode.Contains(in_ggdn))
			{
				in_ggdn.Enable(this, in_enable: true);
				_listCurrentNode.Add(in_ggdn);
			}
			if (MonoSingleton<DungeonSwitchMgr>.Valid() && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData != null && MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.subType == 10)
			{
				SSReport.TutorialBattle(MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext().DungeonGameData.ID, name, nodeIndex);
			}
		}
	}

	private void currentNode_remove(DDGN in_ggdn)
	{
		if (!(in_ggdn == null))
		{
			in_ggdn.Enable(this, in_enable: false);
			_listCurrentNode.Remove(in_ggdn);
		}
	}

	private int GetNodeIndex(DDGN in_node)
	{
		DungeonDesignGraph dungeonDesignGraph = in_node?.graph as DungeonDesignGraph;
		if (dungeonDesignGraph != null)
		{
			return dungeonDesignGraph.GetMyCount(in_node);
		}
		return -1;
	}

	private void nodeToNext(DDGN in_node)
	{
		if (in_node == null)
		{
			return;
		}
		currentNode_remove(in_node);
		NodePort outputPort = in_node.GetOutputPort();
		if (outputPort == null)
		{
			Debug.LogError("get none output port");
			return;
		}
		List<DDGN> list = new List<DDGN>();
		List<NodePort> connections = outputPort.GetConnections();
		for (int i = 0; i < connections.Count; i++)
		{
			if (connections.get_Item(i) == null || !(connections.get_Item(i).node != null))
			{
				continue;
			}
			DDGN dDGN = connections.get_Item(i).node as DDGN;
			if (!(dDGN != null) || list.Contains(dDGN))
			{
				continue;
			}
			list.Add(dDGN);
			if (dDGN.MyType == EnumDDGN.Do)
			{
				if (dDGN.UseCountLimit < 0)
				{
					currentNode_addNew(dDGN);
				}
				else if (dDGN.UseCountLimit > 0 && dDGN.UseCountLimit > dDGN.UseCount)
				{
					currentNode_addNew(dDGN);
				}
			}
			else
			{
				currentNode_addNew(dDGN);
			}
		}
	}
}
