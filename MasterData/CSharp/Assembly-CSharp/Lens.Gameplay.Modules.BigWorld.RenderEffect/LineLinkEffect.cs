using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.RenderEffect;

public class LineLinkEffect : LinkEffectBase
{
	public int targetCount { get; private set; }

	public void SetTargetCount(int targetCount)
	{
		this.targetCount = targetCount;
	}

	public override void StartLink()
	{
		for (int i = 0; i <= linkIndex && i < m_linkNodes.Count; i++)
		{
			ExecuteLink(i);
		}
	}

	private void ExecuteLink(int _linkIndex)
	{
		LinkNode linkNode = m_linkNodes.get_Item(_linkIndex);
		TwoNodeLinkEffect twoNodeLinkEffect = ClassManager.Get<TwoNodeLinkEffect>();
		if (_linkIndex == 0)
		{
			twoNodeLinkEffect.SetFirstNode(startNode);
			startNode.SetIsLinked(isLinked: true);
		}
		else
		{
			LinkNode linkNode2 = m_linkNodes.get_Item(_linkIndex - 1);
			twoNodeLinkEffect.SetFirstNode(linkNode2);
			linkNode2.SetIsLinked(isLinked: true);
		}
		linkNode.SetIsLinked(isLinked: true);
		twoNodeLinkEffect.SetNextNode(linkNode);
		twoNodeLinkEffect.SetMediaPackName(mediaPackName);
		twoNodeLinkEffect.SetAudioPackName(audioPackName, playAudio);
		twoNodeLinkEffect.Link();
		m_linkEffects.Add(twoNodeLinkEffect);
	}

	public override void LinkTarget(int _linkIndex)
	{
		if (_linkIndex < m_linkNodes.Count)
		{
			linkIndex = _linkIndex;
			ExecuteLink(linkIndex);
			if (targetCount > 0 && _linkIndex == targetCount - 1 && closeLink)
			{
				LinkStart();
			}
		}
	}

	private void LinkStart()
	{
		LinkNode linkNode = startNode;
		TwoNodeLinkEffect twoNodeLinkEffect = ClassManager.Get<TwoNodeLinkEffect>();
		LinkNode firstNode = m_linkNodes.get_Item(linkIndex);
		twoNodeLinkEffect.SetFirstNode(firstNode);
		linkNode.SetIsLinked(isLinked: true);
		twoNodeLinkEffect.SetNextNode(linkNode);
		twoNodeLinkEffect.SetMediaPackName(mediaPackName);
		twoNodeLinkEffect.SetAudioPackName(audioPackName, playAudio);
		twoNodeLinkEffect.Link();
		m_linkEffects.Add(twoNodeLinkEffect);
	}

	public override void ReLink(LinkNode linkNode)
	{
		base.ReLink(linkNode);
		if (!linkNode.isLinked)
		{
			return;
		}
		TwoNodeLinkEffect twoNodeLinkEffect = null;
		TwoNodeLinkEffect twoNodeLinkEffect2 = null;
		for (int i = 0; i < m_linkEffects.Count; i++)
		{
			TwoNodeLinkEffect twoNodeLinkEffect3 = m_linkEffects.get_Item(i);
			if (twoNodeLinkEffect3.nextNode.nodeIndex == linkNode.nodeIndex)
			{
				twoNodeLinkEffect = twoNodeLinkEffect3;
			}
			if (twoNodeLinkEffect3.firstNode.nodeIndex == linkNode.nodeIndex)
			{
				twoNodeLinkEffect2 = twoNodeLinkEffect3;
			}
		}
		if (closeLink)
		{
			if (twoNodeLinkEffect != null && twoNodeLinkEffect2 != null)
			{
				if (twoNodeLinkEffect.firstNode.nodeIndex == twoNodeLinkEffect2.nextNode.nodeIndex)
				{
					m_linkEffects.Remove(twoNodeLinkEffect);
					twoNodeLinkEffect.DisLink();
					ClassManager.Free(twoNodeLinkEffect);
					m_linkEffects.Remove(twoNodeLinkEffect2);
					twoNodeLinkEffect2.DisLink();
					ClassManager.Free(twoNodeLinkEffect2);
				}
				else
				{
					twoNodeLinkEffect.SetNextNode(twoNodeLinkEffect2.nextNode);
					m_linkEffects.Remove(twoNodeLinkEffect2);
					twoNodeLinkEffect2.DisLink();
					ClassManager.Free(twoNodeLinkEffect2);
				}
			}
		}
		else if (twoNodeLinkEffect != null && twoNodeLinkEffect2 != null)
		{
			twoNodeLinkEffect.SetNextNode(twoNodeLinkEffect2.nextNode);
			m_linkEffects.Remove(twoNodeLinkEffect2);
			twoNodeLinkEffect2.DisLink();
			ClassManager.Free(twoNodeLinkEffect2);
		}
		else if (twoNodeLinkEffect2 != null)
		{
			m_linkEffects.Remove(twoNodeLinkEffect2);
			twoNodeLinkEffect2.DisLink();
			ClassManager.Free(twoNodeLinkEffect2);
		}
		else if (twoNodeLinkEffect != null)
		{
			m_linkEffects.Remove(twoNodeLinkEffect);
			twoNodeLinkEffect.DisLink();
			ClassManager.Free(twoNodeLinkEffect);
		}
	}
}
