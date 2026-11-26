using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class NPCFuncToken : IHudSysViewToken, WorldHudDefine.IUserTokenData
{
	public string functionTitle;

	public EntityHandle owner { get; set; }
}
