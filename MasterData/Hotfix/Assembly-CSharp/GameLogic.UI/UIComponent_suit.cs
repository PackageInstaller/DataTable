using System;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_suit : UIComponentBase
{
	private static readonly float _STAR_OFSSET_X = -34f;

	private static readonly float _PER_STAR_DIS = 8.5f;

	[Header("魂迹")]
	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_rarity;

	public UILabel uiLabel_level;

	public Transform uiTrans_star;

	public GameObject[] arrObj_stars = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	[Header("穿戴图标")]
	public UI2DSprite uiSprite_wear;

	[Header("当前装备")]
	public GameObject uiObj_current;

	[Header("锁定图标")]
	public UI2DSprite uiSprite_lock;

	[Header("选中")]
	public GameObject uiObj_select;

	[Header("选择")]
	public GameObject uiObj_click;

	[Header("遮罩")]
	public GameObject uiObj_mask;

	[Header("空白节点")]
	public GameObject uiObj_blank;

	public GameObject uiObj_own;

	[Header("新道具标志")]
	public GameObject uiObj_new;

	private Action<UIComponent_suit> _callback;

	private bool _isLock;

	private SuitCompStage _suitCompStage;

	public bool IsLock => _isLock;

	public SuitCompStage SuitStage => _suitCompStage;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		if (!(uiObj_blank != null) || !uiObj_blank.activeSelf)
		{
			_callback?.Invoke(this);
		}
	}

	public void RefreshData(CompSuitData data, Action<UIComponent_suit> callback = null)
	{
		uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(data.Item.icon);
		uiSprite_rarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG + ((data.Rarity == 0) ? 1 : data.Rarity));
		uiLabel_level.text = (data.Proto.level - 1).ToString();
		for (int i = 0; i < arrObj_stars.Length; i++)
		{
			if (i < data.Rarity)
			{
				GLMisc.SetActive(arrObj_stars[i], in_enable: true);
			}
			else
			{
				GLMisc.SetActive(arrObj_stars[i], in_enable: false);
			}
		}
		Vector3 localPosition = uiTrans_star.localPosition;
		localPosition.x = _STAR_OFSSET_X + _PER_STAR_DIS * (float)(GlobalConfig.ITEM_RARITY_MAX - data.Rarity);
		uiTrans_star.localPosition = localPosition;
		if (data.Valid())
		{
			RefreshLock(data.Proto.locked == 1);
		}
		else
		{
			RefreshLock(enable: false);
		}
		RefreshWear(null);
		RefreshSelect(enable: false);
		RefreshCurrent(enable: false);
		_callback = callback;
	}

	public void RefreshData(GameData_Item data, Action<UIComponent_suit> callback = null)
	{
		uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(data.icon);
		uiSprite_rarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG + ((data.rare == 0) ? 1 : data.rare));
		uiLabel_level.text = "1";
		for (int i = 0; i < arrObj_stars.Length; i++)
		{
			GLMisc.SetActive(arrObj_stars[i], in_enable: false);
		}
		RefreshWear(null);
		RefreshLock(enable: false);
		RefreshSelect(enable: false);
		RefreshCurrent(enable: false);
		_callback = callback;
	}

	public void RefreshLock(bool enable)
	{
		_isLock = enable;
		if (!(uiSprite_lock == null))
		{
			GLMisc.SetActive(uiSprite_lock, enable);
		}
	}

	public void RefreshSelect(bool enable)
	{
		if (!(uiObj_select == null))
		{
			GLMisc.SetActive(uiObj_select, enable);
		}
	}

	public void RefreshWear(string icon)
	{
		if (!(uiSprite_wear == null))
		{
			uiSprite_wear.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite(icon);
		}
	}

	public void RefreshCurrent(bool enable)
	{
		if (!(uiObj_current == null))
		{
			GLMisc.SetActive(uiObj_current, enable);
		}
	}

	public void RefreshMask(bool isMask)
	{
		if (!(uiObj_mask == null))
		{
			GLMisc.SetActive(uiObj_mask, isMask);
		}
	}

	public void EnableWear(bool enabled)
	{
		GLMisc.SetActive(uiSprite_wear.gameObject, enabled);
	}

	public void RefreshBlank(bool isEmpty)
	{
		if (!(uiObj_blank == null))
		{
			GLMisc.SetActive(uiObj_blank, isEmpty);
			GLMisc.SetActive(uiObj_own, !isEmpty);
		}
	}

	public void SetNewTip(bool isShow)
	{
		GLMisc.SetActive(uiObj_new, isShow);
	}

	public void SetSelectStage(SuitCompStage suitCompStage)
	{
		_suitCompStage = suitCompStage;
		switch (suitCompStage)
		{
		case SuitCompStage.None:
			GLMisc.SetActive(uiObj_click, in_enable: false);
			GLMisc.SetActive(uiObj_select, in_enable: false);
			break;
		case SuitCompStage.Click:
			GLMisc.SetActive(uiObj_click, in_enable: true);
			GLMisc.SetActive(uiObj_select, in_enable: false);
			break;
		case SuitCompStage.Select:
			GLMisc.SetActive(uiObj_click, in_enable: false);
			GLMisc.SetActive(uiObj_select, in_enable: true);
			break;
		}
	}
}
