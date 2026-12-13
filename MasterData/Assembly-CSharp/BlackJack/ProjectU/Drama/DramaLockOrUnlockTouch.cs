using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Drama;

public class DramaLockOrUnlockTouch : DramaBase
{
	private bool m_isLock;

	public override bool TryGet(string _1, ref bool _1)
	{
		if (_1 != null && _1 == "isLock")
		{
			_1 = m_isLock;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, bool _1)
	{
		if (_1 != null && _1 == "isLock")
		{
			m_isLock = _1;
		}
		base.Set(_1, _1);
	}

	public override bool ParseData()
	{
		base.ParseData();
		return true;
	}

	protected override void OnStart()
	{
		Singleton<EventManager>.Instance._0024SNb(EventID.TouchMoveLockEvent, TouchLockType.Drama, m_isLock);
		base.OnStart();
		mbCheckEnd = true;
	}
}
