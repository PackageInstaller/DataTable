using System;
using UnityEngine;

namespace GameLogic.UI;

[Serializable]
public sealed class StateNode : UIStateController.IState
{
	[SerializeField]
	private Component _node;

	public Component node
	{
		get
		{
			return _node;
		}
		set
		{
			if (value != _node)
			{
				_node = value;
				CopyComToData();
			}
		}
	}

	public override Component CopyComToData()
	{
		return node;
	}

	public override Component CopyDataToCom()
	{
		if ((bool)node)
		{
			node.gameObject.SetActive(enable);
		}
		return node;
	}

	public override Component DefauleHide()
	{
		if (node != null)
		{
			node.gameObject.SetActive(value: false);
		}
		return node;
	}

	public override Component GetComponent()
	{
		return node;
	}
}
