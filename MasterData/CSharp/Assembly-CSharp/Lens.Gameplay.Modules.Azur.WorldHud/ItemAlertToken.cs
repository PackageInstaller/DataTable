using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class ItemAlertToken : IHudSysViewToken, WorldHudDefine.IUserTokenData
{
	public bool showAlert;

	public EntityHandle owner { get; set; }
}
