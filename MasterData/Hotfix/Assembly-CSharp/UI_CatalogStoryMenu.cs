using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_CatalogStoryMenu : UIBase
{
	public NewCommonLoopScrollList loopScrollList;

	public string TexturePath = "Chapter";

	public DEffect_Toggle toggle;

	private List<CompChapter> compChapterList;

	private List<CompActivityChapter> compActChapterList;

	public override void Init()
	{
		base.Init();
		loopScrollList.refreshFunc = ScrollRenderer;
		CB_SwitchStory();
	}

	private void ScrollRenderer(int index, Transform trans)
	{
		CompChapter compChapter = compChapterList.get_Item(index);
		GLMisc.SetText(trans, "Content/label_name", compChapter.Chapter.name);
		GLMisc.GetUITexture(trans, "Content/Texture").mainTexture = GLMisc.LoadUITexture(TexturePath + (index + 1), TexturePath);
		bool locked = GLMisc.CheckChapterLock(compChapter.Chapter);
		GLMisc.SetActive(trans, "Content/Lock", locked);
		GLMisc.AddButtonListener(trans, () =>
		{
			if (locked)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_CatalogStoryMenu_LockTip"));
			}
			else
			{
				Singleton<CatalogMgr>.Get().SelectChapter = compChapter;
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogStoryList });
			}
		});
	}

	private void ScrollActRenderer(int index, Transform trans)
	{
		CompActivityChapter compChapter = compActChapterList.get_Item(index);
		GLMisc.SetText(trans, "Content/label_name", compChapter.Chapter.name);
		GLMisc.GetUITexture(trans, "Content/Texture").mainTexture = GLMisc.LoadUITexture(TexturePath + (index + 1), TexturePath);
		bool locked = GLMisc.CheckChapterLock(compChapter.Chapter);
		GLMisc.SetActive(trans, "Content/Lock", locked);
		GLMisc.AddButtonListener(trans, () =>
		{
			if (locked)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_CatalogStoryMenu_LockTip"));
			}
			else
			{
				Singleton<CatalogMgr>.Get().SelectActChapter = compChapter;
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogActStoryList });
			}
		});
	}

	public void CB_SwitchStory()
	{
		toggle.SwitchTo(0, RefreshList);
	}

	public void CB_SwitchActivity()
	{
		toggle.SwitchTo(1, RefreshList);
	}

	public void RefreshList()
	{
		if (toggle.Index == 0)
		{
			compChapterList = Singleton<CatalogMgr>.Get().GetChapterList();
			loopScrollList.refreshFunc = ScrollRenderer;
			loopScrollList.RefreshList(compChapterList.Count);
		}
		else
		{
			compActChapterList = Singleton<CatalogMgr>.Get().GetActChapterList();
			loopScrollList.refreshFunc = ScrollActRenderer;
			loopScrollList.RefreshList(compActChapterList.Count);
		}
	}

	public override void Term()
	{
		base.Term();
		UI_CatalogMenu.ViewTime_story = Time.realtimeSinceStartup - _showBeginTime;
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogStoryMenuTitle", PrefabName);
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
