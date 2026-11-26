using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class PetEmojToken : IHudSysViewToken, WorldHudDefine.IUserTokenData
{
	public string emojiName;

	public EDamageElementalType elementalType;

	public EntityHandle owner { get; set; }
}
