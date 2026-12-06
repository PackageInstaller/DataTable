using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_item : UIComponentBase
{
	private static readonly float _PER_STAR_DIS = 8.5f;

	private static readonly float _ITEM_NUM_OFFSET = -50f;

	[Header("道具节点")]
	public GameObject uiObj_itemNode;

	[Header("道具图标")]
	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_core;

	[Header("道具堆叠数量")]
	public GameObject uiObj_overlapNode;

	public UILabel uiLabel_overlap;

	[Header("记忆等级")]
	public Transform trans_coreLevel;

	public UILabel label_coreLevel;

	[Header("攻击类型")]
	public Transform trans_attackType;

	public UI2DSprite sprite_attackType;

	[Header("觉醒等级")]
	public Transform trans_awaken;

	public UILabel label_awaken;

	[Header("穿戴")]
	public Transform trans_wear;

	public UI2DSprite sprite_wear;

	[Header("锁定")]
	public Transform trans_lock;

	[Header("弃置")]
	public GameObject uiObj_discard;

	[Header("道具稀有度")]
	public UI2DSprite uiSprite_raritySelect;

	public UI2DSprite uiSprite_rarity;

	public UI2DSprite[] arrSprite_star = new UI2DSprite[GlobalConfig.ITEM_RARITY_MAX];

	public UIGrid grid_starList;

	[Header("选定状态")]
	public GameObject uiObj_current;

	[Header("减少按钮")]
	public GameObject uiObj_reduce;

	[Header("背包空白格")]
	public GameObject uiObj_blank;

	public GameObject uiObj_item;

	[Header("新道具标志")]
	public GameObject uiObj_new;

	[Header("堆叠数量")]
	public Transform trans_stacking;

	public UILabel label_stacking;

	[Header("首通一星等标志")]
	public UIController uictr_tag;

	[Header("喜爱")]
	public GameObject uiObj_love;

	[Header("碎片特效")]
	public GameObject uiObj_fragmentEffect;

	public DynamicEffectLayer dynamicEffectLayer;

	[Header("额外")]
	public GameObject uiObj_extra;

	[Header("印记")]
	public GameObject uiObj_stamp;

	public UI2DSprite uiSprite_stamp;

	public UI2DSprite uiSprite_stampTitle;

	public UI2DSprite uiSprite_stampBg;

	public UI2DSprite uiSprite_stampRank;

	private Action<GameObject> _click;

	private Action<GameObject> _reduce;

	private Action<GameObject> _longPress;

	private int _id = -1;

	private int _num;

	public int ID => _id;

	public override void Reset()
	{
		_id = -1;
		_click = null;
		_reduce = null;
		_longPress = null;
		GLMisc.SetRedPoint(transform, active: false);
		GLMisc.SetColor(uiLabel_overlap, Color.black);
	}

	public override void DoClick()
	{
		base.DoClick();
		_click?.Invoke(gameObject);
	}

	public override void DoLongPress()
	{
		base.DoClick();
		_longPress?.Invoke(gameObject);
	}

	public void CB_Reduce()
	{
		_reduce?.Invoke(gameObject);
	}

	public void RefreshData(ProtoData_Item comData, Action<GameObject> click = null, Action<GameObject> longPress = null, Action<GameObject> reduce = null)
	{
		if (comData.Valid())
		{
			if (comData.Csv.itemType == 102)
			{
				CompWeaponData comData2 = new CompWeaponData(comData);
				RefreshData(comData2, click, longPress, reduce);
			}
			else if (comData.Csv.itemType == 103)
			{
				CompSuitData comp = new CompSuitData(comData);
				RefreshData(comp, click, reduce, longPress);
			}
			else if (comData.Csv.itemType == 701)
			{
				CompStampData comp2 = new CompStampData(comData);
				RefreshData(comp2, click, longPress, reduce);
			}
			else
			{
				CompItemData comData3 = new CompItemData(comData);
				RefreshData(comData3, click, longPress, reduce);
			}
		}
	}

	public void RefreshData(ProtoData_Item comData, bool love, Action<GameObject> click = null, Action<GameObject> longPress = null, Action<GameObject> reduce = null)
	{
		if (comData.Valid())
		{
			if (comData.Csv.itemType == 102)
			{
				CompWeaponData comData2 = new CompWeaponData(comData);
				RefreshData(comData2, click, longPress, reduce);
			}
			else if (comData.Csv.itemType == 103)
			{
				CompSuitData comp = new CompSuitData(comData);
				RefreshData(comp, click, reduce, longPress);
			}
			else if (comData.Csv.itemType == 701)
			{
				CompStampData comp2 = new CompStampData(comData);
				RefreshData(comp2, click, longPress, reduce);
			}
			else
			{
				CompItemData comData3 = new CompItemData(comData);
				RefreshData(comData3, click, longPress, reduce);
			}
			SetLove(love);
		}
	}

	public void RefreshData(CompItemData comData, Action<GameObject> click = null, Action<GameObject> longPress = null, Action<GameObject> reduce = null)
	{
		if (comData.Valid())
		{
			GLMisc.SetActive(uiObj_itemNode, in_enable: true);
			GLMisc.SetActive(uiObj_fragmentEffect, in_enable: false);
			_id = comData.Item.ID;
			SetItemIcon(comData.Item);
			if (comData.Item.itemType == 701)
			{
				RefreshRarity(-1);
			}
			else
			{
				RefreshRarity(comData.Item.rare);
			}
			if (comData.Item.overlap == 1)
			{
				RefreshCount(-1);
			}
			else
			{
				RefreshCount(comData.RawItemNum);
			}
			RefreshCoreLevel();
			RefreshAttackType();
			RefreshLock();
			RefreshDiscard(comData.Proto.itemId);
			RefreshOwn();
			RefreshAwaken();
			RefreshSelect(isSelected: false);
			RefreshCurrent(isCurrent: false);
			SetLove(love: false);
			SetExtra(isExtra: false);
			RefreshStampByItem(comData.Item);
			if (comData.Select > 0)
			{
				RefreshStack(isStacking: true, comData.Select);
			}
			else
			{
				RefreshStack(isStacking: false);
			}
			_click = click;
			_longPress = longPress;
			_reduce = reduce;
		}
	}

	public void RefreshData(GameData_Item comData, Action<GameObject> click = null, Action<GameObject> longPress = null, Action<GameObject> reduce = null)
	{
		if (comData != null)
		{
			_id = comData.ID;
			SetItemIcon(comData);
			RefreshRarity(comData.rare);
			RefreshCount(string.Empty);
			RefreshCoreLevel();
			RefreshAttackType();
			RefreshLock();
			RefreshDiscard(0L);
			RefreshOwn();
			RefreshAwaken();
			RefreshSelect(isSelected: false);
			RefreshCurrent(isCurrent: false);
			RefreshStack(isStacking: false);
			SetLove(love: false);
			SetExtra(isExtra: false);
			RefreshStampByItem(comData);
			GLMisc.SetActive(uiObj_fragmentEffect, in_enable: false);
			_click = click;
			_longPress = longPress;
			_reduce = reduce;
		}
	}

	public void RefreshData(CompStampData comp, Action<GameObject> click = null, Action<GameObject> reduce = null, Action<GameObject> longPress = null)
	{
		if (comp.Valid())
		{
			_id = comp.Item.ID;
			SetItemIcon(comp.Item);
			RefreshRarity(-1);
			RefreshCount(string.Empty);
			RefreshCoreLevel();
			RefreshAttackType();
			RefreshLock(comp.Proto.locked == 1);
			RefreshDiscard(comp.Proto.itemId);
			RefreshOwn();
			RefreshAwaken();
			RefreshSelect(isSelected: false);
			RefreshCurrent(isCurrent: false);
			RefreshStack(isStacking: false);
			SetLove(love: false);
			SetExtra(isExtra: false);
			RefreshStamp(comp.Stamp);
			GLMisc.SetActive(uiObj_fragmentEffect, in_enable: false);
			_click = click;
			_reduce = reduce;
			_longPress = longPress;
		}
	}

	public void RefreshData(CompSuitData comp, Action<GameObject> click = null, Action<GameObject> reduce = null, Action<GameObject> longPress = null)
	{
		if (comp.Valid())
		{
			_id = comp.Item.ID;
			SetItemIcon(comp.Item);
			RefreshRarity(comp.Rarity);
			RefreshCount("+" + (comp.Proto.level - 1));
			RefreshCoreLevel();
			RefreshAttackType();
			RefreshLock(comp.Proto.locked == 1);
			RefreshDiscard(comp.Proto.itemId);
			RefreshOwn(comp.Owner);
			RefreshAwaken();
			RefreshSelect(isSelected: false);
			RefreshCurrent(isCurrent: false);
			RefreshStack(isStacking: false);
			SetLove(love: false);
			SetExtra(isExtra: false);
			GLMisc.SetActive(uiObj_fragmentEffect, in_enable: false);
			RefreshStampByItem(null);
			_click = click;
			_reduce = reduce;
			_longPress = longPress;
		}
	}

	public void RefreshData(CompWeaponData comData, Action<GameObject> click = null, Action<GameObject> longPress = null, Action<GameObject> reduce = null)
	{
		if (comData.Valid())
		{
			_id = comData.Item.ID;
			_click = click;
			_longPress = longPress;
			_reduce = reduce;
			SetItemIcon(comData.Item);
			RefreshRarity(comData.Item.rare);
			RefreshCount(string.Empty);
			RefreshCoreLevel(comData.Proto.level);
			RefreshAttackType(comData.Weapon.charType);
			RefreshLock(comData.Proto.locked == 1);
			RefreshDiscard(comData.Proto.itemId);
			RefreshOwn(comData.Wear);
			RefreshAwaken(comData.Proto.awake + 1);
			RefreshSelect(isSelected: false);
			RefreshCurrent(isCurrent: false);
			RefreshStack(isStacking: false);
			SetLove(love: false);
			SetExtra(isExtra: false);
			RefreshStampByItem(null);
			GLMisc.SetActive(uiObj_fragmentEffect, in_enable: false);
		}
	}

	public void SetItemIcon(GameData_Item in_itemData)
	{
		if (in_itemData != null && !(uiSprite_icon == null))
		{
			if (in_itemData.itemType == 102)
			{
				uiSprite_icon.sprite2D = null;
				uiSprite_core.sprite2D = MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(in_itemData.icon);
				uiSprite_stamp.sprite2D = null;
			}
			else if (in_itemData.itemType == 103)
			{
				uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(in_itemData.icon);
				uiSprite_core.sprite2D = null;
				uiSprite_stamp.sprite2D = null;
			}
			else if (in_itemData.itemType == 701)
			{
				uiSprite_icon.sprite2D = null;
				uiSprite_core.sprite2D = null;
				uiSprite_stamp.sprite2D = MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(in_itemData.icon);
			}
			else
			{
				uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(in_itemData.icon);
				uiSprite_core.sprite2D = null;
				uiSprite_stamp.sprite2D = null;
			}
		}
	}

	public void SetFunc(Action<GameObject> click)
	{
		_click = click;
	}

	public void RefreshRarity(int rarity)
	{
		uiSprite_rarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG + ((rarity == 0) ? 1 : rarity));
		uiSprite_raritySelect.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG_SELECT + ((rarity == 0) ? 1 : rarity));
		for (int i = 0; i < arrSprite_star.Length; i++)
		{
			if (arrSprite_star[i] != null)
			{
				GLMisc.SetActive(arrSprite_star[i].gameObject, i < rarity);
			}
		}
		grid_starList.Reposition();
	}

	public void RefreshCount(int count)
	{
		_num = count;
		string text = ((count < 0) ? string.Empty : count.ToString());
		GLMisc.SetText(uiLabel_overlap, text);
	}

	public void RefreshCount(string count)
	{
		GLMisc.SetText(uiLabel_overlap, count);
	}

	public void RefreshCoreLevel(int level = -1)
	{
		if (level == -1)
		{
			GLMisc.SetActive(trans_coreLevel, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_coreLevel, in_enable: true);
		GLMisc.SetText(label_coreLevel, level.ToString());
	}

	public void RefreshAttackType(int type = 0)
	{
		if (GLMisc.GetTraitSprite(type) == null)
		{
			GLMisc.SetActive(trans_attackType, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_attackType, in_enable: true);
		GLMisc.SetUI2DSprite(sprite_attackType, GLMisc.GetTraitSprite(type));
	}

	public void RefreshGreenAttackType(int type)
	{
		if (GLMisc.GetTraitGreenSprite(type) == null)
		{
			GLMisc.SetActive(trans_attackType, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_attackType, in_enable: true);
		GLMisc.SetUI2DSprite(sprite_attackType, GLMisc.GetTraitGreenSprite(type));
	}

	public void RefreshLock(bool isLock = false)
	{
		GLMisc.SetActive(trans_lock, isLock);
	}

	public void RefreshDiscard(long itemId)
	{
		bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(itemId);
		GLMisc.SetActive(uiObj_discard, discardFlag);
	}

	public void ExchangeLock()
	{
		GLMisc.SetActive(trans_lock, !GLMisc.GetActive(trans_lock));
	}

	public void RefreshOwn(Character owner = null)
	{
		if (owner == null)
		{
			GLMisc.SetActive(trans_wear, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_wear, in_enable: true);
		GLMisc.SetUI2DSprite(sprite_wear, MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite(owner.Data.icon));
	}

	public void RefreshAwaken(int awakenLevel = -1)
	{
		if (awakenLevel == -1)
		{
			GLMisc.SetActive(trans_awaken, in_enable: false);
			return;
		}
		GLMisc.SetActive(trans_awaken, in_enable: true);
		GLMisc.SetText(label_awaken, awakenLevel.ToString());
	}

	public void RefreshSelect(bool isSelected)
	{
		if (isSelected)
		{
			for (int i = 0; i < arrSprite_star.Length; i++)
			{
				arrSprite_star[i].color = CommonColor.C_BLACK;
			}
		}
		else
		{
			for (int j = 0; j < arrSprite_star.Length; j++)
			{
				arrSprite_star[j].color = CommonColor.C_FFFFFF;
			}
		}
		GLMisc.SetActive(uiSprite_rarity.gameObject, !isSelected);
		GLMisc.SetActive(uiSprite_raritySelect.gameObject, isSelected);
		GLMisc.SetActive(uiObj_reduce, isSelected);
	}

	public void RefreshStack(bool isStacking, int stackingNum = 1)
	{
		if (isStacking)
		{
			GLMisc.SetActive(trans_stacking, in_enable: true);
			GLMisc.SetText(label_stacking, stackingNum.ToString());
		}
		else
		{
			GLMisc.SetActive(trans_stacking, in_enable: false);
		}
	}

	public void RefreshReduce(bool isReduce)
	{
		GLMisc.SetActive(uiObj_reduce, isReduce);
	}

	public void RefreshCurrent(bool isCurrent)
	{
		GLMisc.SetActive(uiObj_current, isCurrent);
		if (isCurrent)
		{
			uiObj_itemNode.transform.localScale = new Vector3(1.025f, 1.025f, 1.025f);
		}
		else
		{
			uiObj_itemNode.transform.localScale = Vector3.one;
		}
	}

	public void RefreshStampByItem(GameData_Item item)
	{
		if (item != null)
		{
			GameData_AbyssStamp abyssStampByCItemId = DataMisc.GetAbyssStampByCItemId(item.ID);
			if (abyssStampByCItemId != null)
			{
				RefreshStamp(abyssStampByCItemId);
			}
			else
			{
				RefreshStamp(null);
			}
		}
		else
		{
			RefreshStamp(null);
		}
	}

	public void RefreshStamp(GameData_AbyssStamp stamp)
	{
		if (stamp != null)
		{
			GLMisc.SetActive(uiObj_stamp, in_enable: true);
			GLMisc.SetUI2DSprite(uiSprite_stampBg, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(stamp.bg));
			GLMisc.SetUI2DSprite(uiSprite_stampTitle, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(stamp.title));
			GLMisc.SetUI2DSprite(uiSprite_stampRank, MonoSingleton<UIAtlasMgr>.Get().StampIcon.GetSprite(stamp.stage));
		}
		else
		{
			GLMisc.SetActive(uiObj_stamp, in_enable: false);
		}
	}

	public void SetDisable()
	{
		UI2DSprite[] componentsInChildren = GetComponentsInChildren<UI2DSprite>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].color = Color.gray;
		}
	}

	public void HiddenThings()
	{
		HiddenCount();
		HiddenStars();
	}

	public void HiddenStars()
	{
		for (int i = 0; i < arrSprite_star.Length; i++)
		{
			GLMisc.SetActive(arrSprite_star[i].gameObject, in_enable: false);
		}
	}

	public void HiddenCount()
	{
		GLMisc.SetActive(uiLabel_overlap, in_enable: false);
	}

	public void SetOffset(bool enabled)
	{
		Vector3 localPosition = uiObj_overlapNode.transform.localPosition;
		localPosition.y = (enabled ? _ITEM_NUM_OFFSET : 0f);
		uiObj_overlapNode.transform.localPosition = localPosition;
	}

	public void ShowBlank(bool isShow)
	{
		if (uiObj_blank != null)
		{
			GLMisc.SetActive(uiObj_blank, isShow);
			GLMisc.SetActive(uiObj_item, !isShow);
		}
	}

	public void SetNewTip(bool isShow)
	{
		GLMisc.SetActive(uiObj_new, isShow);
	}

	public void RefreshColorCount(int left, int right)
	{
		uiLabel_overlap.color = Color.white;
		string str = ((left < right) ? CommonColor.WRed(GLMisc.DealItemNum(left)) : GLMisc.DealItemNum(left)) + "/" + GLMisc.DealItemNum(right);
		GLMisc.SetText(uiLabel_overlap, CommonColor.WColor(str, "ffffff"));
	}

	public void SetRewardTag(int index = -1)
	{
		if (!(uictr_tag == null))
		{
			if (index == -1)
			{
				uictr_tag.gameObject.SetActive(value: false);
				return;
			}
			uictr_tag.gameObject.SetActive(value: true);
			uictr_tag.Switch(index);
		}
	}

	public void SetLove(bool love)
	{
		GLMisc.SetActive(uiObj_love, love);
	}

	public void SetExtra(bool isExtra)
	{
		GLMisc.SetActive(uiObj_extra, isExtra);
	}

	public void PlayFragmentConvertEffect(UIPanel panel)
	{
		GLMisc.SetActive(uiSprite_icon, in_enable: false);
		GLMisc.SetActive(uiObj_fragmentEffect, in_enable: true);
		Misc.SetLayer(GLMisc.PlayUIEffect("Effect_UI_Card_Convert", uiObj_fragmentEffect.transform).gameObject, gameObject.layer);
		dynamicEffectLayer.SetPanel(panel);
		dynamicEffectLayer.UpdateData();
		List<ItemData> itemUseRewardShow = DataMisc.GetItemUseRewardShow(_id);
		if (itemUseRewardShow.Count <= 0)
		{
			return;
		}
		int itemId = itemUseRewardShow.get_Item(0).itemId;
		int itemNum = itemUseRewardShow.get_Item(0).itemNum;
		int convertNum = itemNum * _num;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(itemId);
		if (data != null)
		{
			SetItemIcon(data);
			RefreshCount(convertNum);
			SetFunc((GameObject obj) =>
			{
				CommonUI.ShowCommonItemTips(data);
			});
		}
		GameTimer.CreateOnce(gameObject.GetInstanceID().ToString(), 0.8f, null, () =>
		{
			GLMisc.SetActive(uiSprite_icon, in_enable: true);
			RefreshCount(convertNum);
		});
	}

	public void PlayFragmentAppearEffect(UIPanel panel)
	{
		GLMisc.SetActive(uiObj_itemNode, in_enable: false);
		GLMisc.SetActive(uiObj_fragmentEffect, in_enable: true);
		Misc.SetLayer(GLMisc.PlayUIEffect("Effect_UI_Card_LotteryTicket_ Appear", uiObj_fragmentEffect.transform).gameObject, gameObject.layer);
		dynamicEffectLayer.SetPanel(panel);
		dynamicEffectLayer.UpdateData();
		GameTimer.CreateOnce(gameObject.GetInstanceID().ToString(), 1.5f, null, () =>
		{
			GLMisc.SetActive(uiObj_itemNode, in_enable: true);
		});
	}
}
