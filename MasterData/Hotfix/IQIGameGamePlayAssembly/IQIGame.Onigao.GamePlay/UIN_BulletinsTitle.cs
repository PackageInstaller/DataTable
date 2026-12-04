using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BulletinsTitle : UIBaseNode
{
	protected class UIB_UIN_BulletinsTitle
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

	private BulletinInfo _bulletin;

	protected UIB_UIN_BulletinsTitle ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BulletinsTitle();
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
		_bulletin = null;
	}

	public void Show(BulletinInfo bulletin)
	{
		_bulletin = bulletin;
		RefreshTitle();
		Show();
	}

	private void RefreshTitle()
	{
		string text = _bulletin?.title ?? string.Empty;
		ui.textOff.text = text;
		ui.textOn.text = text;
	}
}
