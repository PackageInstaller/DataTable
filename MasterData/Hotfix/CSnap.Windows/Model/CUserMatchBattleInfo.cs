using ProtoObject;

namespace Model;

public struct CUserMatchBattleInfo(UserMatchBattleInfo battleInfo, int index)
{
	public CUserBase user_base = ((battleInfo != null) ? new CUserBase(battleInfo.UserBaseSimpleShow) : default(CUserBase));

	public E_User_Match_State state = (E_User_Match_State)(battleInfo?.State ?? 0);

	public bool owner = battleInfo?.Owner ?? false;

	public CUserTroop troop = ((battleInfo != null) ? new CUserTroop(battleInfo.UserTroopShowBase) : default(CUserTroop));

	public int index = index;

	public UserBaseSimpleShow userBaseSimple = battleInfo?.UserBaseSimpleShow;

	public void ChangeState(E_User_Match_State m_state)
	{
		state = m_state;
	}
}
