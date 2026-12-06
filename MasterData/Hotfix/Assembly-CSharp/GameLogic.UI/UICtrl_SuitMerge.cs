using System.Collections.Generic;
using System.Text;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_SuitMerge : MonoBehaviour
{
	private static readonly float _STAR_OFSSET_X = 13.5f;

	private bool _showTip = true;

	[Header("魂迹")]
	public UI2DSprite uiSprite_currentSuit;

	public UI2DSprite uiSprite_currentRarity;

	public Transform uiTrans_currentStar;

	public GameObject[] arrObj_currentStars = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	public UILabel uiLabel_currentTip;

	[Header("材料")]
	public GameObject uiObj_select;

	public UI2DSprite uiSprite_selectSuit;

	public UI2DSprite uiSprite_selectRarity;

	public Transform uiTrans_selectStar;

	public GameObject[] arrObj_selectStars = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	[Header("主属性")]
	public UILabel uiLabel_mainKey;

	public UILabel uiLabel_mainVal;

	[Header("额外属性")]
	public GameObject[] arrObj_attr = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject[] arrObj_attrActive = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject[] arrObj_attrInactive = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject[] arrObj_ready = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraKey = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraVal = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UI2DSprite[] arrSprite_merging = new UI2DSprite[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraEmpty = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	[Header("提示")]
	public GameObject uiObj_tip;

	[Header("属性池")]
	public UILabel uiLabel_attr;

	public UILabel uiLabel_tips;

	[Header("选择材料")]
	public UIComponent_suitSelect uiCom_select;

	public void RefreshCurrentSuit(CompSuitData compData)
	{
		if (!compData.Valid())
		{
			return;
		}
		uiSprite_currentSuit.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(compData.Item.icon);
		uiSprite_currentRarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG + ((compData.Rarity == 0) ? 1 : compData.Rarity));
		for (int i = 0; i < arrObj_currentStars.Length; i++)
		{
			if (i < compData.Rarity)
			{
				GLMisc.SetActive(arrObj_currentStars[i], in_enable: true);
			}
			else
			{
				GLMisc.SetActive(arrObj_currentStars[i], in_enable: false);
			}
		}
		Vector3 localPosition = uiTrans_currentStar.localPosition;
		localPosition.x = _STAR_OFSSET_X * (float)(GlobalConfig.ITEM_RARITY_MAX - compData.Rarity);
		uiTrans_currentStar.localPosition = localPosition;
	}

	public void RefreshSelectSuit(CompSuitData compData)
	{
		if (compData.Valid())
		{
			GLMisc.SetActive(uiObj_select, in_enable: true);
			uiSprite_selectSuit.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(compData.Item.icon);
			uiSprite_selectRarity.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(GlobalConfig.REWARD_BG + ((compData.Rarity == 0) ? 1 : compData.Rarity));
			for (int i = 0; i < arrObj_selectStars.Length; i++)
			{
				if (i < compData.Rarity)
				{
					GLMisc.SetActive(arrObj_selectStars[i], in_enable: true);
				}
				else
				{
					GLMisc.SetActive(arrObj_selectStars[i], in_enable: false);
				}
			}
			Vector3 localPosition = uiTrans_selectStar.localPosition;
			localPosition.x = _STAR_OFSSET_X * (float)(GlobalConfig.ITEM_RARITY_MAX - compData.Rarity);
			uiTrans_selectStar.localPosition = localPosition;
		}
		else
		{
			GLMisc.SetActive(uiObj_select, in_enable: false);
		}
		uiCom_select.RefreshData(compData, showLevel: false, () =>
		{
			Singleton<SignalManager>.Get().Find<Signal_UI__SuitMerge_OpenSelect>()?.Invoke();
		});
	}

	public void RefreshMain(VecInt2 attr)
	{
		uiLabel_mainKey.text = GLMisc.GetAttributeTitle(attr.x);
		uiLabel_mainVal.text = GLMisc.GetAttributeValueText(attr.x, attr.y);
	}

	public void RefreshExtra(List<VecInt2> listAttr, ProtoData_SuitEntry[] entry, int rare)
	{
		bool flag = true;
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
					continue;
				}
				GLMisc.SetActive(arrObj_attrActive[i], in_enable: false);
				GLMisc.SetActive(arrObj_attrInactive[i], in_enable: true);
				if (flag)
				{
					GLMisc.SetActive(arrObj_ready[i], in_enable: true);
					arrLabel_extraEmpty[i].text = Localization.Get("UI_SuitUpgrade_Ready");
					flag = false;
				}
				else
				{
					GLMisc.SetActive(arrObj_ready[i], in_enable: false);
					arrLabel_extraEmpty[i].text = Localization.Get("UI_SuitUpgrade_Empty");
				}
			}
			else
			{
				GLMisc.SetActive(arrObj_attr[i], in_enable: false);
			}
		}
		if (!Singleton<EquipManager>.Get().CheckSuitEmptyEntry(entry, rare))
		{
			uiLabel_currentTip.text = "*" + Localization.Get("UI_SuitMerge_Full");
		}
		else
		{
			uiLabel_currentTip.text = string.Empty;
		}
	}

	public void RefreshMergePool(List<VecInt2> listAttr, bool full)
	{
		if (listAttr == null || listAttr.Count == 0)
		{
			GLMisc.SetActive(uiLabel_tips, in_enable: false);
			uiLabel_attr.text = Localization.Get("UI_SuitMerge_Select");
			for (int i = 0; i < arrObj_ready.Length; i++)
			{
				GLMisc.SetActive(arrSprite_merging[i].gameObject, in_enable: false);
			}
			return;
		}
		GLMisc.SetActive(uiLabel_tips, in_enable: true);
		if (full)
		{
			uiLabel_attr.text = Localization.Get("UI_SuitMerge_Full");
		}
		else
		{
			StringBuilder stringBuilder = new StringBuilder(4);
			for (int j = 0; j < listAttr.Count; j++)
			{
				stringBuilder.Append(GLMisc.GetAttributeTitle(listAttr.get_Item(j).x));
				if (j < listAttr.Count - 1)
				{
					stringBuilder.Append("\n");
				}
			}
			uiLabel_attr.text = stringBuilder.ToString();
		}
		for (int k = 0; k < arrObj_ready.Length; k++)
		{
			GLMisc.SetActive(arrSprite_merging[k].gameObject, GLMisc.GetActive(arrObj_attrInactive[k]) && GLMisc.GetActive(arrObj_ready[k]));
		}
	}

	public void ShowTip(bool visible)
	{
		_showTip = visible;
		GLMisc.SetActive(uiObj_tip, _showTip);
	}

	public void ShowTip()
	{
		_showTip = !_showTip;
		GLMisc.SetActive(uiObj_tip, _showTip);
	}
}
