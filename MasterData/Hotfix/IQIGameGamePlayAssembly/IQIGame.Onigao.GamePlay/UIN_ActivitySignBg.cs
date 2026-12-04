using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ActivitySignBg : UIBaseNode
{
	protected class UIB_UIN_ActivitySignBg
	{
		public ExText text_Date { get; protected set; }

		public ExText text_Year { get; protected set; }

		public ExText text_Month { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_Date", out var value);
			text_Date = value;
			__binding.TryGetVariableValue<ExText>("text_Year", out var value2);
			text_Year = value2;
			__binding.TryGetVariableValue<ExText>("text_Month", out var value3);
			text_Month = value3;
		}
	}

	protected UIB_UIN_ActivitySignBg ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ActivitySignBg();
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
		ui.text_Date.text = APIUIActivitySign.GetShowDay(dateTime);
		ui.text_Year.text = APIUIActivitySign.GetShowYearAndMoteh(dateTime);
		ui.text_Month.text = APIUIActivitySign.GetShowMonth(dateTime);
		Show();
	}
}
