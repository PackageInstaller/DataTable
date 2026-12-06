using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using GameLogic.WorldModule;
using HttpProto;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_DungeonResult : UIController<DungeonResultModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public GameData_Dungeon GetDungeonInfo()
	{
		return Model.Context?.DungeonGameData;
	}

	public List<DungeonFailResult> GetFailureTips()
	{
		GameData_Dungeon gameData_Dungeon = Model.Context?.DungeonGameData;
		List<DungeonFailResult> list = new List<DungeonFailResult>();
		if (gameData_Dungeon == null)
		{
			return list;
		}
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(gameData_Dungeon.ID);
		int num = 0;
		for (int i = 0; i < team.Standings.Length; i++)
		{
			if (team.Standings[i] != null)
			{
				num++;
			}
		}
		int tEAM_COUNT_MAX = TeamSystem.TEAM_COUNT_MAX;
		int num2 = ((gameData_Dungeon.lockNumber >= tEAM_COUNT_MAX) ? tEAM_COUNT_MAX : (tEAM_COUNT_MAX - gameData_Dungeon.lockNumber));
		if (num < num2)
		{
			list.Add(DungeonFailResult.Empty);
		}
		bool flag = true;
		List<int> dungeonWeak = gameData_Dungeon.DungeonWeak;
		if (dungeonWeak != null && dungeonWeak.Count > 0)
		{
			for (int j = 0; j < dungeonWeak.Count; j++)
			{
				flag = false;
				int num3 = dungeonWeak.get_Item(j);
				for (int k = 0; k < team.Standings.Length; k++)
				{
					if (team.Standings[k] != null && int.TryParse(team.Standings[k].ElementType, out var result) && result == num3)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(DungeonFailResult.Weak);
					break;
				}
			}
		}
		for (int l = 0; l < team.Standings.Length; l++)
		{
			if (team.Standings[l] != null && team.Standings[l].EquipWear.GetActiveEffectSuits().Count == 0)
			{
				list.Add(DungeonFailResult.SuitGroup);
				break;
			}
		}
		list.Add(DungeonFailResult.Team);
		if (gameData_Dungeon.subType == 14)
		{
			list.Add(DungeonFailResult.Rogue);
		}
		list.Add(DungeonFailResult.AutoBattle);
		return list;
	}

	public float[] GetRecommendIntensity()
	{
		float[] array = new float[PageDungeonResult_Failure.CHARACTER_INTENSITY_COUNT];
		GameData_Dungeon gameData_Dungeon = Model.Context?.DungeonGameData;
		if (gameData_Dungeon != null)
		{
			if (gameData_Dungeon.subType == 14)
			{
				GameData_Rogue gameData_Rogue = Singleton<RogueManager>.Get().GetGameData_Rogue();
				if (gameData_Rogue != null)
				{
					string[] array2 = gameData_Rogue.recommendIntensity.Split(';');
					for (int i = 0; i < array.Length; i++)
					{
						if (i < array2.Length)
						{
							float.TryParse(array2[i], out array[i]);
						}
					}
				}
			}
			else
			{
				string[] array3 = gameData_Dungeon.GetRecommendIntensity.Split(';');
				for (int j = 0; j < array.Length; j++)
				{
					if (j < array3.Length)
					{
						float.TryParse(array3[j], out array[j]);
					}
				}
			}
		}
		return array;
	}

	public float GetBuddyIntensity()
	{
		float num = 0f;
		GameData_Dungeon gameData_Dungeon = Model.Context?.DungeonGameData;
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(gameData_Dungeon.ID);
		if (team != null)
		{
			for (int i = 0; i < team.Standings.Length; i++)
			{
				Buddy buddy = team.Standings[i];
				if (buddy == null)
				{
					continue;
				}
				int num2 = 0;
				Skill[] selected = buddy.BindChar.SkillSystem.Selected;
				for (int j = 0; j < selected.Length; j++)
				{
					if (selected[j].Data.showType != 0 && selected[j].Data.showType != 6 && selected[j].Data.showType != 7)
					{
						num2 += selected[j].RawLevel;
					}
				}
				num += (float)(buddy.Level + num2 + buddy.Talent.GetActiveCount() * 5);
			}
		}
		return num;
	}

	public float GetCoreIntensity()
	{
		float num = 0f;
		GameData_Dungeon gameData_Dungeon = Model.Context?.DungeonGameData;
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(gameData_Dungeon.ID);
		if (team != null)
		{
			for (int i = 0; i < team.Standings.Length; i++)
			{
				Buddy buddy = team.Standings[i];
				if (buddy != null)
				{
					long in_itemId = buddy.EquipWear[EnumEquipSlot.Core];
					ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(in_itemId);
					if (item != null)
					{
						num += (float)item.level;
					}
				}
			}
		}
		return num;
	}

	public float GetSuitIntensity()
	{
		float num = 0f;
		GameData_Dungeon gameData_Dungeon = Model.Context?.DungeonGameData;
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(gameData_Dungeon.ID);
		if (team != null)
		{
			for (int i = 0; i < team.Standings.Length; i++)
			{
				Buddy buddy = team.Standings[i];
				if (buddy == null)
				{
					continue;
				}
				for (int j = 1; j <= 6; j++)
				{
					long in_itemId = buddy.EquipWear[(EnumSuitSlot)j];
					ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(in_itemId);
					if (item != null && item.Csv != null)
					{
						num += (float)item.level * GlobalConfig.SUIT_INTENSITY_RATE * (float)item.Csv.rare;
					}
				}
			}
		}
		return num;
	}

	public void RP_GetDungeonResultData()
	{
		DungeonContext context = Model.Context;
		if (context != null && context.IsWin)
		{
			if (context.DungeonType == EnumDungeonType.BuddyPlay)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_ShowPage>()?.Invoke(UI_DungeonResult.PageLabel.VictoryBuddyPlay, showStar: false);
				return;
			}
			if (context.DungeonType == EnumDungeonType.BountyEvent)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_ShowPage>()?.Invoke(UI_DungeonResult.PageLabel.Victory, showStar: true);
				return;
			}
			bool showStar = false;
			if (context.DungeonType == EnumDungeonType.Daily)
			{
				GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(context.DungeonId);
				if (data != null && !string.IsNullOrEmpty(data.starCondition))
				{
					showStar = true;
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_ShowPage>()?.Invoke(UI_DungeonResult.PageLabel.Victory, showStar);
		}
		else if (context.DungeonType == EnumDungeonType.BuddyPlay)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_ShowPage>()?.Invoke(UI_DungeonResult.PageLabel.FailureBuddyPlay, showStar: false);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_ShowPage>()?.Invoke(UI_DungeonResult.PageLabel.Failure, showStar: false);
		}
	}

	public void RP_RefreshVictoryPage()
	{
		FlushData_UpdatePlayerInfo();
		FlushData_UpdateDungeonInfo();
		FlushData_UpdateStar();
		FlushData_UpdateBuddyLikeExp();
		FlushData_UpdateReward();
		FlushData_UpdateStatistics();
		FlushData_UpdateModel();
		FlushData_UpdateConsum();
		FlushData_CheckHoldUpTask();
	}

	public void RP_Retry()
	{
		DungeonContext context = Model.Context;
		if (context != null && context.DungeonType == EnumDungeonType.Rotation)
		{
			Singleton<RotateActivityManager>.Get().BeginUpperBattle();
		}
		else if (context != null && context.DungeonType == EnumDungeonType.Abyss)
		{
			GameData_AbyssStage abyssStage = DataMisc.GetAbyssStage(context.DungeonId);
			if (abyssStage != null)
			{
				bool flag = false;
				int in_csvId = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_STREETFIGHT_TICKET);
				if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(in_csvId) > 0)
				{
					flag = true;
				}
				if (flag | (Singleton<AbyssManager>.Get().Times > 0))
				{
					Singleton<DataModelManager>.Get().GetModel<TeamModel>().InitData(abyssStage);
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Team });
				}
				else
				{
					CommonUI.ShowFloatText(GLMisc.StringText("UI_Abyss_CantEnter"));
				}
			}
		}
		else
		{
			MonoSingleton<DungeonSwitchMgr>.Get().LevelAgain();
		}
	}

	public void RP_AbyssNext()
	{
		GameData_Dungeon nextDungeon = DataMisc.GetNextDungeon(Model.Context.DungeonGameData);
		if (nextDungeon != null)
		{
			GameData_AbyssStage abyssStage = DataMisc.GetAbyssStage(nextDungeon.ID);
			if (abyssStage != null)
			{
				bool flag = false;
				int in_csvId = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_STREETFIGHT_TICKET);
				if (Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(in_csvId) > 0)
				{
					flag = true;
				}
				if (flag | (Singleton<AbyssManager>.Get().Times > 0))
				{
					Singleton<DataModelManager>.Get().GetModel<TeamModel>().InitData(abyssStage);
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Team });
				}
				else
				{
					CommonUI.ShowFloatText(GLMisc.StringText("UI_Abyss_CantEnter"));
				}
			}
		}
		else
		{
			MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
		}
	}

	public void RP_NextOrRetry()
	{
		DungeonContext context = Model.Context;
		if (context == null)
		{
			return;
		}
		GameData_Dungeon dungeonGameData = context.DungeonGameData;
		if (dungeonGameData != null)
		{
			if (dungeonGameData.canNext == 1)
			{
				GameData_Dungeon nextDungeon = DataMisc.GetNextDungeon(dungeonGameData);
				if (nextDungeon != null)
				{
					MonoSingleton<DungeonSwitchMgr>.Get().EnterLevel(nextDungeon.ID, context.DungeonType);
				}
				else
				{
					MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
				}
			}
			else
			{
				MonoSingleton<DungeonSwitchMgr>.Get().LevelAgain();
			}
		}
		else
		{
			MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
		}
	}

	public void RP_QuitLevel()
	{
		MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
	}

	public void RP_GotoGrowup(int page)
	{
		MonoSingleton<UIMgr>.Get().SetGotoAction(() =>
		{
			HelperGotoUI.Go(2 + ";" + page);
		});
		MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
	}

	public bool RP_IsWin()
	{
		return Model.Context.IsWin;
	}

	private void FlushData_UpdatePlayerInfo()
	{
		int portrait_headId = Singleton<PlayerManager>.Get().Master.Portrait_headId;
		int portrait_boxId = Singleton<PlayerManager>.Get().Master.Portrait_boxId;
		GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(portrait_headId);
		GameData_Portrait data2 = Singleton<DataHub>.Get().GetData<GameData_Portrait>(portrait_boxId);
		Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdatePlayerInfo>()?.Invoke(UI_DungeonResult.PageLabel.VictoryBuddyPlay, data, data2);
		Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdatePlayerInfo>()?.Invoke(UI_DungeonResult.PageLabel.Victory, data, data2);
	}

	private void FlushData_UpdateDungeonInfo()
	{
		DungeonContext context = Model.Context;
		if (context != null)
		{
			GameData_Dungeon dungeonData = context?.DungeonGameData;
			bool mainLine = context.DungeonType == EnumDungeonType.Main;
			if (context.DungeonType == EnumDungeonType.BuddyPlay)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateDungeonInfo>()?.Invoke(UI_DungeonResult.PageLabel.VictoryBuddyPlay, dungeonData, mainLine);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateDungeonInfo>()?.Invoke(UI_DungeonResult.PageLabel.Victory, dungeonData, mainLine);
			}
		}
	}

	private void FlushData_UpdateStar()
	{
		DungeonContext context = Model.Context;
		if (context == null)
		{
			return;
		}
		if (context.DungeonType == EnumDungeonType.Daily)
		{
			GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(context.DungeonId);
			if (data == null)
			{
				return;
			}
			List<GameData_DungeonStar> list = new List<GameData_DungeonStar>();
			List<int> list2 = data.starCondition.ParseIntFromStr_noCache();
			for (int i = 0; i < list2.Count; i++)
			{
				GameData_DungeonStar data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonStar>(list2.get_Item(i));
				if (data2 != null)
				{
					list.Add(data2);
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateStarDetail>()?.Invoke(UI_DungeonResult.PageLabel.Victory, list, null);
			DungeonResult dungeonResult = context.DungeonResult;
			if (dungeonResult == null || dungeonResult.newStarList == null)
			{
				return;
			}
			bool flag = false;
			List<int> list3 = new List<int>();
			List<int> dungeonChallengeStar = Singleton<DungeonDataManager>.Get().GetDungeonChallengeStar(context.DungeonGameData.ID);
			if (GLMisc.IsDailyBossDifficulty(data.type))
			{
				flag = false;
				List<VecInt2> dungeonStarNeedReport = context.GetDungeonStarNeedReport();
				for (int j = 0; j < list.Count; j++)
				{
					bool flag2 = false;
					for (int k = 0; k < dungeonStarNeedReport.Count; k++)
					{
						if (dungeonStarNeedReport.get_Item(k).x == list.get_Item(j).ID)
						{
							flag2 = Misc.IntCompare(list.get_Item(j).op, dungeonStarNeedReport.get_Item(k).y, list.get_Item(j).parameter);
							break;
						}
					}
					if (flag2)
					{
						list3.Add(1);
					}
					else
					{
						list3.Add(0);
					}
				}
			}
			else
			{
				flag = true;
				for (int l = 0; l < list.Count; l++)
				{
					bool flag3 = false;
					for (int m = 0; m < dungeonResult.newStarList.Length; m++)
					{
						if (dungeonResult.newStarList[m] == list.get_Item(l).ID)
						{
							flag3 = true;
							break;
						}
					}
					if (flag3)
					{
						list3.Add(1);
					}
					else if (dungeonChallengeStar.Contains(list.get_Item(l).ID))
					{
						list3.Add(2);
					}
					else
					{
						list3.Add(0);
					}
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateStarState>()?.Invoke(UI_DungeonResult.PageLabel.Victory, list3, flag);
		}
		else if (context.DungeonType == EnumDungeonType.BountyEvent)
		{
			ProtoData_BountyEvent currentBountyEvent = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_BountyEvent>().CurrentBountyEvent;
			if (currentBountyEvent == null)
			{
				return;
			}
			GameData_WantedDungeon data3 = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(currentBountyEvent.wantedId);
			if (data3 == null)
			{
				return;
			}
			int level = Singleton<PlayerManager>.Get().Master.Level;
			GameData_WantedDifficultyReward wantedDifficultyReward = DataMisc.GetWantedDifficultyReward(data3.OutputType, level);
			if (wantedDifficultyReward == null)
			{
				return;
			}
			List<VecInt2> list4 = GLMisc.ParseMultiVec2FromStr_noCache(DataMisc.GetWantedDifficultyStarReward(wantedDifficultyReward, currentBountyEvent.grade));
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateStarDetail>()?.Invoke(UI_DungeonResult.PageLabel.Victory, null, list4);
			float num = context.DungeonPassTime;
			List<int> list5 = new List<int>();
			for (int n = 0; n < list4.Count; n++)
			{
				if (num < (float)list4.get_Item(n).x)
				{
					list5.Add(1);
				}
				else
				{
					list5.Add(0);
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateStarState>()?.Invoke(UI_DungeonResult.PageLabel.Victory, list5, showTitle: true);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateStarDetail>()?.Invoke(UI_DungeonResult.PageLabel.Victory, null, null);
		}
	}

	private void FlushData_UpdateBuddyLikeExp()
	{
		DungeonContext context = Model.Context;
		if (context == null)
		{
			return;
		}
		DungeonResult dungeonResult = context.DungeonResult;
		if (dungeonResult == null)
		{
			return;
		}
		Singleton<DataModelManager>.Get().GetModel<CombatModel>();
		List<Buddy> list = new List<Buddy>();
		int dungeonId = context?.DungeonId ?? 0;
		if (context.DungeonGameData != null && context.DungeonGameData.subType != 10)
		{
			Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(dungeonId);
			if (team != null)
			{
				for (int i = 0; i < team.Standings.Length; i++)
				{
					if (team.Standings[i] != null)
					{
						list.Add(team.Standings[i]);
					}
				}
			}
		}
		List<(int, int)> list2 = new List<(int, int)>();
		if (dungeonResult.likeInfoOri != null)
		{
			for (int j = 0; j < dungeonResult.likeInfoOri.Length; j++)
			{
				ProtoData_LikeResult protoData_LikeResult = dungeonResult.likeInfoOri[j];
				if (protoData_LikeResult == null)
				{
					continue;
				}
				int num = 0;
				Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(protoData_LikeResult.id);
				if (buddy != null && !buddy.IsVirtual)
				{
					GameData_CharacterLike gameData_CharacterLike = null;
					int num2 = protoData_LikeResult.newLevel;
					while (true)
					{
						gameData_CharacterLike = buddy.Archive.GetLikeData(num2);
						if (gameData_CharacterLike == null)
						{
							break;
						}
						num += gameData_CharacterLike.need_exp;
						num2++;
					}
					protoData_LikeResult.addExp = Mathf.Min(protoData_LikeResult.addExp, num - protoData_LikeResult.curExp);
				}
				list2.Add((protoData_LikeResult.id, protoData_LikeResult.addExp));
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateBuddyLikeExp>()?.Invoke(UI_DungeonResult.PageLabel.Victory, list, list2);
	}

	private void FlushData_UpdateReward()
	{
		DungeonContext context = Model.Context;
		if (context == null)
		{
			return;
		}
		DungeonResult dungeonResult = context.DungeonResult;
		if (dungeonResult == null)
		{
			return;
		}
		List<ProtoData_Item> list = new List<ProtoData_Item>();
		if (dungeonResult.firstRewards != null)
		{
			list.AddRange(dungeonResult.firstRewards);
		}
		List<ProtoData_Item> list2 = new List<ProtoData_Item>();
		if (dungeonResult.items != null)
		{
			list2.AddRange(dungeonResult.items);
		}
		List<ProtoData_Item> listEffect = null;
		if (dungeonResult.effect != null)
		{
			listEffect = new List<ProtoData_Item>(dungeonResult.effect);
		}
		List<ProtoData_Item> list3 = new List<ProtoData_Item>();
		if (dungeonResult.extra != null)
		{
			list3.AddRange(dungeonResult.extra);
		}
		if (dungeonResult.activityReward != null)
		{
			if (dungeonResult.activityReward.multip != null)
			{
				list3.AddRange(dungeonResult.activityReward.multip);
			}
			if (dungeonResult.activityReward.extra != null)
			{
				list3.AddRange(dungeonResult.activityReward.extra);
			}
		}
		List<ProtoData_Item> listStar = null;
		if (dungeonResult.star != null)
		{
			listStar = new List<ProtoData_Item>(dungeonResult.star);
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateReward>()?.Invoke(UI_DungeonResult.PageLabel.Victory, list, list2, listEffect, list3, listStar);
	}

	private void FlushData_UpdateStatistics()
	{
		DungeonContext context = Model.Context;
		if (context != null)
		{
			List<VecFloat2> list = new List<VecFloat2>();
			list.Add(new VecFloat2(context.MasterCombo, 9999f));
			list.Add(new VecFloat2(context.DungeonPassTime, 9999f));
			list.Add(new VecFloat2(context.MasterBeHit, 9999f));
			if (context.DungeonType == EnumDungeonType.BuddyPlay)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateStatistics>()?.Invoke(UI_DungeonResult.PageLabel.VictoryBuddyPlay, list);
			}
			else
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateStatistics>()?.Invoke(UI_DungeonResult.PageLabel.Victory, list);
			}
		}
	}

	private void FlushData_UpdateModel()
	{
		DCombater manualCombater = Singleton<DCombatManager>.Get().GetManualCombater();
		Buddy buddy = manualCombater?.BindChar.OwnerBuddy;
		if (buddy != null)
		{
			int iD = manualCombater.BindChar.ActiveModelData.ID;
			GameData_CharacterAwaken awakenData = DataMisc.GetAwakenData(buddy.ID, buddy.Awaken);
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateModel>()?.Invoke(UI_DungeonResult.PageLabel.Victory, iD, awakenData);
		}
	}

	private void FlushData_UpdateConsum()
	{
		DungeonContext context = Model.Context;
		if (context == null)
		{
			return;
		}
		GameData_Dungeon gameData_Dungeon = context?.DungeonGameData;
		if (gameData_Dungeon != null)
		{
			EnumDungeonType enumDungeonType = context?.DungeonType ?? EnumDungeonType.Main;
			bool flag = gameData_Dungeon.canNext > 0;
			bool canRetry = enumDungeonType != EnumDungeonType.Main && !flag;
			switch (enumDungeonType)
			{
			case EnumDungeonType.Tower:
			{
				GameData_TowerFloor data = Singleton<DataHub>.Get().GetData<GameData_TowerFloor>(gameData_Dungeon.ID);
				if (data != null)
				{
					int tower = data.Tower;
					int towerProgress = DataMisc.GetTowerProgress((TowerTrainType)tower);
					if (DataMisc.GetTowerFloorData((TowerTrainType)tower, towerProgress) == null)
					{
						flag = false;
						canRetry = false;
					}
				}
				break;
			}
			case EnumDungeonType.Rogue:
				flag = false;
				canRetry = false;
				break;
			case EnumDungeonType.BountyEvent:
				flag = false;
				canRetry = false;
				break;
			}
			bool canQuit = gameData_Dungeon.canQuit == 0;
			VecInt2 zero = VecInt2.zero;
			GameData_DungeonGeneral data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(gameData_Dungeon.ID);
			if (data2 != null && !string.IsNullOrEmpty(data2.succUseItems))
			{
				string[] array = data2.succUseItems.Split(';');
				if (array != null && array.Length == 2)
				{
					zero.x = Convert.ToInt32(array[0]);
					zero.y = Convert.ToInt32(array[1]);
				}
			}
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateConsum>()?.Invoke(UI_DungeonResult.PageLabel.Victory, zero);
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateState>()?.Invoke(UI_DungeonResult.PageLabel.Victory, canQuit, flag, canRetry);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateConsum>()?.Invoke(UI_DungeonResult.PageLabel.Victory, VecInt2.zero);
			Singleton<SignalManager>.Get().Find<Signal_Flush_DungeonResult_UpdateState>()?.Invoke(UI_DungeonResult.PageLabel.Victory, canQuit: true, canNext: false, canRetry: false);
		}
	}

	private void FlushData_CheckHoldUpTask()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_HoldUp_CheckTaskAppear>()?.Invoke();
	}
}
