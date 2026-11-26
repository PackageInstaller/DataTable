using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.FlyMsgManager.Flymsg;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.PriorityQueue;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.Exploration.PageTips;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("flymsgRoot")]
public class FlymsgRoot : Page
{
	public RectTransform despawnRoot;

	public RectTransform normalRoot;

	public RectTransform rewardRoot;

	public RectTransform petEatFinishRoot;

	public RectTransform petFavorLevelUpRoot;

	public RectTransform touchRoot;

	public RectTransform favorabilityRoot;

	public RectTransform favorabilityMoveRoot;

	public RectTransform longPressRoot;

	public RectTransform leftRoot;

	public RectTransform petDuelResultRoot;

	public FlymsgModuleTouch flymsgTouch;

	public const string FlymsgAcceptInvite = "pageAcceptInvite";

	public const string FlymsgAchievement = "achievement_flyMsg";

	public const string FlymsgActivity = "activity_flyMsg";

	public const string FlymsgAreaMsg = "area_flyMsg";

	public const string FlymsgExploreComplete = "exploreComplete_flyMsg";

	public const string FlymsgExplorationLevel = "pageExplorationLevel";

	public const string FlymsgManyKiboUseTips = "manyKiboUseTips";

	public const string FlymsgManyKiboAreaEndTips = "manyKiboAreaEndTips";

	public const string FlymsgExploreLvUp = "exploreLvUp_flyMsg";

	public const string FlymsgFavorability = "favorability_flymsg";

	public const string FlymsgFlyUnLock = "exploreFlyUnLock_flyMsg";

	public const string FlymsgGetPet = "getPet_flyMsg";

	public const string FlymsgHomeContentUnlock = "homeContentUnlock_flyMsg";

	public const string FlymsgHomeLevelExpUp = "homeLevelExpUp_flyMsg";

	public const string FlymsgHomeLevelUp = "PageHomeLevelUp";

	public const string FlymsgJourneyTaskComplete = "journeyTaskComplete_flyMsg";

	public const string FlymsgJourneyUnlock = "journeyUnlock_flyMsg";

	public const string FlymsgLaborGrade = "petLaborGrade_flyMsg";

	public const string FlymsgLeftMiddleReward = "pageLeftMiddleReward";

	public const string FlymsgLibraryBook = "libraryBook_flyMsg";

	public const string FlymsgMountRidingUnlock = "mountRidingUnlock_flyMsg";

	public const string FlymsgMythicalPet = "mythicalPet_flyMsg";

	public const string FlymsgMultiSurprise = "PageMultiSurprise";

	public const string FlymsgMultiTeamUrge = "multiTeamUrge_flyMsg";

	public const string FlymsgNormalMsg = "normalMsg_flyMsg";

	public const string FlymsgBattleMsg = "battleMsg_flyMsg";

	public const string FlymsgPetCatalog = "petCatalog_flyMsg";

	public const string FlymsgPetEatFinish = "petEatFinishMsg_flyMsg";

	public const string FlymsgPetFavorable = "petFavorable_flyMsg";

	public const string FlymsgPetFavorLevelUp = "petFavorLevelUpMsg_flyMsg";

	public const string FlymsgPetGeneMutation = "petGeneMutation_flyMsg";

	public const string FlymsgRewardMsg = "rewardMsg_flyMsg";

	public const string FlymsgTaskTip = "taskTip_flyMsg";

	public const string FlymsgKiboDuelInvite = "kiboDuelInvite_flyMsg";

	public const string FlymsgKiboDuelArenaStart = "kiboDuelArenaStart_flyMsg";

	public const string FlymsgPlayerExpUp = "playerExpUp_flyMsg";

	public const string FlymsgMapWorldLevelChange = "mapWorldLevelChange_flyMsg";

	public const string FlymsgPetEvolution = "petEvolution_flyMsg";

	public const string FlymsgMainCityMsg = "mainCity_flyMsg";

	public const string FlymsgManagedBattle = "managedBattle_flyMag";

	public const string FlymsgTeamMatchInvite = "teamMatchInvite_flyMsg";

	public const string FlymsgPetDuelResult = "petlDuelResult_flyMsg";

	public const string FlymsgAutoSubQuality = "autoSubQuality_flyMsg";

	private readonly Dictionary<string, Type> flymsgName2Type = new Dictionary<string, Type>
	{
		{
			"pageAcceptInvite",
			typeof(FlymsgAcceptInvite)
		},
		{
			"achievement_flyMsg",
			typeof(FlymsgAchievement)
		},
		{
			"activity_flyMsg",
			typeof(FlymsgActivity)
		},
		{
			"area_flyMsg",
			typeof(FlymsgAreamsg)
		},
		{
			"exploreComplete_flyMsg",
			typeof(FlymsgExploreComplete)
		},
		{
			"pageExplorationLevel",
			typeof(PageExplorationLevelTip)
		},
		{
			"manyKiboUseTips",
			typeof(ManyKiboUseTips)
		},
		{
			"exploreLvUp_flyMsg",
			typeof(FlymsgExploreLvUp)
		},
		{
			"manyKiboAreaEndTips",
			typeof(ManyKiboUseTips)
		},
		{
			"favorability_flymsg",
			typeof(FlymsgFavorability)
		},
		{
			"exploreFlyUnLock_flyMsg",
			typeof(FlymsgFlyUnLock)
		},
		{
			"getPet_flyMsg",
			typeof(FlymsgGetPet)
		},
		{
			"homeContentUnlock_flyMsg",
			typeof(FlymsgHomeContentUnlock)
		},
		{
			"homeLevelExpUp_flyMsg",
			typeof(FlymsgHomeLevelExpUp)
		},
		{
			"journeyTaskComplete_flyMsg",
			typeof(FlymsgJourneyTaskComplete)
		},
		{
			"journeyUnlock_flyMsg",
			typeof(FlymsgJourneyUnlock)
		},
		{
			"pageLeftMiddleReward",
			typeof(FlymsgLeftMiddleReward)
		},
		{
			"libraryBook_flyMsg",
			typeof(FlymsgLibrarybook)
		},
		{
			"petLaborGrade_flyMsg",
			typeof(FlymsgLaborGrade)
		},
		{
			"mountRidingUnlock_flyMsg",
			typeof(FlymsgMountRidingUnlock)
		},
		{
			"mythicalPet_flyMsg",
			typeof(FlymsgMythicalPet)
		},
		{
			"PageMultiSurprise",
			typeof(FlymsgMultiSurprise)
		},
		{
			"multiTeamUrge_flyMsg",
			typeof(FlymsgMultiTeamUrge)
		},
		{
			"normalMsg_flyMsg",
			typeof(FlymsgNormal)
		},
		{
			"battleMsg_flyMsg",
			typeof(FlymsgBattle)
		},
		{
			"petCatalog_flyMsg",
			typeof(FlymsgPetCatalog)
		},
		{
			"petEatFinishMsg_flyMsg",
			typeof(FlymsgPetEatFinish)
		},
		{
			"petFavorLevelUpMsg_flyMsg",
			typeof(FlymsgPetFavorLevelUp)
		},
		{
			"petGeneMutation_flyMsg",
			typeof(FlymsgPetGeneMutation)
		},
		{
			"rewardMsg_flyMsg",
			typeof(FlymsgReward)
		},
		{
			"taskTip_flyMsg",
			typeof(FlymsgTaskTip)
		},
		{
			"kiboDuelInvite_flyMsg",
			typeof(FlymsgKiboDuelInvite)
		},
		{
			"kiboDuelArenaStart_flyMsg",
			typeof(FlymsgKiboDuelArenaStart)
		},
		{
			"playerExpUp_flyMsg",
			typeof(FlymsgPlayerExpUp)
		},
		{
			"mapWorldLevelChange_flyMsg",
			typeof(FlymsgMapWorldLevelChange)
		},
		{
			"petEvolution_flyMsg",
			typeof(FlymsgPetEvolution)
		},
		{
			"mainCity_flyMsg",
			typeof(FlymsgMainCityMsg)
		},
		{
			"managedBattle_flyMag",
			typeof(FlymsgManagedBattle)
		},
		{
			"teamMatchInvite_flyMsg",
			typeof(FlyMsgTeamMatchInvite)
		},
		{
			"petlDuelResult_flyMsg",
			typeof(FlymsgPetDuelResult)
		},
		{
			"autoSubQuality_flyMsg",
			typeof(FlymsgAutoSubQuality)
		}
	};

	private readonly Dictionary<string, RectTransform> flymsgName2Parent = new Dictionary<string, RectTransform>();

	private LongPressComponent longPressComponent;

	public override void Created()
	{
		despawnRoot = bind.GetComponent<RectTransform>("despawnRoot");
		normalRoot = bind.GetComponent<RectTransform>("normalRoot");
		rewardRoot = bind.GetComponent<RectTransform>("rewardRoot");
		petEatFinishRoot = bind.GetComponent<RectTransform>("petEatFinishRoot");
		petFavorLevelUpRoot = bind.GetComponent<RectTransform>("petFavorLevelUpRoot");
		touchRoot = bind.GetComponent<RectTransform>("touchRoot");
		favorabilityRoot = bind.GetComponent<RectTransform>("favorabilityRoot");
		favorabilityMoveRoot = bind.GetComponent<RectTransform>("favorabilityMoveRoot");
		longPressRoot = bind.GetComponent<RectTransform>("longPressRoot");
		leftRoot = bind.GetComponent<RectTransform>("leftRoot");
		petDuelResultRoot = bind.GetComponent<RectTransform>("petDuelResultRoot");
		longPressComponent = AddComponent<LongPressComponent>();
		flymsgTouch = new FlymsgModuleTouch(touchRoot);
		moduleCtrl = new UIModulesCtrl(this);
		moduleCtrl.Init();
		flymsgName2Parent.set_Item("rewardMsg_flyMsg", rewardRoot);
		flymsgName2Parent.set_Item("favorability_flymsg", favorabilityRoot);
		flymsgName2Parent.set_Item("petEatFinishMsg_flyMsg", petEatFinishRoot);
		flymsgName2Parent.set_Item("petFavorLevelUpMsg_flyMsg", petFavorLevelUpRoot);
		flymsgName2Parent.set_Item("petlDuelResult_flyMsg", petDuelResultRoot);
	}

	public override void Destroy()
	{
		base.Destroy();
		flymsgTouch.Destroy();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		AzurWorld.FlymsgManager.RegisterEvent(EventFlymsg.EAllEndFlymsg, OnAllEnd);
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.FlymsgManager.UnregisterEvent(EventFlymsg.EAllEndFlymsg, OnAllEnd);
	}

	private void OnAllEnd(EventFlymsg id, VarList args)
	{
		moduleCtrl.DestroyAllSubModules();
	}

	public void ShowFlymsg(PriorityItem item)
	{
		if (item == null)
		{
			return;
		}
		int uUID = item.UUID;
		string text = item.name;
		object args = item.args;
		if (CheckTargetCanPlay(text) && flymsgName2Type.TryGetValue(text, out var value))
		{
			FlymsgOptions flymsgOptions = ClassManager.Get<FlymsgOptions>();
			flymsgOptions.uuid = uUID;
			flymsgOptions.name = text;
			flymsgOptions.data = args;
			flymsgOptions.closeModule = CloseFlylmsg;
			if (!flymsgName2Parent.TryGetValue(text, out var value2))
			{
				value2 = normalRoot;
			}
			moduleCtrl.OpenSubModule(text, value, value2, flymsgOptions);
		}
		else
		{
			AzurWorld.FlymsgManager.CancelFlymsg(uUID, "ModuleSuppressedOrUnknown");
		}
	}

	private bool CheckTargetCanPlay(string msgName)
	{
		if (!(msgName == "petEvolution_flyMsg"))
		{
			if (msgName == "petCatalog_flyMsg")
			{
				return AzurWorld.IntegrateMgr.SystemUnlockModule.Check(172);
			}
			return true;
		}
		return !AzurWorld.abyssMgr.isInAbyss;
	}

	private void CloseFlylmsg(string name)
	{
		moduleCtrl.CloseSubModule(name, isDestroyImm: true);
	}

	internal bool IsFlymsgModuleLoaded(string name)
	{
		return moduleCtrl.GetSubModule(name)?.script is FlymsgModule;
	}

	public bool PauseFlymsg(string name)
	{
		bool result = false;
		if (moduleCtrl.GetSubModule(name)?.script is FlymsgModule flymsgModule)
		{
			result = true;
			flymsgModule.OnPause();
		}
		moduleCtrl.CloseSubModule(name, isDestroyImm: true);
		return result;
	}

	internal void DiscardFlymsg(string name)
	{
		moduleCtrl.CloseSubModule(name, isDestroyImm: true);
	}

	public void PauseAllFlymsg()
	{
		List<string> list = AzurCollectionPool<List<string>, string>.Get();
		foreach (KeyValuePair<string, UISubModule> curModule in moduleCtrl.curModules)
		{
			if (curModule.Value.script == null)
			{
				list.Add(curModule.Key);
			}
			else if (curModule.Value.isActive && curModule.Value.script is FlymsgModule flymsgModule)
			{
				flymsgModule.OnPause();
			}
		}
		foreach (string item in list)
		{
			moduleCtrl.CloseSubModule(item, isDestroyImm: true);
		}
		AzurCollectionPool<List<string>, string>.Release(list);
		moduleCtrl.CloseAllSubModules();
	}

	public void ClearFlymsg()
	{
		moduleCtrl?.DestroyAllSubModules();
	}

	internal void StartLongPress(Gesture gesture, float time, Action callback)
	{
		longPressComponent?.StartLongPress(gesture, time, callback);
	}

	internal void StopLongPress()
	{
		longPressComponent?.StopLongPress();
	}
}
