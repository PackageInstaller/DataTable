using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_CatalogEnemyList : UIBase
{
	public NewCommonLoopScrollList loopScrollList;

	public NewCommonLoopScrollList loopScrollList1;

	public DEffect_Toggle toggle;

	public string TextureFolder = "Catalog";

	private List<GameData_CatalogRoles> showList;

	public override void Init()
	{
		base.Init();
		loopScrollList.refreshFunc = ScrollRenderer;
		loopScrollList1.refreshFunc = Scroll1Renderer;
		CB_SwitchToBoss();
	}

	private void ScrollRenderer(int index, Transform trans)
	{
		GameData_CatalogRoles data = showList.get_Item(index);
		bool unlock = Singleton<CatalogMgr>.Get().IsDungeonFinish(data.dungeon);
		if (unlock)
		{
			GLMisc.SetText(trans, "Content/label_name", data.ch_name);
			GLMisc.SetText(trans, "Content/en_name/label_name_en", data.eng_name);
			UITexture uITexture = GLMisc.GetUITexture(trans, "Content/texture_enemy");
			Texture texture = GLMisc.LoadUITexture(data.pic_cut, TextureFolder);
			GLMisc.SetUITexture(uITexture, texture);
		}
		else
		{
			string text = "??????";
			GLMisc.SetText(trans, "Content/label_name", text);
			GLMisc.SetText(trans, "Content/en_name/label_name_en", text);
			UITexture uITexture2 = GLMisc.GetUITexture(trans, "Content/texture_enemy");
			Texture texture2 = GLMisc.LoadUITexture("Enemy/空", TextureFolder);
			GLMisc.SetUITexture(uITexture2, texture2);
		}
		GLMisc.AddButtonListener(trans, () =>
		{
			if (!unlock)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_CatalogEnemyList_LockTip"));
			}
			else
			{
				Singleton<CatalogMgr>.Get().SelectCatalogRole = data;
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogEnemy });
			}
		});
	}

	private void Scroll1Renderer(int index, Transform trans)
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

	public void CB_SwitchToBoss()
	{
		toggle.SwitchTo(0, RefreshList);
	}

	public void CB_SwitchToElite()
	{
		toggle.SwitchTo(1, RefreshList);
	}

	public void CB_SwitchToSmallRoles()
	{
		toggle.SwitchTo(2, RefreshList);
	}

	public void RefreshList()
	{
		showList = Singleton<CatalogMgr>.Get().GetCatalogRoles(1, toggle.Index + 1, showList);
		if (toggle.Index == 0)
		{
			loopScrollList.RefreshList(showList.Count);
			loopScrollList.gameObject.SetActive(value: true);
			loopScrollList1.gameObject.SetActive(value: false);
		}
		else
		{
			loopScrollList1.RefreshList(showList.Count);
			loopScrollList.gameObject.SetActive(value: false);
			loopScrollList1.gameObject.SetActive(value: true);
		}
	}

	public override void Term()
	{
		base.Term();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogEnemyListTitle", PrefabName);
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
