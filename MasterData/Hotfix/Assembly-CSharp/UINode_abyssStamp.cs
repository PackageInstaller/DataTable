using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UINode_abyssStamp : MonoBehaviour
{
	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_season;

	public UI2DSprite uiSprite_rank;

	public UI2DSprite uiSprite_iconMask;

	public UI2DSprite uiSprite_seasonMask;

	public GameObject uiObj_active;

	public GameObject uiObj_inactive;

	private GameData_Item _item;

	public void CB_Click()
	{
		if (_item != null)
		{
			CommonUI.ShowCommonItemTips(_item);
		}
	}

	public void RefreshData(GameData_AbyssStamp stampData, bool active)
	{
		if (stampData == null)
		{
			return;
		}
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(stampData.itemId);
		if (data != null)
		{
			_item = data;
			GLMisc.SetUI2DSprite_Stamp(uiSprite_icon, data.icon);
			GLMisc.SetUI2DSprite_Stamp(uiSprite_season, stampData.title);
			GLMisc.SetUI2DSprite_Stamp(uiSprite_rank, stampData.stage);
			if (active)
			{
				uiSprite_iconMask.sprite2D = null;
				uiSprite_seasonMask.sprite2D = null;
				GLMisc.SetActive(uiObj_active, in_enable: true);
				GLMisc.SetActive(uiObj_inactive, in_enable: false);
			}
			else
			{
				GLMisc.SetUI2DSprite_Stamp(uiSprite_iconMask, data.icon);
				GLMisc.SetUI2DSprite_Stamp(uiSprite_seasonMask, stampData.title);
				GLMisc.SetActive(uiObj_active, in_enable: false);
				GLMisc.SetActive(uiObj_inactive, in_enable: true);
			}
		}
	}
}
