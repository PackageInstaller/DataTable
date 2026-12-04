using ProtoObject;

namespace Model;

public struct CUserTroop
{
	public CUserTroopRoleShowInfo[] rolesShowInfo;

	public CUserTroop(UserTroopShowBase utroop)
	{
		rolesShowInfo = new CUserTroopRoleShowInfo[utroop.RolesShowBase.Count];
		int num = 0;
		foreach (UserTroopRoleShowInfoBase item in utroop.RolesShowBase)
		{
			CUserTroopRoleShowInfo cUserTroopRoleShowInfo = ((item != null) ? new CUserTroopRoleShowInfo(item) : default(CUserTroopRoleShowInfo));
			rolesShowInfo[num] = cUserTroopRoleShowInfo;
			num++;
		}
	}
}
