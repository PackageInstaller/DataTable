using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public static class SuitEchoUIBinder
{
	public static int Refresh(GameObject echoTitle, GameObject[] arrObj, UILabel[] arrKey, UILabel[] arrVal, List<VecInt2> echoAttr, ProtoData_SuitEntry[] echoEntries = null)
	{
		if (echoAttr == null || echoAttr.Count == 0)
		{
			GLMisc.SetActive(echoTitle, in_enable: false);
			for (int i = 0; i < arrObj.Length; i++)
			{
				GLMisc.SetActive(arrObj[i], in_enable: false);
			}
			return 0;
		}
		GLMisc.SetActive(echoTitle, in_enable: true);
		int num = 0;
		for (int j = 0; j < arrObj.Length; j++)
		{
			if (j < echoAttr.Count && echoAttr.get_Item(j).y > 0)
			{
				GLMisc.SetActive(arrObj[j], in_enable: true);
				if (echoAttr.get_Item(j).x == 59)
				{
					GameData_Skill data = Singleton<DataHub>.Get().GetData<GameData_Skill>(echoAttr.get_Item(j).y);
					UILabel obj = arrKey[j];
					string text;
					if (data == null)
					{
						text = string.Empty;
					}
					else
					{
						text = ((!string.IsNullOrEmpty(data.descEffect)) ? data.descEffect : data.desc);
					}
					obj.text = text;
					arrVal[j].text = string.Empty;
				}
				else
				{
					arrKey[j].text = GLMisc.GetAttributeTitle(echoAttr.get_Item(j).x);
					arrVal[j].text = GLMisc.GetAttributeValueText(echoAttr.get_Item(j).x, echoAttr.get_Item(j).y);
				}
				if (echoEntries != null && j < echoEntries.Length)
				{
					GameData_EquipEntry equipSuitEntryData = DataMisc.GetEquipSuitEntryData(echoEntries[j].id);
					string text2 = null;
					if (equipSuitEntryData != null && equipSuitEntryData.attr_rare == 3)
					{
						text2 = "ff526f";
					}
					else if (equipSuitEntryData != null && equipSuitEntryData.attr_rare == 2)
					{
						text2 = "ffbf35";
					}
					if (text2 != null)
					{
						if (!string.IsNullOrEmpty(arrKey[j].text))
						{
							arrKey[j].text = "[" + text2 + "]" + arrKey[j].text + "[-]";
						}
						if (!string.IsNullOrEmpty(arrVal[j].text))
						{
							arrVal[j].text = "[" + text2 + "]" + arrVal[j].text + "[-]";
						}
					}
				}
				arrKey[j].ProcessText();
				arrVal[j].ProcessText();
				num++;
			}
			else
			{
				GLMisc.SetActive(arrObj[j], in_enable: false);
			}
		}
		return num;
	}

	public static void SetAsLastSibling(GameObject echoTitle, GameObject[] arrObj)
	{
		if (echoTitle != null)
		{
			echoTitle.transform.SetAsLastSibling();
		}
		if (arrObj == null)
		{
			return;
		}
		for (int i = 0; i < arrObj.Length; i++)
		{
			if (arrObj[i] != null)
			{
				arrObj[i].transform.SetAsLastSibling();
			}
		}
	}
}
