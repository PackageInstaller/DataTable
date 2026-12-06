using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_PopSuit : MonoBehaviour
{
	private static readonly int PANEL_HEIGHT_NONE = 984;

	private static readonly int PANEL_HEIGHT_WEAR = 1058;

	private static readonly int PANEL_HEIGHT_FUNC = 1088;

	private static readonly int PANEL_HEIGHT_ALL = 1152;

	private static readonly int BUTTON_POS_Y_WAER = -560;

	private static readonly int BUTTON_POS_Y_UNWAER = -490;

	[Header("底板")]
	public UI2DSprite uiSprite_bg;

	[Header("魂迹")]
	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_rarity;

	public UI2DSprite uiSprite_rarity2;

	public UILabel uiLabel_level;

	public UILabel uiLabel_type;

	public Transform uiTrans_star;

	public GameObject[] arrObj_stars = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	[Header("魂迹详情")]
	public GameObject uiObj_lock;

	public GameObject uiObj_unlock;

	public UILabel uiLabel_name;

	[Header("主属性")]
	public UILabel uiLabel_mainKey;

	public UILabel uiLabel_mainVal;

	[Header("额外属性")]
	public GameObject[] arrObj_attr = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject[] arrObj_attrActive = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject[] arrObj_attrInactive = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraKey = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraVal = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	[Header("回响属性")]
	public GameObject uiObj_echoTitle;

	public GameObject[] arrObj_echoAttr = new GameObject[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoKey = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoVal = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	[Header("套装效果")]
	public UILabel uiLabel_groupName;

	public UILabel[] arrLabel_effectContent = new UILabel[GlobalConfig.SUIT_GROUP_EFFECT_MAX];

	[Header("套装状态")]
	public UILabel uiLabel_btnWear;

	public GameObject uiObj_btnWear;

	public GameObject uiObj_btnTakeOff;

	public GameObject uiObj_btnUpgrade;

	[Header("穿戴状态")]
	public GameObject uiObj_wear;

	public UI2DSprite uiSprite_wear;

	public UILabel uiLabel_wear;

	[Header("按钮")]
	public GameObject uiObj_func;

	[Header("弃置")]
	public UI2DSprite uiSprite_discardRarity;

	public GameObject uiObj_discardActive;

	public GameObject uiObj_discardInactive;

	public void RefreshSuit(CompSuitData compData, bool own, bool wear, bool canOperate)
	{
		if (compData.Valid())
		{
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(compData.Item.icon);
			int rarity = ((compData.Rarity == 0) ? 1 : compData.Rarity);
			int suitMaxLevel = DataMisc.GetSuitMaxLevel(compData.Rarity);
			uiSprite_rarity.color = CommonColor.GetRarity(rarity);
			uiSprite_rarity2.color = CommonColor.GetRarity(rarity);
			uiSprite_rarity2.alpha = 0.4f;
			uiLabel_type.text = Localization.Get("UIPop_ItemType" + compData.Item.showType);
			uiLabel_level.text = ((compData.Proto.level >= suitMaxLevel) ? Localization.Get("UI_Common_Max") : ("+" + Mathf.Max(0, compData.Proto.level - 1)));
			uiLabel_groupName.text = compData.Group.name;
			for (int i = 0; i < arrObj_stars.Length; i++)
			{
				if (i < compData.Rarity)
				{
					GLMisc.SetActive(arrObj_stars[i], in_enable: true);
				}
				else
				{
					GLMisc.SetActive(arrObj_stars[i], in_enable: false);
				}
			}
			GLMisc.SetActive(uiObj_lock, compData.Proto.locked == 1);
			GLMisc.SetActive(uiObj_unlock, compData.Proto.locked != 1);
			uiSprite_discardRarity.color = CommonColor.GetRarity(compData.Rarity);
			bool discardFlag = Singleton<EquipManager>.Get().GetDiscardFlag(compData.Proto.itemId);
			RefreshDiscard(discardFlag);
			uiLabel_name.text = compData.Item.name;
			if (own)
			{
				GLMisc.SetActive(uiObj_btnWear, in_enable: false);
				GLMisc.SetActive(uiObj_btnTakeOff, in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiObj_btnWear, in_enable: true);
				GLMisc.SetActive(uiObj_btnTakeOff, in_enable: false);
				if (wear)
				{
					uiLabel_btnWear.text = Localization.Get("UI_Replace");
				}
				else
				{
					uiLabel_btnWear.text = Localization.Get("UI_Wear");
				}
			}
			if (compData.Owner != null)
			{
				GLMisc.SetActive(uiObj_wear, in_enable: true);
				uiSprite_wear.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite(compData.Owner.Data.icon);
				uiLabel_wear.text = string.Format(Localization.Get("UI_EquipWear_Wearing"), compData.Owner.Data.name);
			}
			else
			{
				GLMisc.SetActive(uiObj_wear, in_enable: false);
				uiSprite_wear.sprite2D = null;
				uiLabel_wear.text = string.Empty;
			}
		}
		if (canOperate)
		{
			GLMisc.SetActive(uiObj_func, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_func, in_enable: false);
		}
		bool active = GLMisc.GetActive(uiObj_wear);
		bool active2 = GLMisc.GetActive(uiObj_func);
		if (active & active2)
		{
			uiSprite_bg.height = PANEL_HEIGHT_ALL;
		}
		else if (active)
		{
			uiSprite_bg.height = PANEL_HEIGHT_WEAR;
		}
		else if (active2)
		{
			uiSprite_bg.height = PANEL_HEIGHT_FUNC;
		}
		else
		{
			uiSprite_bg.height = PANEL_HEIGHT_NONE;
		}
		if (active)
		{
			Vector3 localPosition = uiObj_btnWear.transform.localPosition;
			localPosition.y = BUTTON_POS_Y_WAER;
			uiObj_btnWear.transform.localPosition = localPosition;
			localPosition = uiObj_btnTakeOff.transform.localPosition;
			localPosition.y = BUTTON_POS_Y_WAER;
			uiObj_btnTakeOff.transform.localPosition = localPosition;
			localPosition = uiObj_btnUpgrade.transform.localPosition;
			localPosition.y = BUTTON_POS_Y_WAER;
			uiObj_btnUpgrade.transform.localPosition = localPosition;
		}
		else
		{
			Vector3 localPosition2 = uiObj_btnWear.transform.localPosition;
			localPosition2.y = BUTTON_POS_Y_UNWAER;
			uiObj_btnWear.transform.localPosition = localPosition2;
			localPosition2 = uiObj_btnTakeOff.transform.localPosition;
			localPosition2.y = BUTTON_POS_Y_UNWAER;
			uiObj_btnTakeOff.transform.localPosition = localPosition2;
			localPosition2 = uiObj_btnUpgrade.transform.localPosition;
			localPosition2.y = BUTTON_POS_Y_UNWAER;
			uiObj_btnUpgrade.transform.localPosition = localPosition2;
		}
	}

	public void RefreshMain(VecInt2 attr)
	{
		uiLabel_mainKey.text = GLMisc.GetAttributeTitle(attr.x);
		uiLabel_mainVal.text = GLMisc.GetAttributeValueText(attr.x, attr.y);
	}

	public void RefreshExtra(List<VecInt2> listAttr, List<VecInt2> echoAttr = null, ProtoData_SuitEntry[] echoEntries = null)
	{
		for (int i = 0; i < GlobalConfig.SUIT_ATTR_ONE_MAX; i++)
		{
			if (listAttr != null && i < listAttr.Count)
			{
				GLMisc.SetActive(arrObj_attr[i], in_enable: true);
				if (listAttr.get_Item(i).y > 0)
				{
					GLMisc.SetActive(arrObj_attrActive[i], in_enable: true);
					GLMisc.SetActive(arrObj_attrInactive[i], in_enable: false);
					arrLabel_extraKey[i].text = GLMisc.GetAttributeTitle(listAttr.get_Item(i).x);
					arrLabel_extraVal[i].text = GLMisc.GetAttributeValueText(listAttr.get_Item(i).x, listAttr.get_Item(i).y);
				}
				else
				{
					GLMisc.SetActive(arrObj_attrActive[i], in_enable: false);
					GLMisc.SetActive(arrObj_attrInactive[i], in_enable: false);
				}
			}
			else
			{
				GLMisc.SetActive(arrObj_attr[i], in_enable: false);
			}
		}
		int echoVisibleCount = SuitEchoUIBinder.Refresh(uiObj_echoTitle, arrObj_echoAttr, arrLabel_echoKey, arrLabel_echoVal, echoAttr ?? listAttr, echoEntries);
		RefreshEchoLayout(echoVisibleCount);
	}

	private void RefreshEchoLayout(int echoVisibleCount)
	{
		bool flag = uiObj_wear != null && GLMisc.GetActive(uiObj_wear);
		float y = -26.2f;
		float y2 = -296f;
		if (echoVisibleCount > 0)
		{
			y = (flag ? (-242f) : (-242f));
			y2 = (flag ? (-472f) : (-472f));
		}
		RefreshEffectViewport(echoVisibleCount > 0);
		if (uiLabel_groupName != null && uiLabel_groupName.transform.parent != null)
		{
			Transform parent = uiLabel_groupName.transform.parent;
			Vector3 localPosition = parent.localPosition;
			localPosition.y = y;
			parent.localPosition = localPosition;
		}
		if (uiObj_wear != null)
		{
			Vector3 localPosition2 = uiObj_wear.transform.localPosition;
			localPosition2.y = y2;
			uiObj_wear.transform.localPosition = localPosition2;
		}
	}

	private void RefreshEffectViewport(bool compact)
	{
		if (uiLabel_groupName == null || uiLabel_groupName.transform.parent == null)
		{
			return;
		}
		Transform transform = uiLabel_groupName.transform.parent.Find("EffectList");
		if (transform == null)
		{
			return;
		}
		float y = (compact ? (-92f) : (-157f));
		float num = (compact ? 132f : 258f);
		Transform transform2 = transform.Find("ctrlPanelScroll");
		if (transform2 != null)
		{
			UIPanel component = transform2.GetComponent<UIPanel>();
			if (component != null)
			{
				Vector4 baseClipRegion = component.baseClipRegion;
				baseClipRegion.x = 0f;
				baseClipRegion.y = y;
				baseClipRegion.z = 448f;
				baseClipRegion.w = num;
				component.baseClipRegion = baseClipRegion;
				component.clipRange = baseClipRegion;
			}
		}
		Transform transform3 = transform.Find("colliderScroll");
		if (!(transform3 != null))
		{
			return;
		}
		UIWidget component2 = transform3.GetComponent<UIWidget>();
		if (component2 != null)
		{
			component2.width = 448;
			component2.height = (int)num;
		}
		BoxCollider component3 = transform3.GetComponent<BoxCollider>();
		if (component3 != null)
		{
			Vector3 center = component3.center;
			center.x = 0f;
			center.y = y;
			component3.center = center;
			Vector3 size = component3.size;
			size.x = 448f;
			size.y = num;
			if (size.z <= 0f)
			{
				size.z = 1f;
			}
			component3.size = size;
		}
	}

	public void RefreshPromoteData(CompSuitData compData)
	{
		if (compData.Valid())
		{
			int suitMaxLevel = DataMisc.GetSuitMaxLevel(compData.Rarity);
			uiLabel_level.text = ((compData.Proto.level >= suitMaxLevel) ? Localization.Get("UI_Common_Max") : ("+" + Mathf.Max(0, compData.Proto.level - 1)));
			VecInt2 suitMainAttribute = Singleton<EquipManager>.Get().GetSuitMainAttribute(compData.Proto.attr, compData.Proto.level, compData.Rarity);
			List<VecInt2> suitExtraAttribute = Singleton<EquipManager>.Get().GetSuitExtraAttribute(compData.Proto.entrys, compData.Rarity, compData.Proto.level, 0);
			List<VecInt2> suitEchoAttribute = Singleton<EquipManager>.Get().GetSuitEchoAttribute(compData.Proto.entrys_echo, compData.Rarity, compData.Proto.level, 0);
			RefreshMain(suitMainAttribute);
			RefreshExtra(suitExtraAttribute, suitEchoAttribute, compData.Proto.entrys_echo);
		}
	}

	public void RefreshGroupEffect(CompSuitGroupData comGroup)
	{
		if (!comGroup.Valid())
		{
			return;
		}
		string[] suitGroupEffectText = GLMisc.GetSuitGroupEffectText(comGroup.Group);
		for (int i = 0; i < GlobalConfig.SUIT_GROUP_EFFECT_MAX; i++)
		{
			if (i < GlobalConfig.SuitEffectStage.Count)
			{
				GLMisc.SetActive(arrLabel_effectContent[i].gameObject, in_enable: true);
				if (i < suitGroupEffectText.Length && !string.IsNullOrEmpty(suitGroupEffectText[i]) && i < GlobalConfig.SuitEffectStage.Count)
				{
					arrLabel_effectContent[i].text = string.Format(Localization.Get("UI_SuitGroupDescCommon"), GlobalConfig.SuitEffectStage.get_Item(i), suitGroupEffectText[i]);
					if (comGroup.activeEffect >= GlobalConfig.SuitEffectStage.get_Item(i))
					{
						arrLabel_effectContent[i].color = CommonColor.C_D0FF95;
					}
					else
					{
						arrLabel_effectContent[i].color = CommonColor.C_FFFFFF;
					}
				}
				else
				{
					arrLabel_effectContent[i].text = "-";
					arrLabel_effectContent[i].color = CommonColor.C_FFFFFF;
				}
			}
			else
			{
				GLMisc.SetActive(arrLabel_effectContent[i].gameObject, in_enable: false);
			}
		}
	}

	public void RefreshLock(bool isLock)
	{
		GLMisc.SetActive(uiObj_lock, isLock);
		GLMisc.SetActive(uiObj_unlock, !isLock);
	}

	public void RefreshDiscard(bool isDiscard)
	{
		GLMisc.SetActive(uiObj_discardActive, isDiscard);
		GLMisc.SetActive(uiObj_discardInactive, !isDiscard);
	}

	public void RefreshBtnText(bool showWear)
	{
		if (showWear)
		{
			uiLabel_btnWear.text = Localization.Get("UI_Wear");
		}
		else
		{
			uiLabel_btnWear.text = Localization.Get("UI_Replace");
		}
	}
}
