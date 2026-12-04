using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_DayToggle : UIBaseNode
{
	protected class UIB_UIN_DayToggle
	{
		public ExText text { get; protected set; }

		public ExText text1 { get; protected set; }

		public ExToggle dayToggle { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text", out var value);
			text = value;
			__binding.TryGetVariableValue<ExText>("text1", out var value2);
			text1 = value2;
			__binding.TryGetVariableValue<ExToggle>("dayToggle", out var value3);
			dayToggle = value3;
		}
	}

	protected UIB_UIN_DayToggle ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_DayToggle();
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

	public void Show(DayOfWeek dayOfWeek)
	{
		ui.text.text = APIUIActivitySign.GetDayOfWeekTitle(dayOfWeek);
		ui.text1.text = APIUIActivitySign.GetDayOfWeekTitle(dayOfWeek);
		DayOfWeek dayOfWeek2 = Singleton<SignInModule>.Instance.GetCurSignInTime().DayOfWeek;
		ui.dayToggle.isOn = dayOfWeek2 == dayOfWeek;
		Show();
	}
}
