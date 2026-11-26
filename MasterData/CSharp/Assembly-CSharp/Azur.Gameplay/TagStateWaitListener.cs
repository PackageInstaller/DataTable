using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay;

public class TagStateWaitListener
{
	private GlobalTagContainer m_container;

	private LinkedList<ITagState> m_list = new LinkedList<ITagState>();

	public void Initialize(GlobalTagContainer container)
	{
		m_container = container;
	}

	public void Resist(ITagState state)
	{
		for (LinkedListNode<ITagState> linkedListNode = m_list.Last; linkedListNode != null; linkedListNode = linkedListNode.Previous)
		{
			if (CheckWaitDependence(linkedListNode.Value, state))
			{
				m_list.AddAfter(linkedListNode, state);
				break;
			}
		}
	}

	private bool CheckWaitDependence(ITagState sou, ITagState target)
	{
		List<GameplayTag> ownedTags = target.stateData.ownedTags;
		for (int i = 0; i < ownedTags.Count; i++)
		{
			if (sou.ContainsWait(ownedTags.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}

	public void Unregist(ITagState state)
	{
		m_list.Remove(state);
	}
}
