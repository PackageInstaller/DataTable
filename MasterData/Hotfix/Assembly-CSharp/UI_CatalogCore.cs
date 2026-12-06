using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_CatalogCore : UIBase
{
	public UITexture texture_equip;

	public UILabel label_des;

	public Transform[] ui_hide;

	public override void Init()
	{
		base.Init();
		GameData_Equip selectEquip = Singleton<CatalogMgr>.Get().SelectEquip;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(selectEquip.ID);
		GLMisc.SetTexture_Core(texture_equip, data.icon);
		GLMisc.SetText(label_des, Localization.Get("CoreltemDes_" + data.ID));
	}

	public override void Term()
	{
		base.Term();
	}

	public void CB_ShowUI()
	{
		Transform[] array = ui_hide;
		for (int i = 0; i < array.Length; i++)
		{
			GLMisc.SetActive(array[i], in_enable: true);
		}
		ShowOverlayProcess();
	}

	public void CB_HideUI()
	{
		Transform[] array = ui_hide;
		for (int i = 0; i < array.Length; i++)
		{
			GLMisc.SetActive(array[i], in_enable: false);
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIOverlay_Title });
	}

	public void CB_ShowAttr()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CatalogTipsCore });
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogCoreTitle", PrefabName);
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
