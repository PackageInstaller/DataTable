using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class NameBarToken : IHudSysViewToken, WorldHudDefine.IUserTokenData
{
	public string text;

	public EntityHandle owner { get; set; }
}
