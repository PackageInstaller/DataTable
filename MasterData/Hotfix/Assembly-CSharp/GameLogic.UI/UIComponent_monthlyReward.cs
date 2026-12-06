using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_monthlyReward : UIComponentBase
{
	private static readonly float STAR_OFFSET_X = 9.5f;

	private static readonly string ITEM_BG_PREFIX = "RewardBg";

	public UIWidget uiWidget_content;

	[Header("道具背景")]
	public UI2DSprite uiSprite_bg;

	[Header("道具图标")]
	public UI2DSprite uiSprite_icon;

	[Header("道具数量")]
	public UILabel uiLabel_count;

	public Transform uiTrans_count;

	public UIWidget uiWidget_count;

	[Header("已领取")]
	public UIWidget uiWidget_got;

	[Header("魂迹星级")]
	public Transform uiTrans_star;

	public UIWidget uiWidget_star;

	public UI2DSprite[] arrSprite_star = new UI2DSprite[GlobalConfig.ITEM_RARITY_MAX];

	[Header("动画")]
	public Animation anim;

	private GameData_Item _itemData;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		CommonUI.ShowCommonItemTips(_itemData);
	}

	public void RefreshData(GameData_Item data, int count, RewardGet state)
	{
		if (data == null)
		{
			return;
		}
		_itemData = data;
		if (data.itemType == 103 || data.itemType == 102)
		{
			if (DataMisc.GetEquipSuit(data.ID) == null)
			{
				return;
			}
			uiSprite_bg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(ITEM_BG_PREFIX + data.rare);
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(data.icon);
			RefreshStar(data.rare);
			uiWidget_count.alpha = 0f;
			uiWidget_star.alpha = 1f;
		}
		else
		{
			uiSprite_bg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(ITEM_BG_PREFIX + data.rare);
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
			uiLabel_count.text = count.ToString();
			uiWidget_count.alpha = 1f;
			uiWidget_star.alpha = 0f;
		}
		SetState(state);
	}

	public void SetVisible(bool enabled)
	{
		if (enabled)
		{
			uiWidget_content.alpha = 1f;
		}
		else
		{
			uiWidget_content.alpha = 0f;
		}
	}

	public void PlayShowAnim()
	{
		if (!(anim == null))
		{
			anim.Play();
		}
	}

	public void SetState(RewardGet state)
	{
		switch (state)
		{
		case RewardGet.None:
		case RewardGet.CanGet:
			uiWidget_got.alpha = 0f;
			SetColor(got: false);
			break;
		case RewardGet.Got:
			uiWidget_got.alpha = 1f;
			SetColor(got: true);
			break;
		}
	}

	public void RefreshStar(int rarity)
	{
		for (int i = 0; i < arrSprite_star.Length; i++)
		{
			GLMisc.SetActive(arrSprite_star[i].gameObject, i < rarity);
		}
		Vector3 localPosition = uiTrans_star.localPosition;
		localPosition.x = STAR_OFFSET_X * (float)(GlobalConfig.ITEM_RARITY_MAX - rarity);
		uiTrans_star.localPosition = localPosition;
	}

	private void SetColor(bool got)
	{
		Color color = (got ? new Color(0.4f, 0.4f, 0.4f) : Color.white);
		uiSprite_bg.color = color;
		uiSprite_icon.color = color;
		uiLabel_count.color = color;
		if (uiWidget_star.alpha > 0f)
		{
			for (int i = 0; i < arrSprite_star.Length; i++)
			{
				arrSprite_star[i].color = color;
			}
		}
	}
}
