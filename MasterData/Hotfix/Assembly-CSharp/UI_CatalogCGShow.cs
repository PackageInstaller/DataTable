using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_CatalogCGShow : UIBase
{
	public UITexture texture_cg;

	public UILabel label_title;

	public UILabel label_des;

	public Transform trans_ui;

	public Transform trans_bottom;

	public override void Init()
	{
		base.Init();
		GameData_CatalogCG selectCG = Singleton<CatalogMgr>.Get().SelectCG;
		string newValue = ((GLMisc.GetPlayerSex() == 1) ? "男" : "女");
		string path = selectCG.texture.Replace("{PlayerSex}", newValue);
		texture_cg.mainTexture = Singleton<AssetsManager>.Get().Load<Texture>(path);
		GLMisc.SetText(label_title, selectCG.name);
		GLMisc.SetText(label_des, selectCG.des);
	}

	public override void Term()
	{
		base.Term();
	}

	public void CB_ShowUI()
	{
		GLMisc.SetActive(trans_ui, in_enable: true);
		GLMisc.SetActive(trans_bottom, in_enable: true);
		ShowOverlayProcess();
	}

	public void CB_HideUI()
	{
		GLMisc.SetActive(trans_ui, in_enable: false);
		GLMisc.SetActive(trans_bottom, in_enable: false);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIOverlay_Title });
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogCGShowTitle", PrefabName);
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
