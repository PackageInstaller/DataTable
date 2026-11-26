using System.Collections.Generic;
using Azur.Core.MMap;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.Config.Bullet;
using Lens.Gameplay.Modules.BigWorld.RenderEffect;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class LinkBulletSystem : ISystem, IClass, IUpdate, ITransmit
{
	private int m_nodeIndex;

	private LinkBulletData m_linkBulletData;

	private LinkEffectBase m_linkEffect;

	private EntityHandle m_bulletHandle;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; }

	public bool isUpdateFrameAble { get; }

	public bool staticBeforeUpdateCondition { get; }

	public bool staticLateUpdateCondition { get; }

	private void StartLink()
	{
		if (m_linkEffect != null)
		{
			return;
		}
		ConfigLinkElementEffect linkElementEffect = m_linkBulletData.bulletConfig.linkBulletInfo.linkElementEffect;
		LinkNode linkNode = null;
		if (m_linkBulletData.bulletConfig.linkBulletInfo.startPointType == LinkBulletInfo.EStartPointType.FirstBullet)
		{
			linkNode = m_linkBulletData.startNode;
			if (linkNode == null)
			{
				return;
			}
		}
		else if (m_linkBulletData.bulletConfig.linkBulletInfo.startPointType == LinkBulletInfo.EStartPointType.Owner)
		{
			linkNode = ClassManager.Get<LinkNode>();
			linkNode.SetNodePosType(LinkNode.ENodePosType.Entity);
			linkNode.SetNodeOffset(linkElementEffect.start.offset);
			linkNode.SetEntityNode(m_linkBulletData.owner);
		}
		else if (m_linkBulletData.bulletConfig.linkBulletInfo.startPointType == LinkBulletInfo.EStartPointType.Shooter)
		{
			linkNode = ClassManager.Get<LinkNode>();
			linkNode.SetNodePosType(LinkNode.ENodePosType.Entity);
			linkNode.SetNodeOffset(linkElementEffect.start.offset);
			linkNode.SetEntityNode(m_linkBulletData.shotOwner);
		}
		linkNode.SetNodeIndex(m_nodeIndex);
		if (m_linkBulletData.bulletConfig.linkBulletInfo.linkType == LinkBulletInfo.ELinkType.ParallelConnection)
		{
			m_linkEffect = ClassManager.Get<ForkedLinkEffect>();
		}
		else if (m_linkBulletData.bulletConfig.linkBulletInfo.linkType == LinkBulletInfo.ELinkType.LineConnection)
		{
			m_linkEffect = ClassManager.Get<LineLinkEffect>();
			(m_linkEffect as LineLinkEffect)?.SetTargetCount(m_linkBulletData.targetCount);
		}
		m_linkEffect.SetMediaPackName(m_linkBulletData.bulletConfig.effectMediaPackName);
		linkNode.SetBindPoint(linkElementEffect.start.bindPoint);
		m_linkBulletData.SetStartNode(linkNode);
		List<LinkNode> targetNodes = m_linkBulletData.targetNodes;
		if (targetNodes != null && targetNodes.Count > 0)
		{
			for (int i = 0; i < m_linkBulletData.targetNodes.Count; i++)
			{
				Vector3.Distance(linkNode.GetLinkPos(), m_linkBulletData.targetNodes.get_Item(i).GetLinkPos());
				m_linkBulletData.targetNodes.get_Item(i).SetNodeIndex(++m_nodeIndex);
				m_linkBulletData.targetNodes.get_Item(i).SetBindPoint(linkElementEffect.end.bindPoint);
				m_linkEffect.AddNode(m_linkBulletData.targetNodes.get_Item(i));
			}
		}
		m_linkEffect.SetTotalTime(linkElementEffect.duration);
		m_linkEffect.SetStartNode(linkNode);
		m_linkEffect.SetLinkIndex(m_linkBulletData.linkIndex);
		m_linkEffect.SetCloseLink(m_linkBulletData.bulletConfig.linkBulletInfo.closeLink);
		m_linkEffect.StartLink();
	}

	private void OnRemove(LinkNode linkNode)
	{
		if (linkNode.isStartNode && m_linkBulletData.bulletConfig.linkBulletInfo.startPointType == LinkBulletInfo.EStartPointType.FirstBullet)
		{
			m_linkBulletData.StopRunning();
		}
		else if (m_linkBulletData.bulletConfig.linkBulletInfo.linkType == LinkBulletInfo.ELinkType.ParallelConnection)
		{
			if (m_linkBulletData.bulletConfig.linkBulletInfo.forkedTargetDeadProcess == EForkedTargetDeadProcess.Remove)
			{
				m_linkEffect.ReLink(linkNode);
				m_linkBulletData.targetNodes.Remove(linkNode);
				ClassManager.Free(linkNode);
			}
			else if (m_linkBulletData.bulletConfig.linkBulletInfo.forkedTargetDeadProcess == EForkedTargetDeadProcess.AdGround)
			{
				linkNode.AdGround();
			}
		}
		else if (m_linkBulletData.bulletConfig.linkBulletInfo.linkTargetDeadProcess == ELinkTargetDeadProcess.Again)
		{
			m_linkEffect.ReLink(linkNode);
			m_linkBulletData.targetNodes.Remove(linkNode);
			ClassManager.Free(linkNode);
		}
		else if (m_linkBulletData.bulletConfig.linkBulletInfo.linkTargetDeadProcess == ELinkTargetDeadProcess.AdGround)
		{
			linkNode.AdGround();
		}
	}

	public void OnReset()
	{
		m_nodeIndex = 0;
		if (m_linkEffect != null)
		{
			ClassManager.Free(m_linkEffect);
			m_linkEffect = null;
		}
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_linkBulletData = entity.GetData<LinkBulletData>();
		if (m_linkBulletData.linkBulletInfo.startPointType == LinkBulletInfo.EStartPointType.FirstBullet)
		{
			if (m_linkBulletData.targetNodes != null && m_linkBulletData.targetNodes.Count > 0)
			{
				StartLink();
			}
		}
		else
		{
			StartLink();
		}
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
		m_linkEffect?.UpdateEffect(deltaTime);
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type != ETransmitType.AddBulletLinkTarget)
		{
			return;
		}
		ConfigLinkElementEffect linkElementEffect = m_linkBulletData.bulletConfig.linkBulletInfo.linkElementEffect;
		if (args is AddLinkBulletTargetArgs addLinkBulletTargetArgs)
		{
			LinkNode linkNode = ClassManager.Get<LinkNode>();
			linkNode.SetNodePosType(LinkNode.ENodePosType.Entity);
			linkNode.SetEntityNode(addLinkBulletTargetArgs.bullet);
			linkNode.SetNodeOffset(linkElementEffect.start.offset);
			linkNode.SetReboundOffset(linkElementEffect.end.endPosInfo.reboundOffset);
			linkNode.SetNoTargetAdground(linkElementEffect.end.endPosInfo.noTargetAdground);
			linkNode.SetEvadeAdGround(linkElementEffect.end.endPosInfo.evadeAdGround);
			linkNode.RegisterDead(OnRemove);
			linkNode.SetNodeIndex(++m_nodeIndex);
			if (m_linkBulletData.isMainControl)
			{
				ServiceProxy.Instance.Get<BulletService>().SendAddBulletBattleLinkNode(m_linkBulletData.ownerUid, m_linkBulletData.UUID, linkNode.nodeIndex, linkNode.entityNode.GetData<BulletData>().UUID);
			}
			if (m_linkBulletData.linkBulletInfo.startPointType == LinkBulletInfo.EStartPointType.FirstBullet && m_nodeIndex == 1)
			{
				m_linkBulletData.SetStartNode(linkNode);
				StartLink();
				return;
			}
			m_linkBulletData.AddTargetNode(linkNode);
			m_linkEffect?.AddNode(linkNode);
			m_linkEffect?.LinkTarget(m_linkBulletData.linkIndex);
			m_linkBulletData.SetLinkIndex(m_linkBulletData.linkIndex + 1);
		}
	}
}
