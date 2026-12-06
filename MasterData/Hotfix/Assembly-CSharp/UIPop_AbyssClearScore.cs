using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;

public class UIPop_AbyssClearScore : UIBase
{
	public UILabel label_title;

	private Ctrl_AbyssArea ctrl_AbyssArea;

	public override void Init()
	{
		base.Init();
		ctrl_AbyssArea = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_AbyssArea>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssClearScore_RefreshPanel>(CallBack_RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssClearScore_RefreshPanel>(CallBack_RefreshPanel);
	}

	private void CallBack_RefreshPanel(GameData_AbyssStage stageData)
	{
		GLMisc.SetText(label_title, GLMisc.StringText("UIPop_AbyssClearScore_ClearScore", stageData.Name));
	}

	public void CB_ClickSureBtn()
	{
		ctrl_AbyssArea.RP_ClearScore();
		closeMe();
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
