using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.Controller;

public class Ctrl_Sweep : UIController<SweepModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void RP_RefreshSweepResult()
	{
		FlushData_UpdatePlayerInfo();
		FlushData_UpdateDungeonInfo();
		FlushData_UpdateBuddyLikeExp();
		FlushData_UpdateReward();
		FlushData_CheckHoldUpTask();
	}

	public void RP_Retry()
	{
		if (Model.DungeonData == null)
		{
			return;
		}
		GameData_DungeonGeneral data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(Model.DungeonData.ID);
		if (data != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SweepPop });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_SweepPop__SetContent>(new object[2] { Model.DungeonData, data });
			return;
		}
		GameData_DungeonGeneralActivity data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneralActivity>(Model.DungeonData.ID);
		if (data2 != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_SweepPop });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_SweepPop_Activity__SetContent>(new object[2] { Model.DungeonData, data2 });
		}
	}

	public void Proto_Sweep(GameData_Dungeon data, int count, Action action = null)
	{
		if (data == null || count == 0)
		{
			return;
		}
		Model.RewardCache.Clear();
		Model.RewardExtra.Clear();
		Model.UpdateDungeon(data, count);
		Model.CacheLikeBeforeSweep();
		string url = Proto_Dungeon_sweep.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Dungeon_sweep proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				SSReport.dungeon_sweep(data.ID, count, proto.DATA);
				List<ProtoData_Item> rewardCache = Model.RewardCache;
				List<ProtoData_Item> rewardExtra = Model.RewardExtra;
				if (proto.DATA != null)
				{
					int sweepExp = Model.GetSweepExp();
					Singleton<PlayerManager>.Get().Master.CurrentPlayerExpGain = sweepExp;
					Singleton<PlayerManager>.Get().Master.UpdatePlayerExp(Singleton<PlayerManager>.Get().Master.Exp, sweepExp);
					for (int i = 0; i < proto.DATA.Length; i++)
					{
						ProtoData_DungeonGeneralResult protoData_DungeonGeneralResult = proto.DATA[i];
						Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(protoData_DungeonGeneralResult.useItemList);
						Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(protoData_DungeonGeneralResult.reward.items);
						Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(protoData_DungeonGeneralResult.reward.extra);
						if (protoData_DungeonGeneralResult.reward.activity != null)
						{
							Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(protoData_DungeonGeneralResult.reward.activity.multip);
							Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(protoData_DungeonGeneralResult.reward.activity.extra);
							if (protoData_DungeonGeneralResult.reward.activity.multipNum > 0)
							{
								Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
								GameData_DungeonGeneral data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneral>(data.ID);
								if (data2 != null)
								{
									controller.UpdateDungeonDropRewardCount(data2.type, protoData_DungeonGeneralResult.reward.activity.multipNum);
								}
							}
						}
						if (protoData_DungeonGeneralResult.reward != null)
						{
							ProtoData_Item[] items = protoData_DungeonGeneralResult.reward.items;
							if (items != null)
							{
								for (int j = 0; j < items.Length; j++)
								{
									bool flag = false;
									for (int k = 0; k < rewardCache.Count; k++)
									{
										if (items[j].itemId == rewardCache.get_Item(k).itemId)
										{
											rewardCache.get_Item(k).itemNum += items[j].itemNum;
											flag = true;
											break;
										}
									}
									if (!flag)
									{
										rewardCache.Add(items[j]);
									}
								}
							}
							ProtoData_Item[] extra = protoData_DungeonGeneralResult.reward.extra;
							if (extra != null)
							{
								for (int l = 0; l < extra.Length; l++)
								{
									bool flag2 = false;
									for (int m = 0; m < rewardExtra.Count; m++)
									{
										if (extra[l].itemId == rewardExtra.get_Item(m).itemId)
										{
											rewardExtra.get_Item(m).itemNum += extra[l].itemNum;
											flag2 = true;
											break;
										}
									}
									if (!flag2)
									{
										rewardExtra.Add(extra[l]);
									}
								}
							}
							if (protoData_DungeonGeneralResult.reward.activity != null)
							{
								ProtoData_Item[] multip = protoData_DungeonGeneralResult.reward.activity.multip;
								if (multip != null)
								{
									for (int n = 0; n < multip.Length; n++)
									{
										bool flag3 = false;
										for (int num = 0; num < rewardExtra.Count; num++)
										{
											if (multip[n].itemId == rewardExtra.get_Item(num).itemId)
											{
												rewardExtra.get_Item(num).itemNum += multip[n].itemNum;
												flag3 = true;
												break;
											}
										}
										if (!flag3)
										{
											rewardExtra.Add(multip[n]);
										}
									}
								}
								ProtoData_Item[] extra2 = protoData_DungeonGeneralResult.reward.activity.extra;
								if (extra2 != null)
								{
									for (int num2 = 0; num2 < extra2.Length; num2++)
									{
										bool flag4 = false;
										for (int num3 = 0; num3 < rewardExtra.Count; num3++)
										{
											if (extra2[num2].itemId == rewardExtra.get_Item(num3).itemId)
											{
												rewardExtra.get_Item(num3).itemNum += extra2[num2].itemNum;
												flag4 = true;
												break;
											}
										}
										if (!flag4)
										{
											rewardExtra.Add(extra2[num2]);
										}
									}
								}
							}
							ProtoData_LikeResult[] likeInfo = protoData_DungeonGeneralResult.likeInfo;
							if (likeInfo != null)
							{
								Singleton<PlayerManager>.Get().Master.BuddySubSystem.Update_BuddyLike(likeInfo);
								ProtoData_LikeResult[] likeCache = Model.LikeCache;
								if (likeCache != null)
								{
									for (int num4 = 0; num4 < likeCache.Length; num4++)
									{
										for (int num5 = 0; num5 < likeInfo.Length; num5++)
										{
											if (likeCache[num4] != null && likeInfo[num5] != null && likeCache[num4].id == likeInfo[num5].id)
											{
												likeCache[num4].addExp += likeInfo[num5].addExp;
												break;
											}
										}
									}
									foreach (ProtoData_LikeResult protoData_LikeResult in likeCache)
									{
										if (protoData_LikeResult != null)
										{
											int num7 = 0;
											Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(protoData_LikeResult.id);
											if (buddy != null)
											{
												GameData_CharacterLike gameData_CharacterLike = null;
												int num8 = protoData_LikeResult.newLevel;
												while (true)
												{
													gameData_CharacterLike = buddy.Archive.GetLikeData(num8);
													if (gameData_CharacterLike == null)
													{
														break;
													}
													num7 += gameData_CharacterLike.need_exp;
													num8++;
												}
											}
											protoData_LikeResult.addExp = Mathf.Min(protoData_LikeResult.addExp, num7 - protoData_LikeResult.curExp);
										}
									}
								}
							}
						}
					}
				}
				action?.Invoke();
				Singleton<SignalManager>.Get().Find<Signal_Flush_HoldUp_CheckTaskAppear>()?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, data.ID, count);
	}

	public void Proto_SweepActivity(GameData_Dungeon data, GameData_DungeonGeneralActivity dungeonData, int count, Action action = null)
	{
		if (data == null || count == 0)
		{
			return;
		}
		Model.RewardCache.Clear();
		Model.RewardExtra.Clear();
		Model.UpdateDungeon(data, count);
		Model.CacheLikeBeforeSweep();
		string url = Proto_CharacterActivity_Boss_End.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_CharacterActivity_Boss_End proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				ActivityBossModel model = Singleton<DataModelManager>.Get().GetModel<ActivityBossModel>();
				GameData_Item item = Singleton<ActivityCharacterManager>.Get().GetActTicket(model.Current.activityId).Item1;
				if (item != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.ItemForceUse(item, count);
				}
				List<ProtoData_Item> rewardCache = Model.RewardCache;
				if (proto.DATA != null)
				{
					int num = -1;
					for (int i = 0; i < proto.DATA.Length; i++)
					{
						ProtoData_CharacterActivity_Boss_Result protoData_CharacterActivity_Boss_Result = proto.DATA[i];
						num = ((num != -1) ? Mathf.Min(num, protoData_CharacterActivity_Boss_Result.activityPoint) : protoData_CharacterActivity_Boss_Result.activityPoint);
						if (protoData_CharacterActivity_Boss_Result.reward != null)
						{
							ProtoData_Item[] items = protoData_CharacterActivity_Boss_Result.reward.items;
							if (items != null)
							{
								for (int j = 0; j < items.Length; j++)
								{
									bool flag = false;
									for (int k = 0; k < rewardCache.Count; k++)
									{
										if (items[j].itemId == rewardCache.get_Item(k).itemId)
										{
											rewardCache.get_Item(k).itemNum += items[j].itemNum;
											flag = true;
											break;
										}
									}
									if (!flag)
									{
										rewardCache.Add(items[j]);
									}
								}
							}
						}
					}
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(rewardCache.ToArray());
					if (num >= 0)
					{
						Singleton<ActivityCharacterManager>.Get().UpdateActTicket(dungeonData.activityId, num);
					}
				}
				Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_ActivityCharacter>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_ActivityCharacterSup_BossChallengeRed>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_ActivityCharacter_BossChallengeRed>()?.Invoke();
				action?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, 0, data.ID, new List<int>(), count);
	}

	private void FlushData_UpdatePlayerInfo()
	{
		int portrait_headId = Singleton<PlayerManager>.Get().Master.Portrait_headId;
		int portrait_boxId = Singleton<PlayerManager>.Get().Master.Portrait_boxId;
		GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(portrait_headId);
		GameData_Portrait data2 = Singleton<DataHub>.Get().GetData<GameData_Portrait>(portrait_boxId);
		Singleton<SignalManager>.Get().Find<Signal_Flush_SweepOver_RefreshPlayerInfo>()?.Invoke(data, data2);
	}

	private void FlushData_UpdateDungeonInfo()
	{
		GameData_Dungeon dungeonData = Model.DungeonData;
		if (dungeonData != null)
		{
			_ = dungeonData.subType;
			Singleton<SignalManager>.Get().Find<Signal_Flush_SweepOver_RefreshTitle>()?.Invoke(dungeonData);
			Singleton<SignalManager>.Get().Find<Signal_Flush_SweepOver_RefreshDungeonDrop>()?.Invoke(dungeonData);
		}
	}

	private void FlushData_UpdateBuddyLikeExp()
	{
		GameData_Dungeon dungeonData = Model.DungeonData;
		if (dungeonData == null)
		{
			return;
		}
		Singleton<DataModelManager>.Get().GetModel<CombatModel>();
		List<Buddy> list = new List<Buddy>();
		Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(dungeonData.ID);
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
		List<(int, int)> list2 = new List<(int, int)>();
		for (int j = 0; j < Model.LikeCache.Length; j++)
		{
			ProtoData_LikeResult protoData_LikeResult = Model.LikeCache[j];
			if (protoData_LikeResult != null)
			{
				list2.Add((protoData_LikeResult.id, protoData_LikeResult.addExp));
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_Flush_SweepOver_RefreshLikeExp>()?.Invoke(list, list2);
	}

	private void FlushData_UpdateReward()
	{
		if (Model.DungeonData != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_SweepOver_RefreshReward>()?.Invoke(null, Model.RewardCache, null, Model.RewardExtra, null);
		}
	}

	private void FlushData_CheckHoldUpTask()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_HoldUp_CheckTaskAppear>()?.Invoke();
	}
}
