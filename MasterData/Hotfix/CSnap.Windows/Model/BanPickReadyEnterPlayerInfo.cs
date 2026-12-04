using ProtoObject;

namespace Model;

public class BanPickReadyEnterPlayerInfo
{
	public UserTroopRoleShowInfoBase troopInfo;

	public UserBaseSimpleShow userInfo;

	public BanPickReadyEnterPlayerInfo(UserTroopRoleShowInfoBase troopInfo, UserBaseSimpleShow userInfo)
	{
		this.troopInfo = troopInfo;
		this.userInfo = userInfo;
	}
}
