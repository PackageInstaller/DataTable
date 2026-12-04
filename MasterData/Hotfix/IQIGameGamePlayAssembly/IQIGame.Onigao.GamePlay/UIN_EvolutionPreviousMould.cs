using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EvolutionPreviousMould : UIBaseNode
{
	protected class UIB_UIN_EvolutionPreviousMould
	{
		public ExText name { get; protected set; }

		public ExText desc { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("name", out var value);
			name = value;
			__binding.TryGetVariableValue<ExText>("desc", out var value2);
			desc = value2;
		}
	}

	protected UIB_UIN_EvolutionPreviousMould ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EvolutionPreviousMould();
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

	public void Refresh(string name, string desc)
	{
		ui.name.text = name;
		ui.desc.text = desc;
	}
}
