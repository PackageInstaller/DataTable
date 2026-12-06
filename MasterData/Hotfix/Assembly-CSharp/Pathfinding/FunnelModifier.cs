using System;
using System.Collections.Generic;
using Pathfinding.Util;
using UnityEngine;

namespace Pathfinding;

[Serializable]
[AddComponentMenu("Pathfinding/Modifiers/Funnel")]
[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_funnel_modifier.php")]
public class FunnelModifier : MonoModifier
{
	public bool unwrap = true;

	public bool splitAtEveryPortal;

	public override int Order => 10;

	public override void Apply(Path p)
	{
		if (p.path == null || p.path.Count == 0 || p.vectorPath == null || p.vectorPath.Count == 0)
		{
			return;
		}
		List<Vector3> list = ListPool<Vector3>.Claim();
		List<Funnel.PathPart> list2 = Funnel.SplitIntoParts(p);
		for (int i = 0; i < list2.Count; i++)
		{
			Funnel.PathPart part = list2.get_Item(i);
			if (!part.isLink)
			{
				List<Vector3> list3 = Funnel.Calculate(Funnel.ConstructFunnelPortals(p.path, part), unwrap, splitAtEveryPortal);
				for (int j = 0; j < list3.Count; j++)
				{
					list.Add(list3.get_Item(j));
				}
				ListPool<Vector3>.Release(list3);
			}
		}
		ListPool<Funnel.PathPart>.Release(list2);
		ListPool<Vector3>.Release(p.vectorPath);
		p.vectorPath = list;
	}
}
