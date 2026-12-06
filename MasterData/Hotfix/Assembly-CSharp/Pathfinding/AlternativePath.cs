using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding;

[Serializable]
[AddComponentMenu("Pathfinding/Modifiers/Alternative Path")]
[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_alternative_path.php")]
public class AlternativePath : MonoModifier
{
	public int penalty = 1000;

	public int randomStep = 10;

	private List<GraphNode> prevNodes = new List<GraphNode>();

	private int prevPenalty;

	private readonly System.Random rnd = new System.Random();

	private bool destroyed;

	public override int Order => 10;

	public override void Apply(Path p)
	{
		if (!(this == null))
		{
			ApplyNow(p.path);
		}
	}

	public override void OnDestroy()
	{
		destroyed = true;
		ClearOnDestroy();
		base.OnDestroy();
	}

	private void ClearOnDestroy()
	{
		InversePrevious();
	}

	private void InversePrevious()
	{
		if (prevNodes == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < prevNodes.Count; i++)
		{
			if (prevNodes.get_Item(i).Penalty < prevPenalty)
			{
				flag = true;
				prevNodes.get_Item(i).Penalty = 0u;
			}
			else
			{
				prevNodes.get_Item(i).Penalty = (uint)(prevNodes.get_Item(i).Penalty - prevPenalty);
			}
		}
	}

	private void ApplyNow(List<GraphNode> nodes)
	{
		InversePrevious();
		prevNodes.Clear();
		if (destroyed)
		{
			return;
		}
		if (nodes != null)
		{
			for (int i = rnd.Next(randomStep); i < nodes.Count; i += rnd.Next(1, randomStep))
			{
				nodes.get_Item(i).Penalty = (uint)(nodes.get_Item(i).Penalty + penalty);
				prevNodes.Add(nodes.get_Item(i));
			}
		}
		prevPenalty = penalty;
	}
}
