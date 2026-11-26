using Azur.Gameplay.PlayerModule;
using UnityEngine;

namespace Azur.Gameplay.Timeline;

public class AssetLoadDataOption
{
	public EAssetType AssetType;

	public string AssetPath;

	public bool isAsync;

	public GameObject Root;

	public int ActorSlot;

	public int heroConfigId;

	public ulong heroGuid;

	public int clothingId;

	public int unitId;

	public int sex;

	public bool bDefaultCostume;

	public string bindName;

	public AvatarData customAvatarData;

	public bool openMagicaCloth;

	public string TimelineLoadChunkKey;

	public int TimelineWeaponSkinId;
}
