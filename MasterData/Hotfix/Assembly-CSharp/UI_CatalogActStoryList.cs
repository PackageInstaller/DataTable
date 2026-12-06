using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using Naninovel;
using UnityEngine;

public class UI_CatalogActStoryList : UIBase
{
	public NewCommonLoopScrollList storyScrollList;

	public UILabel label_chapterName;

	public UILabel label_chapterIndex;

	public UITexture texture_chapter;

	public Transform trans_story;

	public Transform trans_cg;

	public UILabel label_cg_collect;

	public NewCommonLoopScrollList cgScrollList;

	public DEffect_Toggle toggle_switch;

	public string TexturePath = "Catalog/Chapter";

	private List<GameData_DungeonDramaActivity> dramaList;

	private List<GameData_CatalogCG> catalogCGList;

	private List<string> dramPlayList = new List<string>();

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__playEnd>(CallBack_ScenarioPlayEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CommonUseMessage>(CommonUseMessage);
		storyScrollList.refreshFunc = StoryScrollRenderer;
		cgScrollList.refreshFunc = CGScrollRenderer;
		GameData_DungeonChapterActivity chapter = Singleton<CatalogMgr>.Get().SelectActChapter.Chapter;
		GLMisc.SetText(label_chapterName, chapter.name);
		GLMisc.SetText(label_chapterIndex, $"{chapter.chapterId:D2}");
		GLMisc.SetActive(trans_story, in_enable: true);
		GLMisc.SetActive(trans_cg, in_enable: false);
		GLMisc.SetUITexture(texture_chapter, GLMisc.LoadUITexture(chapter.activityId + "_" + chapter.chapterId, TexturePath));
		RefreshStoryList();
	}

	private void StoryScrollRenderer(int index, Transform trans)
	{
		GameData_DungeonDramaActivity gameData_DungeonDramaActivity = dramaList.get_Item(index);
		GameData_Dungeon dungeonData = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(gameData_DungeonDramaActivity.ID);
		bool flag = dungeonData.subType == 3;
		GLMisc.SetActive(trans, "Content/sprite_comic", !flag);
		bool finished = Singleton<CatalogMgr>.Get().IsDungeonFinish(gameData_DungeonDramaActivity.ID);
		GLMisc.SetActive(trans, "Content/Lock", !finished);
		string text = dungeonData.name.Substring(dungeonData.name.LastIndexOf("-") + 1);
		int num = text.IndexOf("|");
		int.TryParse(text.Substring(0, (num > 0) ? num : 0), out var result);
		GLMisc.SetText(trans, "Content/label_name", $"STORY-{result:D2}");
		if (finished)
		{
			Sprite sprite = MonoSingleton<UIAtlasMgr>.Get().DungeonEntrance.GetSprite(dungeonData.mainLineIcon);
			GLMisc.SetUI2DSprite(trans, "Content/sprite_icon", sprite);
		}
		GLMisc.SetActive(trans, "Content/sprite_icon", finished);
		GLMisc.AddButtonListener(trans, () =>
		{
			if (!finished)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_CatalogStoryList_LockTip"));
			}
			else if (Engine.GetService<IScriptPlayer>() != null)
			{
				dramPlayList.Clear();
				if (!string.IsNullOrEmpty(dungeonData.showStartDrama))
				{
					dramPlayList.Add($"Level{dungeonData.ID}");
				}
				if (!string.IsNullOrEmpty(dungeonData.showEndDrama))
				{
					dramPlayList.Add($"Level{dungeonData.ID}_end");
				}
				if (dramPlayList.Count > 0)
				{
					Singleton<ScenarioManager>.Get().PlayScenario(dramPlayList.get_Item(0));
				}
			}
		});
	}

	private void CGScrollRenderer(int index, Transform trans)
	{
		GameData_CatalogCG cgData = catalogCGList.get_Item(index);
		GLMisc.SetText(trans, "Content/Unlock/label_index", $"{index + 1:D2}");
		bool flag = Singleton<CatalogMgr>.Get().IsDungeonFinish(cgData.dungeonId);
		GLMisc.SetActive(trans, "Content/Unlock", flag);
		GLMisc.SetActive(trans, "Content/Lock", !flag);
		UITexture uITexture = GLMisc.GetUITexture(trans, "Content/Unlock/Texture");
		if (flag)
		{
			string newValue = ((GLMisc.GetPlayerSex() == 1) ? "男" : "女");
			string path = cgData.texture.Replace("{PlayerSex}", newValue);
			Texture texture = Singleton<AssetsManager>.Get().Load<Texture>(path);
			GLMisc.SetUITexture(uITexture, texture);
			GLMisc.AddButtonListener(trans, () =>
			{
				Singleton<CatalogMgr>.Get().SelectCG = cgData;
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogCGShow });
			});
		}
		else
		{
			GLMisc.SetUITexture(uITexture, null);
			GLMisc.AddButtonListener(trans, null);
		}
	}

	public void RefreshStoryList()
	{
		dramaList = Singleton<CatalogMgr>.Get().RefreshDramaList(dramaList);
		storyScrollList.RefreshList(dramaList.Count);
	}

	public void RefreshCGList()
	{
		catalogCGList = Singleton<CatalogMgr>.Get().RefreshActCGList(catalogCGList);
		int num = 0;
		for (int i = 0; i < catalogCGList.Count; i++)
		{
			if (Singleton<CatalogMgr>.Get().IsDungeonFinish(catalogCGList.get_Item(i).dungeonId))
			{
				num++;
			}
		}
		GLMisc.SetText(label_cg_collect, Localization.Format("UI_CatalogStoryList_3", num, catalogCGList.Count));
		cgScrollList.RefreshList(catalogCGList.Count);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__playEnd>(CallBack_ScenarioPlayEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CommonUseMessage>(CommonUseMessage);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_CatalogStoryListTitle", PrefabName);
	}

	public void CB_ToggleSwitchToStory()
	{
		toggle_switch.SwitchTo(0, () =>
		{
			GLMisc.SetActive(trans_story, in_enable: true);
			GLMisc.SetActive(trans_cg, in_enable: false);
			RefreshStoryList();
		});
	}

	public void CB_ToggleSwitchToCG()
	{
		toggle_switch.SwitchTo(1, () =>
		{
			GLMisc.SetActive(trans_story, in_enable: false);
			GLMisc.SetActive(trans_cg, in_enable: true);
			RefreshCGList();
		});
	}

	private void CallBack_ScenarioPlayEnd(string curPlayeDrama)
	{
		int num = dramPlayList.IndexOf(curPlayeDrama);
		if (num >= 0 && num + 1 < dramPlayList.Count)
		{
			Singleton<SignalManager>.Get().Find<Signal_Scenario__setEndInfo>()?.Invoke(dramPlayList.get_Item(num + 1));
		}
	}

	private void CommonUseMessage(int msgType, int msgId, string msgStr)
	{
		int num = dramPlayList.IndexOf(msgStr);
		if (num >= 0 && num < dramPlayList.Count)
		{
			Singleton<ScenarioManager>.Get().PlayScenario(msgStr);
		}
		if (num + 1 >= dramPlayList.Count)
		{
			dramPlayList.Clear();
		}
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
