using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_PopMergeWear : MonoBehaviour
{
	private static readonly float DESC_INITIAL_HEIGHT = 32f;

	private static readonly float DESC_INTERVAL_Y = 50f;

	[Header("穿戴状态")]
	public GameObject uiObj_wear;

	public GameObject uiObj_add;

	[Header("魂迹")]
	public UIComponent_suit uiCom_suit;

	[Header("魂迹详情")]
	public GameObject uiObj_lock;

	public GameObject uiObj_unlock;

	public UILabel uiLabel_name;

	[Header("主属性")]
	public UILabel uiLabel_mainKey;

	public UILabel uiLabel_mainVal;

	[Header("额外属性")]
	public GameObject[] arrObj_attr = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraKey = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraVal = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject[] arrObj_entryCommon = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject[] arrObj_entryEmpty = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public GameObject uiObj_echoTitle;

	public GameObject[] arrObj_echoAttr = new GameObject[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoKey = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoVal = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	[Header("套装效果")]
	public UILabel[] arrLabel_effectContent = new UILabel[GlobalConfig.SUIT_GROUP_MAX];

	private CompSuitData _data = new CompSuitData(null);

	public void RefreshSuit(CompSuitData compData)
	{
		_data = compData;
		if (_data.Valid())
		{
			GLMisc.SetActive(uiObj_wear, in_enable: true);
			GLMisc.SetActive(uiObj_add, in_enable: false);
			uiCom_suit.RefreshData(compData);
			uiCom_suit.EnableWear(enabled: false);
			GLMisc.SetActive(uiObj_lock, compData.Proto.locked == 1);
			GLMisc.SetActive(uiObj_unlock, compData.Proto.locked != 1);
			uiLabel_name.text = compData.Item.name;
		}
		else
		{
			GLMisc.SetActive(uiObj_wear, in_enable: false);
			GLMisc.SetActive(uiObj_add, in_enable: true);
		}
	}

	public void RefreshMain(VecInt2 attr)
	{
		uiLabel_mainKey.text = GLMisc.GetAttributeTitle(attr.x);
		uiLabel_mainVal.text = GLMisc.GetAttributeValueText(attr.x, attr.y);
	}

	public void RefreshExtra(List<VecInt2> listAttr)
	{
		for (int i = 0; i < GlobalConfig.SUIT_ATTR_ONE_MAX; i++)
		{
			if (listAttr != null && i < listAttr.Count)
			{
				GLMisc.SetActive(arrObj_attr[i], in_enable: true);
				if (listAttr.get_Item(i).y > 0)
				{
					GLMisc.SetActive(arrObj_entryCommon[i], in_enable: true);
					GLMisc.SetActive(arrObj_entryEmpty[i], in_enable: false);
					arrLabel_extraKey[i].text = GLMisc.GetAttributeTitle(listAttr.get_Item(i).x);
					arrLabel_extraVal[i].text = GLMisc.GetAttributeValueText(listAttr.get_Item(i).x, listAttr.get_Item(i).y);
				}
				else if (listAttr.get_Item(i).y == 0)
				{
					GLMisc.SetActive(arrObj_entryCommon[i], in_enable: false);
					GLMisc.SetActive(arrObj_entryEmpty[i], in_enable: true);
				}
			}
			else
			{
				GLMisc.SetActive(arrObj_attr[i], in_enable: false);
			}
		}
		SuitEchoUIBinder.Refresh(uiObj_echoTitle, arrObj_echoAttr, arrLabel_echoKey, arrLabel_echoVal, listAttr);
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
				if (i < suitGroupEffectText.Length && !string.IsNullOrEmpty(suitGroupEffectText[i]))
				{
					arrLabel_effectContent[i].text = string.Format(Localization.Get("UI_SuitGroupDescCommon"), GlobalConfig.SuitEffectStage.get_Item(i), suitGroupEffectText[i]);
				}
				else
				{
					arrLabel_effectContent[i].text = string.Format(Localization.Get("UI_SuitGroupDescCommon"), GlobalConfig.SuitEffectStage.get_Item(i), "-");
				}
			}
			else
			{
				GLMisc.SetActive(arrLabel_effectContent[i].gameObject, in_enable: false);
			}
		}
		ResetDescPosition(arrLabel_effectContent);
	}

	public void RefreshLock(bool isLock)
	{
		GLMisc.SetActive(uiObj_lock, isLock);
		GLMisc.SetActive(uiObj_unlock, !isLock);
	}

	public void ClosePop()
	{
		GLMisc.SetActive(gameObject, in_enable: false);
	}

	private void ResetDescPosition(UILabel[] labels)
	{
		for (int i = 1; i < GlobalConfig.SUIT_GROUP_EFFECT_MAX; i++)
		{
			Vector3 localPosition = labels[i - 1].transform.localPosition;
			float num = (float)labels[i - 1].height - DESC_INITIAL_HEIGHT;
			localPosition.y -= num + DESC_INTERVAL_Y;
			labels[i].transform.localPosition = localPosition;
		}
	}
}
