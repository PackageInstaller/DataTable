using System;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemSTP : AOIItemBase
{
	private bool m_IsCreated;

	private int m_STPID;

	private Action<int, int> m_AfterCreateEntityCallBack;

	private Action<int, int> m_BeforeDestoryEntityCallBack;

	public void Init(int stpId, Action<int, int> afterCreateCall, Action<int, int> beforeDestroyCall)
	{
		m_STPID = stpId;
		m_AfterCreateEntityCallBack = afterCreateCall;
		m_BeforeDestoryEntityCallBack = beforeDestroyCall;
	}

	protected override void OnItemInRange()
	{
		m_AfterCreateEntityCallBack?.Invoke(GetSID(), m_STPID);
		m_IsCreated = true;
	}

	protected override void OnItemOutOfRange(EAOIOutOfRangeReason destroyType)
	{
		m_BeforeDestoryEntityCallBack?.Invoke(GetSID(), m_STPID);
		m_IsCreated = false;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_AfterCreateEntityCallBack = null;
		m_BeforeDestoryEntityCallBack = null;
		m_STPID = 0;
		m_IsCreated = false;
	}
}
