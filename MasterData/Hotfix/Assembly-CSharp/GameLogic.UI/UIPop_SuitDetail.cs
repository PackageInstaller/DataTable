using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPop_SuitDetail : MonoBehaviour
{
	private static readonly float DESC_INITIAL_HEIGHT = 32f;

	private static readonly float DESC_INTERVAL_Y = 95f;

	[Header("弹窗")]
	public GameObject uiObj_pop;

	[Header("御魂界面")]
	public GameObject uiObj_wear;

	public GameObject uiObj_unwear;

	[Header("道具详情")]
	public UIComponent_item uiCom_item;

	[Header("空御魂位置")]
	public UILabel uiLabel_seatEmpty;

	[Header("御魂名称")]
	public UILabel uiLabel_name;

	[Header("主属性")]
	public UILabel uiLabel_mainKey;

	public UILabel uiLabel_mainVal;

	[Header("额外属性")]
	public GameObject[] arrObj_attr = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraKey = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_extraVal = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	[Header("回响属性")]
	public GameObject uiObj_echoTitle;

	public GameObject[] arrObj_echoAttr = new GameObject[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoKey = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	public UILabel[] arrLabel_echoVal = new UILabel[GlobalConfig.SUIT_ECHO_ATTR_MAX];

	[Header("套装效果")]
	public GameObject[] arrObj_effect = new GameObject[GlobalConfig.SUIT_GROUP_MAX];

	public GameObject[] arrObj_active = new GameObject[GlobalConfig.SUIT_GROUP_MAX];

	public GameObject[] arrObj_inactive = new GameObject[GlobalConfig.SUIT_GROUP_MAX];

	public UILabel[] arrLabel_effectContent = new UILabel[GlobalConfig.SUIT_GROUP_MAX];

	[Header("当前状态")]
	public GameObject uiObj_btnReplace;

	public GameObject uiObj_btnWear;

	public GameObject uiObj_btnTakeOff;

	public GameObject uiObj_btnGrowUp;

	public GameObject uiObj_currentWear;

	public void RefreshItem(CompSuitData compData)
	{
		uiCom_item.RefreshData(compData, (GameObject go) =>
		{
			Singleton<SignalManager>.Get().Find<Signal_UI__SuitStorage_CheckDetail>()?.Invoke(compData);
			GLMisc.SetActive(uiObj_pop, in_enable: false);
		});
	}

	public void RefreshEmptySeat(CompSuitData compData)
	{
		if (compData.Valid())
		{
			uiLabel_seatEmpty.text = compData.Suit.seat.ToString();
		}
	}

	public void RefreshName(string name)
	{
		uiLabel_name.text = name;
	}

	public void RefreshMain(VecInt2 attr, VecInt2 compare)
	{
		uiLabel_mainKey.text = GLMisc.GetAttributeTitle(attr.x);
		if (compare.x != attr.x)
		{
			uiLabel_mainVal.text = "[111510]" + GLMisc.GetAttributeValueText(attr.x, attr.y) + "[-]";
			return;
		}
		int num = 0;
		if (compare.y > attr.y)
		{
			num = -1;
		}
		else if (compare.y < attr.y)
		{
			num = 1;
		}
		switch (num)
		{
		case -1:
			uiLabel_mainVal.text = "[B52727]" + GLMisc.GetAttributeValueText(attr.x, attr.y) + "[-]";
			break;
		case 1:
			uiLabel_mainVal.text = "[3FA13E]" + GLMisc.GetAttributeValueText(attr.x, attr.y) + "[-]";
			break;
		default:
			uiLabel_mainVal.text = "[111510]" + GLMisc.GetAttributeValueText(attr.x, attr.y) + "[-]";
			break;
		}
	}

	public void RefreshExtra(List<VecInt2> listAttr, List<VecInt2> listCompare = null)
	{
		for (int i = 0; i < GlobalConfig.SUIT_ATTR_ONE_MAX; i++)
		{
			if (listAttr != null && i < listAttr.Count)
			{
				GLMisc.SetActive(arrObj_attr[i], in_enable: true);
				arrLabel_extraKey[i].text = GLMisc.GetAttributeTitle(listAttr.get_Item(i).x);
				if (listAttr.get_Item(i).y > 0)
				{
					if (listCompare == null)
					{
						arrLabel_extraVal[i].text = "[111510]" + GLMisc.GetAttributeValueText(listAttr.get_Item(i).x, listAttr.get_Item(i).y) + "[-]";
						continue;
					}
					int num = 0;
					for (int j = 0; j < listCompare.Count; j++)
					{
						if (listCompare.get_Item(j).x == listAttr.get_Item(i).x)
						{
							if (listCompare.get_Item(j).y > listAttr.get_Item(i).y)
							{
								num = -1;
							}
							else if (listCompare.get_Item(j).y < listAttr.get_Item(i).y)
							{
								num = 1;
							}
							break;
						}
					}
					switch (num)
					{
					case -1:
						arrLabel_extraVal[i].text = "[B52727]" + GLMisc.GetAttributeValueText(listAttr.get_Item(i).x, listAttr.get_Item(i).y) + "[-]";
						break;
					case 1:
						arrLabel_extraVal[i].text = "[3FA13E]" + GLMisc.GetAttributeValueText(listAttr.get_Item(i).x, listAttr.get_Item(i).y) + "[-]";
						break;
					default:
						arrLabel_extraVal[i].text = "[111510]" + GLMisc.GetAttributeValueText(listAttr.get_Item(i).x, listAttr.get_Item(i).y) + "[-]";
						break;
					}
				}
				else
				{
					arrLabel_extraVal[i].text = "[111510]" + GLMisc.GetLockSuitEntryText(i) + "[-]";
				}
			}
			else
			{
				GLMisc.SetActive(arrObj_attr[i], in_enable: false);
			}
		}
		SuitEchoUIBinder.Refresh(uiObj_echoTitle, arrObj_echoAttr, arrLabel_echoKey, arrLabel_echoVal, listAttr);
	}

	public void RefreshStatus(EquipWearState state)
	{
		if (state == EquipWearState.None)
		{
			GLMisc.SetActive(uiObj_wear, in_enable: false);
			GLMisc.SetActive(uiObj_unwear, in_enable: true);
			return;
		}
		GLMisc.SetActive(uiObj_wear, in_enable: true);
		GLMisc.SetActive(uiObj_unwear, in_enable: false);
		switch (state)
		{
		case EquipWearState.CurrentWear:
			GLMisc.SetActive(uiObj_btnWear, in_enable: false);
			GLMisc.SetActive(uiObj_btnTakeOff, in_enable: false);
			GLMisc.SetActive(uiObj_btnGrowUp, in_enable: false);
			GLMisc.SetActive(uiObj_currentWear, in_enable: true);
			GLMisc.SetActive(uiObj_btnReplace, in_enable: false);
			break;
		case EquipWearState.Demountable:
			GLMisc.SetActive(uiObj_btnWear, in_enable: false);
			GLMisc.SetActive(uiObj_btnTakeOff, in_enable: true);
			GLMisc.SetActive(uiObj_btnGrowUp, in_enable: true);
			GLMisc.SetActive(uiObj_currentWear, in_enable: false);
			GLMisc.SetActive(uiObj_btnReplace, in_enable: false);
			break;
		case EquipWearState.Replaceable:
			GLMisc.SetActive(uiObj_btnWear, in_enable: false);
			GLMisc.SetActive(uiObj_btnTakeOff, in_enable: false);
			GLMisc.SetActive(uiObj_btnGrowUp, in_enable: true);
			GLMisc.SetActive(uiObj_currentWear, in_enable: false);
			GLMisc.SetActive(uiObj_btnReplace, in_enable: true);
			break;
		case EquipWearState.Wearable:
			GLMisc.SetActive(uiObj_btnWear, in_enable: true);
			GLMisc.SetActive(uiObj_btnTakeOff, in_enable: false);
			GLMisc.SetActive(uiObj_btnGrowUp, in_enable: true);
			GLMisc.SetActive(uiObj_currentWear, in_enable: false);
			GLMisc.SetActive(uiObj_btnReplace, in_enable: false);
			break;
		default:
			GLMisc.SetActive(uiObj_btnWear, in_enable: false);
			GLMisc.SetActive(uiObj_btnTakeOff, in_enable: false);
			GLMisc.SetActive(uiObj_btnGrowUp, in_enable: false);
			GLMisc.SetActive(uiObj_currentWear, in_enable: false);
			GLMisc.SetActive(uiObj_btnReplace, in_enable: false);
			break;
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
				if (comGroup.activeEffect >= GlobalConfig.SuitEffectStage.get_Item(i))
				{
					GLMisc.SetActive(arrObj_active[i], in_enable: true);
					GLMisc.SetActive(arrObj_inactive[i], in_enable: false);
					if (i < suitGroupEffectText.Length && !string.IsNullOrEmpty(suitGroupEffectText[i]))
					{
						arrLabel_effectContent[i].text = "[151416]" + suitGroupEffectText[i] + "[-]";
					}
					else
					{
						arrLabel_effectContent[i].text = "[151416]-[-]";
					}
				}
				else
				{
					GLMisc.SetActive(arrObj_active[i], in_enable: false);
					GLMisc.SetActive(arrObj_inactive[i], in_enable: true);
					if (i < suitGroupEffectText.Length && !string.IsNullOrEmpty(suitGroupEffectText[i]))
					{
						arrLabel_effectContent[i].text = "[7b7b7b]" + suitGroupEffectText[i] + "[-]";
					}
					else
					{
						arrLabel_effectContent[i].text = "[7b7b7b]-[-]";
					}
				}
			}
			else
			{
				GLMisc.SetActive(arrObj_active[i], in_enable: false);
				GLMisc.SetActive(arrObj_inactive[i], in_enable: false);
			}
		}
		ResetDescPosition();
	}

	private void ResetDescPosition()
	{
		for (int i = 1; i < GlobalConfig.SUIT_GROUP_EFFECT_MAX; i++)
		{
			Vector3 localPosition = arrObj_effect[i - 1].transform.localPosition;
			float num = (float)arrLabel_effectContent[i - 1].height - DESC_INITIAL_HEIGHT;
			localPosition.y -= num + DESC_INTERVAL_Y;
			arrObj_effect[i].transform.localPosition = localPosition;
		}
	}
}
