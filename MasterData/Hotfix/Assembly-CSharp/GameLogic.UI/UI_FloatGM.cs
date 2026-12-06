using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.UI;

public class UI_FloatGM : UIBase
{
	private Ctrl_GM _ctrl_gm;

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
		_ctrl_gm = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_GM>();
	}

	public override void Term()
	{
		base.Term();
	}

	public void CB_OpenGM()
	{
		_ctrl_gm.RP_OpenGM();
	}
}
