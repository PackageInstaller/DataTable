using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_GachaDetailText : UIComponentBase
{
	[Header("角色")]
	public Transform trans_character;

	public UILabel label_characterName;

	public UILabel label_characterCareer;

	public UILabel label_characterPercent;

	public UILabel label_characterElement;

	[Header("记忆")]
	public Transform trans_core;

	public UILabel label_coreName;

	public UILabel label_coreCareer;

	public UILabel label_corePercent;

	public override void Reset()
	{
	}

	public float InitData(GameData_GachaItem gachaItem, int basePercent)
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(Convert.ToInt32(gachaItem.mainItem.Split(';')[0]));
		if (data == null)
		{
			return 0f;
		}
		float result = (float)basePercent / 10000f * ((float)gachaItem.rateShow / 10000f) * 100f;
		string text = result.ToString("f2") + "%";
		if (gachaItem.type == 1)
		{
			GLMisc.SetActive(trans_character, in_enable: true);
			GLMisc.SetActive(trans_core, in_enable: false);
			GLMisc.SetText(label_characterName, data.name);
			GLMisc.SetText(label_characterPercent, text);
			GameData_ItemEffect data2 = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(data.ID);
			if (data2 != null)
			{
				int value = data2.value;
				GameData_Character data3 = Singleton<DataHub>.Get().GetData<GameData_Character>(value);
				if (data3 != null)
				{
					int num = GLMisc.ParseStringToInt(data3.element_type);
					Color elementColor = CommonColor.GetElementColor(num);
					GLMisc.SetText(label_characterElement, GLMisc.GetElementText(num), elementColor);
					GLMisc.SetText(label_characterCareer, GLMisc.GetCareerName(data3.attackType));
				}
			}
		}
		else
		{
			GLMisc.SetActive(trans_core, in_enable: true);
			GLMisc.SetActive(trans_character, in_enable: false);
			GLMisc.SetText(label_coreName, data.name);
			GLMisc.SetText(label_corePercent, text);
			GameData_Equip equipDataOfItemCsvId = DataMisc.GetEquipDataOfItemCsvId(data.ID);
			if (equipDataOfItemCsvId != null)
			{
				GLMisc.SetText(label_coreCareer, GLMisc.GetCareerName(equipDataOfItemCsvId.charType));
			}
		}
		return result;
	}
}
