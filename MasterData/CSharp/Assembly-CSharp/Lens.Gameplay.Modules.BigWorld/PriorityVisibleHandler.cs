using System.Collections.Generic;
using System.Linq;

namespace Lens.Gameplay.Modules.BigWorld;

public class PriorityVisibleHandler : VisibleHandler
{
	private SortedList<VisibleConst.ECustomVisibleReason, bool> m_PriorityDict = new SortedList<VisibleConst.ECustomVisibleReason, bool>();

	protected override void Merge(bool visible, VisibleConst.ECustomVisibleReason reason)
	{
		m_PriorityDict.set_Item(reason, visible);
	}

	protected override void InternalRelease(VisibleConst.ECustomVisibleReason reason)
	{
		m_PriorityDict.Remove(reason);
	}

	public override bool IsShow()
	{
		if (m_PriorityDict.Keys.Count != 0)
		{
			return m_PriorityDict.Values.Last();
		}
		return m_DefaultValue;
	}

	public override void Clear()
	{
		m_PriorityDict.Clear();
	}
}
