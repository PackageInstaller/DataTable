using System;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class UIComponent_RogueMarvel : MonoBehaviour
{
	public UI2DSprite sprite_icon;

	public UILabel label_name;

	public UILabel label_desc;

	private Action _clickAction;

	public void RefreshMarvelsData(int id, Action action)
	{
		_clickAction = action;
		GameData_RoguePlugin data = Singleton<DataHub>.Get().GetData<GameData_RoguePlugin>(id);
		if (data != null)
		{
			GLMisc.SetText(label_name, data.Name);
			GLMisc.SetText(label_desc, data.Desc);
		}
	}

	public void RefreshMagicalData(int id, Action action)
	{
		_clickAction = action;
		GameData_RogueSupply data = Singleton<DataHub>.Get().GetData<GameData_RogueSupply>(id);
		if (data != null)
		{
			GLMisc.SetText(label_name, data.Name);
			GLMisc.SetText(label_desc, data.Desc);
		}
	}

	public void CallBack_ClickChoose()
	{
		_clickAction?.Invoke();
	}
}
