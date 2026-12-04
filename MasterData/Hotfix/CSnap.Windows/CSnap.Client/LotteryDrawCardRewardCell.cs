#define LOG_PUBLISH
using System.Collections;
using CSnap.Core;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LotteryDrawCardRewardCell : AUILoopCell
{
	public Animation rootAnim;

	private MonoLotteryDrawCardRewardCell monoData;

	protected const string StoreItemGolden_In = "StoreItemGolden_In";

	protected const string StoreItemGolden_Out = "StoreItemGolden_Out";

	private string animationClipName = "Ani_LotteryDrawCardPanelController_Icon_Sizi";

	private static readonly string[] BGQUALITYImage = new string[6]
	{
		string.Empty,
		string.Empty,
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_SkinBg_1.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_SkinBg_2.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_SkinBg_3.png",
		"Assets/GameRes/UI/Lobby/Image/Image512/Store/Icon_Shop_SkinBg_4.png"
	};

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryDrawCardRewardCell>();
		}
	}

	public override void OnRecycleCell()
	{
		base.OnRecycleCell();
		AudioManager.Instance.PostVFXEvent("play_ui_outside_luckycapsule_PKP_draw_2");
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		LotteryRewardData lotteryRewardData = (LotteryRewardData)dataList.get_Item(index);
		RewardData rewardData = lotteryRewardData.rewardData;
		int id = (int)rewardData.id;
		int rewardCount = (int)rewardData.count;
		ShowDataWithAnim(id, rewardCount);
		monoData.goConvert.SetActive(lotteryRewardData.isConvert);
		if (!lotteryRewardData.isConvert)
		{
			return;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(id);
		if (itemsBase.Transform.Count > 1)
		{
			monoData.txtConvertNum.SetText(itemsBase.Transform.get_Item(1).ToString());
			ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(itemsBase.Transform.get_Item(0));
			if (itemsBase2 != null)
			{
				UIUtils.SetImage(itemsBase2.Icon, monoData.imgConvertIcon);
			}
		}
		else
		{
			monoData.goConvert.SetActive(value: false);
		}
	}

	public void ShowDataWithAnim(int itemid, int rewardCount)
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLotteryDrawCardRewardCell>();
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(itemid);
		LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
		if (rewardCount > 1)
		{
			value = value + "×" + rewardCount;
		}
		monoData.txtSkinName.SetText(value);
		if (itemsBase.Type == 106)
		{
			monoData.rawimgSkinIcon.gameObject.SetActive(value: true);
			monoData.imgIcon.gameObject.SetActive(value: false);
			RefreshUIByWeasonSkin(itemsBase.Param1);
		}
		else
		{
			monoData.rawimgSkinIcon.gameObject.SetActive(value: false);
			monoData.imgIcon.gameObject.SetActive(value: true);
			RefreshUIByItem(itemsBase);
		}
	}

	public void ShowAnim()
	{
		rootAnim.Stop();
		rootAnim.get_Item(animationClipName).time = 0f;
		rootAnim.get_Item(animationClipName).speed = 1f;
		rootAnim.Play(animationClipName);
	}

	private void RefreshUIByWeasonSkin(int weaponId)
	{
		WeaponSkin weaponSkin = PbConfigManager.GetTables().TbWeaponSkin.Get(weaponId);
		if (weaponSkin == null)
		{
			CSnapLogInstance.Error("tbWeaponSkin 配置缺失" + weaponId);
			return;
		}
		UIUtils.SetActive(monoData.rawimgSkinIcon.gameObject, flag: true);
		UIUtils.SetImageAsync(weaponSkin.SIcon, monoData.rawimgSkinIcon);
		if (weaponSkin.Quality == 5)
		{
			monoData.aniGolden.Play("StoreItemGolden_In");
		}
		else
		{
			monoData.aniGolden.Play("StoreItemGolden_Out");
		}
		UIUtils.SetImageAsync(BGQUALITYImage[weaponSkin.Quality], monoData.rawimgQuality);
	}

	private void RefreshUIByItem(ItemsBase itemData)
	{
		UIUtils.SetActive(monoData.imgIcon.gameObject, flag: true);
		UIUtils.SetImageAsync(itemData.Icon, monoData.imgIcon);
		UIUtils.SetImageAsync(BGQUALITYImage[itemData.Quality], monoData.rawimgQuality);
	}
}
