using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_weaponUpgrade : UIComponentBase
{
	private static readonly string RARE_BG = "RewardBg";

	[Header("道具")]
	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_rareBg;

	public UILabel uiLabel_count;

	[Header("选择框")]
	public GameObject uiObj_select;

	public UILabel uiLabel_select;

	[Header("经验数值")]
	public UILabel uiLabel_expValue;

	private Action<UIComponent_weaponUpgrade> _click;

	private Action<UIComponent_weaponUpgrade> _reduce;

	private Action<UIComponent_weaponUpgrade> _longPress;

	public override void Reset()
	{
		uiSprite_icon.sprite2D = null;
		uiSprite_rareBg.sprite2D = null;
		uiLabel_count.text = "0";
		GLMisc.SetActive(uiObj_select, in_enable: false);
		uiLabel_select.text = "0";
		uiLabel_expValue.text = "0";
	}

	public override void DoClick()
	{
		base.DoClick();
		_click?.Invoke(this);
	}

	public override void DoLongPress()
	{
		base.DoClick();
		_longPress?.Invoke(this);
	}

	public void CB_Reduce()
	{
		_reduce?.Invoke(this);
	}

	public void RefreshData(CompItemData itemData, Action<UIComponent_weaponUpgrade> click, Action<UIComponent_weaponUpgrade> longPress, Action<UIComponent_weaponUpgrade> reduce)
	{
		if (!itemData.Valid())
		{
			return;
		}
		uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(itemData.Item.icon);
		uiSprite_rareBg.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(RARE_BG + itemData.Item.rare);
		uiLabel_count.text = itemData.Proto.itemNum.ToString();
		GLMisc.SetActive(uiObj_select, in_enable: false);
		uiLabel_select.text = "0";
		ProtoData_Item proto = itemData.Proto;
		if (proto != null)
		{
			int num = 0;
			GameData_ItemEffect data = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(proto.cItemId);
			if (data != null)
			{
				num = data.value;
			}
			uiLabel_expValue.text = "+" + num;
		}
		_click = click;
		_longPress = longPress;
		_reduce = reduce;
	}

	public void RefreshCount(int count)
	{
		uiLabel_count.text = count.ToString();
	}

	public void RefreshSelect(int count)
	{
		GLMisc.SetActive(uiObj_select, count > 0);
		uiLabel_select.text = count.ToString();
	}
}
