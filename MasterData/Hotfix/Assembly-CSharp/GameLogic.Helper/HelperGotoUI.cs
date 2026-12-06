using System;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.UI;

namespace GameLogic.Helper;

public static class HelperGotoUI
{
	public static void Go(string keyStr)
	{
		if (!string.IsNullOrEmpty(keyStr))
		{
			string[] array = keyStr.Split(';', 2);
			if (array.Length != 0 && !string.IsNullOrEmpty(array[0]))
			{
				int.TryParse(array[0], out var result);
				GotoPage target = (GotoPage)result;
				FuncGoto funcGoto = null;
				funcGoto = ((array.Length < 2) ? InitTarget(target, string.Empty) : InitTarget(target, array[1]));
				Goto(funcGoto);
			}
		}
	}

	private static FuncGoto InitTarget(GotoPage target, string path)
	{
		FuncGoto result = null;
		switch (target)
		{
		case GotoPage.Web:
			result = new GotoWeb(path);
			break;
		case GotoPage.Growup:
			result = new GotoGrowup(path);
			break;
		case GotoPage.Shop:
			result = new GotoShop(path);
			break;
		case GotoPage.Daily:
			result = new GotoDaily(path);
			break;
		case GotoPage.Package:
			result = new GotoPackage(path);
			break;
		case GotoPage.Notice:
			result = new GotoNotice(path);
			break;
		case GotoPage.Task:
			result = new GotoTask(path);
			break;
		case GotoPage.Achievement:
			result = new GotoAchievement(path);
			break;
		case GotoPage.Gacha:
			result = new GotoGacha(path);
			break;
		case GotoPage.Team:
			result = new GotoTeam(path);
			break;
		case GotoPage.Mainline:
			result = new GotoMainline(path);
			break;
		case GotoPage.Setting:
			result = new GotoSetting(path);
			break;
		case GotoPage.Friend:
			result = new GotoFriend(path);
			break;
		case GotoPage.Mail:
			result = new GotoMail();
			break;
		case GotoPage.Personal:
			result = new GotoPersonal();
			break;
		case GotoPage.Menu:
			result = new GotoMenu();
			break;
		case GotoPage.MainCity:
			result = new GotoMainCity(path);
			break;
		case GotoPage.Synthetic:
			result = new GotoSynthetic(path);
			break;
		case GotoPage.ItemCombine:
			result = new GotoItemCombine(path);
			break;
		case GotoPage.ItemReplace:
			result = new GotoItemReplace(path);
			break;
		case GotoPage.SuitCombine:
			result = new GotoSuitCombine(path);
			break;
		case GotoPage.Suit:
			result = new GotoSuit(path);
			break;
		case GotoPage.Abyss:
			result = new GotoAbyss();
			break;
		case GotoPage.Tower:
			result = new GotoTower(path);
			break;
		case GotoPage.Rogue:
			result = new GotoRogue(path);
			break;
		case GotoPage.Play:
			result = new GotoPlay(path);
			break;
		case GotoPage.DailyCareer:
			result = new GotoDailyCareer(path);
			break;
		case GotoPage.Dispatch:
			result = new GotoDispatch();
			break;
		case GotoPage.Mall:
			result = new GotoMall(path);
			break;
		case GotoPage.Passport:
			result = new GotoPassport(path);
			break;
		case GotoPage.Catalog:
			result = new GotoCatalog();
			break;
		case GotoPage.Message:
			result = new GotoMessage();
			break;
		case GotoPage.Exchange:
			result = new GotoExchange();
			break;
		case GotoPage.ShowGirl:
			result = new GotoShowGirl();
			break;
		case GotoPage.ActivityEntrance:
			result = new GotoActivityEntrance();
			break;
		case GotoPage.Activity:
			result = new GotoActivity(path);
			break;
		case GotoPage.SuitFactory:
			result = new GotoSuitFactory(path);
			break;
		case GotoPage.Special:
			result = new GotoSepcial(path);
			break;
		case GotoPage.BuddyPlay:
			result = new GotoBuddyPlay(path);
			break;
		case GotoPage.AccumulateRecharge:
			result = new GotoAccumulateRecharge(path);
			break;
		case GotoPage.CharacterActivity:
			result = new GotoCharacterActivity(path);
			break;
		case GotoPage.RotationActivity:
			result = new GotoRotationActivity(path);
			break;
		case GotoPage.BountyEvent:
			result = new GotoBountyEvent(path);
			break;
		case GotoPage.CharacterActivitySup:
			result = new GotoCharacterActivitySup(path);
			break;
		case GotoPage.CircuitActivity:
			result = new GotoCircuitActivity(path);
			break;
		case GotoPage.ConsumeActivity:
			result = new GotoConsumeActivity(path);
			break;
		case GotoPage.RechargeActivity:
			result = new GotoRechargeActivity(path);
			break;
		case GotoPage.CharacterSign:
			result = new GotoCharacterSign(path);
			break;
		case GotoPage.GachaSign:
			result = new GotoGachaSign(path);
			break;
		}
		return result;
	}

	private static void Goto(FuncGoto func)
	{
		if (func == null)
		{
			return;
		}
		if (!GLMisc.InCity() && MonoSingleton<DungeonSwitchMgr>.Get().IsInTutorialDungeon())
		{
			CommonUI.ShowFloatText(GLMisc.StringText("TutorialDungeonCantJump"));
		}
		else if (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_RogueChooseRoom, ignoreInvisible: true))
		{
			CommonUI.ShowFloatText(GLMisc.StringText("RogueCantJump"));
		}
		else if (GLMisc.InCity())
		{
			if (func.CheckOpen())
			{
				func.GotoPage();
				if (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UIPop_RewardList))
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUIAndSkipAnim>(new object[1] { Name_UI.UIPop_RewardList });
				}
			}
			func.Dispose();
		}
		else if (func.CheckOpen())
		{
			if (MonoSingleton<DungeonSwitchMgr>.Get().CurrentDungeon.Data != null && MonoSingleton<DungeonSwitchMgr>.Get().CurrentDungeon.Data.subType == 16)
			{
				MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel(() =>
				{
					MonoSingleton<UIMgr>.Get().SetGotoAction(() =>
					{
						func.GotoPage();
						func.Dispose();
						if (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UIPop_RewardList))
						{
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUIAndSkipAnim>(new object[1] { Name_UI.UIPop_RewardList });
						}
					});
				});
				return;
			}
			if (MonoSingleton<DungeonSwitchMgr>.Get().CurrentDungeon.State == EnumDungeonState.Start)
			{
				MonoSingleton<DungeonSwitchMgr>.Get().EndLevel(in_win: false, () =>
				{
					MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel(() =>
					{
						MonoSingleton<UIMgr>.Get().SetGotoAction(() =>
						{
							func.GotoPage();
							func.Dispose();
							if (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UIPop_RewardList))
							{
								MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUIAndSkipAnim>(new object[1] { Name_UI.UIPop_RewardList });
							}
						});
					});
				});
				return;
			}
			MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel(() =>
			{
				MonoSingleton<UIMgr>.Get().SetGotoAction(() =>
				{
					func.GotoPage();
					func.Dispose();
					if (MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UIPop_RewardList))
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUIAndSkipAnim>(new object[1] { Name_UI.UIPop_RewardList });
					}
				});
			});
		}
		else
		{
			func.Dispose();
		}
	}

	public static bool CheckSystemIsOpen(EnumSystemOpen in_sys)
	{
		if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(in_sys))
		{
			string closeNotifyText = Singleton<SystemOpenManager>.Get().GetCloseNotifyText(in_sys);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				closeNotifyText,
				string.Empty
			});
			return false;
		}
		return true;
	}

	public static bool CheckSystemIsOpen(string _str, string _param)
	{
		_str = (string.IsNullOrEmpty(_str) ? "0" : _str);
		_param = (string.IsNullOrEmpty(_param) ? "0" : _param);
		GotoPage gotoPage = (GotoPage)Convert.ToInt32(_str);
		string[] array = _param.Split(';');
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = Convert.ToInt32(array[i]);
		}
		bool result = false;
		switch (gotoPage)
		{
		case GotoPage.Web:
			return !string.IsNullOrEmpty(_param);
		case GotoPage.Growup:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Growup);
		case GotoPage.Shop:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Shop);
		case GotoPage.Daily:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.DailyDungeon);
		case GotoPage.Package:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Package);
		case GotoPage.Notice:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Notice);
		case GotoPage.Play:
			result = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Play);
			if (!result)
			{
				return false;
			}
			if (array2[0] == 1)
			{
				return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Explore);
			}
			if (array2[0] == 2)
			{
				return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Abyss);
			}
			if (array2[0] == 3)
			{
				return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Infinite);
			}
			if (array2[0] == 4)
			{
				return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Rogue);
			}
			return result;
		case GotoPage.Task:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Task);
		case GotoPage.Achievement:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Achievement);
		case GotoPage.Gacha:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Gacha);
		case GotoPage.Team:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Team);
		case GotoPage.Mainline:
			if (array2.Length > 1 && array2[1] != 0)
			{
				return false;
			}
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.DramaDungeon);
		case GotoPage.Setting:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Setting);
		case GotoPage.Friend:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Friend);
		case GotoPage.Mail:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Mail);
		case GotoPage.Personal:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.PlayerInfo);
		case GotoPage.Menu:
			return true;
		case GotoPage.Suit:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUP_Suit);
		case GotoPage.MainCity:
			if (array2[0] == 0)
			{
				result = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Member);
			}
			else if (array2[0] == 1)
			{
				result = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Avg);
			}
			else if (array2[0] == 2)
			{
				result = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Club);
			}
			else if (array2[0] == 3)
			{
				result = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Investigate);
			}
			else if (array2[0] == 4)
			{
				result = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Gacha);
			}
			return result;
		case GotoPage.Synthetic:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Synthetic);
		case GotoPage.ItemCombine:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.ItemCombine);
		case GotoPage.ItemReplace:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.ItemReplace);
		case GotoPage.SuitCombine:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.SuitCombine);
		case GotoPage.SuitFactory:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Explore);
		case GotoPage.Abyss:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Abyss);
		case GotoPage.Tower:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Infinite);
		case GotoPage.Rogue:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Rogue);
		case GotoPage.ActivityEntrance:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.ActivityEntrance);
		case GotoPage.CharacterActivity:
		case GotoPage.CharacterActivitySup:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.CharacterActivity);
		case GotoPage.Activity:
			result = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.ActivityEntrance);
			if (array2[0] == 4)
			{
				result &= Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.LevelTask);
			}
			else if (array2[0] == 5)
			{
				result &= Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Task);
			}
			else if (array2[0] == 6)
			{
				result &= Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.SevenDaySign);
			}
			else if (array2[0] == 2)
			{
				result &= Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Infinite);
			}
			else if (array2[0] == 3)
			{
				result &= Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Rogue);
			}
			return result;
		case GotoPage.DailyCareer:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.CareerDungeon);
		case GotoPage.Dispatch:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Dispatch);
		case GotoPage.BountyEvent:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.BountyEvent);
		case GotoPage.CharacterSign:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.DailySign);
		case GotoPage.GachaSign:
			return Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.Play);
		default:
			return false;
		}
	}
}
