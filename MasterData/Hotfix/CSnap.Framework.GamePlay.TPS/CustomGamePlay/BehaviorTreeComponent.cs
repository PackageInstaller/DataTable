using System.Collections.Generic;
using CSnap.Core;
using NodeCanvas.BehaviourTrees;
using NodeCanvas.Framework;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class BehaviorTreeComponent : BaseComponent
{
	public Dictionary<string, List<Graph>> behaviorTreeAssets = new Dictionary<string, List<Graph>>();

	public Dictionary<string, BehaviourTree> templateTree = new Dictionary<string, BehaviourTree>();

	public bool TryGetGraphInstance(string path, out Graph btAsset)
	{
		if (behaviorTreeAssets.TryGetValue(path, out var value) && value.Count > 0)
		{
			int index = value.Count - 1;
			btAsset = value.get_Item(index);
			value.RemoveAt(index);
			return true;
		}
		btAsset = null;
		return false;
	}

	public void AddGraphInstance(string path, Graph btAsset)
	{
		if (!string.IsNullOrEmpty(path))
		{
			if (behaviorTreeAssets.TryGetValue(path, out var value))
			{
				value.Add(btAsset);
				return;
			}
			behaviorTreeAssets.Add(path, new List<Graph> { btAsset });
		}
	}

	public bool TryGetTemplateBehaviorTree(string path, out BehaviourTree btAsset)
	{
		if (templateTree.TryGetValue(path, out btAsset))
		{
			return true;
		}
		return false;
	}

	public void AddTemplateBehaviorTree(string path, BehaviourTree btAsset)
	{
		if (templateTree.ContainsKey(path))
		{
			templateTree.set_Item(path, btAsset);
		}
		else
		{
			templateTree.Add(path, btAsset);
		}
	}

	public override void OnReset()
	{
		behaviorTreeAssets.Clear();
		templateTree.Clear();
	}
}
