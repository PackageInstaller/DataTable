using Azur.Gameplay.PlayerModule;

namespace Azur.Gameplay.Timeline;

public struct ActorLoadSpec
{
	public EAssetType AssetType;

	public int HeroConfigId;

	public ulong HeroGuid;

	public int ClothingId;

	public int UnitId;

	public int Sex;

	public bool DefaultCostume;

	public string BindName;

	public AvatarData CustomAvatarData;

	public bool OpenMagicaCloth;

	public int ActorSlot;
}
