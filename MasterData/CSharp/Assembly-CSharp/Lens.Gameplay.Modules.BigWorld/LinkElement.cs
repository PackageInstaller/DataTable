using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.RenderEffect;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld;

public class LinkElement : BaseElement
{
	private ConfigTLinkElementParams m_linkElementParams;

	private List<LinkNode> m_targetNodes;

	private LinkEffectBase m_linkEffect;

	private LinkNode m_startNode;

	private int m_linkIndex;

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInf)
	{
		m_linkElementParams = param.ReadAs<ConfigTLinkElementParams>();
		ParseBase(m_linkElementParams, source, verifyInf);
		isLasting = true;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = CheckIsForever(m_linkElementParams.time) / 1000f;
	}

	public void SyncSetLinkNodes(List<BattleLinkNode> linkNodes, int linkId)
	{
		m_linkIndex = linkId;
		m_targetNodes = ListPool<LinkNode>.Get();
		if (m_linkElementParams.endPointType != TLinkElementParams.EEndPointType.ColliderTarget)
		{
			return;
		}
		for (int i = 0; i < linkNodes.Count; i++)
		{
			if (m_targetNodes.Count >= m_linkElementParams.maxLimit)
			{
				break;
			}
			LinkNode linkNode = ClassManager.Get<LinkNode>();
			BattleLinkNode battleLinkNode = linkNodes.get_Item(i);
			if (battleLinkNode.data.type == 0)
			{
				linkNode.SetNodePosType(LinkNode.ENodePosType.Entity);
				EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(battleLinkNode.data.targetUid);
				linkNode.SetEntityNode(aliveEntityByUUID);
			}
			else
			{
				linkNode.SetNodePosType(LinkNode.ENodePosType.StaticPoint);
				linkNode.SetNodeStaticPosition(battleLinkNode.data.pos.ToClientPos());
			}
			linkNode.SetNodeOffset(m_linkElementParams.linkElementEffect[0].start.offset);
			linkNode.SetReboundOffset(m_linkElementParams.linkElementEffect[0].end.endPosInfo.reboundOffset);
			linkNode.SetNoTargetAdground(m_linkElementParams.linkElementEffect[0].end.endPosInfo.noTargetAdground);
			linkNode.SetEvadeAdGround(m_linkElementParams.linkElementEffect[0].end.endPosInfo.evadeAdGround);
			linkNode.RegisterDead(OnRemove);
			m_targetNodes.Add(linkNode);
		}
	}

	public override void SetCollisionTargets(List<EntityHandle> entityHandles)
	{
		base.SetCollisionTargets(entityHandles);
		m_targetNodes = ListPool<LinkNode>.Get();
		if (m_linkElementParams.endPointType == TLinkElementParams.EEndPointType.ColliderTarget)
		{
			Vector3 startPos = Vector3.zero;
			if (m_linkElementParams.startPointType == TLinkElementParams.EStartPointType.Bullet)
			{
				if (p_creator == null || !p_creator.IsValid())
				{
					return;
				}
				startPos = p_creator.GetData<AliveData>().transform.position;
			}
			else if (m_linkElementParams.startPointType == TLinkElementParams.EStartPointType.Self)
			{
				startPos = executor.GetData<AliveData>().transform.position;
			}
			entityHandles.Sort((EntityHandle a, EntityHandle b) => Vector3.Distance(startPos, a.GetData<AliveData>().transform.position).CompareTo(Vector3.Distance(startPos, b.GetData<AliveData>().transform.position)));
			for (int num = 0; num < entityHandles.Count; num++)
			{
				if (m_targetNodes.Count >= m_linkElementParams.maxLimit)
				{
					break;
				}
				LinkNode linkNode = ClassManager.Get<LinkNode>();
				linkNode.SetNodePosType(LinkNode.ENodePosType.Entity);
				linkNode.SetEntityNode(entityHandles.get_Item(num));
				linkNode.SetNodeOffset(m_linkElementParams.linkElementEffect[0].start.offset);
				linkNode.SetEndOffset(m_linkElementParams.linkElementEffect[0].end.offset);
				linkNode.SetReboundOffset(m_linkElementParams.linkElementEffect[0].end.endPosInfo.reboundOffset);
				linkNode.SetNoTargetAdground(m_linkElementParams.linkElementEffect[0].end.endPosInfo.noTargetAdground);
				linkNode.SetEvadeAdGround(m_linkElementParams.linkElementEffect[0].end.endPosInfo.evadeAdGround);
				linkNode.RegisterDead(OnRemove);
				m_targetNodes.Add(linkNode);
			}
		}
		else
		{
			if (m_linkElementParams.endPointType != TLinkElementParams.EEndPointType.SkillTarget)
			{
				return;
			}
			AliveEntity aliveEntity = p_source?.GetEntity<AliveEntity>();
			if (aliveEntity != null && aliveEntity.IsValid())
			{
				EntityHandle lockTarget = aliveEntity.data.lockTarget;
				if (lockTarget != null && lockTarget.IsValid())
				{
					LinkNode linkNode2 = ClassManager.Get<LinkNode>();
					linkNode2.SetNodePosType(LinkNode.ENodePosType.Entity);
					linkNode2.SetEntityNode(lockTarget);
					linkNode2.SetNodeOffset(m_linkElementParams.linkElementEffect[0].start.offset);
					linkNode2.SetEndOffset(m_linkElementParams.linkElementEffect[0].end.offset);
					linkNode2.SetReboundOffset(m_linkElementParams.linkElementEffect[0].end.endPosInfo.reboundOffset);
					linkNode2.SetNoTargetAdground(m_linkElementParams.linkElementEffect[0].end.endPosInfo.noTargetAdground);
					linkNode2.SetEvadeAdGround(m_linkElementParams.linkElementEffect[0].end.endPosInfo.evadeAdGround);
					m_targetNodes.Add(linkNode2);
				}
			}
		}
	}

	private void OnRemove(LinkNode linkNode)
	{
		if (linkNode.isStartNode && m_linkElementParams.startPointType == TLinkElementParams.EStartPointType.Bullet)
		{
			free = true;
		}
		else if (m_linkElementParams.linkType == TLinkElementParams.ELinkType.ForkedLink)
		{
			if (m_linkElementParams.forkedTargetDeadProcess == EForkedTargetDeadProcess.Remove)
			{
				m_linkEffect?.ReLink(linkNode);
				m_targetNodes.Remove(linkNode);
				ClassManager.Free(linkNode);
			}
			else if (m_linkElementParams.forkedTargetDeadProcess == EForkedTargetDeadProcess.AdGround)
			{
				linkNode.AdGround();
			}
		}
		else if (m_linkElementParams.linkTargetDeadProcess == ELinkTargetDeadProcess.Again)
		{
			m_linkEffect.ReLink(linkNode);
			m_targetNodes?.Remove(linkNode);
			ClassManager.Free(linkNode);
		}
		else if (m_linkElementParams.linkTargetDeadProcess == ELinkTargetDeadProcess.AdGround)
		{
			linkNode.AdGround();
		}
	}

	public override void Execute()
	{
		base.Execute();
		StartLink();
		if (m_linkIndex == 0)
		{
			InjectTarget();
			m_linkIndex++;
		}
	}

	public override void RemoteExecute()
	{
		base.RemoteExecute();
		StartLink();
	}

	private void StartLink()
	{
		if (m_linkElementParams.linkType == TLinkElementParams.ELinkType.ForkedLink)
		{
			m_linkEffect = ClassManager.Get<ForkedLinkEffect>();
		}
		else if (m_linkElementParams.linkType == TLinkElementParams.ELinkType.LineLink)
		{
			m_linkEffect = ClassManager.Get<LineLinkEffect>();
			(m_linkEffect as LineLinkEffect)?.SetTargetCount(m_targetNodes.Count);
		}
		ConfigLinkElementEffect configLinkElementEffect = default;
		configLinkElementEffect = ((p_executeData.entityType != EEntityType.Hero) ? m_linkElementParams.linkElementEffect[0] : m_linkElementParams.linkElementEffect[1]);
		m_linkEffect.SetMediaPackName(configLinkElementEffect.mediaPackName);
		m_linkEffect.SetAudioPackName(configLinkElementEffect.audioPackName);
		LinkNode linkNode = null;
		if (m_linkElementParams.startPointType == TLinkElementParams.EStartPointType.Bullet)
		{
			if (p_creator == null || !p_creator.IsValid())
			{
				return;
			}
			linkNode = ClassManager.Get<LinkNode>();
			linkNode.SetNodePosType(LinkNode.ENodePosType.Entity);
			linkNode.SetEntityNode(p_creator);
			linkNode.SetNodeOffset(m_linkElementParams.linkElementEffect[0].start.offset);
		}
		else if (m_linkElementParams.startPointType == TLinkElementParams.EStartPointType.Self)
		{
			linkNode = ClassManager.Get<LinkNode>();
			linkNode.SetNodePosType(LinkNode.ENodePosType.Entity);
			linkNode.SetEntityNode(executor);
			linkNode.SetNodeOffset(m_linkElementParams.linkElementEffect[0].start.offset);
		}
		int num = 0;
		linkNode.SetNodeIndex(num);
		linkNode.SetBindPoint(configLinkElementEffect.start.bindPoint);
		m_startNode = linkNode;
		if (m_targetNodes.Count > 0)
		{
			for (int i = 0; i < m_targetNodes.Count; i++)
			{
				Vector3.Distance(linkNode.GetLinkPos(), m_targetNodes.get_Item(i).GetLinkPos());
				m_targetNodes.get_Item(i).SetNodeIndex(++num);
				m_targetNodes.get_Item(i).SetBindPoint(configLinkElementEffect.end.bindPoint);
				m_linkEffect.AddNode(m_targetNodes.get_Item(i));
			}
		}
		else
		{
			LinkNode linkNode2 = ClassManager.Get<LinkNode>();
			linkNode2.SetNodePosType(LinkNode.ENodePosType.StaticPoint);
			linkNode2.SetNodeStaticPosition(linkNode.GetLinkPos() + executor.GetData<AliveData>().transform.rotation * configLinkElementEffect.end.endPosInfo.noTargetOffset);
			linkNode2.SetNodeOffset(configLinkElementEffect.start.offset);
			linkNode2.SetReboundOffset(configLinkElementEffect.end.endPosInfo.reboundOffset);
			linkNode2.SetNoTargetAdground(configLinkElementEffect.end.endPosInfo.noTargetAdground);
			linkNode2.SetEvadeAdGround(configLinkElementEffect.end.endPosInfo.evadeAdGround);
			linkNode2.RegisterDead(OnRemove);
			m_targetNodes.Add(linkNode2);
		}
		m_linkEffect.SetTotalTime(configLinkElementEffect.duration);
		m_linkEffect.SetStartNode(linkNode);
		m_linkEffect.SetLinkIndex(m_linkIndex);
		m_linkEffect.SetCloseLink(m_linkElementParams.closeLink);
		m_linkEffect.StartLink();
		if (m_linkElementParams.linkType == TLinkElementParams.ELinkType.ForkedLink && m_linkIndex == 0)
		{
			m_linkEffect?.LinkTarget(m_linkIndex);
		}
	}

	protected void InjectTarget()
	{
		if (isRemote)
		{
			return;
		}
		EntityHandle entityNode = m_targetNodes.get_Item(m_linkIndex).entityNode;
		if (entityNode == null || !entityNode.IsValid())
		{
			return;
		}
		HeroReboundBehaviorData.ReboundType reboundType = HeroReboundBehaviorData.ReboundType.None;
		for (int i = 0; i < m_linkElementParams.injectElementDataList.Count; i++)
		{
			IConfigTDamageElementParams realConfig;
			using ConfigInterfaceHandle configInterfaceHandle = ConfigUObjectTable.GetConfigObject(m_linkElementParams.injectElementDataList[i]).ReadAsInterface<IConfigTDamageElementParams>(out realConfig);
			if (configInterfaceHandle.isValid && realConfig.useCountermeasures)
			{
				reboundType = realConfig.reboundType;
				break;
			}
		}
		for (int j = 0; j < m_linkElementParams.injectElementDataList.Count; j++)
		{
			UObjectId uObjectId = m_linkElementParams.injectElementDataList[j];
			CustomBattleVerifyInfo verifyInfo = CreateRelatedVerifyInfo();
			IElement element = ElementRuntimeTypeMap.ParseToElement(uObjectId);
			if (element != null)
			{
				element.SetExecutor(executor, entityNode, source);
				element?.Parse(ConfigUObjectTable.GetConfigObject(uObjectId), new SkillSourceStruct(skillId, skillIndex, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeElemConfigId, elementId)), verifyInfo);
				element.SetCustomReboundId(customReboundId);
				element.SetCustomReboundType((uint)reboundType);
				entityNode.entity.Execute(element);
			}
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		base.OnUpdate(deltaTime);
		UpdateIntervalLink();
		m_linkEffect?.UpdateEffect(deltaTime);
	}

	private void UpdateIntervalLink()
	{
		if (m_linkIndex < m_targetNodes.Count)
		{
			int num = m_linkIndex * m_linkElementParams.interval;
			if (duration * 1000f - (float)num >= (float)m_linkElementParams.interval)
			{
				m_linkEffect?.LinkTarget(m_linkIndex);
				InjectTarget();
				m_linkIndex++;
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		m_linkIndex = 0;
		if (m_targetNodes != null)
		{
			for (int i = 0; i < m_targetNodes.Count; i++)
			{
				ClassManager.Free(m_targetNodes.get_Item(i));
			}
			m_targetNodes.Clear();
			ListPool<LinkNode>.Release(m_targetNodes);
			m_targetNodes = null;
		}
		if (m_linkEffect != null)
		{
			ClassManager.Free(m_linkEffect);
			m_linkEffect = null;
		}
		if (m_startNode != null)
		{
			ClassManager.Free(m_startNode);
			m_startNode = null;
		}
	}
}
