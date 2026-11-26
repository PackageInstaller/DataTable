using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class EmotionToken : IHudSysViewToken, WorldHudDefine.IUserTokenData
{
	public string path;

	public EntityHandle owner { get; set; }
}
