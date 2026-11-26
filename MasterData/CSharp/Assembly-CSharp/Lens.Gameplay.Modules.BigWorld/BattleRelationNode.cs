using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class BattleRelationNode : IClass
{
	protected struct NodeConnection : IEquatable<NodeConnection>
	{
		public BattleRelationNode OtherNode;

		public int Weight;

		public override bool Equals(object obj)
		{
			if (!(obj is NodeConnection obj2))
			{
				return false;
			}
			return Equals(obj2);
		}

		public bool Equals(NodeConnection obj)
		{
			return this == obj;
		}

		public override int GetHashCode()
		{
			return OtherNode.SetInfo.GetHashCode();
		}

		public static bool operator ==(NodeConnection a, NodeConnection b)
		{
			return a.OtherNode == b.OtherNode;
		}

		public static bool operator !=(NodeConnection a, NodeConnection b)
		{
			return a.OtherNode != b.OtherNode;
		}
	}

	protected HashSet<NodeConnection> m_Connections = new HashSet<NodeConnection>();

	protected FightSetInfo SetInfo { get; set; }

	public List<FightSetInfo> EnemyCache { get; private set; } = new List<FightSetInfo>();

	public int ConnectionCount => m_Connections.Count;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		OnDispose();
		SetInfo = default;
		m_Connections.Clear();
		EnemyCache.Clear();
	}

	public void ResetWhileRemove()
	{
		m_Connections.Clear();
		EnemyCache.Clear();
	}

	public void Init(FightSetInfo setInfo, CommonArgs args)
	{
		SetInfo = setInfo;
		OnInit(args);
	}

	public void Connect2Node(BattleRelationNode node)
	{
		NodeConnection nodeConnection = FindConnection(node);
		if (nodeConnection == default(NodeConnection))
		{
			nodeConnection = new NodeConnection
			{
				OtherNode = node,
				Weight = 0
			};
			m_Connections.Add(nodeConnection);
			if (node.SetInfo.CampType != SetInfo.CampType)
			{
				EnemyCache.Add(node.SetInfo);
			}
		}
	}

	public bool Disconnect2Node(BattleRelationNode node)
	{
		NodeConnection nodeConnection = FindConnection(node);
		if (nodeConnection != default(NodeConnection))
		{
			m_Connections.Remove(nodeConnection);
			if (EnemyCache.Contains(node.SetInfo))
			{
				EnemyCache.Remove(node.SetInfo);
			}
			return true;
		}
		return false;
	}

	public bool HasConnection(BattleRelationNode node)
	{
		if (FindConnection(node) != default(NodeConnection))
		{
			return true;
		}
		return false;
	}

	protected NodeConnection FindConnection(BattleRelationNode node)
	{
		foreach (NodeConnection connection in m_Connections)
		{
			if (connection.OtherNode == node)
			{
				return connection;
			}
		}
		return default;
	}

	protected abstract void OnDispose();

	protected abstract void OnInit(CommonArgs args);

	public abstract void GetOwnEntity(ref List<EntityHandle> refList);

	public virtual void GetEnemyEntity(ref List<EntityHandle> refList)
	{
		foreach (NodeConnection connection in m_Connections)
		{
			connection.OtherNode.GetOwnEntity(ref refList);
		}
	}

	public virtual bool CanRemoveNode()
	{
		return m_Connections.Count == 0;
	}

	public virtual string GetSerializedData()
	{
		return SetInfo.BattleRelationSetType.ToName();
	}
}
