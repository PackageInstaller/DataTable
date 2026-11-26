using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.EditorTool.StorySimulator;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class DefaultHeroUtility
{
	public static GameObject CreateDefaultPlayerModel(out AvatarController controller, out AssetOperation operation)
	{
		if (StorySimulator.HasInstance)
		{
			controller = null;
			return InstantiateByAssetManager((StorySimulator.GetPlayerSexType() == 1) ? "Character/Prefab/pre_1_15_199002.prefab" : "Character/Prefab/pre_1_06_199001.prefab", out operation);
		}
		int num = (int)AzurWorld.playerMgr.myPlayerData.baseInfoData.sex;
		if (num == 0)
		{
			num = 2;
		}
		GameObject gameObject = InstantiateByAssetManager(MyPlayerHelper.GetMainHeroEmptyPath(num), out operation);
		if (gameObject == null)
		{
			controller = null;
			return null;
		}
		gameObject.gameObject.name = "defaultAvatarHero";
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator componentInChildren = gameObject.GetComponentInChildren<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator>();
		if (componentInChildren != null)
		{
			Object.DestroyImmediate(componentInChildren);
		}
		MyPlayerData myPlayerData = AzurWorld.playerMgr.myPlayerData;
		AvatarData avatarData = ((myPlayerData.avatarData != null) ? AzurWorld.avatarMgr.GetSelfData() : null);
		if (avatarData == null)
		{
			avatarData = AzurWorld.avatarMgr.GetDefaultData(num);
		}
		HeroStore heroData = myPlayerData.heroData;
		int heroConfigId = heroData.GetHero(heroData.GetDefaultHeroGuid())?.configId ?? GameUtil.GetDefaultHeroId(num);
		if (avatarData.GetClothId() != AvatarData.Default_Cloth_ID)
		{
			avatarData.ClearClothes();
		}
		controller = AzurWorld.avatarMgr.SetAvatarWithoutClothes(gameObject.GetComponent<ModelControl>(), avatarData, heroConfigId);
		BiologyAvatar componentInChildren2 = gameObject.GetComponentInChildren<BiologyAvatar>();
		if (componentInChildren2 != null)
		{
			componentInChildren2.ResetDefaultBoneAndDefaultBlendShape();
		}
		return gameObject;
	}

	private static GameObject InstantiateByAssetManager(string path, out AssetOperation operation)
	{
		operation = AssetManager.Instance.LoadAssetSync<GameObject>(path, EAssetOperationModule.Entity);
		GameObject asset = operation.GetAsset<GameObject>();
		if (asset == null)
		{
			operation.Dispose();
			operation = default;
			return null;
		}
		return Object.Instantiate(asset);
	}
}
