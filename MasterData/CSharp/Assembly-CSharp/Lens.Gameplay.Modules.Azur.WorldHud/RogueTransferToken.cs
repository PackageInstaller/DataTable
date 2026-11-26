using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class RogueTransferToken : IHudSysViewToken, WorldHudDefine.IUserTokenData
{
	public uint roomGuid;

	public EntityHandle owner { get; set; }
}
