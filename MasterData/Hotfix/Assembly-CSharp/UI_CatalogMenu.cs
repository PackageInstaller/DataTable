using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.UI;

public class UI_CatalogMenu : UIBase
{
	public static float ViewTime_char;

	public static float ViewTime_story;

	public static float ViewTime_world;

	public static float ViewTime_core;

	public static float ViewTime_suit;

	public static float ViewTime_ext;

	public override void Init()
	{
		base.Init();
		ViewTime_char = 0f;
		ViewTime_story = 0f;
		ViewTime_world = 0f;
		ViewTime_core = 0f;
		ViewTime_suit = 0f;
		ViewTime_ext = 0f;
	}

	public override void Term()
	{
		base.Term();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogMenuTitle", PrefabName);
	}

	public void CB_Character()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogCharList });
	}

	public void CB_Story()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogStoryMenu });
	}

	public void CB_WorldView()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogWorld });
	}

	public void CB_Core()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogCoreList });
	}

	public void CB_Suit()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogSuitList });
	}

	public void CB_Other()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogMenuExt });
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
