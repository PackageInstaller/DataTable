using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UICtrl_gachaDetailList : MonoBehaviour
{
	public UIGrid grid_addTo;

	public UIGrid grid_addTo_character;

	public void RefreshData(List<GameData_GachaItem> gachaItems, int basePercent, int star)
	{
		if (gachaItems == null || gachaItems.Count <= 0)
		{
			GLMisc.SetActive(transform, in_enable: false);
			return;
		}
		GLMisc.SetActive(transform, in_enable: true);
		GLMisc.ReleaseChildItems(grid_addTo.transform);
		for (int i = 0; i < gachaItems.Count; i++)
		{
			GameData_GachaItem gachaItem = gachaItems.get_Item(i);
			GLMisc.GetUIComponent<UIComponent_GachaDetailText>(Name_UIComponent.UIComponent_GachaDetailText, grid_addTo.transform).InitData(gachaItem, basePercent);
		}
		grid_addTo.Reposition();
	}

	public void RefreshUpData(string upContent, bool isCharacter)
	{
		if (!string.IsNullOrEmpty(upContent))
		{
			GLMisc.SetActive(transform, in_enable: true);
			if (isCharacter)
			{
				RefreshCharacterCard(upContent);
			}
			else
			{
				RefreshCore(upContent);
			}
		}
		else
		{
			GLMisc.SetActive(transform, in_enable: false);
		}
	}

	private void RefreshCore(string upContent)
	{
		List<int> list = upContent.ParseIntFromStr_noCache();
		GLMisc.SetActive(grid_addTo, in_enable: true);
		GLMisc.SetActive(grid_addTo_character, in_enable: false);
		GLMisc.ReleaseChildItems(grid_addTo.transform);
		for (int i = 0; i < list.Count; i++)
		{
			int id = list.get_Item(i);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(id);
			if (data == null)
			{
				continue;
			}
			UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, grid_addTo.transform);
			if (uIComponent != null)
			{
				uIComponent.RefreshData(data, -1, () =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
				uIComponent.RefreshName(isShow: true);
			}
		}
		grid_addTo.Reposition();
	}

	private void RefreshCharacterCard(string upContent)
	{
		List<int> list = upContent.ParseIntFromStr_noCache();
		GLMisc.SetActive(grid_addTo, in_enable: false);
		GLMisc.SetActive(grid_addTo_character, in_enable: true);
		GLMisc.ReleaseChildItems(grid_addTo_character.transform);
		for (int i = 0; i < list.Count; i++)
		{
			int num = list.get_Item(i);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(num);
			if (data != null && data.itemType == 14)
			{
				int itemEffectValue = DataMisc.GetItemEffectValue(num);
				UIComponent_CharacterCard uIComponent = GLMisc.GetUIComponent<UIComponent_CharacterCard>(Name_UIComponent.UIComponent_CharacterCard, grid_addTo_character.transform);
				if (uIComponent != null)
				{
					uIComponent.RefreshData(itemEffectValue);
				}
			}
		}
		grid_addTo_character.Reposition();
	}
}
