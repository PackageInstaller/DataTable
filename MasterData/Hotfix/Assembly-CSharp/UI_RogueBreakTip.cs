using System;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.UI;

public class UI_RogueBreakTip : UIBase
{
	private Ctrl_Rogue _ctrl_rogue;

	private Action _sureAction;

	private Action _canelAction;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		_ctrl_rogue = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>();
	}

	public override void Term()
	{
		base.Term();
	}

	public void CB_Enter()
	{
		CB_BottomBack();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseOtherPop>(new object[1] { "" });
		_ctrl_rogue.RP_EndRogue();
	}

	public void CB_CanCel()
	{
		CB_BottomBack();
	}
}
