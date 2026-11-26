using System;
using System.Collections.Generic;
using Azur.Gameplay.Flows;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Proxy;

public static class ProxyDefine
{
	public struct UIRootData
	{
		public string PageName;

		public bool ExitClose;
	}

	public static Dictionary<EWorldType, Type> proxyTypeDict = new Dictionary<EWorldType, Type>
	{
		{
			EWorldType.World,
			typeof(WorldProxy)
		},
		{
			EWorldType.MultipleWorld,
			typeof(WorldProxy)
		},
		{
			EWorldType.Dungeon,
			typeof(DungeonProxy)
		},
		{
			EWorldType.Rogue,
			typeof(RogueProxy)
		},
		{
			EWorldType.MultiDungeon,
			typeof(MultiDungeonProxy)
		},
		{
			EWorldType.WhiteBox,
			typeof(WhiteBoxProxy)
		},
		{
			EWorldType.Prologue,
			typeof(PrologueProxy)
		},
		{
			EWorldType.Interim,
			typeof(InterimProxy)
		},
		{
			EWorldType.Home,
			typeof(HomeProxy)
		},
		{
			EWorldType.KiboDuel,
			typeof(KiBoDuelProxy)
		},
		{
			EWorldType.Photo,
			typeof(WorldProxy)
		},
		{
			EWorldType.HomeDorm,
			typeof(HomeDormProxy)
		},
		{
			EWorldType.NestCoop,
			typeof(NestCoopProxy)
		},
		{
			EWorldType.PopperParty,
			typeof(PopperPartyProxy)
		},
		{
			EWorldType.KiboDuelArena,
			typeof(KiboDuelArenaProxy)
		},
		{
			EWorldType.Abyss,
			typeof(AbyssProxy)
		},
		{
			EWorldType.CulTrial,
			typeof(CulTrialProxy)
		},
		{
			EWorldType.CulMain,
			typeof(WorldProxy)
		}
	};

	public static Dictionary<ESimulateType, Type> simulateTypeDict = new Dictionary<ESimulateType, Type>
	{
		{
			ESimulateType.BattleSimulate,
			typeof(BattleSimulateProxy)
		},
		{
			ESimulateType.LevelSimulate,
			typeof(LevelSimulateProxy)
		},
		{
			ESimulateType.StorySimulate,
			typeof(StorySimulateProxy)
		},
		{
			ESimulateType.KiboDuelSimulate,
			typeof(KiboDuelSimulateProxy)
		},
		{
			ESimulateType.PurifySimulate,
			typeof(PurifySimulatorProxy)
		}
	};

	public static Dictionary<ESimulateType, EWorldType> simulateStringDict = new Dictionary<ESimulateType, EWorldType>
	{
		{
			ESimulateType.BattleSimulate,
			EWorldType.BigBattleWorld
		},
		{
			ESimulateType.LevelSimulate,
			EWorldType.LevelSimulator
		},
		{
			ESimulateType.StorySimulate,
			EWorldType.StorySimulator
		},
		{
			ESimulateType.KiboDuelSimulate,
			EWorldType.KiboDuelSimulator
		},
		{
			ESimulateType.PurifySimulate,
			EWorldType.PurifySimulator
		}
	};

	public static Dictionary<ESimulateType, EFlowType> simulateFlowDict = new Dictionary<ESimulateType, EFlowType>
	{
		{
			ESimulateType.BattleSimulate,
			EFlowType.ToSimulate
		},
		{
			ESimulateType.LevelSimulate,
			EFlowType.ToLevelSimulate
		},
		{
			ESimulateType.StorySimulate,
			EFlowType.ToSimulate
		},
		{
			ESimulateType.KiboDuelSimulate,
			EFlowType.ToSimulate
		},
		{
			ESimulateType.PurifySimulate,
			EFlowType.ToPurifySimulate
		}
	};

	public static Dictionary<EWorldType, UIRootData> UIRootDic = new Dictionary<EWorldType, UIRootData>
	{
		{
			EWorldType.World,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = false
			}
		},
		{
			EWorldType.WhiteBox,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = false
			}
		},
		{
			EWorldType.Prologue,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = false
			}
		},
		{
			EWorldType.MultipleWorld,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = false
			}
		},
		{
			EWorldType.Dungeon,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = true
			}
		},
		{
			EWorldType.MultiDungeon,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = true
			}
		},
		{
			EWorldType.Home,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = true
			}
		},
		{
			EWorldType.HomeBase,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = false
			}
		},
		{
			EWorldType.BigBattleWorld,
			new UIRootData
			{
				PageName = "PageSimulatorMain",
				ExitClose = false
			}
		},
		{
			EWorldType.LevelSimulator,
			new UIRootData
			{
				PageName = "pageLevelSimulator",
				ExitClose = false
			}
		},
		{
			EWorldType.PurifySimulator,
			new UIRootData
			{
				PageName = "PagePurifySimulator",
				ExitClose = false
			}
		},
		{
			EWorldType.Interim,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = false
			}
		},
		{
			EWorldType.KiboDuel,
			new UIRootData
			{
				PageName = "pagePetDuel",
				ExitClose = true
			}
		},
		{
			EWorldType.StorySimulator,
			new UIRootData
			{
				PageName = "pageLevelSimulator",
				ExitClose = false
			}
		},
		{
			EWorldType.KiboDuelSimulator,
			new UIRootData
			{
				PageName = "pageMainKiboDuelSimulator",
				ExitClose = false
			}
		},
		{
			EWorldType.Photo,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = false
			}
		},
		{
			EWorldType.HomeDorm,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = false
			}
		},
		{
			EWorldType.HomeStory,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = false
			}
		},
		{
			EWorldType.Rogue,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = true
			}
		},
		{
			EWorldType.NestCoop,
			new UIRootData
			{
				PageName = "pagePetDuel",
				ExitClose = true
			}
		},
		{
			EWorldType.PopperParty,
			new UIRootData
			{
				PageName = "PagePopperPartyCity",
				ExitClose = false
			}
		},
		{
			EWorldType.KiboDuelArena,
			new UIRootData
			{
				PageName = "",
				ExitClose = true
			}
		},
		{
			EWorldType.Abyss,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = true
			}
		},
		{
			EWorldType.CulTrial,
			new UIRootData
			{
				PageName = "pageMainCity",
				ExitClose = true
			}
		},
		{
			EWorldType.CulMain,
			new UIRootData
			{
				PageName = "PageRaisingScenarioMain",
				ExitClose = true
			}
		}
	};

	public static bool TryGetUIRoot(EWorldType eWorldType, out UIRootData uiRootData)
	{
		if (eWorldType == EWorldType.CulMain && AzurWorld.scenarioManager.RuntimeData.GetUIRootData(out uiRootData))
		{
			return true;
		}
		return UIRootDic.TryGetValue(eWorldType, out uiRootData);
	}
}
