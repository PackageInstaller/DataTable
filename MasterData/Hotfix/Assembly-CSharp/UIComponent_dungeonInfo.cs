using System;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_dungeonInfo : UIComponentBase
{
	public UI2DSprite uiSprite_icon;

	public UI2DSprite uiSprite_bgColor;

	public UILabel uiLabel_typeName;

	public GameObject uiObj_select;

	private GameData_DungeonEnemy _enemyData;

	private Action<GameData_DungeonEnemy> _click;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
		_click?.Invoke(_enemyData);
	}

	public void RefreshData(GameData_DungeonEnemy enemyData, Action<GameData_DungeonEnemy> click)
	{
		if (enemyData != null)
		{
			_enemyData = enemyData;
			_click = click;
			uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Enemy.GetSprite(enemyData.icon);
			if (enemyData.type == 2)
			{
				uiSprite_bgColor.color = GLMisc.Color(255, 255, 255);
				uiLabel_typeName.text = Localization.Get("CS_AutoExportText95");
				uiLabel_typeName.color = CommonColor.C_BLACK;
			}
			else if (enemyData.type == 3)
			{
				uiSprite_bgColor.color = GLMisc.Color(208, 255, 149);
				uiLabel_typeName.text = Localization.Get("CS_AutoExportText96");
				uiLabel_typeName.color = CommonColor.C_BLACK;
			}
			else if (enemyData.type == 4)
			{
				uiSprite_bgColor.color = GLMisc.Color(254, 0, 0);
				uiLabel_typeName.text = Localization.Get("Prefab_AutoExportText26");
				uiLabel_typeName.color = CommonColor.C_FFFFFF;
			}
		}
	}

	public void RefreshSelect(int select)
	{
		if (_enemyData != null && _enemyData.ID == select)
		{
			GLMisc.SetActive(uiObj_select, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_select, in_enable: false);
		}
	}
}
