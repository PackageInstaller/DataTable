using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class EntityToken : IHudSysViewToken, WorldHudDefine.IUserTokenData
{
	public EntityHandle owner { get; set; }
}
