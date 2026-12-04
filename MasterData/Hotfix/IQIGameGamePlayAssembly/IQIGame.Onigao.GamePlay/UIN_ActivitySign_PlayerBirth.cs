using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ActivitySign_PlayerBirth : UIBaseNode
{
	protected class UIB_UIN_ActivitySign_PlayerBirth
	{
		public ExText text_month { get; protected set; }

		public ExImage image_Num1 { get; protected set; }

		public ExImage image_Num2 { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_month", out var value);
			text_month = value;
			__binding.TryGetVariableValue<ExImage>("image_Num1", out var value2);
			image_Num1 = value2;
			__binding.TryGetVariableValue<ExImage>("image_Num2", out var value3);
			image_Num2 = value3;
		}
	}

	protected UIB_UIN_ActivitySign_PlayerBirth ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ActivitySign_PlayerBirth();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(DateTime dateTime)
	{
		string showDay = APIUIActivitySign.GetShowDay(dateTime);
		ui.text_month.text = APIUIActivitySign.GetShowMonth(dateTime);
		SetImageSprite(ui.image_Num1, APIUIActivitySign.GetPlayerBirthdayNumberSpritePath(showDay.get_Chars(0) - 48));
		SetImageSprite(ui.image_Num2, APIUIActivitySign.GetPlayerBirthdayNumberSpritePath(showDay.get_Chars(1) - 48));
		Show();
	}
}
