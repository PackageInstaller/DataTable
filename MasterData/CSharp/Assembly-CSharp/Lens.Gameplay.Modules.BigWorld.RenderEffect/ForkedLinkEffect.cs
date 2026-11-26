using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.RenderEffect;

public class ForkedLinkEffect : LinkEffectBase
{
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
		twoNodeLinkEffect.SetFirstNode(startNode);
		startNode.SetIsLinked(isLinked: true);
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
		for (int i = 0; i < m_linkEffects.Count; i++)
		{
			TwoNodeLinkEffect twoNodeLinkEffect = m_linkEffects.get_Item(i);
			if (twoNodeLinkEffect.nextNode.nodeIndex == linkNode.nodeIndex)
			{
				twoNodeLinkEffect.DisLink();
				ClassManager.Free(twoNodeLinkEffect);
				m_linkEffects.RemoveAt(i);
			}
		}
	}

	public override void LinkTarget(int _linkIndex)
	{
		if (_linkIndex < m_linkNodes.Count)
		{
			linkIndex = _linkIndex;
			ExecuteLink(linkIndex);
		}
	}
}
