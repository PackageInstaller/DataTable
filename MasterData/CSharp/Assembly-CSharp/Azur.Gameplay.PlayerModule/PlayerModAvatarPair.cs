using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerModAvatarPair : IStoreData<AvatarPair>
{
	public string avatarType;

	public string avatarUrl;

	public void Populate(AvatarPair data)
	{
		avatarType = data.avatarType;
		avatarUrl = data.avatarUrl;
	}
}
