using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_GachaItem : UIComponentBase
{
	private static readonly string ITEM_DISAPPEAR = "UIPop_ActivityExploreGacha_Roll_Close";

	private static readonly string ITEM_APPEAR = "UIPop_ActivityExploreGacha_Roll_Open";

	private static readonly float ROLL_DURATION = 1f;

	public UIWidget uiWidget_content;

	[Header("道具背景")]
	public UI2DSprite uiSprite_bg;

	[Header("道具图标")]
	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_core;

	[Header("已售罄")]
	public GameObject uiObj_soldout;

	[Header("道具数量")]
	public UILabel uiLabel_count;

	[Header("存量")]
	public UILabel uiLabel_stock;

	[Header("动画")]
	public Animation anim;

	public GameObject uiObj_rolling;

	private Action<int> _click;

	private int _citemId;

	public override void Reset()
	{
		_click = null;
		_citemId = 0;
	}

	public override void DoClick()
	{
		base.DoClick();
		_click?.Invoke(_citemId);
	}

	public void RefreshData(GameData_ActivityGachaItem gachaItem, int stock, Action<int> click)
	{
		if (gachaItem == null)
		{
			return;
		}
		string[] array = gachaItem.item.Split(';');
		if (array.Length < 2)
		{
			return;
		}
		int.TryParse(array[0], out _citemId);
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(_citemId);
		if (data != null)
		{
			int.TryParse(array[1], out var result);
			_click = click;
			int pop_count = gachaItem.pop_count;
			uiSprite_bg.color = CommonColor.GetRarity(data.rare);
			if (data.itemType == 103)
			{
				uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(data.icon);
				uiSprite_core.sprite2D = null;
				RefreshCount(-1);
			}
			else if (data.itemType == 102)
			{
				uiSprite_icon.sprite2D = null;
				uiSprite_core.sprite2D = MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(data.icon);
				RefreshCount(-1);
			}
			else if (data.itemType == 14)
			{
				uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
				uiSprite_core.sprite2D = null;
				RefreshCount(-1);
			}
			else if (data.itemType == 105)
			{
				uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
				uiSprite_core.sprite2D = null;
				RefreshCount(-1);
			}
			else
			{
				uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
				uiSprite_core.sprite2D = null;
				RefreshCount(result);
			}
			RefreshStock(stock, pop_count);
		}
	}

	public void RefreshStock(int rest, int max)
	{
		if (rest > 0)
		{
			uiLabel_stock.text = $"{rest}/{max}";
			GLMisc.SetActive(uiObj_soldout, in_enable: false);
		}
		else
		{
			uiLabel_stock.text = $"[FF0000]{rest}[-]/{max}";
			GLMisc.SetActive(uiObj_soldout, in_enable: true);
		}
	}

	public void StartGacha()
	{
		if (!GLMisc.GetActive(uiObj_soldout) && anim != null)
		{
			anim.Play(ITEM_DISAPPEAR);
			GameTimer.Create(0.3f, null, () =>
			{
				Anim_Rolling();
			});
		}
	}

	public void Anim_Rolling()
	{
		if (uiObj_rolling != null)
		{
			GLMisc.SetActive(uiObj_rolling, in_enable: true);
		}
		GameTimer.Create(ROLL_DURATION, null, () =>
		{
			if (uiObj_rolling != null)
			{
				GLMisc.SetActive(uiObj_rolling, in_enable: false);
				EndGacha();
			}
		});
	}

	public void EndGacha()
	{
		if (anim != null)
		{
			anim.Play(ITEM_APPEAR);
		}
	}

	private void RefreshCount(int count)
	{
		if (count > 0)
		{
			GLMisc.SetText(uiLabel_count, count.ToString());
		}
		else
		{
			GLMisc.SetText(uiLabel_count, string.Empty);
		}
	}
}
