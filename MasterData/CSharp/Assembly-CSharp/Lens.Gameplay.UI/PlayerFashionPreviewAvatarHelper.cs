using Azur.Gameplay.PlayerModule;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public static class PlayerFashionPreviewAvatarHelper
{
	public static AvatarData GetPreviewAvatarData(EPlayerSexType sexType, int previewClothId, bool useDefaultAvatarData)
	{
		AvatarData avatarDataForPreview = MyPlayerHelper.GetAvatarDataForPreview(sexType, useDefaultAvatarData);
		if (previewClothId > 0)
		{
			avatarDataForPreview.SetClothesId(previewClothId);
		}
		return avatarDataForPreview;
	}

	public static AvatarController LoadWithPrefabContainer(LPrefabContainer heroMain, EPlayerSexType sexType, int previewClothId, bool useDefaultAvatarData, bool isSync = true, string animName = "Idle")
	{
		AvatarData previewAvatarData = GetPreviewAvatarData(sexType, previewClothId, useDefaultAvatarData);
		int pathClothId = ((previewClothId > 0) ? previewClothId : 0);
		return MyPlayerHelper.LoadUIPreviewWithPrefabContainer(heroMain, previewAvatarData, sexType, pathClothId, isSync, animName);
	}

	public static void ChangePreviewDefaultState(AvatarController avatarCtrl, bool useDefaultAvatarData, int previewClothId)
	{
		if (avatarCtrl != null)
		{
			AvatarData previewAvatarData = GetPreviewAvatarData((EPlayerSexType)avatarCtrl.Sex, previewClothId, useDefaultAvatarData);
			avatarCtrl.SetAvatarData(previewAvatarData, AnimatorControllerType.UIPreview, new string[1] { "Idle" });
		}
	}
}
