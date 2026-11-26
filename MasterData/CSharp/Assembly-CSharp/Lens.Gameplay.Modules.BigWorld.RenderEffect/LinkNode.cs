using System;
using Azur.Gameplay.Table;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.RenderEffect;

public class LinkNode : IClass
{
	public enum ENodePosType
	{
		Entity,
		StaticPoint
	}

	private EventListHandler<LinkNode> m_deadHandler = new EventListHandler<LinkNode>();

	private bool m_useInWitchPos;

	private Vector3 m_evadePos;

	public ENodePosType nodePosType { get; private set; }

	public int nodeIndex { get; private set; }

	public EntityHandle entityNode { get; private set; }

	public Vector3 nodeStaticPosition { get; private set; }

	public bool noTargetAdground { get; protected set; }

	public bool evadeAdGround { get; protected set; }

	public Vector3 reboundOffset { get; protected set; }

	public Transform bonePoint { get; private set; }

	public string bindPoint { get; protected set; }

	public bool isStartNode { get; private set; }

	public bool isLinked { get; private set; }

	public Vector3 nodeOffset { get; private set; }

	public Vector3 endOffset { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetNodeIndex(int _nodeIndex)
	{
		nodeIndex = _nodeIndex;
	}

	public void SetNoTargetAdground(bool noTargetAdground)
	{
		this.noTargetAdground = noTargetAdground;
	}

	public void SetEvadeAdGround(bool evadeAdGround)
	{
		this.evadeAdGround = evadeAdGround;
	}

	public void SetReboundOffset(Vector3 reboundOffset)
	{
		this.reboundOffset = reboundOffset;
	}

	public void SetNodeStaticPosition(Vector3 nodeStaticPosition)
	{
		this.nodeStaticPosition = nodeStaticPosition;
		if (noTargetAdground && PhysicalUtility.CheckTerrian(nodeStaticPosition, Vector3.down, 20f, out var _hitPos))
		{
			this.nodeStaticPosition = _hitPos;
		}
	}

	public void SetEntityNode(EntityHandle entityHandle)
	{
		entityNode = entityHandle;
		entityNode?.GetEntity<AliveEntity>()?.handler?.onDeadHandler.Add(OnDeadHandler);
	}

	public void AdGround()
	{
		nodePosType = ENodePosType.StaticPoint;
	}

	public void SetBindPoint(string bindPoint)
	{
		this.bindPoint = bindPoint;
		IModel model = entityNode?.GetEntity<AliveEntity>().model;
		if (!string.IsNullOrEmpty(bindPoint) && model != null)
		{
			bonePoint = model.GetTransform(bindPoint);
		}
		else
		{
			bonePoint = null;
		}
	}

	public void SetIsStartNode(bool isStartNode)
	{
		this.isStartNode = isStartNode;
	}

	public void SetIsLinked(bool isLinked)
	{
		this.isLinked = isLinked;
	}

	public void RegisterDead(Action<LinkNode> node)
	{
		m_deadHandler?.Add(node);
	}

	private void OnDeadHandler(EntityHandle obj)
	{
		m_deadHandler?.Invoke(this);
		entityNode = null;
		nodePosType = ENodePosType.StaticPoint;
	}

	public void SetNodePosType(ENodePosType nodePosType)
	{
		this.nodePosType = nodePosType;
	}

	public void SetNodeOffset(Vector3 offset)
	{
		nodeOffset = offset;
	}

	public void SetEndOffset(Vector3 offset)
	{
		endOffset = offset;
	}

	public Vector3 GetLinkPos()
	{
		if (nodePosType == ENodePosType.StaticPoint)
		{
			return nodeStaticPosition;
		}
		AliveEntity entity = entityNode.GetEntity<AliveEntity>();
		Quaternion rotation = entity.data.transform.rotation;
		Vector3 position = entity.data.transform.position;
		int curSkillId = entity.data.skillSyncInfo.curSkillId;
		bool flag = false;
		if (curSkillId > 0)
		{
			TDSkillsubLogic data = TDBaseTable<TDSkillsubLogicTable, TDSkillsubLogic, int>.GetData(curSkillId);
			if (data != null && data.skillTag.Contains(12))
			{
				flag = true;
			}
		}
		if (flag && !m_useInWitchPos)
		{
			m_evadePos = position;
			m_useInWitchPos = true;
		}
		if (!flag)
		{
			m_useInWitchPos = false;
		}
		if (bonePoint != null)
		{
			Vector3 position2 = bonePoint.position;
			if (flag && evadeAdGround && PhysicalUtility.CheckTerrian(m_evadePos, Vector3.down, 20f, out var _hitPos))
			{
				return _hitPos;
			}
			if (entity.data.skillSyncInfo.isReboundTime)
			{
				return position2 + entity.data.transform.rotation * reboundOffset;
			}
			return position2 + rotation * (isStartNode ? nodeOffset : endOffset);
		}
		if (flag && evadeAdGround && PhysicalUtility.CheckTerrian(m_evadePos, Vector3.down, 20f, out var _hitPos2))
		{
			return _hitPos2;
		}
		return position + rotation * (isStartNode ? nodeOffset : endOffset);
	}

	public Quaternion GetRotation()
	{
		if (nodePosType == ENodePosType.StaticPoint)
		{
			return Quaternion.identity;
		}
		return entityNode.GetEntity<AliveEntity>().transform.rotation;
	}

	public void OnReset()
	{
		m_deadHandler.Clear();
		entityNode?.GetEntity<AliveEntity>()?.handler?.onDeadHandler?.Remove(OnDeadHandler);
		isStartNode = false;
		isLinked = false;
		entityNode = null;
		nodeIndex = 0;
		m_useInWitchPos = false;
		bonePoint = null;
		endOffset = Vector3.zero;
		nodeOffset = Vector3.zero;
	}
}
