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
using GameLogic.WorldModule;
using HttpProto;
using Pathfinding.RVO;
using UnityEngine;

public class CityMainMgr : WorldMgrBase
{
	[SerializeField]
	private InteractiveObject[] arrInteractives = new InteractiveObject[2];

	private IAgent _rvoAgent;

	private GameData_World _worldData;

	protected override void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_Input__RStickMove>(Callback_RStickMove);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__playStart>(Callback_ScenarioStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_Scenario__playEnd>(Callback_ScenarioEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__ReloadShowGirls>(Callback_ReloadShowGirls);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__FocusOnSchema>(CallBack_FocusOnSchema);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__ResetShowGirl>(CallBack_ResetShowGirl);
		Singleton<SignalManager>.Get().Subscribe<Signal_Player__MasterDataChangeLevel>(CallBack_ShowUpgradePop);
		Singleton<SignalManager>.Get().Find<Signal_Input__ChangeJoyStickMode>()?.Invoke(JoyStickMode.Common);
		Time.fixedDeltaTime = 0.066666f;
		Singleton<ShortMessageManager>.Get().IsIdle = true;
	}

	protected override void Term()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Input__RStickMove>(Callback_RStickMove);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__playStart>(Callback_ScenarioStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Scenario__playEnd>(Callback_ScenarioEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__ReloadShowGirls>(Callback_ReloadShowGirls);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__FocusOnSchema>(CallBack_FocusOnSchema);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__ResetShowGirl>(CallBack_ResetShowGirl);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Player__MasterDataChangeLevel>(CallBack_ShowUpgradePop);
		if (Singleton<PlayerManager>.Valid())
		{
			Character character = Singleton<PlayerManager>.Get().Master?.BuddySubSystem.Main?.BindChar;
			if (character != null)
			{
				character.Deactivate(dontDestroyAvatarModels: false);
			}
		}
		List<ShowGirl> allShowGirlActive = Singleton<PlayerManager>.Get().Master.ShowGirlSystem.GetAllShowGirlActive();
		for (int i = 0; i < allShowGirlActive.Count; i++)
		{
			if (allShowGirlActive.get_Item(i) != null)
			{
				allShowGirlActive.get_Item(i).Deactivate();
			}
		}
		allShowGirlActive.Clear();
		_worldData = null;
		Singleton<ShortMessageManager>.Get().IsIdle = false;
	}

	private new void Update()
	{
		if (Time.frameCount % 6 == 0)
		{
			Singleton<DispatchManager>.Get().Update();
			Singleton<ShortMessageManager>.Get().Update();
			Singleton<ActivityCharacterManager>.Get().Update();
		}
	}

	private void Callback_WorldLoadEnd(int id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		gameObject.SetActive(value: true);
		Singleton<SignalManager>.Get().Find<Signal_World__ModeChangeRequest>()?.Invoke(initParam.startMode, WorldChangeMode.Mode2, immediate: true);
		_worldData = Singleton<DataHub>.Get().GetData<GameData_World>(id);
		if (_worldData != null)
		{
			LoadShowGirls();
			_ = _worldData.playerSync;
			if (MonoSingleton<SceneImageMgr>.Valid())
			{
				MonoSingleton<SceneImageMgr>.Get().SwitchSchema(2, init: true);
			}
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.CheckItemNeedAutoUse();
			ShowPopupTypePanel();
			if (MonoSingleton<WwiseAudioMgr>.Valid() && !MonoSingleton<WwiseAudioMgr>.Get().IsPlayingBGM(_worldData.bgm) && !string.IsNullOrEmpty(_worldData.bgm))
			{
				MonoSingleton<WwiseAudioMgr>.Get().PlayBGM(_worldData.bgm);
			}
			Singleton<SignalManager>.Get().Find<Signal_World__LoadEndLoadUI>()?.Invoke(id, initParam);
		}
	}

	private void Callback_RStickMove(int index, Vector2 dir)
	{
		float num = Singleton<GameSettingManager>.Get().CameraManualRotFactor + 1f;
		MonoSingleton<WorldCameraCradle>.Get().ChangeManualRotation(new Vector2
		{
			x = dir.y * num,
			y = dir.x * num
		});
	}

	private void Callback_ScenarioStart(string scenarioName)
	{
		if (MonoSingleton<UITransitionMgr>.Valid())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ColliderBlock });
			if (MonoSingleton<UIMgr>.Get().GetUI<UI_Loading>(Name_UI.UI_Loading) != null)
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_Loading });
			}
		}
	}

	private void Callback_ScenarioEnd(string scenarioName)
	{
		if (MonoSingleton<UITransitionMgr>.Valid())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_ColliderBlock });
		}
	}

	private void Callback_ReloadShowGirls()
	{
		LoadShowGirls();
	}

	private void CallBack_FocusOnSchema(EasyCameraSchema schema)
	{
		if (schema == null)
		{
			return;
		}
		InteractiveObject[] array = arrInteractives;
		for (int i = 0; i < array.Length; i++)
		{
			array[i]?.Activate(schema.ID);
		}
		List<ShowGirl> allShowGirlActive = Singleton<PlayerManager>.Get().Master.ShowGirlSystem.GetAllShowGirlActive();
		for (int j = 0; j < allShowGirlActive.Count; j++)
		{
			if (allShowGirlActive.get_Item(j) != null && schema.showScenes.ArrayContains(allShowGirlActive.get_Item(j).Scene))
			{
				allShowGirlActive.get_Item(j).AdjustPositionInScene();
			}
		}
	}

	private void CallBack_ResetShowGirl(Buddy[] current, Buddy[] replace)
	{
		if (current != null)
		{
			for (int i = 0; i < current.Length; i++)
			{
				ShowGirl showGirl = ((current[i] != null) ? Singleton<PlayerManager>.Get().Master.ShowGirlSystem.GetShowGirlById(current[i].ID) : null);
				if (showGirl != null && !replace.ArrayContains(current[i]))
				{
					showGirl.SetShowScene(ShowScene.None);
					showGirl.Deactivate();
				}
			}
		}
		if (replace == null)
		{
			return;
		}
		for (int j = 0; j < replace.Length; j++)
		{
			ShowGirl showGirl2 = ((replace[j] != null) ? Singleton<PlayerManager>.Get().Master.ShowGirlSystem.GetShowGirlById(replace[j].ID) : null);
			if (showGirl2 == null)
			{
				continue;
			}
			if (!current.ArrayContains(replace[j]))
			{
				if (MonoSingleton<VGMain>.Get().MemoryLess4G)
				{
					if (MonoSingleton<SceneImageMgr>.Valid() && MonoSingleton<SceneImageMgr>.Get().CurrentSchema.IsContains((ShowScene)j))
					{
						showGirl2.Activate(needCreateAvatarModels: true, ModelType.Show);
					}
				}
				else
				{
					showGirl2.Activate(needCreateAvatarModels: true, ModelType.Show);
				}
			}
			else if (MonoSingleton<VGMain>.Get().MemoryLess4G && MonoSingleton<SceneImageMgr>.Valid() && !MonoSingleton<SceneImageMgr>.Get().CurrentSchema.IsContains((ShowScene)j))
			{
				showGirl2.Deactivate();
			}
			showGirl2.SetShowScene((ShowScene)j);
			if (MonoSingleton<SceneImageMgr>.Valid() && MonoSingleton<SceneImageMgr>.Get().CurrentSchema.IsContains((ShowScene)j) && showGirl2.ActiveModel == null)
			{
				showGirl2.Activate(needCreateAvatarModels: true, ModelType.Show);
			}
			WorldMarker marker = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[_worldData.playerMarker + j];
			showGirl2.InitMarker(marker);
			showGirl2.AdjustPositionInScene();
			if (showGirl2.Core != null)
			{
				if (MonoSingleton<SceneImageMgr>.Get().CurrentSchema != null && MonoSingleton<SceneImageMgr>.Get().CurrentSchema.IsContains(showGirl2.Scene))
				{
					GLMisc.SetActive(showGirl2.Core.gameObject, in_enable: true);
					showGirl2.PlayCutShow(reset: true);
				}
				else
				{
					GLMisc.SetActive(showGirl2.Core.gameObject, in_enable: false);
				}
			}
		}
	}

	private void LoadShowGirls()
	{
		if (_worldData == null)
		{
			return;
		}
		List<ShowGirl> allShowGirlActive = Singleton<PlayerManager>.Get().Master.ShowGirlSystem.GetAllShowGirlActive();
		for (int i = 0; i < allShowGirlActive.Count; i++)
		{
			if (allShowGirlActive.get_Item(i) != null)
			{
				allShowGirlActive.get_Item(i).Deactivate();
			}
		}
		allShowGirlActive.Clear();
		for (int j = 0; j < ShowGirlSystem.SHOWGIRL_MAX; j++)
		{
			ShowGirl showGirl = Singleton<PlayerManager>.Get().Master.ShowGirlSystem.GetShowGirl(j);
			if (showGirl == null)
			{
				continue;
			}
			WorldMarker marker = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldMarkerArray[_worldData.playerMarker + j];
			showGirl.InitMarker(marker);
			if (MonoSingleton<VGMain>.Get().MemoryLess4G)
			{
				if (MonoSingleton<SceneImageMgr>.Valid() && MonoSingleton<SceneImageMgr>.Get().CurrentSchema.IsContains((ShowScene)j))
				{
					showGirl.Activate(needCreateAvatarModels: true, ModelType.Show);
				}
			}
			else
			{
				showGirl.Activate(needCreateAvatarModels: true, ModelType.Show);
			}
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_ShowGirl });
	}

	private void ShowPopupTypePanel()
	{
		Singleton<PayManager>.Get().CheckShowFixPayResult();
		Singleton<PopupManager>.Get().CheckShowPopupPanel();
		Singleton<SignRewardManager>.Get().PlaySevenDaySign();
		Singleton<SignRewardManager>.Get().PlayDailySign(force: false);
		Singleton<SignRewardManager>.Get().PlayCharacterSign();
		Singleton<SignRewardManager>.Get().PlayGachaSign();
		PlayEvaluation();
		Singleton<ActivityManager>.Get().CheckShowActivitySign();
		Singleton<NoticeManager>.Get().PlaySdkNotice();
		Singleton<AbyssManager>.Get().ShowLastSeasonResult(isEnter: false, null);
		PlayRewardShow();
		CheckFinishChapter();
		UI_SpecialSupply.ShouldShowSpecialSupplyBought();
	}

	private void ShowAccountMigrate()
	{
		string key = "AccountMigrate";
		if (!PlayerPrefs.HasKey(key) || PlayerPrefs.GetInt(key) != 1)
		{
			MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, Name_UI.UIPop_AccountMigrate, WaitActionSort.AccountMigrate, () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AccountMigrate });
			});
		}
	}

	private void PlayRewardShow()
	{
		Dungeon currentDungeon = MonoSingleton<DungeonSwitchMgr>.Get().CurrentDungeon;
		if (currentDungeon != null && currentDungeon.DungeonContext != null && currentDungeon.DungeonContext.DungeonType == EnumDungeonType.Main && currentDungeon.DungeonContext.DungeonGameData != null && currentDungeon.DungeonContext.DungeonGameData.subType == 3 && currentDungeon.DungeonContext.DungeonResult != null)
		{
			DungeonResult dungeonResult = currentDungeon.DungeonContext.DungeonResult;
			if (dungeonResult != null && dungeonResult.firstRewards != null && dungeonResult.firstRewards.Length != 0)
			{
				CommonUI.ShowRewardList(null, new List<ProtoData_Item>(dungeonResult.firstRewards));
			}
		}
	}

	public void PlayEvaluation()
	{
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Play))
		{
			return;
		}
		string recKey = $"{Singleton<PlayerManager>.Get().Master.UserID}_{Name_UI.UIPop_Evaluation}";
		if (!PlayerPrefs.HasKey(recKey) || PlayerPrefs.GetInt(recKey) != 1)
		{
			MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, Name_UI.UIPop_Evaluation, WaitActionSort.Evaluation, () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_Evaluation });
				PlayerPrefs.SetInt(recKey, 1);
			});
		}
	}

	private void CheckFinishChapter()
	{
		Dungeon currentDungeon = MonoSingleton<DungeonSwitchMgr>.Get().CurrentDungeon;
		if (currentDungeon == null || currentDungeon.DungeonContext == null || currentDungeon.DungeonContext.DungeonType != EnumDungeonType.Main || currentDungeon.DungeonContext.DungeonGameData == null)
		{
			return;
		}
		GameData_Dungeon dungeonGameData = currentDungeon.DungeonContext.DungeonGameData;
		GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(dungeonGameData.ID);
		if (data == null)
		{
			return;
		}
		GameData_DungeonChapter chapterData = Singleton<DataHub>.Get().GetData<GameData_DungeonChapter>(data.chapterId);
		if (chapterData == null || chapterData.openNext != 1 || chapterData.finishDungeon != data.ID || GLMisc.CheckChapterGuide(chapterData.ID))
		{
			return;
		}
		GLMisc.CacheChapterGuide(chapterData.ID);
		MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.CityOnly, Name_UI.UI_DungeonEntrance, WaitActionSort.Common, () =>
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_DungeonEntrance });
			GameData_DungeonChapter chapterData2 = GLMisc.GetChapterData(chapterData.chapterId + 1, chapterData.diff);
			if (chapterData2 != null)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Chapter_FocusCurrent>()?.Invoke(chapterData2);
			}
		});
	}

	private void CallBack_ShowUpgradePop()
	{
		CommonUI.ShowPlayerUpgrade(0f);
	}
}
