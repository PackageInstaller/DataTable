using System.Collections.Generic;
using Lens.Framework.Managers;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Setting;

public static class SettingKeyMap
{
	public static readonly IReadOnlyDictionary<SettingType, SettingKeyInfo> Map = new Dictionary<SettingType, SettingKeyInfo>
	{
		{
			SettingType.Up,
			new SettingKeyInfo("MainMovement", 1)
		},
		{
			SettingType.Down,
			new SettingKeyInfo("MainMovement", 2)
		},
		{
			SettingType.Left,
			new SettingKeyInfo("MainMovement", 3)
		},
		{
			SettingType.Right,
			new SettingKeyInfo("MainMovement", 4)
		},
		{
			SettingType.Countermeasures,
			new SettingKeyInfo("MainCountermeasures", 0)
		},
		{
			SettingType.Dodge2,
			new SettingKeyInfo("MainEvade", 0)
		},
		{
			SettingType.Jump,
			new SettingKeyInfo("MainJump", 0)
		},
		{
			SettingType.WalkOrRun,
			new SettingKeyInfo("MainSwitchWalkMove", 0)
		},
		{
			SettingType.Interaction,
			new SettingKeyInfo("Interact", 0)
		},
		{
			SettingType.SwitchingRole1,
			new SettingKeyInfo("MainSwitchHero1", 0)
		},
		{
			SettingType.SwitchingRole2,
			new SettingKeyInfo("MainSwitchHero2", 0)
		},
		{
			SettingType.SwitchingRole3,
			new SettingKeyInfo("MainSwitchHero3", 0)
		},
		{
			SettingType.SummonPet,
			new SettingKeyInfo("MainCallMount", 0)
		},
		{
			SettingType.HideShowPet,
			new SettingKeyInfo("MainHideShowPet", 0)
		},
		{
			SettingType.Scanning,
			new SettingKeyInfo("MainScanning", 0)
		},
		{
			SettingType.CurTask,
			new SettingKeyInfo("MainTaskToMap", 0)
		},
		{
			SettingType.OpenChat,
			new SettingKeyInfo("MainTalking", 0)
		},
		{
			SettingType.OpenMouse,
			new SettingKeyInfo("MainMouseLock", 0)
		},
		{
			SettingType.Attack,
			new SettingKeyInfo("MainAttack", 0)
		},
		{
			SettingType.Skill,
			new SettingKeyInfo("MainSkill", 0)
		},
		{
			SettingType.PetCatch,
			new SettingKeyInfo("MainPetCatch", 0)
		},
		{
			SettingType.UltimateSkill,
			new SettingKeyInfo("MainUltimateSkill", 0)
		},
		{
			SettingType.PetSkill,
			new SettingKeyInfo("MainPetSkill", 0)
		},
		{
			SettingType.OpenBag,
			new SettingKeyInfo("MainOpenBag", 0)
		},
		{
			SettingType.OpenTeam,
			new SettingKeyInfo("MainOpenTeam", 0)
		},
		{
			SettingType.OpenMap,
			new SettingKeyInfo("MainOpenMap", 0)
		},
		{
			SettingType.OpenHero,
			new SettingKeyInfo("MainOpenHero", 0)
		},
		{
			SettingType.OpenMenu,
			new SettingKeyInfo("MainBack", 0)
		},
		{
			SettingType.OpenHome,
			new SettingKeyInfo("MainOpenHome", 0)
		},
		{
			SettingType.OpenAdventure,
			new SettingKeyInfo("MainOpenAdventure", 0)
		},
		{
			SettingType.OpenTask,
			new SettingKeyInfo("MainOpenTasks", 0)
		},
		{
			SettingType.OpenPet,
			new SettingKeyInfo("MainOpenPet", 0)
		},
		{
			SettingType.OpenActivity,
			new SettingKeyInfo("MainOpenActivity", 0)
		},
		{
			SettingType.OpenMail,
			new SettingKeyInfo("MainOpenMail", 0)
		},
		{
			SettingType.OpenNoviceTask,
			new SettingKeyInfo("MainOpenNoviceTask", 0)
		},
		{
			SettingType.MainHomeTechnology,
			new SettingKeyInfo("MainHomeTechnology", 0)
		},
		{
			SettingType.OpenAchieve,
			new SettingKeyInfo("MainOpenAchieve", 0)
		},
		{
			SettingType.OpenSocialRoulette,
			new SettingKeyInfo("MainSocialRoulette", 0)
		},
		{
			SettingType.OpenProductQuick,
			new SettingKeyInfo("MainProductQuick", 0)
		},
		{
			SettingType.PetCatalog,
			new SettingKeyInfo("MainPetCatalog", 0)
		},
		{
			SettingType.Tutorial,
			new SettingKeyInfo("MainOpenTutorial", 0)
		},
		{
			SettingType.GameAct,
			new SettingKeyInfo("MainOpenGameAct", 0)
		},
		{
			SettingType.OpenEntrustTask,
			new SettingKeyInfo("MainOpenEntrustTask", 0)
		},
		{
			SettingType.OpenBattlePass,
			new SettingKeyInfo("MainOpenBattlePass", 0)
		},
		{
			SettingType.OpenQuickBag,
			new SettingKeyInfo("MainQuickItemBar", 0)
		},
		{
			SettingType.OpenGacha,
			new SettingKeyInfo("MainOpenGacha", 0)
		},
		{
			SettingType.OpenMountRoulette,
			new SettingKeyInfo("MainMountRoulette", 0)
		},
		{
			SettingType.OpenKiboRoulette,
			new SettingKeyInfo("MainPetSkillRoulette", 0)
		},
		{
			SettingType.PetBreakSkill,
			new SettingKeyInfo("MainPetBreakSkill", 0)
		},
		{
			SettingType.OpenMall,
			new SettingKeyInfo("MainOpenMall", 0)
		},
		{
			SettingType.OpenPageHomeCenter,
			new SettingKeyInfo("PageHomeCenter", 0)
		},
		{
			SettingType.OpenFarm,
			new SettingKeyInfo("HomeEnterPlowMode", 0)
		},
		{
			SettingType.MountFlyUp,
			new SettingKeyInfo("MainFlyUp", 0)
		},
		{
			SettingType.MountFlyDown,
			new SettingKeyInfo("MainFlyFall", 0)
		}
	};

	public static readonly IReadOnlyDictionary<SettingType, SettingType> GamepadKeyMap = new Dictionary<SettingType, SettingType>
	{
		{
			SettingType.PadAttack,
			SettingType.Attack
		},
		{
			SettingType.PadSkill,
			SettingType.Skill
		},
		{
			SettingType.PadUltimateSkill,
			SettingType.UltimateSkill
		},
		{
			SettingType.PadPetSkill,
			SettingType.PetSkill
		},
		{
			SettingType.PadJump,
			SettingType.Jump
		},
		{
			SettingType.PadCountermeasures,
			SettingType.Countermeasures
		},
		{
			SettingType.PadDodge2,
			SettingType.Dodge2
		}
	};

	public static readonly IReadOnlyDictionary<SettingType, List<string>> LinkedActionMap = new Dictionary<SettingType, List<string>>
	{
		{
			SettingType.PadAttack,
			new List<string> { "RealTimePetCatch/MainFlyFall", "PageHomeCropEditor/HomeEditorPlace", "PagePlayerEditInput/HomePlayerBuilding", "GamepadUI/PagePhoto_Capture", "MainInput/MainFlyFall" }
		},
		{
			SettingType.PadSkill,
			new List<string> { "PageHomeCropEditor/HomeEditorFarmlandEffectTip", "PageCoolRunning/MainCoolRunningSkill", "GamepadUI/PagePhoto_SwitchMode" }
		},
		{
			SettingType.PadUltimateSkill,
			new List<string> { "RealTimePetCatch/MainKiboCatchShoot" }
		},
		{
			SettingType.PadPetSkill,
			new List<string> { "MainInput/MainPetSkillWithoutBattle", "HomeInput/MainPetPuzzleSkill" }
		},
		{
			SettingType.PadJump,
			new List<string> { "RealTimePetCatch/MainFlyUp", "MainInput/MainFlyUp" }
		},
		{
			SettingType.PadDodge2,
			new List<string> { "RealTimePetCatch/MainFlySprint", "RealTimePetCatch/MainSwimSprint", "MainInput/MainFlySprint" }
		}
	};

	private static readonly IReadOnlyDictionary<string, string[]> KeyboardLinkedActionMap = new Dictionary<string, string[]>
	{
		{
			"MainPetSkill",
			new string[2] { "MainPetSkillWithoutBattle", "MainPetPuzzleSkill" }
		},
		{
			"MainPetSkillRoulette",
			new string[1] { "MainPetSkillRouletteHold" }
		},
		{
			"MainJump",
			new string[1] { "MainFlyUp" }
		}
	};

	public static bool TryGet(SettingType type, out SettingKeyInfo info)
	{
		return Map.TryGetValue(type, out info);
	}

	internal static void ApplyKeyboardBindingOverride(string actionName, int bindingIndex, string path)
	{
		ApplyBindingOverrideToAllMaps(actionName, bindingIndex, path);
		if (KeyboardLinkedActionMap.TryGetValue(actionName, out var value))
		{
			string[] array = value;
			for (int i = 0; i < array.Length; i++)
			{
				ApplyBindingOverrideToAllMaps(array[i], 0, path);
			}
		}
	}

	private static void ApplyBindingOverrideToAllMaps(string actionName, int bindingIndex, string path)
	{
		List<InputAction> actions = InputManager.GetActions(actionName);
		if (actions == null)
		{
			return;
		}
		foreach (InputAction item in actions)
		{
			item.ApplyBindingOverride(bindingIndex, path);
		}
	}

	public static void SyncGamepadLinkedActions()
	{
		foreach (KeyValuePair<SettingType, List<string>> item in LinkedActionMap)
		{
			if (!GamepadKeyMap.TryGetValue(item.Key, out var value) || !Map.TryGetValue(value, out var value2))
			{
				continue;
			}
			List<InputAction> actions = InputManager.GetActions(value2.Action);
			if (actions == null)
			{
				continue;
			}
			foreach (InputAction item2 in actions)
			{
				int num = FindGamepadBindingIndex(item2);
				if (num < 0)
				{
					continue;
				}
				InputBinding inputBinding = item2.bindings.get_Item(num);
				if (string.IsNullOrEmpty(inputBinding.overridePath))
				{
					continue;
				}
				foreach (string item3 in item.Value)
				{
					InputAction action = InputManager.GetAction(item3);
					if (action != null && action.actionMap == item2.actionMap)
					{
						int num2 = FindGamepadBindingIndex(action);
						if (num2 >= 0 && !(action.bindings.get_Item(num2).effectivePath == inputBinding.effectivePath))
						{
							action.ApplyBindingOverride(num2, inputBinding.effectivePath);
						}
					}
				}
			}
		}
	}

	private static int FindGamepadBindingIndex(InputAction action)
	{
		for (int i = 0; i < action.bindings.Count; i++)
		{
			InputBinding inputBinding = action.bindings.get_Item(i);
			if (!inputBinding.isComposite && !inputBinding.isPartOfComposite && inputBinding.groups.Contains("Gamepad"))
			{
				return i;
			}
		}
		return -1;
	}

	public static bool IsVector2(this InputAction action)
	{
		return action.expectedControlType == "Vector2";
	}
}
