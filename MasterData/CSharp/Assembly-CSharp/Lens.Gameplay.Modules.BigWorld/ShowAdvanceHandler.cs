using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class ShowAdvanceHandler : VisibleHandler
{
	private HashSet<VisibleConst.ECustomVisibleReason> m_ShowReasons = new HashSet<VisibleConst.ECustomVisibleReason>();

	protected override void Merge(bool visible, VisibleConst.ECustomVisibleReason reason)
	{
		if (visible)
		{
			m_ShowReasons.Add(reason);
		}
		else
		{
			m_ShowReasons.Remove(reason);
		}
	}

	protected override void InternalRelease(VisibleConst.ECustomVisibleReason reason)
	{
		m_ShowReasons.Remove(reason);
	}

	public override bool IsShow()
	{
		return m_ShowReasons.Count == 0;
	}

	public override void Clear()
	{
		m_ShowReasons.Clear();
	}
}
