namespace Lens.Gameplay.Managers.CostumeChangeManager;

public interface IPartIndexer
{
	PartAsset.LodLv GetBottomLod(string partName);

	BodyBoneAsset GetBodyBoneAsset(string raceType);

	void ReleaseBodyBoneAsset(string raceType);

	PartAssetItem GetDescPartAssetItem(string partName, PartAsset.LodLv lodLv, bool isLodSuffix = true);
}
