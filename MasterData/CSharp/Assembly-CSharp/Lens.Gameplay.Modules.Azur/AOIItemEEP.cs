using System;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemEEP : AOIItemBase
{
	private int m_EEPId;

	private bool m_isCreate;

	private Action<int, int> m_AfterCreateEntityCallBack;

	private Action<int, int> m_BeforeDestroyEntityCallBack;

	public void Init(int eepId, AOIBaseInfo data, Action<int, int> afterCreateCall, Action<int, int> beforeDestroyCall)
	{
		m_AOIBaseInfo = data;
		m_EEPId = eepId;
		SetPos(data.pos);
		m_AfterCreateEntityCallBack = afterCreateCall;
		m_BeforeDestroyEntityCallBack = beforeDestroyCall;
	}

	public override bool IsEntityCreated()
	{
		return m_isCreate;
	}

	protected override void OnItemInRange()
	{
		m_AfterCreateEntityCallBack?.Invoke(GetSID(), m_EEPId);
		m_isCreate = true;
	}

	protected override void OnItemOutOfRange(EAOIOutOfRangeReason destroyType)
	{
		m_BeforeDestroyEntityCallBack?.Invoke(GetSID(), m_EEPId);
		m_isCreate = false;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_AfterCreateEntityCallBack = null;
		m_BeforeDestroyEntityCallBack = null;
		m_EEPId = 0;
	}
}
