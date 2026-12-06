using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UIComponent_RogueRoom : MonoBehaviour
{
	public UITexture texture_icon;

	public UITexture texture_iconBg;

	public UILabel label_name;

	public UILabel label_desc;

	private Action _clickAction;

	public void RefreshData(int eventId, int optionEventId, int eventsType, GameData_Rogue rogue, Action click)
	{
		_clickAction = click;
		if (IsBattleType(eventsType))
		{
			GameData_RogueFightEvent data = Singleton<DataHub>.Get().GetData<GameData_RogueFightEvent>(eventId);
			if (data != null)
			{
				GLMisc.SetUITexture(texture_iconBg, GLMisc.LoadUITexture(data.Icon, "Rogue"));
				GLMisc.SetUITexture(texture_icon, GLMisc.LoadUITexture(data.IconTip, "Rogue/tips"));
				GLMisc.SetText(label_name, data.Desc);
				GLMisc.SetText(label_desc, data.PreDesc);
			}
		}
		else
		{
			GameData_RogueOptionalEvent data2 = Singleton<DataHub>.Get().GetData<GameData_RogueOptionalEvent>(eventId);
			if (data2 != null)
			{
				GLMisc.SetUITexture(texture_iconBg, GLMisc.LoadUITexture(data2.Icon, "Rogue"));
				GLMisc.SetUITexture(texture_icon, GLMisc.LoadUITexture(data2.IconTip, "Rogue/tips"));
				GLMisc.SetText(label_name, data2.Desc);
				GLMisc.SetText(label_desc, data2.PreDesc);
			}
		}
	}

	public void RefreshTreasure(Action click)
	{
		_clickAction = click;
		GLMisc.SetText(label_name, GLMisc.StringText("UI_RogueTreasureText3"));
		GLMisc.SetText(label_desc, GLMisc.StringText("UI_RogueTreasureText9"));
		GLMisc.SetUITexture(texture_iconBg, GLMisc.LoadUITexture("icon_宝箱", "Rogue"));
		GLMisc.SetUITexture(texture_icon, GLMisc.LoadUITexture("EventTip99", "Rogue/tips"));
	}

	private bool IsBattleType(int type)
	{
		if (type != 5 && type != 6 && type != 7 && type != 18)
		{
			return type == 19;
		}
		return true;
	}

	public void CallBack_ClickChoose()
	{
		_clickAction?.Invoke();
	}
}
