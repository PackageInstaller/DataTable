using CSnap.Client;
using ProtoObject;

namespace Model;

public struct RoomUserData
{
	public ulong userId;

	public string userName;

	public UserHead head;

	public E_User_Room_State userState;

	public bool isOwner;

	public bool isAi;

	public TroopUserData userTroop;

	public int level;

	public bool isWatcher;

	public bool vipIcon;

	public int dan;

	public RoomUserData(UserBattleShowInfo userInfo, bool watcher)
	{
		userId = userInfo.UserBaseSimpleShow.UserId;
		userName = UIUtils.ClientDisplayUserName(userInfo.UserBaseSimpleShow.UserName);
		head = new UserHead(userInfo.UserBaseSimpleShow.Head);
		userState = (E_User_Room_State)userInfo.State;
		isOwner = userInfo.Owner;
		isAi = userInfo.IsAi;
		isWatcher = watcher;
		level = userInfo.UserBaseSimpleShow.Level;
		userTroop = default;
		userTroop.aiId = userInfo.UserTroopShowBase.TroopId;
		if (userInfo.UserTroopShowBase != null)
		{
			userTroop.aryTroopInfo = new TroopMemberInfo[userInfo.UserTroopShowBase.RolesShowBase.Count];
			int i = 0;
			for (int num = userTroop.aryTroopInfo.Length; i < num; i++)
			{
				TroopMemberInfo troopMemberInfo = new TroopMemberInfo(userInfo.UserTroopShowBase.RolesShowBase.get_Item(i));
				userTroop.aryTroopInfo[i] = troopMemberInfo;
			}
		}
		vipIcon = userInfo.UserBaseSimpleShow.ShowUserParams.Contains(2);
		dan = userInfo.UserBaseSimpleShow.Dan;
	}
}
