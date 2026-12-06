using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class RewardGridItemCtrl : HotBehaviour
{
	public RawImage Bg;

	public GameObject Reward;

	public RawImage ResIcon;

	public Text NumText;

	public CanvasGroup CanvasGroup;

	private ResourceModel _res;

	public static RewardGridItemCtrl Show(Transform parent, ResourceModel res = null)
	{
		RewardGridItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/FinallyDialog/RewardGridItem", -1, string.Empty).GetHotComponent<RewardGridItemCtrl>();
		hotComponent.Init(res);
		return hotComponent;
	}

	private void Init(ResourceModel res)
	{
		_res = res;
		Reward.SetActive(res != null);
		CanvasGroup.alpha = 0f;
		if (res == null)
		{
			WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/ResTexture/ResRarity132/ui-zd-bg-wp-bk-none.png", (Texture tex) =>
			{
				Bg.SetNativeSize();
			});
		}
		else
		{
			int num = int.Parse(LogicCache.DicResInfo.get_Item(res.r_id).get_Item("rarity"));
			WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/ResTexture/ResRarity132/rw-zx-" + num + ".png", (Texture tex) =>
			{
				Bg.SetNativeSize();
			});
			string text = LogicCache.DicResInfo.get_Item(res.r_id).get_Item("img");
			WMResourcesHelper.LoadTextureToRawImage(ResIcon, "ResTexture/Res96/" + text + ".png", (Texture tex) =>
			{
				ResIcon.SetNativeSize();
			});
			NumText.text = res.r_num.ToString();
		}
		CanvasGroup.DOFade(1f, 1f);
	}

	private void OnClickRes()
	{
		StorageResInfoDialogCtrl.GetDialog().Show(_res.r_id, isJump: false);
	}
}
