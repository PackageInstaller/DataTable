using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class CommonToken : IHudSysViewToken, WorldHudDefine.IUserTokenData
{
	public EntityHandle owner { get; set; }
}
