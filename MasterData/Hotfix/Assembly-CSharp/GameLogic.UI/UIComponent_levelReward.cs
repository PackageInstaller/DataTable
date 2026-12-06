using System;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_levelReward : UIComponentBase
{
	public UI2DSprite uiSprite_icon;

	public GameObject uiObj_first;

	public GameObject uiObj_extra;

	public UILabel uiLabel_context;

	public UI2DSprite uiSprite_rarity;

	public GameObject[] arrObj_star = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	private Action<GameObject> _callback;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		_callback?.Invoke(gameObject);
	}

	public void RefreshData(CompItemData item, EnumRewarType rewardType, Action<GameObject> callback = null)
	{
		if (item.Valid())
		{
			RefreshIcon(item.Item.icon);
			RefreshType(rewardType);
			RefreshRarity(item.Item.rare);
			RefreshCount(item.Proto.itemNum);
			_callback = callback;
		}
	}

	public void RefreshIcon(string icon)
	{
		if (uiSprite_icon != null)
		{
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(icon);
		}
	}

	public void RefreshType(EnumRewarType rewardType)
	{
		switch (rewardType)
		{
		case EnumRewarType.Common:
		case EnumRewarType.Effect:
		case EnumRewarType.Star:
			GLMisc.SetActive(uiObj_first, in_enable: false);
			GLMisc.SetActive(uiObj_extra, in_enable: false);
			break;
		case EnumRewarType.First:
			GLMisc.SetActive(uiObj_first, in_enable: true);
			GLMisc.SetActive(uiObj_extra, in_enable: false);
			break;
		case EnumRewarType.Extra:
			GLMisc.SetActive(uiObj_first, in_enable: false);
			GLMisc.SetActive(uiObj_extra, in_enable: true);
			break;
		}
	}

	public void RefreshRarity(int rarity)
	{
		uiSprite_rarity.color = CommonColor.GetRarity(rarity);
		for (int i = 0; i < arrObj_star.Length; i++)
		{
			GLMisc.SetActive(arrObj_star[i], i < rarity);
		}
	}

	public void RefreshCount(int count)
	{
		uiLabel_context.text = "x" + count;
	}
}
