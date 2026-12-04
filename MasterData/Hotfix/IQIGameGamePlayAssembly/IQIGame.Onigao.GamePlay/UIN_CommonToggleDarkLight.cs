using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CommonToggleDarkLight : UIBaseNode
{
	protected class UIB_UIN_AccessoriesToggleItem
	{
		public ExToggle toggle { get; protected set; }

		public ExText labelDark { get; protected set; }

		public ExText labelLight { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggle>("toggle", out var value);
			toggle = value;
			__binding.TryGetVariableValue<ExText>("labelDark", out var value2);
			labelDark = value2;
			__binding.TryGetVariableValue<ExText>("labelLight", out var value3);
			labelLight = value3;
		}
	}

	protected UIB_UIN_AccessoriesToggleItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_AccessoriesToggleItem();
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

	public void Initialize(string lable)
	{
		ui.labelDark.text = lable;
		ui.labelLight.text = lable;
	}
}
