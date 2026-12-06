using System.Collections.Generic;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_PopMergeSelect : MonoBehaviour
{
	private static readonly float ENTRY_POS_START = 32f;

	private static readonly float ENTRY_POS_OFFSET = 95f;

	[Header("穿戴状态")]
	public GameObject uiObj_wear;

	public GameObject uiObj_add;

	[Header("魂迹")]
	public UIComponent_suit uiCom_suit;

	[Header("属性库")]
	public GameObject[] arrObj_entry = new GameObject[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public UILabel[] arrLabel_entry = new UILabel[GlobalConfig.SUIT_ATTR_ONE_MAX];

	public void RefreshSuit(CompSuitData compData)
	{
		if (compData.Valid())
		{
			GLMisc.SetActive(uiObj_wear, in_enable: true);
			GLMisc.SetActive(uiObj_add, in_enable: false);
			uiCom_suit.RefreshData(compData);
			uiCom_suit.EnableWear(enabled: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_wear, in_enable: false);
			GLMisc.SetActive(uiObj_add, in_enable: true);
		}
	}

	public void RefreshMergePool(List<VecInt2> listAttr)
	{
		for (int i = 0; i < GlobalConfig.SUIT_ATTR_ONE_MAX; i++)
		{
			if (listAttr != null && i < listAttr.Count)
			{
				if (listAttr.get_Item(i).y > 0)
				{
					GLMisc.SetActive(arrObj_entry[i], in_enable: true);
					arrLabel_entry[i].text = GLMisc.GetAttributeTitle(listAttr.get_Item(i).x);
				}
				else
				{
					GLMisc.SetActive(arrObj_entry[i], in_enable: false);
				}
			}
			else
			{
				GLMisc.SetActive(arrObj_entry[i], in_enable: false);
			}
		}
		SetEntryPos();
	}

	private void SetEntryPos()
	{
		float num = ENTRY_POS_START;
		for (int i = 0; i < GlobalConfig.SUIT_ATTR_ONE_MAX; i++)
		{
			if (GLMisc.GetActive(arrObj_entry[i]))
			{
				Vector3 localPosition = arrObj_entry[i].transform.localPosition;
				localPosition.y = num;
				num += ENTRY_POS_OFFSET;
			}
		}
	}
}
