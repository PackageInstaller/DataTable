using Azur.Gameplay.PlayerModule;

namespace Lens.Gameplay.UI;

public class FriendToLuaManager
{
	public static AvatarData GetAvatarData(long playerId)
	{
		return StoreManager.GetStore<FriendStore>().GetAvatarData(playerId);
	}
}
