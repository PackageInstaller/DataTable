using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_CatalogEnemy : UIBase
{
	public UITexture texture_enemy;

	public UILabel label_name;

	public UILabel label_en_name;

	public UILabel label_des;

	public string TextureFolder = "Enemy";

	public override void Init()
	{
		base.Init();
		GameData_CatalogRoles selectCatalogRole = Singleton<CatalogMgr>.Get().SelectCatalogRole;
		GLMisc.SetText(label_name, selectCatalogRole.ch_name);
		GLMisc.SetText(label_en_name, selectCatalogRole.eng_name);
		GLMisc.SetText(label_des, selectCatalogRole.des);
		Texture texture = GLMisc.LoadUITexture(selectCatalogRole.pic, TextureFolder);
		GLMisc.SetUITexture(texture_enemy, texture);
		texture_enemy.MakePixelPerfect();
		texture_enemy.transform.localPosition = (string.IsNullOrEmpty(selectCatalogRole.pic_pos) ? Vector3.zero : GLMisc.ParseVec3FromStr_noCache(selectCatalogRole.pic_pos));
		texture_enemy.transform.localScale = (string.IsNullOrEmpty(selectCatalogRole.pic_scale) ? Vector3.one : GLMisc.ParseVec3FromStr_noCache(selectCatalogRole.pic_scale));
	}

	public override void Term()
	{
		base.Term();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogEnemyTitle", PrefabName);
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
