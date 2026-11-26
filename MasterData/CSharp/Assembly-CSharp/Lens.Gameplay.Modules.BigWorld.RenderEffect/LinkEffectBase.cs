using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.RenderEffect;

public abstract class LinkEffectBase : IClass
{
	protected List<TwoNodeLinkEffect> m_linkEffects = new List<TwoNodeLinkEffect>(8);

	protected List<LinkNode> m_linkNodes = new List<LinkNode>(16);

	public LinkNode startNode { get; private set; }

	public int duration { get; protected set; }

	public int totalTime { get; protected set; }

	public int linkIndex { get; protected set; }

	public bool isFree { get; protected set; }

	public int interval { get; protected set; }

	public string mediaPackName { get; protected set; }

	protected string audioPackName { get; private set; }

	protected bool playAudio { get; private set; }

	public bool closeLink { get; protected set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void SetLinkIndex(int _linkIndex)
	{
		linkIndex = _linkIndex;
	}

	public void SetCloseLink(bool closeLink)
	{
		this.closeLink = closeLink;
	}

	public void SetTotalTime(int totalTime)
	{
		this.totalTime = totalTime;
	}

	public void SetMediaPackName(string _mediaPackName)
	{
		mediaPackName = _mediaPackName;
	}

	public void SetAudioPackName(string _audioPackName)
	{
		audioPackName = _audioPackName;
		playAudio = true;
	}

	public void AddNode(LinkNode linkNode)
	{
		m_linkNodes.Add(linkNode);
	}

	public void SetStartNode(LinkNode linkNode)
	{
		startNode = linkNode;
		startNode.SetIsStartNode(isStartNode: true);
	}

	public abstract void StartLink();

	public abstract void LinkTarget(int linkIndex);

	public virtual void UpdateEffect(float deltaTime)
	{
		duration += (int)(deltaTime * 1000f);
		for (int i = 0; i < m_linkEffects.Count; i++)
		{
			m_linkEffects.get_Item(i).Update(deltaTime);
		}
		for (int num = m_linkEffects.Count - 1; num >= 0; num--)
		{
			TwoNodeLinkEffect twoNodeLinkEffect = m_linkEffects.get_Item(num);
			if (twoNodeLinkEffect.duration >= totalTime && totalTime > 0)
			{
				ClassManager.Free(twoNodeLinkEffect);
				m_linkEffects.RemoveAt(num);
			}
		}
	}

	public virtual void ReLink(LinkNode linkNode)
	{
		m_linkNodes.Remove(linkNode);
	}

	public virtual void OnReset()
	{
		duration = 0;
		totalTime = 0;
		interval = 0;
		mediaPackName = null;
		audioPackName = null;
		playAudio = false;
		for (int i = 0; i < m_linkEffects.Count; i++)
		{
			ClassManager.Free(m_linkEffects.get_Item(i));
		}
		m_linkNodes.Clear();
		m_linkEffects.Clear();
	}
}
