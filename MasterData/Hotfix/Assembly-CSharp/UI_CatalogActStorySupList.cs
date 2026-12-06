using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_CatalogActStorySupList : UIBase
{
	public UICtrl_staticList storyScrollList;

	public UILabel label_chapterName;

	public UILabel label_chapterIndex;

	public UITexture texture_chapter;

	public Transform trans_story;

	public Transform trans_cg;

	public UICtrl_staticList cgScrollList;

	public DEffect_Toggle toggle_switch;

	public string TexturePath = "Catalog/Chapter";

	private List<string> dramPlayList = new List<string>();

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__playEnd>(CallBack_ScenarioPlayEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CommonUseMessage>(CommonUseMessage);
		GameData_DungeonChapterActivity chapter = Singleton<CatalogMgr>.Get().SelectActChapter.Chapter;
		if (chapter == null)
		{
			return;
		}
		GLMisc.SetText(label_chapterName, chapter.name);
		GameData_Activity data = Singleton<DataHub>.Get().GetData<GameData_Activity>(chapter.activityId);
		if (data != null)
		{
			CommonActivityData mainActivity = Singleton<ActivityCharacterManager>.Get().GetMainActivity(data.ID);
			if (mainActivity != null && mainActivity.csvData != null && !mainActivity.csvData.subActivitys.IsNullOrEmpty())
			{
				string[] array = mainActivity.csvData.subActivitys.Split('|');
				for (int i = 0; i < array.Length; i++)
				{
					if (!array[i].IsNullOrEmpty())
					{
						int id = array[i].ToInt();
						GameData_Activity data2 = Singleton<DataHub>.Get().GetData<GameData_Activity>(id);
						if (data2 != null && data2.subType == 1041)
						{
							GLMisc.SetText(label_chapterName, data2.activity_name);
							break;
						}
					}
				}
			}
		}
		GLMisc.SetText(label_chapterIndex, "SP");
		GLMisc.SetActive(trans_story, in_enable: true);
		GLMisc.SetActive(trans_cg, in_enable: false);
		GLMisc.SetUITexture(texture_chapter, GLMisc.LoadUITexture(chapter.activityId + "_" + chapter.chapterId, TexturePath));
		RefreshStoryList();
	}

	public void RefreshStoryList()
	{
		if (Singleton<CatalogMgr>.Get().SelectActChapter.DramaList != null && Singleton<CatalogMgr>.Get().SelectActChapter.DramaList.Count > 0 && Singleton<CatalogMgr>.Get().SelectActChapter.DramaList.get_Item(0) != null)
		{
			List<GameData_DungeonDramaActivity> allDungeonDramaActivityByActivityId = Singleton<CatalogMgr>.Get().GetAllDungeonDramaActivityByActivityId(Singleton<CatalogMgr>.Get().SelectActChapter.DramaList.get_Item(0).activityId);
			storyScrollList.RefreshData(allDungeonDramaActivityByActivityId);
		}
	}

	public void RefreshCGList()
	{
		if (Singleton<CatalogMgr>.Get().SelectActChapter.DramaList != null && Singleton<CatalogMgr>.Get().SelectActChapter.DramaList.Count > 0 && Singleton<CatalogMgr>.Get().SelectActChapter.DramaList.get_Item(0) != null)
		{
			List<GameData_CatalogCG> allCGListByActivityId = Singleton<CatalogMgr>.Get().GetAllCGListByActivityId(Singleton<CatalogMgr>.Get().SelectActChapter.DramaList.get_Item(0).activityId);
			cgScrollList.RefreshData(allCGListByActivityId);
		}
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
