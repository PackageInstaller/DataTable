using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class AlertToken : IHudSysViewToken, WorldHudDefine.IUserTokenData
{
	public WorldAlertData data;

	public EntityHandle owner { get; set; }
}
