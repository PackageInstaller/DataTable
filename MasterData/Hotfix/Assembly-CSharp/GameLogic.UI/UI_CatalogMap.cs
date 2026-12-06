using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.UI;

public class UI_CatalogMap : UIBase
{
	private Ctrl_CatalogWorld _ctrl;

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
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_CatalogWorld>();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogWorld_Geonomics", PrefabName);
	}

	public void CB_ClickMap1()
	{
		_ctrl.RP_GotoGeonomicsDetail(1);
	}
}
