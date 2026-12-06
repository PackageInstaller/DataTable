using System;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class Component_CharacterOptionalItem : MonoBehaviour
{
	public UI2DSprite sprite_character;

	public GameObject uiObj_select;

	private Action _clickAction;

	private int _id;

	public int ID => _id;

	public void RefreshData(int cItemId, GameData_Character gameData_Character, Action action)
	{
		_id = cItemId;
		_clickAction = action;
		RefreshSelect(isSelect: false);
		if (gameData_Character != null)
		{
			GLMisc.SetUI2DSprite_CharacterHead(sprite_character, gameData_Character.icon);
		}
	}

	public void RefreshSelect(bool isSelect)
	{
		GLMisc.SetActive(uiObj_select, isSelect);
	}

	public void CB_ClickItem()
	{
		_clickAction?.Invoke();
	}
}
