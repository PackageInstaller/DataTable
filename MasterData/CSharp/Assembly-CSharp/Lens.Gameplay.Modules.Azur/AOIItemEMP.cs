using System;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemEMP : AOIItemBase
{
	private int m_EMPId;

	private bool m_isCreate;

	private Action<int, int> m_AfterCreateEntityCallBack;

	private Action<int, int> m_BeforeDestoryEntityCallBack;

	public void Init(int empId, AOIBaseInfo data, Action<int, int> afterCreateCall, Action<int, int> beforeDestroyCall)
	{
		m_AOIBaseInfo = data;
		m_EMPId = empId;
		SetPos(data.pos);
		m_AfterCreateEntityCallBack = afterCreateCall;
		m_BeforeDestoryEntityCallBack = beforeDestroyCall;
	}

	public override bool IsEntityCreated()
	{
		return m_isCreate;
	}

	protected override void OnItemInRange()
	{
		m_AfterCreateEntityCallBack?.Invoke(GetSID(), m_EMPId);
		m_isCreate = true;
	}

	protected override void OnItemOutOfRange(EAOIOutOfRangeReason destroyType)
	{
		m_BeforeDestoryEntityCallBack?.Invoke(GetSID(), m_EMPId);
		m_isCreate = false;
	}

	public override void OnReset()
	{
		base.OnReset();
		m_AfterCreateEntityCallBack = null;
		m_BeforeDestoryEntityCallBack = null;
		m_EMPId = 0;
	}
}
