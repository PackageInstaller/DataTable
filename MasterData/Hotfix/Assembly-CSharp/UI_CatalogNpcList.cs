using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_CatalogNpcList : UIBase
{
	public DEffect_Toggle toggle;

	public NewCommonLoopScrollList loopScrollList;

	public string TextureFolder = "Catalog";

	private List<GameData_CatalogRoles> showList;

	public override void Init()
	{
		base.Init();
		loopScrollList.refreshFunc = ScrollRenderer;
		CB_SwitchToNormal();
	}

	private void ScrollRenderer(int index, Transform trans)
	{
		GameData_CatalogRoles data = showList.get_Item(index);
		bool unlock = Singleton<CatalogMgr>.Get().IsDungeonFinish(data.dungeon);
		if (unlock)
		{
			GLMisc.SetActive(trans, "Content/Unlock", in_enable: true);
			GLMisc.SetActive(trans, "Content/Lock", in_enable: false);
			GLMisc.SetText(trans, "Content/Unlock/label_name", data.ch_name);
			UITexture uITexture = GLMisc.GetUITexture(trans, "Content/Unlock/texture_npc");
			Texture texture = GLMisc.LoadUITexture(data.pic_cut, TextureFolder);
			GLMisc.SetUITexture(uITexture, texture);
		}
		else
		{
			GLMisc.SetActive(trans, "Content/Unlock", in_enable: false);
			GLMisc.SetActive(trans, "Content/Lock", in_enable: true);
		}
		GLMisc.AddButtonListener(trans, () =>
		{
			if (!unlock)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_CatalogNpcList_LockTip"));
			}
			else
			{
				Singleton<CatalogMgr>.Get().SelectCatalogRole = data;
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogNpc });
			}
		});
	}

	public void RefreshList()
	{
		showList = Singleton<CatalogMgr>.Get().GetCatalogRoles(2, toggle.Index + 1, showList);
		loopScrollList.RefreshList(showList.Count);
	}

	public void CB_SwitchToNormal()
	{
		toggle.SwitchTo(0, RefreshList);
	}

	public void CB_SwitchToSpecial()
	{
		toggle.SwitchTo(1, RefreshList);
	}

	public override void Term()
	{
		base.Term();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogNpcListTitle", PrefabName);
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
