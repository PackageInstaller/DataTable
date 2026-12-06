using System.Collections.Generic;
using System.Text;
using Framework.Data;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.WorldModule;
using HttpProto;
using UnityEngine;

namespace GameLogic.Helper;

public static class SSReport
{
	private static bool _inited = false;

	public static string ServerName = "";

	public static ssReport_nani ssReportNani = new ssReport_nani();

	public static float _checkFileTime = 0f;

	public static Buddy _checkFileBuddy = null;

	public static float _checkEvaTime = 0f;

	public static Buddy _checkEvaBuddy = null;

	public static ssReport_battleEnd ssReportDungeon = new ssReport_battleEnd();

	private static readonly string _NAME_FIRST_INSTALL = "ssFirstReport";

	public static void Init()
	{
		if (!_inited)
		{
			_inited = true;
			if (MonoSingleton<ChannelSDKBridge>.Valid())
			{
				MonoSingleton<ChannelSDKBridge>.Get().CUData_Init();
			}
		}
	}

	public static void Login(string account)
	{
		if (MonoSingleton<ChannelSDKBridge>.Valid())
		{
			MonoSingleton<ChannelSDKBridge>.Get().CUData_Login(account);
		}
	}

	public static void Logout()
	{
		if (MonoSingleton<ChannelSDKBridge>.Valid())
		{
			MonoSingleton<ChannelSDKBridge>.Get().CUData_Logout();
		}
	}

	private static void reportEvent(string eventName, Dictionary<string, object> properties)
	{
		if (properties != null && properties.Count != 0)
		{
			addCommonEventInfo(properties);
			if (MonoSingleton<ChannelSDKBridge>.Valid())
			{
				MonoSingleton<ChannelSDKBridge>.Get().CUData_Track("client_" + eventName, properties);
			}
		}
	}

	private static void setUser(Dictionary<string, object> properties)
	{
		if (properties == null)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, object> property in properties)
		{
			dictionary.Add("client_" + property.Key, property.Value);
		}
		if (MonoSingleton<ChannelSDKBridge>.Valid())
		{
			MonoSingleton<ChannelSDKBridge>.Get().CUData_UserSet(dictionary);
		}
	}

	private static void setUserOnce(Dictionary<string, object> properties)
	{
		if (properties == null)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, object> property in properties)
		{
			dictionary.Add("client_" + property.Key, property.Value);
		}
		if (MonoSingleton<ChannelSDKBridge>.Valid())
		{
			MonoSingleton<ChannelSDKBridge>.Get().CUData_UserSetOnce(dictionary);
		}
	}

	private static void addCommonEventInfo(Dictionary<string, object> properties)
	{
		if (properties == null || !MonoSingleton<VGMain>.Valid())
		{
			return;
		}
		MasterPlayer master = Singleton<PlayerManager>.Get().Master;
		if (master == null || !MonoSingleton<UIControllerMgr>.Valid())
		{
			return;
		}
		Ctrl_Shop controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
		if (!(controller == null) && VGMain.FromServerAccountInfoGlobal != null && MonoSingleton<ChannelSDKBridge>.Valid())
		{
			if (MonoSingleton<VGMain>.Get().LocalSI != null)
			{
				_ = MonoSingleton<VGMain>.Get().LocalSI.server_id;
			}
			properties.Add("common_serverName", ServerName);
			properties.Add("common_gameId", master.UserID);
			properties.Add("common_playerName", master.Name);
			properties.Add("common_createAt", master.CreateTimeStr);
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetParamterItemNum(1, out var ot_num);
			properties.Add("common_gemCharge", ot_num);
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetParamterItemNum(30, out var ot_num2);
			properties.Add("common_gemFree", ot_num2);
			properties.Add("common_playerLevel", master.Level);
			properties.Add("common_sdkId", VGMain.FromServerAccountInfoGlobal.FromServerPlatformUid.IsNullOrEmpty() ? "" : VGMain.FromServerAccountInfoGlobal.FromServerPlatformUid);
			properties.Add("common_anyPay", controller.GetTotalRechargeNum() > 0);
			properties.Add("common_parentChannel", MonoSingleton<ChannelSDKBridge>.Get().GetParentChannelType());
			properties.Add("common_channel", MonoSingleton<ChannelSDKBridge>.Get().GetChannelType());
		}
	}

	public static void SetUserData()
	{
		if (!isLogLevelSkip(3) && Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.PackageSubSystem != null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("player_name", Singleton<PlayerManager>.Get().Master.Name);
			dictionary.Add("server_name", ServerName);
			dictionary.Add("player_level", Singleton<PlayerManager>.Get().Master.Level);
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetParamterItemNum(2, out var ot_num);
			dictionary.Add("gold", ot_num);
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetParamterItemNum(1, out var ot_num2);
			dictionary.Add("gem_charge", ot_num2);
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetParamterItemNum(30, out var ot_num3);
			dictionary.Add("gem_free", ot_num3);
			if (Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection != null)
			{
				dictionary.Add("role_number", Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection.Length);
			}
			else
			{
				dictionary.Add("role_number", 0);
			}
			dictionary.Add("last_dungeon_drama", Singleton<DungeonDataManager>.Get().GetLastPassedNormalDramaId());
			setUser(dictionary);
		}
	}

	public static void SetUserOnceData(int in_level = 3)
	{
		if (!isLogLevelSkip(in_level) && Singleton<PlayerManager>.Get().Master != null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (MonoSingleton<ChannelSDKBridge>.Valid())
			{
				dictionary.Add("channel", MonoSingleton<ChannelSDKBridge>.Get().GetChannelType());
				dictionary.Add("parent_channel", MonoSingleton<ChannelSDKBridge>.Get().GetParentChannelType());
			}
			setUser(dictionary);
			setUserOnce(new Dictionary<string, object>
			{
				{
					"game_id",
					Singleton<PlayerManager>.Get().Master.UserID
				},
				{
					"sdk_id",
					VGMain.FromServerAccountInfoGlobal.FromServerPlatformUid.IsNullOrEmpty() ? "" : VGMain.FromServerAccountInfoGlobal.FromServerPlatformUid
				}
			});
		}
	}

	public static void SetUserData_channel()
	{
		if (!isLogLevelSkip(3))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (MonoSingleton<ChannelSDKBridge>.Valid())
			{
				dictionary.Add("channel", MonoSingleton<ChannelSDKBridge>.Get().GetChannelType());
				dictionary.Add("parent_channel", MonoSingleton<ChannelSDKBridge>.Get().GetParentChannelType());
			}
			setUser(dictionary);
		}
	}

	public static void SetUserData_nameTime()
	{
		if (!isLogLevelSkip(2))
		{
			setUser(new Dictionary<string, object> { 
			{
				"name_time",
				Misc.GetServerTime_dt().ToShortDateString() + " " + Misc.GetServerTime_dt().ToShortTimeString()
			} });
			SetUserOnceData(2);
		}
	}

	private static void setUserData_addPay(float pay)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("client_add_pay", pay);
		if (MonoSingleton<ChannelSDKBridge>.Valid())
		{
			MonoSingleton<ChannelSDKBridge>.Get().CUData_UserAdd(dictionary);
		}
	}

	private static void setUserData_addGetResultPay(float pay)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("client_add_get_result_pay", pay);
		if (MonoSingleton<ChannelSDKBridge>.Valid())
		{
			MonoSingleton<ChannelSDKBridge>.Get().CUData_UserAdd(dictionary);
		}
	}

	public static void AbyssDungeonEnd(int seasonId, int score, bool isAllDead, AbyssScoreData scoreData)
	{
		if (!isLogLevelSkip(1))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("abyssDungeonEnd_seasonId", seasonId);
			dictionary.Add("abyssDungeonEnd_stageRank", scoreData.dataStage.Rank);
			dictionary.Add("abyssDungeonEnd_stageLevel", 0);
			dictionary.Add("abyssDungeonEnd_score", score);
			dictionary.Add("abyssDungeonEnd_normalWave", scoreData.normalWave);
			dictionary.Add("abyssDungeonEnd_bossTime", scoreData.dungeonPassTime);
			dictionary.Add("abyssDungeonEnd_teamInfo", GetTeamCharacterInfo());
			reportEvent("abyss_dungeon_end", dictionary);
		}
	}

	private static List<Dictionary<string, object>> GetTeamCharacterInfo()
	{
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		if (Singleton<PlayerManager>.Get().Master != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem != null && Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection != null && Singleton<PlayerManager>.Get().Master.TeamSubSystem != null)
		{
			Team team = Singleton<PlayerManager>.Get().Master.TeamSubSystem.Current(ssReportDungeon.dungeonId);
			if (team != null && team.Standings != null)
			{
				Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
				foreach (Buddy buddy in collection)
				{
					if (buddy != null && !(buddy.BindChar == null) && buddy.BindChar.Data != null)
					{
						bool flag = team.Standings.ArrayContains(buddy);
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary.Add("deci_id", buddy.BindChar.Data.ID);
						dictionary.Add("deci_level", buddy.Level);
						dictionary.Add("deci_inTeam", flag);
						list.Add(dictionary);
					}
				}
			}
		}
		return list;
	}

	public static void FlashScreen()
	{
		if (!isLogLevelSkip(3))
		{
			reportEvent("flash_screen", new Dictionary<string, object> { { "flashScreen_open", true } });
		}
	}

	public static void BundleDownloadBegin(int size, string localVer, string targetVer)
	{
		if (!isLogLevelSkip(3))
		{
			reportEvent("bundle_download_begin", new Dictionary<string, object>
			{
				{ "bundleDownloadBegin_size", size },
				{ "bundleDownloadBegin_localVer", localVer },
				{ "bundleDownloadBegin_targetVer", targetVer }
			});
		}
	}

	public static void BundleDownloadEnd(int time)
	{
		if (!isLogLevelSkip(3))
		{
			reportEvent("bundle_download_end", new Dictionary<string, object> { { "bundleDownloadEnd_time", time } });
		}
	}

	public static void data_prepare()
	{
		if (!isLogLevelSkip(3))
		{
			reportEvent("data_prepare", new Dictionary<string, object> { { "dataPrepare_begin", true } });
		}
	}

	public static void login_begin()
	{
		if (!isLogLevelSkip(3))
		{
			reportEvent("login_begin", new Dictionary<string, object> { { "loginBegin_start", true } });
		}
	}

	public static void pv_play(int step)
	{
		if (!isLogLevelSkip(2))
		{
			reportEvent("pv_play", new Dictionary<string, object> { { "pvPlay_step", step } });
		}
	}

	public static void choose_sex(int sex)
	{
		if (!isLogLevelSkip(3))
		{
			reportEvent("choose_sex", new Dictionary<string, object> { { "chooseSex_sex", sex } });
		}
	}

	public static void create_name(string name)
	{
		if (!isLogLevelSkip(2))
		{
			reportEvent("create_name", new Dictionary<string, object> { { "createName_name", name } });
		}
	}

	public static void player_upgrade_level(int in_levelAfter)
	{
		if (!isLogLevelSkip(3))
		{
			reportEvent("player_upgrade_level", new Dictionary<string, object> { { "playerUpgradeLevel_newLevel", in_levelAfter } });
		}
	}

	public static void TutorialSystem(int tutorialId, int tutorialStepId)
	{
		if (!isLogLevelSkip(4))
		{
			reportEvent("tutorial_system", new Dictionary<string, object>
			{
				{ "tutorialSystem_tutorialId", tutorialId },
				{ "tutorialSystem_stepId", tutorialStepId }
			});
		}
	}

	public static void TutorialBattle(int dungeonId, string graphName, int ddgnIndex)
	{
		if (!isLogLevelSkip(4))
		{
			reportEvent("tutorial_battle", new Dictionary<string, object>
			{
				{ "tutorialBattle_dungeonId", dungeonId },
				{ "tutorialBattle_graphName", graphName },
				{ "tutorialBattle_ddgnIndex", ddgnIndex }
			});
		}
	}

	public static void ItemExchange(int in_id, int in_num)
	{
		if (!isLogLevelSkip(3))
		{
			reportEvent("item_exchange", new Dictionary<string, object>
			{
				{ "itemExchange_id", in_id },
				{ "itemExchange_num", in_num }
			});
		}
	}

	public static void BuyShopItem(int shopId, int citemId, int num, Protodata_buyPropsReturn data)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("shopBuy_id", shopId);
		dictionary.Add("shopBuy_number", num);
		dictionary.Add("shopBuy_typeGroup", GLMisc.GetShopItemTypeInfo(shopId));
		if (data != null)
		{
			dictionary.Add("shopBuy_itemUse", getItemInfo(data.usedItemList));
			dictionary.Add("shopBuy_itemGet", getItemInfo(data.getItemList));
		}
		if (!isLogLevelSkip(3))
		{
			reportEvent("shop_buy", dictionary);
		}
		MonoSingleton<ChannelSDKBridge>.Get().Singular_Event("shop_buy", new Dictionary<string, object>
		{
			{ "shopId", shopId },
			{ "citemId", citemId },
			{ "num", num }
		});
	}

	public static void CharacterUpgrade(int id, string name, int lvBefore, int lvAfter, ProtoData_UseItem[] useItem)
	{
		if (!isLogLevelSkip(3))
		{
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				{ "charaUpgrade_id", id },
				{ "charaUpgrade_name", name },
				{
					"charaUpgrade_itemUse",
					getItemInfo(useItem)
				},
				{ "charaUpgrade_levelBefore", lvBefore },
				{ "charaUpgrade_levelAfter", lvAfter }
			};
			reportEvent("chara_upgrade", properties);
		}
	}

	public static void CharacterAwake(int id, string name, int lvBefore, int lvAfter, ProtoData_UseItem[] useItem)
	{
		if (!isLogLevelSkip(3))
		{
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				{ "charaAwake_id", id },
				{ "charaAwake_name", name },
				{
					"charaAwake_itemUse",
					getItemInfo(useItem)
				},
				{ "charaAwake_levelBefore", lvBefore },
				{ "charaAwake_levelAfter", lvAfter }
			};
			reportEvent("chara_awake", properties);
		}
	}

	public static void SkillUpgrade(int id, string name, int skillId, int lvBefore, int lvAfter, ProtoData_UseItem[] useItem)
	{
		if (!isLogLevelSkip(3))
		{
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				{ "skillUpgrade_charaId", id },
				{ "skillUpgrade_charaName", name },
				{
					"skillUpgrade_itemUse",
					getItemInfo(useItem)
				},
				{ "skillUpgrade_skillId", skillId },
				{ "skillUpgrade_skillLevelBefore", lvBefore },
				{ "skillUpgrade_skillLevelAfter", lvAfter }
			};
			reportEvent("skill_upgrade", properties);
		}
	}

	public static void TalentUpgrade(int id, string name, TalentNode node, ProtoData_Item[] useItem)
	{
		if (!isLogLevelSkip(3) && node != null)
		{
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				{ "talentUpgrade_charaId", id },
				{ "talentUpgrade_charaName", name },
				{
					"talentUpgrade_itemUse",
					getItemInfo(useItem)
				},
				{
					"talentUpgrade_unlockId",
					node.Data.ID
				},
				{
					"talentUpgrade_unlockName",
					node.Data.name
				}
			};
			reportEvent("talent_upgrade", properties);
		}
	}

	public static void SuitUpgrade(CompSuitData suit, int lvBefore, int lvAfter, ProtoData_UseItem[] useItem)
	{
		if (!isLogLevelSkip(3) && suit.Valid())
		{
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				{
					"suitUpgrade_id",
					suit.Item.ID
				},
				{
					"suitUpgrade_name",
					suit.Item.name
				},
				{
					"suitUpgrade_seat",
					suit.Suit.seat
				},
				{
					"suitUpgrade_uid",
					suit.Proto.itemId
				},
				{
					"suitUpgrade_itemUse",
					getItemInfo(useItem)
				},
				{ "suitUpgrade_levelBefore", lvBefore },
				{ "suitUpgrade_levelAfter", lvAfter },
				{
					"suitUpgrade_ownerId",
					(suit.Owner != null && suit.Owner.Data != null) ? suit.Owner.Data.ID : 0
				},
				{
					"suitUpgrade_ownerName",
					(suit.Owner != null && !string.IsNullOrEmpty(suit.Owner.Name)) ? suit.Owner.Name : string.Empty
				}
			};
			reportEvent("suit_upgrade", properties);
		}
	}

	public static void LikeUpgrade(int id, string name, int lvBefore, int lvAfter, ProtoData_UseItem[] useItem)
	{
		if (!isLogLevelSkip(3))
		{
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				{ "likeUpgrade_charaId", id },
				{ "likeUpgrade_charaName", name },
				{
					"likeUpgrade_itemUse",
					getItemInfo(useItem)
				},
				{ "likeUpgrade_likeLevelBefore", lvBefore },
				{ "likeUpgrade_likeLevelAfter", lvAfter }
			};
			reportEvent("like_upgrade", properties);
		}
	}

	public static void NaniPlay()
	{
		if (!isLogLevelSkip(3) && !ssReportNani.name.IsNullOrEmpty())
		{
			if (ssReportNani.lineRead != ssReportNani.lineTotal)
			{
				Dictionary<string, object> properties = new Dictionary<string, object>
				{
					{
						"naniSkip_type",
						(ssReportNani.lineTotal < 15) ? "漫画" : "剧本"
					},
					{ "naniSkip_name", ssReportNani.name },
					{ "naniSkip_dungeonId", ssReportNani.dungeonId },
					{
						"naniSkip_dungeonTypeGroup",
						GLMisc.GetDungeonSubTypeInfo(ssReportNani.dungeonId)
					},
					{ "naniSkip_useTime", ssReportNani.TimeUse }
				};
				reportEvent("nani_skip", properties);
			}
			else
			{
				Dictionary<string, object> properties2 = new Dictionary<string, object>
				{
					{
						"naniComplete_type",
						(ssReportNani.lineTotal < 15) ? "漫画" : "剧本"
					},
					{ "naniComplete_name", ssReportNani.name },
					{ "naniComplete_dungeonId", ssReportNani.dungeonId },
					{
						"naniComplete_dungeonTypeGroup",
						GLMisc.GetDungeonSubTypeInfo(ssReportNani.dungeonId)
					},
					{ "naniComplete_useTime", ssReportNani.TimeUse }
				};
				reportEvent("nani_complete", properties2);
			}
		}
	}

	public static void DispatchReward(CompDispatch dispatch, ProtoData_Item[] reward)
	{
		if (!isLogLevelSkip(3) && dispatch.Valid())
		{
			List<Buddy> team = dispatch.Team;
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				{ "dispatchReward_id", dispatch.ID },
				{
					"dispatchReward_charaId1",
					(team != null && team.Count >= 1 && team.get_Item(0) != null) ? team.get_Item(0).ID : 0
				},
				{
					"dispatchReward_charaName1",
					(team != null && team.Count >= 1 && team.get_Item(0) != null) ? team.get_Item(0).BindChar.Name : string.Empty
				},
				{
					"dispatchReward_charaId2",
					(team != null && team.Count >= 2 && team.get_Item(1) != null) ? team.get_Item(1).ID : 0
				},
				{
					"dispatchReward_charaName2",
					(team != null && team.Count >= 2 && team.get_Item(1) != null) ? team.get_Item(1).BindChar.Name : string.Empty
				},
				{
					"dispatchReward_charaId3",
					(team != null && team.Count >= 3 && team.get_Item(2) != null) ? team.get_Item(2).ID : 0
				},
				{
					"dispatchReward_charaName3",
					(team != null && team.Count >= 3 && team.get_Item(2) != null) ? team.get_Item(2).BindChar.Name : string.Empty
				},
				{
					"dispatchReward_item",
					getItemInfo(reward)
				}
			};
			reportEvent("dispatch_reward", properties);
		}
	}

	public static void CoreUpgrade(long uid, int cItemId, int charaId, int level, ProtoData_UseItem[] useItems)
	{
		if (!isLogLevelSkip(3))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("equipUpgrade_uid", uid);
			dictionary.Add("equipUpgrade_id", cItemId);
			dictionary.Add("equipUpgrade_level", level);
			dictionary.Add("equipUpgrade_charaId", charaId);
			dictionary.Add("equipUpgrade_itemUse", getItemInfo(useItems));
			reportEvent("equip_upgrade", dictionary);
		}
	}

	public static void CoreAwake(long uid, int cItemId, int charaId, int level, ProtoData_UseItem[] useItems)
	{
		if (!isLogLevelSkip(3))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("equipAwake_uid", uid);
			dictionary.Add("equipAwake_id", cItemId);
			dictionary.Add("equipAwake_awakenLevel", level);
			dictionary.Add("equipAwake_charaId", charaId);
			dictionary.Add("equipAwake_itemUse", getItemInfo(useItems));
			reportEvent("equip_awake", dictionary);
		}
	}

	public static void CoreLevelBreak(ProtoData_Item protoData, int levelPre, int levelAfter, ProtoData_UseItem[] useItems)
	{
		if (!isLogLevelSkip(3) && protoData != null)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("equipBreak_uid", protoData.itemId);
			dictionary.Add("equipBreak_name", protoData.Csv.name);
			dictionary.Add("equipBreak_id", protoData.cItemId);
			dictionary.Add("equipBreak_breakLevelBefore", levelPre);
			dictionary.Add("equipBreak_breakLevelAfter", levelAfter);
			dictionary.Add("equipBreak_itemUse", getItemInfo(useItems));
			reportEvent("equip_break", dictionary);
		}
	}

	public static void ShowGrilSet(ShowGirl showGril)
	{
		if (!isLogLevelSkip(3) && showGril != null && !(showGril.Core == null))
		{
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				{
					"showGirlSet_id",
					showGril.Core.Data.ID
				},
				{
					"showGirlSet_name",
					showGril.Core.Name
				},
				{
					"showGirlSet_scene",
					(int)showGril.Scene
				}
			};
			reportEvent("show_girl_set", properties);
		}
	}

	public static void ActivityBossScore(int score)
	{
		if (!isLogLevelSkip(1))
		{
			Dictionary<string, object> properties = new Dictionary<string, object> { { "activityBossScore_score", score } };
			reportEvent("activity_boss_score", properties);
		}
	}

	public static void VoiceCheck(GameData_CharacterVoice voice)
	{
		if (!isLogLevelSkip(3) && voice != null)
		{
			GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(voice.charaId);
			if (data != null)
			{
				Dictionary<string, object> properties = new Dictionary<string, object>
				{
					{ "charaVoice_charaId", data.ID },
					{ "charaVoice_charaName", data.name },
					{ "charaVoice_voiceId", voice.ID }
				};
				reportEvent("chara_voice", properties);
			}
		}
	}

	public static void New_login(int loginStep)
	{
		if (!isLogLevelSkip(2) && isFirstAfterInstall())
		{
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				{ "newLogin_loginStep", loginStep },
				{
					"newLogin_parentChannel",
					MonoSingleton<ChannelSDKBridge>.Valid() ? MonoSingleton<ChannelSDKBridge>.Get().GetParentChannelType() : "NA"
				},
				{
					"newLogin_channel",
					MonoSingleton<ChannelSDKBridge>.Valid() ? MonoSingleton<ChannelSDKBridge>.Get().GetChannelType() : (-1)
				},
				{
					"newLogin_someId",
					GLMisc.GetPlayerSomeId()
				}
			};
			reportEvent("new_login", properties);
		}
	}

	public static void New_dir(string serverName)
	{
		if (!isLogLevelSkip(2) && isFirstAfterInstall())
		{
			string value = (serverName.IsNullOrEmpty() ? "noName" : serverName);
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				{ "newDir_serverName", value },
				{
					"newLogin_parentChannel",
					MonoSingleton<ChannelSDKBridge>.Valid() ? MonoSingleton<ChannelSDKBridge>.Get().GetParentChannelType() : "NA"
				},
				{
					"newLogin_channel",
					MonoSingleton<ChannelSDKBridge>.Valid() ? MonoSingleton<ChannelSDKBridge>.Get().GetChannelType() : (-1)
				},
				{
					"newLogin_someId",
					GLMisc.GetPlayerSomeId()
				}
			};
			reportEvent("new_dir", properties);
		}
	}

	public static void New_step(string currentStep, string extraInfo = "NA")
	{
		if (!isLogLevelSkip(2) && isFirstAfterInstall())
		{
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				{
					"newStep_current",
					currentStep.IsNullOrEmpty() ? "NA" : currentStep
				},
				{ "newStep_extraInfo", extraInfo },
				{
					"newStep_parentChannel",
					MonoSingleton<ChannelSDKBridge>.Valid() ? MonoSingleton<ChannelSDKBridge>.Get().GetParentChannelType() : "NA"
				},
				{
					"newStep_channel",
					MonoSingleton<ChannelSDKBridge>.Valid() ? MonoSingleton<ChannelSDKBridge>.Get().GetChannelType() : (-1)
				},
				{
					"newStep_someId",
					GLMisc.GetPlayerSomeId()
				}
			};
			reportEvent("new_step", properties);
		}
	}

	public static void RogueTalentActive(List<int> ids, int count)
	{
		if (isLogLevelSkip(3))
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < ids.Count; i++)
		{
			GameData_RogueTalent data = Singleton<DataHub>.Get().GetData<GameData_RogueTalent>(ids.get_Item(i));
			if (data != null)
			{
				list2.Add(data.name);
			}
			else
			{
				list2.Add("0");
			}
			list.Add(ids.get_Item(i).ToString());
		}
		dictionary.Add("rogueTalent_id", list.ToArray());
		dictionary.Add("rogueTalent_name", list2.ToArray());
		dictionary.Add("rogueTalent_count", count);
		reportEvent("rogue_talent", dictionary);
	}

	public static void RogueSelectRogueBuff(ProtoData_Rogue_challengeStart__base challengeBase, int buffId, string name, int quality, string source)
	{
		if (!isLogLevelSkip(3) && challengeBase != null && challengeBase.tempBagChange != null && challengeBase.tempBagChange.Length != 0)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("rogueBuff_rogueType", challengeBase.area);
			dictionary.Add("rogueBuff_rogueDiff", challengeBase.difficulty);
			GameData_Rogue rogueData = DataMisc.GetRogueData(challengeBase.area, challengeBase.difficulty);
			if (rogueData != null)
			{
				dictionary.Add("rogueBuff_rogueId", rogueData.ID);
			}
			dictionary.Add("rogueBuff_rogueFloor", challengeBase.floor);
			dictionary.Add("rogueBuff_id", buffId);
			dictionary.Add("rogueBuff_name", name);
			dictionary.Add("rogueBuff_quality", quality);
			dictionary.Add("rogueBuff_source", source);
			reportEvent("rogue_buff", dictionary);
		}
	}

	public static void ArchiveCheckOpen(Buddy buddy)
	{
		if (buddy != null)
		{
			_checkFileBuddy = buddy;
			_checkFileTime = Time.realtimeSinceStartup;
		}
	}

	public static void ArchiveCheckClose(Buddy buddy)
	{
		if (buddy != null && _checkFileBuddy == buddy && buddy.BindChar != null && _checkFileTime > 0f)
		{
			float num = Time.realtimeSinceStartup - _checkFileTime;
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				{ "charaArchive_charaId", buddy.ID },
				{
					"charaArchive_charaName",
					buddy.BindChar.Name
				},
				{ "charaArchive_time", num }
			};
			if (!isLogLevelSkip(3))
			{
				reportEvent("chara_archive", properties);
			}
		}
		_checkFileTime = 0f;
		_checkFileBuddy = null;
	}

	public static void EvaluateCheckOpen(Buddy buddy)
	{
		if (buddy != null)
		{
			_checkEvaBuddy = buddy;
			_checkEvaTime = Time.realtimeSinceStartup;
		}
	}

	public static void EvaluateCheckClose(Buddy buddy)
	{
		if (buddy != null && _checkEvaBuddy == buddy && buddy.BindChar != null && _checkEvaTime > 0f)
		{
			float num = Time.realtimeSinceStartup - _checkEvaTime;
			Dictionary<string, object> properties = new Dictionary<string, object>
			{
				{ "charaEvaluate_charaId", buddy.ID },
				{
					"charaEvaluate_charaName",
					buddy.BindChar.Name
				},
				{ "charaEvaluate_time", num }
			};
			if (!isLogLevelSkip(3))
			{
				reportEvent("chara_evaluate", properties);
			}
		}
		_checkEvaTime = 0f;
		_checkEvaBuddy = null;
	}

	public static void gacha_lottery(int poolId, int count, ProtoData_Item[] useItems, List<ProtoData_Item> resultItems)
	{
		if (isLogLevelSkip(2))
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("gachaLottery_pool", poolId);
		dictionary.Add("gachaLottery_count", count);
		Singleton<DataHub>.Get().GetDataList(out List<GameData_GachaDetail> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).detailId == poolId)
			{
				dictionary.Add("gachaLottery_name", dataList.get_Item(i).name);
				break;
			}
		}
		dictionary.Add("gachaLottery_itemUse", getItemInfo(useItems));
		StringBuilder stringBuilder = new StringBuilder();
		if (resultItems != null)
		{
			for (int j = 0; j < resultItems.Count; j++)
			{
				GameData_Item csv = resultItems.get_Item(j).Csv;
				if (csv != null)
				{
					stringBuilder.Append(csv.name + ",");
				}
			}
		}
		dictionary.Add("gachaLottery_result", stringBuilder.ToString());
		dictionary.Add("gachaLottery_itemGet", getItemInfo(resultItems));
		reportEvent("gacha_lottery", dictionary);
	}

	public static void task_reward(EnumTaskType taskType, List<int> taskIdList, List<ProtoData_Item> getItemList)
	{
		if (isLogLevelSkip(3))
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		string value = "";
		switch (taskType)
		{
		case EnumTaskType.DailyActive:
			value = "每日任务";
			break;
		case EnumTaskType.WeeklyActive:
			value = "每周任务";
			break;
		case EnumTaskType.Achieve:
			value = "成就";
			break;
		case EnumTaskType.CharacterBreak:
			value = "角色档案";
			break;
		case EnumTaskType.NewPlayer:
			value = "启行指南";
			break;
		case EnumTaskType.ActivityTask:
			value = "主线任务";
			break;
		case EnumTaskType.PassportTask:
			value = "通行证";
			break;
		}
		dictionary.Add("taskReward_type", value);
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < taskIdList.Count; i++)
		{
			TaskData task = Singleton<TaskManager>.Get().GetTask(taskIdList.get_Item(i));
			if (task != null)
			{
				list.Add(task.name);
			}
			else
			{
				list.Add("0");
			}
			list2.Add(taskIdList.get_Item(i).ToString());
		}
		dictionary.Add("taskReward_name", list.ToArray());
		dictionary.Add("taskReward_id", list2.ToArray());
		dictionary.Add("taskReward_itemGet", getItemInfo(getItemList));
		reportEvent("task_reward", dictionary);
	}

	public static void dungeon_sweep(int in_dungeonId, int in_count, ProtoData_DungeonGeneralResult[] in_arrData)
	{
		if (isLogLevelSkip(3) || in_arrData == null)
		{
			return;
		}
		GameData_DungeonEx data = Singleton<DataHub>.Get().GetData<GameData_DungeonEx>(in_dungeonId);
		if (data == null)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("dungeonSweep_systemId", data.systemOpen);
		CSV_systemOpen cSV_systemOpen = ClientCsvCacheSystem.Get_systemOpen(data.systemOpen);
		if (cSV_systemOpen != null && !cSV_systemOpen.title.IsNullOrEmpty())
		{
			dictionary.Add("dungeonSweep_systemName", cSV_systemOpen.title);
		}
		else
		{
			dictionary.Add("dungeonSweep_systemName", "NA");
		}
		dictionary.Add("dungeonSweep_typeGroup", GLMisc.GetDungeonSubTypeInfo(in_dungeonId));
		dictionary.Add("dungeonSweep_id", in_dungeonId);
		dictionary.Add("dungeonSweep_count", in_count);
		List<ProtoData_UseItem> list = new List<ProtoData_UseItem>();
		List<ProtoData_Item> list2 = new List<ProtoData_Item>();
		List<ProtoData_LikeResult> list3 = new List<ProtoData_LikeResult>();
		foreach (ProtoData_DungeonGeneralResult protoData_DungeonGeneralResult in in_arrData)
		{
			if (protoData_DungeonGeneralResult == null)
			{
				continue;
			}
			if (protoData_DungeonGeneralResult.useItemList != null)
			{
				for (int j = 0; j < protoData_DungeonGeneralResult.useItemList.Length; j++)
				{
					if (protoData_DungeonGeneralResult.useItemList[j] != null)
					{
						list.Add(protoData_DungeonGeneralResult.useItemList[j]);
					}
				}
			}
			if (protoData_DungeonGeneralResult.reward != null)
			{
				if (protoData_DungeonGeneralResult.reward.items != null)
				{
					for (int k = 0; k < protoData_DungeonGeneralResult.reward.items.Length; k++)
					{
						if (protoData_DungeonGeneralResult.reward.items[k] != null)
						{
							list2.Add(protoData_DungeonGeneralResult.reward.items[k]);
						}
					}
				}
				if (protoData_DungeonGeneralResult.reward.first != null)
				{
					for (int l = 0; l < protoData_DungeonGeneralResult.reward.first.Length; l++)
					{
						if (protoData_DungeonGeneralResult.reward.first[l] != null)
						{
							list2.Add(protoData_DungeonGeneralResult.reward.first[l]);
						}
					}
				}
				if (protoData_DungeonGeneralResult.reward.extra != null)
				{
					for (int m = 0; m < protoData_DungeonGeneralResult.reward.extra.Length; m++)
					{
						if (protoData_DungeonGeneralResult.reward.extra[m] != null)
						{
							list2.Add(protoData_DungeonGeneralResult.reward.extra[m]);
						}
					}
				}
				if (protoData_DungeonGeneralResult.reward.effect != null)
				{
					for (int n = 0; n < protoData_DungeonGeneralResult.reward.effect.Length; n++)
					{
						if (protoData_DungeonGeneralResult.reward.effect[n] != null)
						{
							list2.Add(protoData_DungeonGeneralResult.reward.effect[n]);
						}
					}
				}
				if (protoData_DungeonGeneralResult.reward.star != null)
				{
					for (int num = 0; num < protoData_DungeonGeneralResult.reward.star.Length; num++)
					{
						if (protoData_DungeonGeneralResult.reward.star[num] != null)
						{
							list2.Add(protoData_DungeonGeneralResult.reward.star[num]);
						}
					}
				}
				if (protoData_DungeonGeneralResult.reward.activity != null)
				{
					if (protoData_DungeonGeneralResult.reward.activity.multip != null)
					{
						for (int num2 = 0; num2 < protoData_DungeonGeneralResult.reward.activity.multip.Length; num2++)
						{
							if (protoData_DungeonGeneralResult.reward.activity.multip[num2] != null)
							{
								list2.Add(protoData_DungeonGeneralResult.reward.activity.multip[num2]);
							}
						}
					}
					if (protoData_DungeonGeneralResult.reward.activity.extra != null)
					{
						for (int num3 = 0; num3 < protoData_DungeonGeneralResult.reward.activity.extra.Length; num3++)
						{
							if (protoData_DungeonGeneralResult.reward.activity.extra[num3] != null)
							{
								list2.Add(protoData_DungeonGeneralResult.reward.activity.extra[num3]);
							}
						}
					}
				}
			}
			if (protoData_DungeonGeneralResult.likeInfo == null)
			{
				continue;
			}
			for (int num4 = 0; num4 < protoData_DungeonGeneralResult.likeInfo.Length; num4++)
			{
				ProtoData_LikeResult protoData_LikeResult = protoData_DungeonGeneralResult.likeInfo[num4];
				if (protoData_LikeResult != null)
				{
					list3.Add(protoData_LikeResult);
				}
			}
		}
		List<ProtoData_LikeResult> list4 = new List<ProtoData_LikeResult>();
		for (int num5 = 0; num5 < list3.Count; num5++)
		{
			ProtoData_LikeResult protoData_LikeResult2 = list3.get_Item(num5);
			if (protoData_LikeResult2 == null)
			{
				continue;
			}
			bool flag = false;
			for (int num6 = 0; num6 < list4.Count; num6++)
			{
				if (list4.get_Item(num6).id == protoData_LikeResult2.id)
				{
					flag = true;
					list4.get_Item(num6).addExp += protoData_LikeResult2.addExp;
				}
			}
			if (!flag)
			{
				list4.Add(new ProtoData_LikeResult
				{
					addExp = protoData_LikeResult2.addExp,
					id = protoData_LikeResult2.id,
					curExp = protoData_LikeResult2.curExp,
					newLevel = protoData_LikeResult2.newLevel
				});
			}
		}
		dictionary.Add("dungeonSweep_itemUse", getItemInfo(list));
		dictionary.Add("dungeonSweep_itemGet", getItemInfo(list2));
		List<Dictionary<string, object>> list5 = new List<Dictionary<string, object>>();
		for (int num7 = 0; num7 < list3.Count; num7++)
		{
			ProtoData_LikeResult protoData_LikeResult3 = list3.get_Item(num7);
			if (protoData_LikeResult3 != null)
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.Add("delk_charaID", protoData_LikeResult3.id);
				dictionary2.Add("delk_add", protoData_LikeResult3.addExp);
				list5.Add(dictionary2);
			}
		}
		dictionary.Add("dungeonSweep_like", list5);
		reportEvent("dungeon_sweep", dictionary);
	}

	public static void PayRequest(string orderId, string productId, string currency, float amount)
	{
		bool flag = false;
		Ctrl_Shop controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
		if (controller != null)
		{
			flag = controller.GetTotalRechargeNum() > 0;
		}
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByProductKey(productId);
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			{ "payCheckout_order", orderId },
			{ "payCheckout_pid", productId },
			{
				"payCheckout_cny",
				(cSV_shopPay != null) ? ((float)cSV_shopPay.amount_cny / 100f) : 0f
			},
			{ "payCheckout_first", flag },
			{
				"payCheckout_shopType",
				GetPayProductType(productId)
			},
			{ "payCheckout_currency", currency },
			{ "payCheckout_amount", amount }
		};
		if (!isLogLevelSkip(2))
		{
			reportEvent("pay_checkout", dictionary);
		}
		MonoSingleton<ChannelSDKBridge>.Get().Singular_Event("pay_checkout", dictionary);
	}

	public static void PaySuccess(string orderId, string productId, string currency, float amount, CSV_shopPay dataPay)
	{
		if (!isLogLevelSkip(1) && !orderId.IsNullOrEmpty() && !productId.IsNullOrEmpty() && !currency.IsNullOrEmpty() && dataPay != null)
		{
			bool flag = false;
			Ctrl_Shop controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Shop>();
			if (controller != null)
			{
				flag = controller.GetTotalRechargeNum() > 0;
			}
			reportEvent("pay_success", new Dictionary<string, object>
			{
				{ "paySuccess_order", orderId },
				{ "paySuccess_pid", productId },
				{
					"paySuccess_cny",
					(float)dataPay.amount_cny / 100f
				},
				{ "paySuccess_first", flag },
				{
					"paySuccess_shopType",
					GetPayProductType(productId)
				},
				{ "paySuccess_currency", currency },
				{ "paySuccess_amount", amount }
			});
			setUserData_addPay(amount);
		}
	}

	public static void PayGetResult(string orderId, string productId)
	{
		if (!isLogLevelSkip(1))
		{
			if (orderId.IsNullOrEmpty())
			{
				orderId = "NA";
			}
			if (productId.IsNullOrEmpty())
			{
				productId = "NA";
			}
			float num = 0f;
			CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByProductKey(productId);
			if (cSV_shopPay != null)
			{
				num = (float)cSV_shopPay.amount_cny / 100f;
			}
			reportEvent("pay_getResult", new Dictionary<string, object>
			{
				{ "payGetResult_order", orderId },
				{ "payGetResult_pid", productId },
				{ "payGetResult_cny", num },
				{
					"payGetResult_shopType",
					GetPayProductType(productId)
				}
			});
			setUserData_addGetResultPay(num);
		}
	}

	public static void DungeonEnd(ProtoData_Rogue_battleFinish data)
	{
		if (data == null)
		{
			return;
		}
		List<ProtoData_UseItem> useItem = new List<ProtoData_UseItem>();
		List<ProtoData_Item> list = new List<ProtoData_Item>();
		if (data.data != null)
		{
			if (data.data.extra_output != null)
			{
				for (int i = 0; i < data.data.extra_output.Length; i++)
				{
					if (data.data.extra_output[i] != null)
					{
						list.Add(data.data.extra_output[i]);
					}
				}
			}
			if (data.data.treasure_output != null)
			{
				for (int j = 0; j < data.data.treasure_output.Length; j++)
				{
					if (data.data.treasure_output[j] != null)
					{
						list.Add(data.data.treasure_output[j]);
					}
				}
			}
			if (data.data.treasure_output_extra != null)
			{
				for (int k = 0; k < data.data.treasure_output_extra.Length; k++)
				{
					if (data.data.treasure_output_extra[k] != null)
					{
						list.Add(data.data.treasure_output_extra[k]);
					}
				}
			}
		}
		DungeonEnd(useItem, list, null, isLogLevelSkip(3));
	}

	public static void DungeonEnd(ProtoData_DungeonGeneralResult data)
	{
		if (data == null)
		{
			return;
		}
		List<ProtoData_UseItem> list = new List<ProtoData_UseItem>();
		List<ProtoData_Item> list2 = new List<ProtoData_Item>();
		if (data.useItemList != null)
		{
			for (int i = 0; i < data.useItemList.Length; i++)
			{
				if (data.useItemList[i] != null)
				{
					list.Add(data.useItemList[i]);
				}
			}
		}
		if (data.reward != null)
		{
			if (data.reward.items != null)
			{
				for (int j = 0; j < data.reward.items.Length; j++)
				{
					if (data.reward.items[j] != null)
					{
						list2.Add(data.reward.items[j]);
					}
				}
			}
			if (data.reward.first != null)
			{
				for (int k = 0; k < data.reward.first.Length; k++)
				{
					if (data.reward.first[k] != null)
					{
						list2.Add(data.reward.first[k]);
					}
				}
			}
			if (data.reward.extra != null)
			{
				for (int l = 0; l < data.reward.extra.Length; l++)
				{
					if (data.reward.extra[l] != null)
					{
						list2.Add(data.reward.extra[l]);
					}
				}
			}
			if (data.reward.effect != null)
			{
				for (int m = 0; m < data.reward.effect.Length; m++)
				{
					if (data.reward.effect[m] != null)
					{
						list2.Add(data.reward.effect[m]);
					}
				}
			}
			if (data.reward.star != null)
			{
				for (int n = 0; n < data.reward.star.Length; n++)
				{
					if (data.reward.star[n] != null)
					{
						list2.Add(data.reward.star[n]);
					}
				}
			}
			if (data.reward.activity != null)
			{
				if (data.reward.activity.multip != null)
				{
					for (int num = 0; num < data.reward.activity.multip.Length; num++)
					{
						if (data.reward.activity.multip[num] != null)
						{
							list2.Add(data.reward.activity.multip[num]);
						}
					}
				}
				if (data.reward.activity.extra != null)
				{
					for (int num2 = 0; num2 < data.reward.activity.extra.Length; num2++)
					{
						if (data.reward.activity.extra[num2] != null)
						{
							list2.Add(data.reward.activity.extra[num2]);
						}
					}
				}
			}
		}
		DungeonEnd(list, list2, data.likeInfo, isLogLevelSkip(3));
	}

	public static void DungeonEnd(ProtoData_DungeonDramaResult data)
	{
		if (data == null)
		{
			return;
		}
		List<ProtoData_UseItem> list = new List<ProtoData_UseItem>();
		List<ProtoData_Item> list2 = new List<ProtoData_Item>();
		if (data.firstUseItems != null)
		{
			for (int i = 0; i < data.firstUseItems.Length; i++)
			{
				if (data.firstUseItems[i] != null)
				{
					list.Add(data.firstUseItems[i]);
				}
			}
		}
		if (data.firstRewards != null)
		{
			for (int j = 0; j < data.firstRewards.Length; j++)
			{
				if (data.firstRewards[j] != null)
				{
					list2.Add(data.firstRewards[j]);
				}
			}
		}
		DungeonEnd(list, list2, data.likeInfo, isLogLevelSkip(3));
	}

	public static void DungeonEnd(ProtoData_Tower__dungeonSettle data)
	{
		if (data == null)
		{
			return;
		}
		List<ProtoData_UseItem> useItem = new List<ProtoData_UseItem>();
		List<ProtoData_Item> list = new List<ProtoData_Item>();
		if (data.reward != null)
		{
			for (int i = 0; i < data.reward.Length; i++)
			{
				if (data.reward[i] != null)
				{
					list.Add(data.reward[i]);
				}
			}
		}
		DungeonEnd(useItem, list, null, isLogLevelSkip(3));
	}

	public static void DungeonEnd(ProtoData_BountyEvent_DungeonResult data)
	{
		if (data == null)
		{
			return;
		}
		List<ProtoData_UseItem> list = new List<ProtoData_UseItem>();
		List<ProtoData_Item> list2 = new List<ProtoData_Item>();
		if (data.useItemList != null)
		{
			for (int i = 0; i < data.useItemList.Length; i++)
			{
				if (data.useItemList[i] != null)
				{
					list.Add(data.useItemList[i]);
				}
			}
		}
		if (data.gradeAddItemList != null)
		{
			for (int j = 0; j < data.gradeAddItemList.Length; j++)
			{
				if (data.gradeAddItemList[j] != null)
				{
					list2.Add(data.gradeAddItemList[j]);
				}
			}
		}
		if (data.starAddItemlist != null)
		{
			for (int k = 0; k < data.starAddItemlist.Length; k++)
			{
				if (data.starAddItemlist[k] != null)
				{
					list2.Add(data.starAddItemlist[k]);
				}
			}
		}
		DungeonEnd(list, list2, null, isLogLevelSkip(3));
	}

	public static void DungeonEnd(ProtoData_CharacterActivity_Boss_Result[] dataNoUse)
	{
		List<ProtoData_UseItem> useItem = new List<ProtoData_UseItem>();
		List<ProtoData_Item> getItem = new List<ProtoData_Item>();
		DungeonEnd(useItem, getItem, null, isLogLevelSkip(1));
	}

	public static void DungeonEnd(ProtoData_NewAbyss_EndResult newAbyssResult)
	{
		List<ProtoData_UseItem> useItem = new List<ProtoData_UseItem>();
		List<ProtoData_Item> getItem = new List<ProtoData_Item>();
		DungeonEnd(useItem, getItem, null, isLogLevelSkip(1));
	}

	public static void DungeonEnd(List<ProtoData_UseItem> useItem, List<ProtoData_Item> getItem, ProtoData_LikeResult[] like, bool skip)
	{
		if (ssReportDungeon.dungeonId < 0 || !MonoSingleton<DungeonSwitchMgr>.Valid() || MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext() == null)
		{
			return;
		}
		DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
		if (dungeonContext.DungeonGameData == null || dungeonContext.DungeonGameData.subType == 3)
		{
			return;
		}
		GameData_DungeonEx data = Singleton<DataHub>.Get().GetData<GameData_DungeonEx>(ssReportDungeon.dungeonId);
		if (data == null)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("dungeonEnd_systemId", data.systemOpen);
		CSV_systemOpen cSV_systemOpen = ClientCsvCacheSystem.Get_systemOpen(data.systemOpen);
		if (cSV_systemOpen != null && !cSV_systemOpen.title.IsNullOrEmpty())
		{
			dictionary.Add("dungeonEnd_systemName", cSV_systemOpen.title);
		}
		else
		{
			dictionary.Add("dungeonEnd_systemName", "NA");
		}
		dictionary.Add("dungeonEnd_typeGroup", GLMisc.GetDungeonSubTypeInfo(ssReportDungeon.dungeonId));
		dictionary.Add("dungeonEnd_id", ssReportDungeon.dungeonId);
		dictionary.Add("dungeonEnd_autoAssist", Singleton<GameSettingManager>.Get().CameraAutoAssist);
		dictionary.Add("dungeonEnd_timeReal", (int)(Time.realtimeSinceStartup - dungeonContext.DungeonEnterRealTime));
		dictionary.Add("dungeonEnd_itemUse", getItemInfo(useItem));
		dictionary.Add("dungeonEnd_itemGet", getItemInfo(getItem));
		dictionary.Add("dungeonEnd_win", dungeonContext.IsWin);
		dictionary.Add("dungeonEnd_first", Singleton<DungeonDataManager>.Get().IsDungeonPassed(ssReportDungeon.dungeonId));
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
		if (manualCombatTeam != null && manualCombatTeam.Members != null)
		{
			List<Member> members = manualCombatTeam.Members;
			for (int i = 0; i < members.Count; i++)
			{
				if (members.get_Item(i) == null || members.get_Item(i).combater == null || members.get_Item(i).combater.Analysis == null || !(members.get_Item(i).combater.BindChar != null) || members.get_Item(i).combater.BindChar.OwnerBuddy == null)
				{
					continue;
				}
				Buddy ownerBuddy = members.get_Item(i).combater.BindChar.OwnerBuddy;
				if (ownerBuddy == null || ownerBuddy.BindChar == null || ownerBuddy.BindChar.Data == null)
				{
					continue;
				}
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.Add("deci_id", ownerBuddy.BindChar.Data.ID);
				dictionary2.Add("deci_name", ownerBuddy.BindChar.Data.name);
				dictionary2.Add("deci_level", ownerBuddy.Level);
				dictionary2.Add("deci_awaken", ownerBuddy.Awaken);
				dictionary2.Add("deci_battleHp", members.get_Item(i).combater.Hp);
				dictionary2.Add("deci_battleAttack", members.get_Item(i).combater.Analysis.Attack);
				dictionary2.Add("deci_battleMaxDamage", members.get_Item(i).combater.Analysis.MaxDamage);
				dictionary2.Add("deci_battleAvgDamage", members.get_Item(i).combater.Analysis.AvgDamage);
				dictionary2.Add("deci_battleMinHurt", members.get_Item(i).combater.Analysis.MinHurt);
				ProtoData_Item item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(ownerBuddy.EquipWear[EnumEquipSlot.Core]);
				if (item != null && item.CsvData() != null)
				{
					dictionary2.Add("deci_coreId", item.CsvData().ID);
					dictionary2.Add("deci_coreLevel", item.level);
					dictionary2.Add("deci_coreRare", item.CsvData().rare);
				}
				for (int j = 1; j <= GlobalConfig.SUIT_SEAT_MAX; j++)
				{
					item = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(ownerBuddy.EquipWear[(EnumSuitSlot)j]);
					if (item != null && item.CsvData() != null)
					{
						dictionary2.Add("deci_suitId" + j, item.CsvData().ID);
						dictionary2.Add("deci_suitLevel" + j, item.level);
						dictionary2.Add("deci_suitRare" + j, item.CsvData().rare);
					}
				}
				list.Add(dictionary2);
			}
			dictionary.Add("dungeonEnd_chara", list);
		}
		if (like != null)
		{
			List<Dictionary<string, object>> list2 = new List<Dictionary<string, object>>();
			foreach (ProtoData_LikeResult protoData_LikeResult in like)
			{
				if (protoData_LikeResult != null)
				{
					Dictionary<string, object> dictionary3 = new Dictionary<string, object>();
					dictionary3.Add("delk_charaID", protoData_LikeResult.id);
					dictionary3.Add("delk_add", protoData_LikeResult.addExp);
					list2.Add(dictionary3);
				}
			}
			dictionary.Add("dungeonEnd_like", list2);
		}
		if (!skip)
		{
			reportEvent("dungeon_end2", dictionary);
		}
		SetUserData();
		MonoSingleton<ChannelSDKBridge>.Get().Singular_Event("dungeon_end", dictionary);
		MonoSingleton<ChannelSDKBridge>.Get().Tp2GetReportData2();
	}

	private static List<Dictionary<string, object>> getItemInfo(ProtoData_UseItem[] in_item)
	{
		List<ProtoData_UseItem> list = new List<ProtoData_UseItem>();
		if (in_item != null)
		{
			for (int i = 0; i < in_item.Length; i++)
			{
				if (in_item[i] != null)
				{
					list.Add(in_item[i]);
				}
			}
		}
		return getItemInfo(list);
	}

	private static List<Dictionary<string, object>> getItemInfo(List<ProtoData_UseItem> in_listItem)
	{
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		if (in_listItem != null)
		{
			List<ProtoData_UseItem> list2 = new List<ProtoData_UseItem>();
			for (int i = 0; i < in_listItem.Count; i++)
			{
				ProtoData_UseItem protoData_UseItem = in_listItem.get_Item(i);
				if (protoData_UseItem == null)
				{
					continue;
				}
				bool flag = false;
				for (int j = 0; j < list2.Count; j++)
				{
					if (list2.get_Item(j).cItemId == protoData_UseItem.cItemId)
					{
						flag = true;
						list2.get_Item(j).itemNum += protoData_UseItem.itemNum;
					}
				}
				if (!flag)
				{
					list2.Add(new ProtoData_UseItem
					{
						cItemId = protoData_UseItem.cItemId,
						itemNum = protoData_UseItem.itemNum,
						itemId = protoData_UseItem.itemId,
						level = protoData_UseItem.level
					});
				}
			}
			for (int k = 0; k < list2.Count; k++)
			{
				ProtoData_UseItem protoData_UseItem2 = list2.get_Item(k);
				if (protoData_UseItem2 != null)
				{
					GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(protoData_UseItem2.cItemId);
					if (data != null)
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary.Add("item_id", protoData_UseItem2.cItemId);
						dictionary.Add("item_name", data.name);
						dictionary.Add("item_number", protoData_UseItem2.itemNum);
						list.Add(dictionary);
					}
				}
			}
		}
		return list;
	}

	private static List<Dictionary<string, object>> getItemInfo(ProtoData_Item[] in_item)
	{
		List<ProtoData_Item> list = new List<ProtoData_Item>();
		if (in_item != null)
		{
			for (int i = 0; i < in_item.Length; i++)
			{
				if (in_item[i] != null)
				{
					list.Add(in_item[i]);
				}
			}
		}
		return getItemInfo(list);
	}

	private static List<Dictionary<string, object>> getItemInfo(List<ProtoData_Item> in_listItem)
	{
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		if (in_listItem != null)
		{
			List<ProtoData_Item> list2 = new List<ProtoData_Item>();
			for (int i = 0; i < in_listItem.Count; i++)
			{
				ProtoData_Item protoData_Item = in_listItem.get_Item(i);
				if (protoData_Item == null)
				{
					continue;
				}
				bool flag = false;
				for (int j = 0; j < list2.Count; j++)
				{
					if (list2.get_Item(j).cItemId == protoData_Item.cItemId)
					{
						flag = true;
						list2.get_Item(j).itemNum += protoData_Item.itemNum;
					}
				}
				if (!flag)
				{
					list2.Add(new ProtoData_Item(protoData_Item.cItemId, protoData_Item.itemNum));
				}
			}
			for (int k = 0; k < list2.Count; k++)
			{
				ProtoData_Item protoData_Item2 = list2.get_Item(k);
				if (protoData_Item2 != null)
				{
					GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(protoData_Item2.cItemId);
					if (data != null)
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						dictionary.Add("item_id", protoData_Item2.cItemId);
						dictionary.Add("item_name", data.name);
						dictionary.Add("item_number", protoData_Item2.itemNum);
						list.Add(dictionary);
					}
				}
			}
		}
		return list;
	}

	private static string GetPayProductType(string productKey)
	{
		CSV_shopPay cSV_shopPay = ClientCsvCacheSystem.Get_shopPayByProductKey(productKey);
		if (cSV_shopPay == null)
		{
			return "";
		}
		if (cSV_shopPay.type == 1)
		{
			return "直充";
		}
		if (cSV_shopPay.type == 2)
		{
			return "月卡";
		}
		if (cSV_shopPay.type == 4)
		{
			return "通行证";
		}
		if (cSV_shopPay.shop_id > 0)
		{
			CSV_shop cSV_shop = ClientCsvCacheSystem.Get_shop(cSV_shopPay.shop_id);
			if (cSV_shop != null && cSV_shop.shop_id > 0)
			{
				if (cSV_shop.shop_id == 201)
				{
					return "新人礼包";
				}
				if (cSV_shop.shop_id == 202)
				{
					return "等级礼包";
				}
				if (cSV_shop.shop_id == 203)
				{
					return "永久礼包";
				}
			}
		}
		return "";
	}

	private static bool isLogLevelSkip(int in_myLevel)
	{
		if (VGMain.SCI != null)
		{
			return in_myLevel >= VGMain.SCI.ssLevel;
		}
		return false;
	}

	private static bool isFirstAfterInstall()
	{
		if (!PlayerPrefs.HasKey(_NAME_FIRST_INSTALL))
		{
			return true;
		}
		return false;
	}

	public static void MarkFirstAfterInstall()
	{
		PlayerPrefs.SetInt(_NAME_FIRST_INSTALL, 1);
	}
}
