using System.Collections.Generic;
using UnityEngine;

namespace Poco;

public class RootNode : AbstractNode
{
	private List<AbstractNode> children;

	public RootNode()
	{
		children = new List<AbstractNode>();
		Object[] array = Object.FindObjectsOfType(typeof(GameObject));
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = (GameObject)array[i];
			if (gameObject.transform.parent == null)
			{
				children.Add(new UnityNode(gameObject));
			}
		}
	}

	public override List<AbstractNode> getChildren()
	{
		return children;
	}
}
