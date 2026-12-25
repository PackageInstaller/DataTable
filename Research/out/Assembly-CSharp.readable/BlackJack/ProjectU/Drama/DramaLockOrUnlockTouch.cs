using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaLockOrUnlockTouch : DramaBase
{
	private bool m_isLock;

	public override bool TryGet(string p1, ref bool p2)
	{
		if (p1 != null && p1 == "isLock")
		{
			p2 = m_isLock;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, bool p2)
	{
		if (p1 != null && p1 == "isLock")
		{
			m_isLock = p2;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		base.ParseData();
		return true;
	}

	protected override void OnStart()
	{
		Singleton<EventManager>.Instance._0024cOb(EventID.TouchMoveLockEvent, TouchLockType.Drama, m_isLock);
		base.OnStart();
		mbCheckEnd = true;
	}
}
