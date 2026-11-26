using Azur.Gameplay.PlayerModule;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class FriendParser : IServerParser
{
	public void Dispose()
	{
	}

	public void OnSocket_5100(int errorCode, PlayerBasicInfos o)
	{
		StoreManager.GetStore<FriendStore>().Sync_PlayerBaseInfos(o);
	}

	public void OnSocket_6230(int errorCode, SCFriendIdList info)
	{
		StoreManager.GetStore<FriendStore>().Sync_FriendInfos(info);
	}

	public void OnSocket_6232(int errorCode, CSChangeFriendRemarkRsp info)
	{
		StoreManager.GetStore<FriendStore>().Sync_FriendMarkChange(info);
	}

	public void OnSocket_6233(int errorCode, SCFriendIncChange info)
	{
		StoreManager.GetStore<FriendStore>().Sync_FriendIncChange(info);
	}

	public void OnSocket_6236(int errorCode, SCFriendShield info)
	{
		StoreManager.GetStore<FriendStore>().Sync_FriendShield(info);
	}
}
