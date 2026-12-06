using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class GachaTip : MonoBehaviour
{
	public UI2DSprite sprite_bg;

	public UILabel uiLabel_name;

	public UI2DSprite sprite_element;

	public Transform[] trans_starList = new Transform[5];

	private Action _clickAction;

	public void InitData(int buddyId, bool isReverse, Action action)
	{
		GameData_CharacterPlayer data = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(buddyId);
		GameData_Character data2 = Singleton<DataHub>.Get().GetData<GameData_Character>(buddyId);
		if (data != null && data2 != null)
		{
			GLMisc.SetText(uiLabel_name, data2.name);
			RefreshElement(data2.element_type);
			RefreshStarList(data.buddyStar);
			sprite_bg.transform.localEulerAngles = new Vector3(0f, isReverse ? 180 : 0, 0f);
			_clickAction = action;
		}
	}

	public void InitData(GameData_Item itemData, Action action)
	{
		if (itemData != null)
		{
			GLMisc.SetText(uiLabel_name, itemData.name);
			RefreshAttackType(itemData.ID);
			RefreshStarList(itemData.rare);
			_clickAction = action;
		}
	}

	public void RefreshAttackType(int itemId)
	{
		GameData_Equip equipDataOfItemCsvId = DataMisc.GetEquipDataOfItemCsvId(itemId);
		if (equipDataOfItemCsvId != null)
		{
			GLMisc.SetUI2DSprite(sprite_element, MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(GlobalConfig.CHARACTER_TRAIT + equipDataOfItemCsvId.charType));
		}
	}

	public void RefreshElement(string elementStr)
	{
		int type = GLMisc.ParseStringToInt(elementStr);
		Color elementColor = CommonColor.GetElementColor(type);
		sprite_element.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + type);
		sprite_element.color = elementColor;
	}

	public void RefreshStarList(int star)
	{
		for (int i = 0; i < trans_starList.Length; i++)
		{
			GLMisc.SetActive(trans_starList[i], star > i);
		}
	}

	public void CB_ClickBtn()
	{
		_clickAction?.Invoke();
	}
}
