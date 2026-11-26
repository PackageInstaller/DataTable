using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class HideAdvanceHandler : VisibleHandler
{
	private HashSet<VisibleConst.ECustomVisibleReason> m_HideReasons = new HashSet<VisibleConst.ECustomVisibleReason>();

	protected override void Merge(bool visible, VisibleConst.ECustomVisibleReason reason)
	{
		if (visible)
		{
			m_HideReasons.Add(reason);
		}
		else
		{
			m_HideReasons.Remove(reason);
		}
	}

	protected override void InternalRelease(VisibleConst.ECustomVisibleReason reason)
	{
		m_HideReasons.Remove(reason);
	}

	public override bool IsShow()
	{
		return m_HideReasons.Count == 0;
	}

	public override void Clear()
	{
		m_HideReasons.Clear();
	}
}
