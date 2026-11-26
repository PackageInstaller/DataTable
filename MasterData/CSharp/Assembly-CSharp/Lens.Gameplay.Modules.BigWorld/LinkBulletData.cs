using System.Collections.Generic;
using Azur.Core.MMap;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.RenderEffect;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld;

public class LinkBulletData : BulletData
{
	public List<LinkNode> targetNodes { get; protected set; }

	public LinkNode startNode { get; private set; }

	public ConfigLinkBulletInfo linkBulletInfo => bulletConfig.linkBulletInfo;

	public int targetCount { get; private set; }

	public int linkIndex { get; private set; }

	public bool close => bulletConfig.linkBulletInfo.closeLink;

	public void SetStartNode(LinkNode startNode)
	{
		this.startNode = startNode;
	}

	public void SetTargetCount(int targetCount)
	{
		this.targetCount = targetCount;
	}

	public void SetLinkIndex(int linkIndex)
	{
		this.linkIndex = linkIndex;
	}

	public void AddTargetNode(LinkNode node)
	{
		if (targetNodes == null)
		{
			targetNodes = ListPool<LinkNode>.Get();
		}
		targetNodes?.Add(node);
	}

	public override void OnReset()
	{
		base.OnReset();
		targetCount = 0;
		linkIndex = 0;
		if (targetNodes != null)
		{
			for (int i = 0; i < targetNodes.Count; i++)
			{
				ClassManager.Free(targetNodes.get_Item(i));
			}
			ListPool<LinkNode>.Release(targetNodes);
			targetNodes = null;
		}
		if (startNode != null)
		{
			ClassManager.Free(startNode);
			startNode = null;
		}
	}
}
