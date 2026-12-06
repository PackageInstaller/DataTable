using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.UI;
using UnityEngine;

public class UI_CatalogMenuExt : UIBase
{
	public override void Init()
	{
		base.Init();
	}

	public override void Term()
	{
		base.Term();
		UI_CatalogMenu.ViewTime_ext = Time.realtimeSinceStartup - _showBeginTime;
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogMenuExtTitle", PrefabName);
	}

	public void CB_Enemy()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogEnemyList });
	}

	public void CB_NPC()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogNpcList });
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
