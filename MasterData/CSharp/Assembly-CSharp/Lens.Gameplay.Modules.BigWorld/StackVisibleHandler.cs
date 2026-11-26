using System.Collections.Generic;
using System.Linq;

namespace Lens.Gameplay.Modules.BigWorld;

public class StackVisibleHandler : VisibleHandler
{
	private LinkedList<VisibleConst.ECustomVisibleReason> m_Stack = new LinkedList<VisibleConst.ECustomVisibleReason>();

	private Dictionary<VisibleConst.ECustomVisibleReason, bool> m_RecordDict = new Dictionary<VisibleConst.ECustomVisibleReason, bool>();

	protected override void Merge(bool visible, VisibleConst.ECustomVisibleReason reason)
	{
		if (!m_RecordDict.ContainsKey(reason))
		{
			m_Stack.AddLast(reason);
			m_RecordDict.set_Item(reason, visible);
		}
		else
		{
			m_Stack.Remove(reason);
			m_Stack.AddLast(reason);
			m_RecordDict.set_Item(reason, visible);
		}
	}

	protected override void InternalRelease(VisibleConst.ECustomVisibleReason reason)
	{
		if (m_RecordDict.Remove(reason, out var _))
		{
			m_Stack.Remove(reason);
		}
	}

	public override bool IsShow()
	{
		if (m_Stack.Count != 0)
		{
			return m_RecordDict.get_Item(Enumerable.Last(m_Stack));
		}
		return m_DefaultValue;
	}

	public override void Clear()
	{
		m_Stack.Clear();
		m_RecordDict.Clear();
	}
}
