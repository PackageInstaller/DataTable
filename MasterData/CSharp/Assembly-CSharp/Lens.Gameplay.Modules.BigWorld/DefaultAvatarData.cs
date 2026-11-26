using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.BigWorld;

public class DefaultAvatarData : AliveData
{
	public AvatarData AvatarData;

	public TDHero heroConfig { get; private set; }

	public void SetAvatarData(AvatarData avatarData)
	{
		AvatarData = avatarData;
	}

	public void SetHeroConfig(TDHero heroConfig)
	{
		this.heroConfig = heroConfig;
	}

	public override void OnReset()
	{
		AvatarData = null;
		heroConfig = default;
		base.OnReset();
	}
}
