using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.Controller;

public class Ctrl_Rogue : UIController<RogueModel>
{
	protected override void SubscribeSignal()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueTeamSetting_ResetTeam>(CallBack_ResetTeam);
	}

	protected override void UnsubscribeSignal()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueTeamSetting_ResetTeam>(CallBack_ResetTeam);
	}

	public void OpenMainPanel()
	{
		Singleton<RogueManager>.Get().InitRogue((bool isSuccess) =>
		{
			if (isSuccess)
			{
				if (!Singleton<RogueManager>.Get().GetRogueBase().hasData)
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Rogue });
				}
				else
				{
					RP_ResumeRogue();
				}
			}
		});
	}

	public void CallBack_ResetTeam(Buddy[] buddys)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < buddys.Length; i++)
		{
			if (buddys[i] != null)
			{
				list.Add(buddys[i].ID);
			}
		}
		for (int j = list.Count; j < 3; j++)
		{
			list.Add(0);
		}
		Singleton<RogueManager>.Get().proto_Rogue_SetTeam(Model.Area, Model.Difficult, list, () =>
		{
			CommonUI.ShowFloatText(GLMisc.StringText("CS_AutoExportText_1002"));
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueTeamSetting_RefreshTeam>()?.Invoke(buddys);
		});
	}

	public void RP_RequestData_RogueMain()
	{
		FlushData_RefreshRogueRankName();
		FlushData_RefreshRogueReward();
		FlushData_RefreshRogueRank();
		FlushData_RefreshRestTime();
		FlushData_RefreshDungeonDrop();
		FlushData_RefreshDungeonExtraDrop();
	}

	public void RP_CheckRougeReset()
	{
		Singleton<RogueManager>.Get().InitRogue((bool isSuccess) =>
		{
			if (isSuccess)
			{
				ProtoData_Rogue_baseInfo rogueBase = Singleton<RogueManager>.Get().GetRogueBase();
				if (rogueBase != null && rogueBase.info != null && rogueBase.info.talentPoint > 0 && rogueBase.scoreInfo.score <= 0 && !GLMisc.CheckTagNotValid("RougeReset" + rogueBase.info.termRefreshTimeNext))
				{
					GLMisc.SetTagNotValid("RougeReset" + rogueBase.info.termRefreshTimeNext);
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueReset });
					FlushData_RefreshRestTime();
				}
			}
		});
	}

	public bool RP_EnterRogueArea(int area, int difficulty = -1)
	{
		if (!CheckRankUnlock(area))
		{
			GameData_Rogue areaFirstRogueData = DataMisc.GetAreaFirstRogueData(area);
			if (areaFirstRogueData != null)
			{
				bool flag = Singleton<PlayerManager>.Get().Master.Level >= areaFirstRogueData.unlockLevel;
				bool flag2 = false;
				string[] array = areaFirstRogueData.preCondition.Split('|');
				int result = 1;
				int result2 = 1;
				if (array.Length >= 2)
				{
					int.TryParse(array[0], out result);
					int.TryParse(array[1], out result2);
					flag2 = Singleton<RogueManager>.Get().CheckRogueDiffClear(result, result2);
				}
				if (flag && !flag2)
				{
					if (result2 == 0)
					{
						CommonUI.ShowFloatText(GLMisc.StringText("UI_RogueTeachLock5", result.ToString()));
					}
					else
					{
						CommonUI.ShowFloatText(GLMisc.StringText("UI_Rogue_RankLockBrief", result.ToString(), result2.ToString()));
					}
				}
				else if (!flag & flag2)
				{
					CommonUI.ShowFloatText(GLMisc.StringText("UI_Dispatch_AreaLockTip1", areaFirstRogueData.unlockLevel.ToString()));
				}
				else if (result2 == 0)
				{
					CommonUI.ShowFloatText(GLMisc.StringText("UI_RogueTeachLock4", areaFirstRogueData.unlockLevel.ToString(), result.ToString()));
				}
				else
				{
					CommonUI.ShowFloatText(GLMisc.StringText("UI_Rogue_RankLock", areaFirstRogueData.unlockLevel.ToString(), result.ToString(), result2.ToString()));
				}
			}
			return false;
		}
		if (!Singleton<RogueManager>.Get().GetRogueBase().hasData)
		{
			Model.SetRogueArea(area);
			Model.SetPresetDifficult(difficulty);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueEntrance });
			return true;
		}
		RP_ResumeRogue();
		return false;
	}

	public void RP_CheckReward(int rank, int seatIndex)
	{
		if (Model.Rewards != null && rank <= Model.Rewards.Count)
		{
			VecInt2 vecInt = Model.Rewards.get_Item(rank - 1);
			int num = 0;
			switch (seatIndex)
			{
			case 0:
				num = vecInt.x;
				break;
			case 1:
				num = vecInt.y;
				break;
			}
			if (num > 0)
			{
				CommonUI.ShowSuitGroupTips(num);
			}
		}
	}

	public void RP_InitDungeonData()
	{
		List<GameData_Rogue> rogueDungeonData = Model.GetRogueDungeonData(Model.Area);
		if (rogueDungeonData.Count > 0)
		{
			bool flag = false;
			for (int i = 0; i < rogueDungeonData.Count; i++)
			{
				if (rogueDungeonData.get_Item(i).Special == 1)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				for (int j = 0; j < rogueDungeonData.Count; j++)
				{
					if (rogueDungeonData.get_Item(j).Difficulty == 1)
					{
						rogueDungeonData.RemoveAt(j);
						break;
					}
				}
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Rogue_InitDungeonData>()?.Invoke(Model.Area, rogueDungeonData);
		bool flag2 = false;
		if (Model.PresetDifficult >= 0)
		{
			for (int k = 0; k < rogueDungeonData.Count; k++)
			{
				if (rogueDungeonData.get_Item(k).Difficulty == Model.PresetDifficult)
				{
					RP_SelectDifficult(rogueDungeonData.get_Item(k));
					flag2 = true;
					break;
				}
			}
		}
		if (!flag2 && rogueDungeonData.Count > 0)
		{
			bool flag3 = false;
			for (int l = 0; l < rogueDungeonData.Count; l++)
			{
				if (rogueDungeonData.get_Item(l).Special == 1)
				{
					flag3 = true;
					break;
				}
			}
			int index = 0;
			if (!flag3)
			{
				for (int m = 0; m < rogueDungeonData.Count; m++)
				{
					if (Singleton<RogueManager>.Get().CheckRogueDiffUnlock(rogueDungeonData.get_Item(m)))
					{
						index = m;
					}
				}
			}
			RP_SelectDifficult(rogueDungeonData.get_Item(index));
		}
		FlushData_RefreshRestTime();
		FlushData_RefreshDungeonExtraDrop();
	}

	public void RP_SelectDifficult(GameData_Rogue rogueData)
	{
		Model.SetGameDataRogue(rogueData);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Rogue_RefreshRogueInfo>()?.Invoke(rogueData);
	}

	public void RP_EnterRogue()
	{
		Buddy[] rogueTeamMember = Singleton<RogueManager>.Get().GetRogueTeamMember(Model.Area, Model.Difficult);
		bool flag = true;
		if (rogueTeamMember != null)
		{
			for (int i = 0; i < rogueTeamMember.Length; i++)
			{
				if (rogueTeamMember[i] != null)
				{
					flag = false;
					break;
				}
			}
		}
		if (!flag)
		{
			Singleton<RogueManager>.Get().proto_Rogue_ChallengeStart(Model.Area, Model.Difficult, () =>
			{
				SwitchRogueEvent();
				CloseOtherRougePanel();
			});
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_Team_CantEmpty"));
		}
	}

	private void CloseOtherRougePanel()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UICloseComplete>(new object[1] { Name_UI.UI_Rogue });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UICloseComplete>(new object[1] { Name_UI.UI_RogueEntrance });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UICloseComplete>(new object[1] { Name_UI.UI_RogueChallengeDetail });
	}

	public void RP_InitTeamSetting()
	{
		Buddy[] rogueTeamMember = Singleton<RogueManager>.Get().GetRogueTeamMember(Model.Area, Model.Difficult);
		Singleton<SignalManager>.Get().Find<Signal_Flush_RogueTeamSetting_RefreshTeam>()?.Invoke(rogueTeamMember);
	}

	public void RP_AdjustTeam()
	{
	}

	public void RP_ResumeRogue(Action action = null)
	{
		Singleton<RogueManager>.Get().proto_Rogue_ResumeRogue(() =>
		{
			ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
			if (challengeBase != null)
			{
				Model.SetRogueArea(challengeBase.area);
				Model.SetDifficult(challengeBase.difficulty);
				GameData_Rogue rogueData = DataMisc.GetRogueData(Model.Area, Model.Difficult);
				Model.SetGameDataRogue(rogueData);
			}
			SwitchRogueEvent();
			action?.Invoke();
		});
	}

	public void RP_EndRogue()
	{
		Singleton<RogueManager>.Get().proto_Rogue_EndRogue(() =>
		{
			RP_SettleReward();
		});
	}

	public void RP_SettleReward()
	{
		Singleton<RogueManager>.Get().proto_Rogue_SettleReward((ProtoData_Rogue_challengeReward data) =>
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueSettle });
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueSettle_RefreshPanel>()?.Invoke(data);
		});
	}

	public void RP_ChooseMarvel(int index, Action finishAction)
	{
		Singleton<RogueManager>.Get().proto_Rogue_ChoosePlugin(index, () =>
		{
			finishAction?.Invoke();
			SwitchRogueEvent();
		});
	}

	public void RP_ChooseMagical(int index, Action finishAction)
	{
		Singleton<RogueManager>.Get().proto_Rogue_ChooseSupply(index, () =>
		{
			finishAction?.Invoke();
			SwitchRogueEvent();
		});
	}

	public void RP_RefreshPlugin(Action finishAction)
	{
		Singleton<RogueManager>.Get().proto_Rogue_marvaleRefresh(() =>
		{
			finishAction?.Invoke();
			ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueChooseMarvel_RefreshMarvels>()?.Invoke(challengeBase.option);
		});
	}

	public void RP_ChooseRoom(int index, Action finishAction)
	{
		if (Singleton<RogueManager>.Get().GetRogueState() == EnumRogueState.WaitChooseRoom)
		{
			Singleton<RogueManager>.Get().proto_Rogue_ChooseRoom(index, () =>
			{
				finishAction?.Invoke();
				SwitchRogueEvent();
			});
		}
		else if (Singleton<RogueManager>.Get().GetRogueState() == EnumRogueState.WaitChooseRogueTreasure)
		{
			OpenRogueTreasure();
		}
		else
		{
			SwitchRogueEvent();
		}
	}

	public void RP_ShopBuy(int index, Action finishAction)
	{
		Singleton<RogueManager>.Get().proto_Rogue_ShopBuy(index, () =>
		{
			finishAction?.Invoke();
			ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueShop_RefreshShopItem>()?.Invoke(challengeBase);
		});
	}

	public void RP_ShopRefresh(Action finishAction)
	{
		Singleton<RogueManager>.Get().proto_Rogue_ShopRefresh(() =>
		{
			finishAction?.Invoke();
			ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueShop_RefreshShopItem>()?.Invoke(challengeBase);
		});
	}

	public void RP_ShopClose(Action finishAction)
	{
		Singleton<RogueManager>.Get().proto_Rogue_ShopClose(() =>
		{
			finishAction?.Invoke();
			SwitchRogueEvent();
		});
	}

	public void RP_ChooseEvent(int index, Action finishAction)
	{
		Singleton<RogueManager>.Get().proto_Rogue_ChooseEvent(index, () =>
		{
			finishAction?.Invoke();
			if (!CheckRogueState(EnumRogueState.WaitChooseEvent))
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUIAndSkipAnim>(new object[1] { Name_UI.UI_RogueChooseEvent });
			}
			SwitchRogueEvent();
		});
	}

	public void RP_ChooseTreasure(bool isOpen)
	{
		if (isOpen)
		{
			Singleton<RogueManager>.Get().proto_Rogue_ChooseTreasure(isOpen: true, () =>
			{
				Singleton<PlayerManager>.Get().Master.StartStaminiaLoopCheck(0f);
				ShowRewardTips(() =>
				{
					SwitchRogueEvent();
					if (CheckRogueState(EnumRogueState.WaitChooseRogueTreasure))
					{
						OpenRogueTreasure();
						Singleton<SignalManager>.Get().Find<Signal_Flush_RogueTreasure_RefreshTitle>()?.Invoke(isAgain: true);
					}
				});
			});
		}
		else
		{
			Singleton<RogueManager>.Get().proto_Rogue_ChooseTreasure(isOpen: false, () =>
			{
				SwitchRogueEvent();
			});
		}
	}

	public void RP_EnterEntrance()
	{
		Singleton<DataModelManager>.Get().GetModel<RogueEntranceModel>().RefreshRogueData(Model.GameDataRogue);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueChallengeDetail });
	}

	private bool CheckRogueState(EnumRogueState state)
	{
		ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
		if (challengeBase == null)
		{
			return false;
		}
		return challengeBase.state == (int)state;
	}

	public void SwitchRogueEvent()
	{
		ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
		if (challengeBase != null)
		{
			switch ((EnumRogueState)challengeBase.state)
			{
			case EnumRogueState.WaitChooseEvent:
				RogueEvent_WaitChooseEvent(challengeBase);
				break;
			case EnumRogueState.WaitChooseRoom:
				RogueEvent_WaitChooseRoom(challengeBase);
				break;
			case EnumRogueState.WaitChooseSupply:
				RogueEvent_WaitChooseSupply(challengeBase);
				break;
			case EnumRogueState.WaitChoosePlugin:
				RogueEvent_WaitChoosePlugin(challengeBase);
				break;
			case EnumRogueState.WaitShopClose:
				RogueEvent_WaitShopClose(challengeBase);
				break;
			case EnumRogueState.WaitBattle:
				RogueEvent_WaitBattle(challengeBase);
				break;
			case EnumRogueState.WaitChooseRogueItem:
				RogueEvent_WaitChooseRogueItem(challengeBase);
				break;
			case EnumRogueState.WaitChooseRogueTreasure:
				RogueEvent_WaitChooseRogueTreasure(challengeBase);
				break;
			case EnumRogueState.Finished:
				RogueEvent_WaitFinished(challengeBase);
				break;
			}
		}
	}

	private void RogueEvent_WaitChooseEvent(ProtoData_Rogue_challengeStart__base baseData)
	{
		if (CheckChooseRoomPanel())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueChooseEvent });
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueEvent_RefreshPanel>()?.Invoke(baseData);
		}
	}

	private void RogueEvent_WaitChooseRoom(ProtoData_Rogue_challengeStart__base baseData)
	{
		Singleton<RogueManager>.Get().SetLastChallengeBase(baseData);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueChooseRoom });
		Singleton<SignalManager>.Get().Find<Signal_Flush_RogueChooseRoom_RefreshAreaInfo>()?.Invoke(baseData, showAnim: true);
		FlushData_RefreshRestTime();
	}

	private void RogueEvent_WaitChoosePlugin(ProtoData_Rogue_challengeStart__base baseData)
	{
		CheckChooseRoomPanel();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_RogueChooseMarvel });
		Singleton<SignalManager>.Get().Find<Signal_Flush_RogueChooseMarvel_RefreshMarvels>()?.Invoke(baseData.option);
	}

	private void RogueEvent_WaitChooseSupply(ProtoData_Rogue_challengeStart__base baseData)
	{
		CheckChooseRoomPanel();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_RogueChooseMarvel });
		Singleton<SignalManager>.Get().Find<Signal_Flush_RogueChooseMarvel_RefreshMagical>()?.Invoke(baseData.option);
	}

	private void RogueEvent_WaitShopClose(ProtoData_Rogue_challengeStart__base baseData)
	{
		if (CheckChooseRoomPanel())
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueShop });
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueShop_RefreshShopItem>()?.Invoke(baseData);
		}
	}

	private void RogueEvent_WaitBattle(ProtoData_Rogue_challengeStart__base baseData)
	{
		if (CheckChooseRoomPanel())
		{
			Singleton<RogueManager>.Get().RP_EnterRogueBattle(baseData.dungeon_id);
		}
	}

	private void RogueEvent_WaitChooseRogueItem(ProtoData_Rogue_challengeStart__base baseData)
	{
		CommonUI.ShowFloatText(GLMisc.StringText("CS_AutoExportText_1003"));
	}

	private void RogueEvent_WaitChooseRogueTreasure(ProtoData_Rogue_challengeStart__base baseData)
	{
		if (CheckChooseRoomPanel())
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueChooseRoom_RefreshAreaInfo>()?.Invoke(baseData, showAnim: false);
		}
	}

	private void RogueEvent_WaitFinished(ProtoData_Rogue_challengeStart__base baseData)
	{
		RP_SettleReward();
	}

	private void OpenRogueTreasure()
	{
		ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
		if (challengeBase != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueTreasure });
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueTreasure_RefreshPanel>()?.Invoke(challengeBase);
		}
	}

	private void FlushData_RefreshRogueRankName()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < UI_Rogue.RANK_COUNT; i++)
		{
			GameData_Rogue areaFirstRogueData = DataMisc.GetAreaFirstRogueData(i + 1);
			if (areaFirstRogueData != null)
			{
				list.Add(areaFirstRogueData.Name);
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Rogue_RefreshRankName>()?.Invoke(list);
	}

	private void FlushData_RefreshRogueReward()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Rogue_RefreshReward>()?.Invoke(Model.Rewards);
	}

	private void FlushData_RefreshRogueRank()
	{
		List<bool> list = new List<bool>();
		for (int i = 0; i < GlobalConfig.ROGUE_RANK_MAX; i++)
		{
			list.Add(CheckRankUnlock(i + 1));
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Rogue_RefreshLockState>()?.Invoke(list);
	}

	private void FlushData_RefreshRestTime()
	{
		ProtoData_Rogue_baseInfo rogueBase = Singleton<RogueManager>.Get().GetRogueBase();
		if (rogueBase != null && rogueBase.info != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_Rogue_RefreshRestTime>()?.Invoke(rogueBase.info.termRefreshTimeNext);
		}
	}

	private void FlushData_RefreshDungeonDrop()
	{
		int dungeonDropExtraTimes = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetDungeonDropExtraTimes(EnumActivitySubType.RougeDungeonDrop);
		List<bool> list = new List<bool>();
		for (int i = 0; i < GlobalConfig.ROGUE_RANK_MAX; i++)
		{
			list.Add(CheckRankUnlock(i + 1));
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_Rogue_RefreshDungeonDrop>()?.Invoke(dungeonDropExtraTimes, list);
	}

	private void FlushData_RefreshDungeonExtraDrop()
	{
		bool item = Singleton<ActivityCharacterManager>.Get().IsExtraDrop().drop;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Rogue_RefreshDungeonExtraDrop>()?.Invoke(item);
	}

	private bool CheckChooseRoomPanel()
	{
		if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_RogueChooseRoom, ignoreInvisible: true))
		{
			ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
			if (challengeBase == null)
			{
				return false;
			}
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueChooseRoom });
			Singleton<SignalManager>.Get().Find<Signal_Flush_RogueChooseRoom_RefreshAreaInfo>()?.Invoke(challengeBase, showAnim: false);
			FlushData_RefreshRestTime();
			return false;
		}
		return true;
	}

	private bool CheckRankUnlock(int rank)
	{
		bool result = false;
		GameData_Rogue areaFirstRogueData = DataMisc.GetAreaFirstRogueData(rank);
		if (areaFirstRogueData != null)
		{
			result = Singleton<RogueManager>.Get().CheckRogueDiffUnlock(areaFirstRogueData);
		}
		return result;
	}

	private void ShowRewardTips(Action action)
	{
		ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
		if (challengeBase == null)
		{
			action?.Invoke();
			return;
		}
		string text = null;
		Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
		GameData_ActivityDungeonDrop dungeonDropGamedata = controller.GetDungeonDropGamedata(10);
		if (dungeonDropGamedata != null)
		{
			if (challengeBase.output_multiple_limit_num > 0)
			{
				controller.UpdateDungeonDropRewardCount(10, challengeBase.output_multiple_limit_num);
			}
			int dungeonDropRewardCount = controller.GetDungeonDropRewardCount(dungeonDropGamedata.ID);
			int limitNum = dungeonDropGamedata.LimitNum;
			string current = ((dungeonDropRewardCount >= limitNum) ? "[ff0000]0[-]" : (limitNum - dungeonDropRewardCount).ToString());
			text = controller.GetDungeonDropRewardCountDesc(dungeonDropGamedata, current, limitNum);
		}
		CommonUI.ShowRewardList(new List<ProtoData_Item>(challengeBase.treasure_output), null, new List<ProtoData_Item>(challengeBase.treasure_output_extra), action, isMerge: true, inDungeon: true, text);
	}

	public int GetSelectDifficult()
	{
		return Model.Difficult;
	}

	public GameData_Rogue GetRougeGameData()
	{
		return Model.GameDataRogue;
	}

	public void ShowRoomPreview(int id, int type)
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RoguePreviewTip });
		Singleton<SignalManager>.Get().Find<Signal_Flush_RoguePreviewTip_RefreshPanel>()?.Invoke(type, id);
	}

	private void FlushData_RefreshBonusReward()
	{
		ProtoData_Rogue_baseInfo rogueBase = Singleton<RogueManager>.Get().GetRogueBase();
		Singleton<SignalManager>.Get().Find<Signal_Flush_Rogue_BonusReward_RefreshPanel>()?.Invoke(rogueBase);
	}

	public void RP_RequestData_BonusReward()
	{
		Singleton<RogueManager>.Get().InitRogue((bool isSuccess) =>
		{
			if (isSuccess)
			{
				FlushData_RefreshBonusReward();
				FlushData_RefreshRestTime();
			}
		});
	}

	public void RP_ScoreReward(int id, List<int> ranks)
	{
		Singleton<RogueManager>.Get().proto_Rogue_scoreReward(new int[1] { id }, ranks, () =>
		{
			FlushData_RefreshBonusReward();
		});
	}

	public void RP_OneKeyGetReward()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		ProtoData_Rogue_baseInfo rogueBase = Singleton<RogueManager>.Get().GetRogueBase();
		if (rogueBase == null)
		{
			return;
		}
		int level = rogueBase.scoreInfo.level;
		int score = rogueBase.scoreInfo.score;
		List<int> gettedList = new List<int>(rogueBase.scoreInfo.reward);
		List<GameData_RogueBonus> rogueBonusList = DataMisc.GetRogueBonusList(level);
		for (int i = 0; i < rogueBonusList.Count; i++)
		{
			GameData_RogueBonus gameData_RogueBonus = rogueBonusList.get_Item(i);
			if (IsRewardCanGet(score, gettedList, gameData_RogueBonus))
			{
				list.Add(gameData_RogueBonus.Rank);
				list2.Add(gameData_RogueBonus.ID);
			}
		}
		if (list.Count <= 0)
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_RogueBonusRewardText7"));
			return;
		}
		Singleton<RogueManager>.Get().proto_Rogue_scoreReward(list2.ToArray(), list, () =>
		{
			FlushData_RefreshBonusReward();
		});
	}

	private bool IsRewardCanGet(int score, List<int> _gettedList, GameData_RogueBonus data)
	{
		if (!_gettedList.Contains(data.Rank))
		{
			return score >= data.Rank;
		}
		return false;
	}
}
