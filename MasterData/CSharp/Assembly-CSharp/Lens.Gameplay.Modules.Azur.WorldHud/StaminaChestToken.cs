using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class StaminaChestToken : IHudSysViewToken, WorldHudDefine.IUserTokenData
{
	public long endTime;

	public EntityHandle owner { get; set; }
}
