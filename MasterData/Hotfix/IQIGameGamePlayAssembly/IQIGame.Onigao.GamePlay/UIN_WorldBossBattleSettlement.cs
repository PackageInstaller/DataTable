using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIN_WorldBossBattleSettlement : UIBaseNode
{
	protected class UIB_UIN_WorldBossBattleSettlement
	{
		public ExText text_01 { get; protected set; }

		public ExText text_02 { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text_01", out var value);
			text_01 = value;
			__binding.TryGetVariableValue<ExText>("text_02", out var value2);
			text_02 = value2;
		}
	}

	protected UIB_UIN_WorldBossBattleSettlement ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_WorldBossBattleSettlement();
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

	public void Show(string name, string value)
	{
		ui.text_01.text = name;
		ui.text_02.text = value;
	}
}
