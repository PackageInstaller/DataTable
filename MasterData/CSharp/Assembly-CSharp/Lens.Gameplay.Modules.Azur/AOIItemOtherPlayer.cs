using System;
using Azur.Gameplay.PlayerModule;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemOtherPlayer : AOIItemBase
{
	private uint m_PlayerRid;

	private Func<int, uint, OtherPlayerData> m_AfterCreateEntityCallBack;

	private Action<int, uint> m_BeforeDestoryEntityCallBack;

	private OtherPlayerData m_OtherPlayerData;

	public void Init(uint playerRid, AOIBaseInfo data, Func<int, uint, OtherPlayerData> afterCreateCall, Action<int, uint> beforeDestroyCall)
	{
		m_AOIBaseInfo = data;
		m_PlayerRid = playerRid;
		SetPos(data.pos);
		m_AfterCreateEntityCallBack = afterCreateCall;
		m_BeforeDestoryEntityCallBack = beforeDestroyCall;
	}

	protected override void OnItemInRange()
	{
		m_OtherPlayerData = m_AfterCreateEntityCallBack?.Invoke(GetSID(), m_PlayerRid);
	}

	protected override void OnItemOutOfRange(EAOIOutOfRangeReason destroyType)
	{
		m_BeforeDestoryEntityCallBack?.Invoke(GetSID(), m_PlayerRid);
	}

	public override void OnReset()
	{
		base.OnReset();
		m_AfterCreateEntityCallBack = null;
		m_BeforeDestoryEntityCallBack = null;
		m_PlayerRid = 0u;
		m_OtherPlayerData = null;
	}
}
