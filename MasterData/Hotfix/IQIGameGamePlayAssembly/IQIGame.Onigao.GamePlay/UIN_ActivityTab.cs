using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ActivityTab : UIBaseNode
{
	protected class UIB_UIN_ActivityTab
	{
		public ExToggle toggleTab { get; protected set; }

		public ExText textOff { get; protected set; }

		public ExText textOn { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggle>("toggleTab", out var value);
			toggleTab = value;
			__binding.TryGetVariableValue<ExText>("textOff", out var value2);
			textOff = value2;
			__binding.TryGetVariableValue<ExText>("textOn", out var value3);
			textOn = value3;
		}
	}

	private int _operationsEventID { get; set; }

	protected UIB_UIN_ActivityTab ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ActivityTab();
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

	public void Show(int operationsEventID)
	{
		_operationsEventID = operationsEventID;
		RefreshTabName();
		Show();
	}

	private void RefreshTabName()
	{
		string operationsEventName = Singleton<OperationsEventModule>.Instance.GetOperationsEventName(_operationsEventID);
		if (!string.IsNullOrEmpty(operationsEventName))
		{
			ui.textOff.text = operationsEventName;
			ui.textOn.text = operationsEventName;
		}
	}
}
