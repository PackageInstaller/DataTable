using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.WorldMap;
using ProBuilder2.Common;
using UnityEngine;

public class CommandLineModuleNet : CommandLineModule
{
	public class GMCmdTask : NetWorkTransactionTask
	{
		private string m_cmdStr;

		private int m_result = int.MinValue;

		public int Result
		{
			get
			{
				return m_result;
			}
			set
			{
				m_result = value;
			}
		}

		public GMCmdTask(string _1)
		{
			m_cmdStr = _1;
			m_blockedUI = false;
		}

		protected override void RegisterNetworkEvent()
		{
			base.RegisterNetworkEvent();
			(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnGMCmdAck += OnCmdAck;
		}

		protected override void UnregisterNetworkEvent()
		{
			base.UnregisterNetworkEvent();
			(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnGMCmdAck -= OnCmdAck;
		}

		protected override bool StartNetWorking()
		{
			base.StartNetWorking();
			return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGMCmd(m_cmdStr);
		}

		private void OnCmdAck(int _1)
		{
			m_result = _1;
			Stop();
		}
	}

	public static class GMCmd
	{
		private static Queue<string> m_cmdQueue = new Queue<string>();

		private static int m_CmdCountEachProtocol = 200;

		public static void SendGMCmdReq(string _1, Action<int> _1)
		{
			GMCmdTask gMCmdTask = new GMCmdTask(_1);
			gMCmdTask.EventOnStop += (Task task) =>
			{
				if (task is GMCmdTask gMCmdTask2)
				{
					if (_1 != null)
					{
						_1(gMCmdTask2.Result);
					}
					Singleton<EventManager>.Instance._0024vNb(EventID.Bag_ItemChange);
				}
			};
			gMCmdTask.Start();
		}

		public static void BuildGMCmd(string _1, Action<int> _1 = null)
		{
			m_cmdQueue.Enqueue(_1);
		}

		public static void SendBuiltGMCmd(Action<int> _1 = null)
		{
			if (m_cmdQueue.Count == 0)
			{
				return;
			}
			int num = 0;
			string text = string.Empty;
			while (m_cmdQueue.Count > 0)
			{
				text = text + m_cmdQueue.Dequeue() + "\n";
				num++;
				if (num >= m_CmdCountEachProtocol)
				{
					SendGMCmdReq(text, _1);
					num = 0;
					text = string.Empty;
				}
			}
			if (num > 0)
			{
				SendGMCmdReq(text, _1);
			}
		}
	}

	private readonly List<string> m_cmds = new List<string>();

	public static bool m_isFlopGameMonsterShow;

	protected void Start()
	{
		commands.Add("+", C);
		commands.Add("summon", Summon);
		commands.Add("summonfacilitie", SummonFacilitie);
		commands.Add("summongroundbuf", SummonGroundBuf);
		commands.Add("summongroundbufall", SummonGroundBufAll);
		commands.Add("kill", KillActor);
		commands.Add("triggerfacilitie", TriggerFacilitie);
		commands.Add("attachbuf", AttachBuff);
		commands.Add("printactorprop", PrintActorProp);
		commands.Add("setgridoverwriteinfo", PrcessBattleGMCmd);
		commands.Add("resetgridoverwriteinfo", PrcessBattleGMCmd);
		commands.Add("setactorhp", PrcessBattleGMCmd);
		commands.Add("setactorhppercent", PrcessBattleGMCmd);
		commands.Add("setactorshieldhp", PrcessBattleGMCmd);
		commands.Add("setpvewarfog", PrcessBattleGMCmd);
		commands.Add("ctriditionalstyleselectbuf", PrcessBattleGMCmd);
		commands.Add("testwldmapevt", TestWorldMapEvent);
		commands.Add("networkerror", NetworkError);
		commands.Add("notice", FlopShow);
		commands.Add("flopShow", FlopShow);
		commands.Add("activategroup", ActivateGroup);
		commands.Add("peakarenapublicboxreq", PeakArenaPublicBoxReq);
		commands.Add("peakarenaselectbox", PeakArenaSelectBox);
		commands.Add("peakarenaunequipskill", PeakArenaUnequipPublicBoxSkill);
		commands.Add("peakarenaequipskill", PeakArenaEquipPublicBoxSkill);
		commands.Add("banpick", PeakArenaBanPick);
		commands.Add("peakarenasetfirstaction", PeakArenaSetFirstAction);
		commands.Add("peakarenaupdateprepareteam", PeakArenaUpdatePrepareTeam);
		commands.Add("peakarenabattleliveroomjoinreq", PeakArenaBattleLiveRoomJoinReq);
		commands.Add("peakarenabattleliveroomquitreq", PeakArenaBattleLiveRoomQuitReq);
		commands.Add("peakarenabattleliveroommatchinforeq", PeakArenaBattleLiveRoomMatchInfoGetReq);
		commands.Add("peakarenahistoricalrankreq", PeakArenaHistoricalRankReq);
		commands.Add("peakarenaclearflagguidespareteam", PeakArenaClearFlagGuideToSpareTeam);
		commands.Add("jettonbuyreq", JettonBuyReq);
		commands.Add("peakarenabetreq", PeakArenaBetReq);
		commands.Add("configcompare", ConfigCompare);
		commands.Add("logbuftrigged", LogBufTrigged);
		commands.Add("unlogbuftrigged", UnLogBufTrigged);
		commands.Add("wait", Wait);
		commands.Add("castskill", CastSkill);
		commands.Add("castfabaoskill", CastFaBaoSkill);
		commands.Add("setfabao", SetFaBao);
		commands.Add("removefabao", RemoveFaBao);
		commands.Add("reinforceadd", AddReInforce);
		commands.Add("reinforcedel", RemoveReInforce);
		commands.Add("summonhuanshou", SummonHuanShou);
		commands.Add("endturn", EndTurn);
		commands.Add("playcard", PlayCard);
		commands.Add("exchangehandcard", ExchangeHandCard);
		commands.Add("monsterrefinerspell", MonsterRefinerSpell);
		commands.Add("putcardintohand", PutCardIntoHand);
		commands.Add("setmaxmana", CardSetMaxMana);
		commands.Add("setcurmana", CardSetCurMana);
		commands.Add("attachsoushenbuf", AttachSouShenBuf);
		commands.Add("attachsoushencustombuf", AttachSouShenCustomBuf);
		commands.Add("addbattleplayerenvsoushenbuf", AddBattlePlayerEnvSouShenBuf);
		commands.Add("battlegm", BattleGm);
		commands.Add("changemap", ChangeMap);
		commands.Add("changetalent", ChangeTalent);
		commands.Add("setplayeractorinformation", SetPlayerActorInFormation);
		commands.Add("confirmchoose", ConfirmChoose);
		commands.Add("settalismaneffect", SetTalismanEffect);
		commands.Add("setprocessbattleinfo", SetProcessBattleInfo);
		commands.Add("showdamage", ShowDamage);
		commands.Add("showcombatdamage", ShowCombatDamage);
		commands.Add("setextraactiontimesofeachturnforeachactor", SetExtraActionTimesOfEachTurnForEachActor);
		commands.Add("battlewinorlose", CompleteBattle);
		commands.Add("relogin", Relogin);
		commands.Add("startbattle", StartBattle);
		commands.Add("openguidegm", OpenGuideGmUI);
		commands.Add("opengmui", OpenGmUI);
		commands.Add("debuggui", CloseDebugGui);
	}

	public override void Help()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("+: modify zoom speed factor. Example： zoom 0.1 or zoom show \n");
		CommandLineCore.Print(stringBuilder.ToString());
	}

	private void C(string[] _1)
	{
		if (_1.Length <= 2)
		{
			CommandLineCore.Print("error, net command line is null");
			return;
		}
		_1 = _1.RemoveAt(0);
		_1 = _1.RemoveAt(0);
		C_Handle(_1);
	}

	public void C_Handle(string[] _1)
	{
		string text = string.Join(" ", _1);
		text = text.ToLower();
		m_cmds.Clear();
		if (text.Contains("marvelv2"))
		{
			string text2 = text.Replace("marvelv2", "").Trim();
			HandleGMMarvelDataV2(text2);
		}
		else if (text.Contains("marvel"))
		{
			if (!int.TryParse(Regex.Replace(text, "[^0-9]+", ""), out var result))
			{
				CommandLineCore.Print("error, net command line index is error");
				return;
			}
			GMMarvelData.GMMarvelModule[] gmMarvelModules = GMMarvelData.Instance.m_gmMarvelModules;
			if (result >= gmMarvelModules.Length)
			{
				MonoBehaviour.print("error,MarvelData index is out of range");
				return;
			}
			GMMarvelData.GMMarvelModule gMMarvelModule = gmMarvelModules[result];
			if (gMMarvelModule != null)
			{
				GMMarvelData.GMMarvelModule.Currency[] currency = gMMarvelModule.m_currency;
				for (int i = 0; i < currency.Length; i++)
				{
					GMMarvelData.GMMarvelModule.Currency currency2 = currency[i];
					List<string> cmds = m_cmds;
					int type = (int)currency2.m_type;
					string text3 = type.ToString();
					long count = currency2.m_count;
					cmds.Add("addcurrency " + text3 + " " + count);
				}
				GMMarvelData.GMMarvelModule.Item[] items = gMMarvelModule.m_items;
				for (int i = 0; i < items.Length; i++)
				{
					GMMarvelData.GMMarvelModule.Item item = items[i];
					List<string> cmds2 = m_cmds;
					string[] array = new string[6] { "additem ", null, null, null, null, null };
					int type = item.m_type;
					array[1] = type.ToString();
					array[2] = " ";
					type = item.m_id;
					array[3] = type.ToString();
					array[4] = " ";
					type = item.m_count;
					array[5] = type.ToString();
					cmds2.Add(string.Concat(array));
				}
				GMMarvelData.GMMarvelModule.SoulItem[] soulItems = gMMarvelModule.m_soulItems;
				for (int i = 0; i < soulItems.Length; i++)
				{
					GMMarvelData.GMMarvelModule.SoulItem soulItem = soulItems[i];
					List<string> cmds3 = m_cmds;
					string[] array2 = new string[8] { "addsoul ", null, null, null, null, null, null, null };
					int type = soulItem.m_id;
					array2[1] = type.ToString();
					array2[2] = " ";
					type = soulItem.m_count;
					array2[3] = type.ToString();
					array2[4] = " ";
					type = soulItem.m_level;
					array2[5] = type.ToString();
					array2[6] = " ";
					array2[7] = soulItem.m_properties;
					cmds3.Add(string.Concat(array2));
				}
				List<string> list = new List<string>();
				GMMarvelData.GMMarvelModule.Character[] characters = gMMarvelModule.m_characters;
				for (int i = 0; i < characters.Length; i++)
				{
					GMMarvelData.GMMarvelModule.Character character = characters[i];
					int type = character.m_charId;
					list.Add(type.ToString());
				}
				string text4 = string.Join("|", list.ToArray());
				m_cmds.Add("addcharacter " + text4);
				if (!string.IsNullOrEmpty(gMMarvelModule.m_scenarioIds))
				{
					string[] array3 = gMMarvelModule.m_scenarioIds.Split('|');
					foreach (string text5 in array3)
					{
						m_cmds.Add("completescenario " + text5);
					}
				}
				else
				{
					m_cmds.Add("completescenario");
				}
				m_cmds.Add("completeoperationincamp " + gMMarvelModule.m_completeOperationInCamp);
				m_cmds.Add("setplayerlevel " + gMMarvelModule.m_playerLevel);
				string text6 = gMMarvelModule.m_achievementIds.ToString("|");
				m_cmds.Add("completeachievement " + text6);
				if (gMMarvelModule.m_completeAllRiftSection)
				{
					m_cmds.Add("completerift2section");
				}
				GMMarvelData.GMMarvelModule.RiftSectionItem[] riftSections = gMMarvelModule.m_riftSections;
				for (int i = 0; i < riftSections.Length; i++)
				{
					GMMarvelData.GMMarvelModule.RiftSectionItem riftSectionItem = riftSections[i];
					string text7 = riftSectionItem.m_achieveIds.ToString("|");
					string text8 = riftSectionItem.m_boxIds.ToString("|");
					List<string> cmds4 = m_cmds;
					string[] array4 = new string[8] { "completeriftsection ", null, null, null, null, null, null, null };
					int type = riftSectionItem.m_id;
					array4[1] = type.ToString();
					array4[2] = " ";
					type = riftSectionItem.m_grade;
					array4[3] = type.ToString();
					array4[4] = " ";
					array4[5] = text7;
					array4[6] = " ";
					array4[7] = text8;
					cmds4.Add(string.Concat(array4));
					Debug.LogError(m_cmds.get_Item(m_cmds.Count - 1));
				}
				characters = gMMarvelModule.m_characters;
				for (int i = 0; i < characters.Length; i++)
				{
					GMMarvelData.GMMarvelModule.Character character2 = characters[i];
					int type = character2.m_charId;
					string text9 = type.ToString();
					type = character2.m_charStar;
					string text10 = type.ToString();
					type = character2.m_charLevel;
					string text11 = type.ToString();
					string text12 = (character2.m_weaponGrade - 1).ToString();
					type = character2.m_weaponEnhanceLevel;
					string text13 = type.ToString();
					if (text10 != "0")
					{
						m_cmds.Add("characterstarup " + text9 + " " + text10);
					}
					if (text11 != "0")
					{
						m_cmds.Add("characterlevelup " + text9 + " " + text11);
					}
					List<string> cmds5 = m_cmds;
					string[] array5 = new string[6]
					{
						"learninnerpower ",
						text9,
						" ",
						1.ToString(),
						" ",
						null
					};
					type = character2.m_inner.m_mainLevel;
					array5[5] = type.ToString();
					cmds5.Add(string.Concat(array5));
					List<string> cmds6 = m_cmds;
					string[] array6 = new string[6]
					{
						"learninnerpower ",
						text9,
						" ",
						2.ToString(),
						" ",
						null
					};
					type = character2.m_inner.m_support1Level;
					array6[5] = type.ToString();
					cmds6.Add(string.Concat(array6));
					List<string> cmds7 = m_cmds;
					string[] array7 = new string[6]
					{
						"learninnerpower ",
						text9,
						" ",
						3.ToString(),
						" ",
						null
					};
					type = character2.m_inner.m_support2Level;
					array7[5] = type.ToString();
					cmds7.Add(string.Concat(array7));
					m_cmds.Add("weapongradeup " + text12 + " " + text9);
					if (text13 != "0")
					{
						m_cmds.Add("weaponenhance " + text9 + " " + text13);
					}
					m_cmds.Add($"equipenhance {text9} {character2.m_equipInfo.m_section}");
					int cuirassScrollId = character2.m_equipInfo.m_cuirassScrollId;
					m_cmds.Add("additem " + 6 + " " + cuirassScrollId + " 1");
					m_cmds.Add($"equipenchantment {text9} {cuirassScrollId}");
					int helmetScrollId = character2.m_equipInfo.m_helmetScrollId;
					m_cmds.Add("additem " + 6 + " " + helmetScrollId + " 1");
					m_cmds.Add($"equipenchantment {text9} {helmetScrollId}");
					int hangingScrollId = character2.m_equipInfo.m_hangingScrollId;
					m_cmds.Add("additem " + 6 + " " + hangingScrollId + " 1");
					m_cmds.Add($"equipenchantment {text9} {hangingScrollId}");
					int utensilScrollId = character2.m_equipInfo.m_utensilScrollId;
					m_cmds.Add("additem " + 6 + " " + utensilScrollId + " 1");
					m_cmds.Add($"equipenchantment {text9} {utensilScrollId}");
					string[] array8 = character2.m_newInlaySoulItemIds.Split('/');
					for (int j = 0; j < array8.Length; j++)
					{
						if (int.TryParse(array8[j], out var result2))
						{
							m_cmds.Add("addsoul " + result2 + " " + 1);
							m_cmds.Add("inlaysoul " + text9 + " " + result2 + " " + j);
						}
					}
				}
				m_cmds.Add($"charinlaysoullevelup {gMMarvelModule.m_charInlaySoulLevel}");
				if (gMMarvelModule.m_secrets != null)
				{
					GMMarvelData.SecretsComplete[] secrets = gMMarvelModule.m_secrets;
					foreach (GMMarvelData.SecretsComplete secretsComplete in secrets)
					{
						m_cmds.Add($"BattleDropStat 2 {(int)secretsComplete.m_secretsCopyType} {secretsComplete.m_sectionId}");
					}
				}
			}
		}
		else if (_1.Length > 1 && _1[0] == "battle")
		{
			CompleteBattle(_1[1]);
		}
		else
		{
			m_cmds.Add(text);
		}
		SendGMCmd(m_cmds);
	}

	private void HandleGMMarvelDataV2(string _1)
	{
		if (!GMMarvelDataV2.Instance.m_gmMarvelModules.TryGetValue(_1, out var value))
		{
			MonoBehaviour.print("error,MarvelDataV2 key error");
		}
		else
		{
			if (value == null)
			{
				return;
			}
			if (!value.m_currency.IsNullOrEmpty())
			{
				foreach (GMMarvelData.GMMarvelModule.Currency item in value.m_currency)
				{
					List<string> cmds = m_cmds;
					int type = (int)item.m_type;
					string text = type.ToString();
					long count = item.m_count;
					cmds.Add("addcurrency " + text + " " + count);
				}
			}
			if (!value.m_items.IsNullOrEmpty())
			{
				foreach (GMMarvelData.GMMarvelModule.Item item2 in value.m_items)
				{
					List<string> cmds2 = m_cmds;
					string[] array = new string[6] { "additem ", null, null, null, null, null };
					int type = item2.m_type;
					array[1] = type.ToString();
					array[2] = " ";
					type = item2.m_id;
					array[3] = type.ToString();
					array[4] = " ";
					type = item2.m_count;
					array[5] = type.ToString();
					cmds2.Add(string.Concat(array));
				}
			}
			if (!value.m_soulItems.IsNullOrEmpty())
			{
				foreach (GMMarvelData.GMMarvelModule.SoulItem soulItem in value.m_soulItems)
				{
					List<string> cmds3 = m_cmds;
					string[] array2 = new string[8] { "addsoul ", null, null, null, null, null, null, null };
					int type = soulItem.m_id;
					array2[1] = type.ToString();
					array2[2] = " ";
					type = soulItem.m_count;
					array2[3] = type.ToString();
					array2[4] = " ";
					type = soulItem.m_level;
					array2[5] = type.ToString();
					array2[6] = " ";
					array2[7] = soulItem.m_properties;
					cmds3.Add(string.Concat(array2));
				}
			}
			List<string> list = new List<string>();
			if (value.m_characters.IsNullOrEmpty())
			{
				foreach (KeyValuePair<int, ConfigDataCharacterBaseInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo())
				{
					list.Add(item3.Key.ToString());
				}
			}
			else
			{
				foreach (GMMarvelDataV2.GMMarvelModuleV2.Character character in value.m_characters)
				{
					int type = character.m_charId;
					list.Add(type.ToString());
				}
			}
			string text2 = string.Join("|", list.ToArray());
			m_cmds.Add("addcharacter " + text2);
			if (!string.IsNullOrEmpty(value.m_scenarioIds))
			{
				string[] array3 = value.m_scenarioIds.Split('|');
				foreach (string text3 in array3)
				{
					m_cmds.Add("completescenario " + text3);
				}
			}
			else
			{
				m_cmds.Add("completescenario");
			}
			m_cmds.Add("completeoperationincamp " + value.m_completeOperationInCamp);
			m_cmds.Add("setplayerlevel " + value.m_playerLevel);
			if (!value.m_achievementIds.IsNullOrEmpty())
			{
				string text4 = value.m_achievementIds.ToString("|");
				m_cmds.Add("completeachievement " + text4);
			}
			if (value.m_completeAllRiftSection)
			{
				m_cmds.Add("completerift2section");
			}
			if (!value.m_riftSections.IsNullOrEmpty())
			{
				foreach (GMMarvelData.GMMarvelModule.RiftSectionItem riftSection in value.m_riftSections)
				{
					string text5 = riftSection.m_achieveIds.ToString("|");
					string text6 = riftSection.m_boxIds.ToString("|");
					List<string> cmds4 = m_cmds;
					string[] array4 = new string[8] { "completeriftsection ", null, null, null, null, null, null, null };
					int type = riftSection.m_id;
					array4[1] = type.ToString();
					array4[2] = " ";
					type = riftSection.m_grade;
					array4[3] = type.ToString();
					array4[4] = " ";
					array4[5] = text5;
					array4[6] = " ";
					array4[7] = text6;
					cmds4.Add(string.Concat(array4));
				}
			}
			foreach (string item4 in list)
			{
				int num = int.Parse(item4);
				string text7 = value.m_charStar.ToString();
				string text8 = value.m_charLevel.ToString();
				string text9 = (value.m_weaponGrade - 1).ToString();
				string text10 = value.m_weaponEnhanceLevel.ToString();
				if (text7 != "0")
				{
					m_cmds.Add("characterstarup " + num + " " + text7);
				}
				if (text8 != "0")
				{
					m_cmds.Add("characterlevelup " + num + " " + text8);
				}
				m_cmds.Add("learninnerpower " + num + " " + 1 + " " + value.m_inner.m_mainLevel);
				m_cmds.Add("learninnerpower " + num + " " + 2 + " " + value.m_inner.m_support1Level);
				m_cmds.Add("learninnerpower " + num + " " + 3 + " " + value.m_inner.m_support2Level);
				m_cmds.Add("weapongradeup " + text9 + " " + num);
				if (text10 != "0")
				{
					m_cmds.Add("weaponenhance " + num + " " + text10);
				}
				if (value.m_divineWeaponOpen)
				{
					m_cmds.Add($"unlockdivineweapon {1} {num}");
				}
				if (value.m_starCrystalSlotLevel > 0)
				{
					m_cmds.Add($"SetStarCrystalSlotRecommend {num} {value.m_starCrystalSlotLevel}");
				}
				if (value.m_innerForceMax)
				{
					m_cmds.Add($"SetInnerForceMax {num} {1}");
				}
				if (value.m_innerForceSkillOpen)
				{
					m_cmds.Add($"SetInnerForceSkill {num} {1} {0}");
				}
				if (value.m_section > 0)
				{
					m_cmds.Add($"equipenhance {num} {value.m_section}");
				}
				if (value.m_charSkinOpen)
				{
					m_cmds.Add($"unlockallskins {num}");
				}
				ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(num);
				if (configDataCharacterStargazingInfo != null)
				{
					foreach (int item5 in configDataCharacterStargazingInfo.StepKey)
					{
						ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item5);
						if (configDataCharacterStargazingStepInfo != null)
						{
							int num2 = Math.Min(value.m_stargazingLevel, configDataCharacterStargazingStepInfo.LevelNum);
							m_cmds.Add($"setcharacterstargazinglevel {num} {item5} {num2}");
						}
					}
					if (value.m_bigStarOpen)
					{
						foreach (int item6 in configDataCharacterStargazingInfo.StarStepKey)
						{
							ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item6);
							if (configDataCharacterStargazingStepInfo2 != null)
							{
								m_cmds.Add($"setcharacterbigstarlevel {num} {item6} {configDataCharacterStargazingStepInfo2.LevelNum}");
							}
						}
					}
				}
				foreach (GMMarvelDataV2.GMMarvelModuleV2.EquipInlaySoulInfo item7 in value.m_equipInlaySoulInfo)
				{
					GMMarvelDataV2.GMMarvelModuleV2.FilterCondition filterCondition = item7.m_filterCondition;
					bool flag = filterCondition.m_careerTypes.IsNullOrEmpty() && filterCondition.m_actorSign.IsNullOrEmpty() && filterCondition.m_charIds.IsNullOrEmpty();
					if (!flag)
					{
						ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
						if ((filterCondition.m_careerTypes.IsNullOrEmpty() || filterCondition.m_careerTypes.Contains(configDataCharacterInfo.Career)) && (filterCondition.m_actorSign.IsNullOrEmpty() || filterCondition.m_actorSign.Contains(configDataCharacterInfo.ActorSign)) && (filterCondition.m_charIds.IsNullOrEmpty() || filterCondition.m_charIds.Contains(num)))
						{
							flag = true;
						}
					}
					if (!flag)
					{
						continue;
					}
					if (!string.IsNullOrEmpty(item7.m_equipInfo))
					{
						string[] array5 = item7.m_equipInfo.Split('/');
						if (array5.Length != 0)
						{
							int num3 = int.Parse(array5[0]);
							m_cmds.Add("additem " + 6 + " " + num3 + " 1");
							m_cmds.Add($"equipenchantment {num} {num3}");
						}
						if (array5.Length > 1)
						{
							int num4 = int.Parse(array5[1]);
							m_cmds.Add("additem " + 6 + " " + num4 + " 1");
							m_cmds.Add($"equipenchantment {num} {num4}");
						}
						if (array5.Length > 2)
						{
							int num5 = int.Parse(array5[2]);
							m_cmds.Add("additem " + 6 + " " + num5 + " 1");
							m_cmds.Add($"equipenchantment {num} {num5}");
						}
						if (array5.Length > 3)
						{
							int num6 = int.Parse(array5[3]);
							m_cmds.Add("additem " + 6 + " " + num6 + " 1");
							m_cmds.Add($"equipenchantment {num} {num6}");
						}
					}
					if (string.IsNullOrEmpty(item7.m_newInlaySoulItemIds))
					{
						continue;
					}
					string[] array6 = item7.m_newInlaySoulItemIds.Split('/');
					for (int i = 0; i < array6.Length; i++)
					{
						if (int.TryParse(array6[i], out var result))
						{
							m_cmds.Add("addsoul " + result + " " + 1);
							m_cmds.Add("inlaysoul " + num + " " + result + " " + i);
						}
					}
				}
			}
			if (value.m_reinforceAllOpen)
			{
				m_cmds.Add("reinforceunlock");
			}
			m_cmds.Add($"charinlaysoullevelup {value.m_charInlaySoulLevel}");
			if (value.m_secrets != null)
			{
				foreach (GMMarvelData.SecretsComplete secret in value.m_secrets)
				{
					m_cmds.Add($"BattleDropStat 2 {(int)secret.m_secretsCopyType} {secret.m_sectionId}");
				}
			}
			MonoBehaviour.print("发送成功");
		}
	}

	private void SendGMCmd(List<string> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return;
		}
		foreach (string item in _1)
		{
			GMCmd.BuildGMCmd(item);
		}
		GMCmd.SendBuiltGMCmd();
	}

	private void TryShowGMCmdTips(string _1, int _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return;
		}
		string[] array = _1.Split(' ');
		if (array.Length != 0)
		{
			string text = array[0];
			string text2 = $"命令'{text}'使用后，请重新登录！";
			if (text != null && text == "completehometravel" && _1 == 0)
			{
				CommandLineModule.PrintSuccess(text2);
			}
		}
	}

	private void CompleteBattle(string _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		GMCmd.SendGMCmdReq("completebattle " + _1, delegate
		{
			if (_1 == "win")
			{
				Singleton<BattleManager>.Instance.mainBattle._0024wDd(_1: true);
				CommandLineCore.Print("胜利");
			}
			else if (_1 == "lose")
			{
				Singleton<BattleManager>.Instance.mainBattle._0024wDd(_1: false);
				CommandLineCore.Print("失败");
			}
			CommandLineCore.Print("指令执行完毕");
		});
	}

	private void ShowNotice(string[] _1)
	{
		WorldMapTask.Instance().ChangeWorldMap(7, WorldMapPipeType.StrangeAndMapChange);
	}

	private void ShowChatNotice(string[] _1)
	{
		WorldMapUITask mapUITask = WorldMapTask.Instance().MapUITask;
		if (mapUITask != null)
		{
			ChatContentText chatContentText = new ChatContentText();
			chatContentText.m_text = "我是无敌破坏神，哇咔咔咔咔咔 ！";
			chatContentText.m_contentType = ChatContentType.Text;
			mapUITask.ShowChatContent(chatContentText, ChatChannelType.World);
		}
	}

	private void LogBufTrigged(string[] _1)
	{
		int num = int.Parse(_1[2]);
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (mainBattle != null && ConfigDataLoader.Instance.GetConfigDataActorBufInfo(num) != null)
		{
			mainBattle._0024LDC(num, _1: true);
			CommandLineCore.Print("指令执行成功");
		}
		else
		{
			CommandLineCore.Print("指令执行失败");
		}
	}

	private void UnLogBufTrigged(string[] _1)
	{
		int num = int.Parse(_1[2]);
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (mainBattle != null && ConfigDataLoader.Instance.GetConfigDataActorBufInfo(num) != null)
		{
			mainBattle._0024LDC(num, _1: false);
			CommandLineCore.Print("指令执行成功");
		}
		else
		{
			CommandLineCore.Print("指令执行失败");
		}
	}

	private void Summon(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[3]);
		int num3 = int.Parse(_1[4]);
		int num4 = ((_1.Length <= 5) ? 1 : int.Parse(_1[5]));
		int num5 = ((_1.Length > 6) ? int.Parse(_1[6]) : 0);
		int num6 = ((_1.Length > 7) ? int.Parse(_1[7]) : 0);
		int num7 = ((_1.Length > 8) ? int.Parse(_1[8]) : 0);
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (mainBattle != null)
		{
			for (int i = 0; i <= num7; i++)
			{
				for (int j = 0; j <= num6; j++)
				{
					mainBattle._0024WDd(num, num2 + j, num3 + i, num4, num5);
				}
			}
		}
		CommandLineCore.Print("指令执行完毕");
	}

	private void SummonFacilitie(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[3]);
		int num3 = int.Parse(_1[4]);
		int num4 = ((_1.Length <= 5) ? 1 : int.Parse(_1[5]));
		int num5 = ((_1.Length > 6) ? int.Parse(_1[6]) : 0);
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (mainBattle != null)
		{
			mainBattle._0024JXA(num, num2, num3, num4, num5);
			mainBattle._0024ked();
		}
		CommandLineCore.Print("指令执行完毕");
	}

	private void SummonGroundBuf(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[3]);
		int num3 = int.Parse(_1[4]);
		int num4 = ((_1.Length <= 5) ? 1 : int.Parse(_1[5]));
		int num5 = ((_1.Length > 6) ? int.Parse(_1[6]) : 0);
		BattleStaticVar.mainBattle._0024kXA(num, num2, num3, num4, num5);
		BattleStaticVar.mainBattle._0024ked();
		CommandLineCore.Print("指令执行完毕");
	}

	private void SummonGroundBufAll(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		if (_1.Length < 3 || _1.Length > 5)
		{
			CommandLineCore.Print("用法：summongroundbufall <GroundBufId> [teamId] [lifeTurn]");
			return;
		}
		int num = int.Parse(_1[2]);
		int num2 = ((_1.Length <= 3) ? 1 : int.Parse(_1[3]));
		int num3 = ((_1.Length > 4) ? int.Parse(_1[4]) : 0);
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		foreach (BattleGrid item in mainBattle._0024Jzc())
		{
			Grid2D grid2D = item._0024DH();
			mainBattle._0024kXA(num, grid2D.m_x, grid2D.m_y, num2, num3);
		}
		mainBattle._0024ked();
		CommandLineCore.Print("指令执行完毕");
	}

	private void ActivateGroup(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		int num = int.Parse(_1[2]);
		(BattleStaticVar.mainBattle._0024rCd() as BattleCompActorContainer)._0024ojA(num);
	}

	private void KillActor(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[3]);
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (mainBattle != null)
		{
			BattleActorChar battleActorChar = mainBattle._0024jzc(num, num2)._0024JH();
			if (battleActorChar != null)
			{
				int currHp = battleActorChar.GetCurrHp();
				if (currHp > 0)
				{
					DamageInfo damageInfo = new DamageInfo(null, battleActorChar, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, 0, currHp, currHp, 0, _1: false, _1: false, _1: false, null, 0, null);
					battleActorChar._0024DgC(damageInfo);
					battleActorChar._0024TZA(battleActorChar, damageInfo, 0, 0);
					battleActorChar._0024sFC(new LogicEventDamage(damageInfo));
					AttackInfo attackInfo = new AttackInfo();
					attackInfo.m_srcActor = battleActorChar;
					attackInfo.m_srcSkill = null;
					attackInfo._0024VyA(battleActorChar, damageInfo, null);
					battleActorChar._0024kgC()._0024OyA(attackInfo);
					if (battleActorChar._0024Ki())
					{
						battleActorChar._0024oi(_1: true);
					}
					if (battleActorChar._0024MFC())
					{
						battleActorChar._0024pi(battleActorChar, null);
					}
					else
					{
						battleActorChar._0024NgC();
					}
					battleActorChar._0024kgC().MapPassiveSkillAttackInfos.Clear();
					((IBattleActorCompOwner)battleActorChar)._0024qsC()._0024zDd();
				}
				mainBattle._0024ked();
			}
		}
		CommandLineCore.Print("指令执行完毕");
	}

	private void TriggerFacilitie(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[3]);
		int num3 = int.Parse(_1[4]);
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (mainBattle != null)
		{
			BattleGrid battleGrid = mainBattle._0024jzc(num, num2);
			if (battleGrid != null && battleGrid._0024oH() != null)
			{
				battleGrid._0024oH()._0024rBA(num3);
				mainBattle._0024ked();
			}
		}
		CommandLineCore.Print("指令执行完毕");
	}

	private void PetShow(string[] _1)
	{
		PlayerInfoChgHeadUIController.m_showAll = int.Parse(_1[2]) > 0;
	}

	private void FlopShow(string[] _1)
	{
		m_isFlopGameMonsterShow = int.Parse(_1[2]) > 0;
	}

	private void AttachBuff(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[3]);
		int num3 = int.Parse(_1[4]);
		int num4 = ((_1.Length > 5) ? int.Parse(_1[5]) : (-1));
		int num5 = ((_1.Length <= 6) ? 1 : int.Parse(_1[6]));
		BattleActorChar battleActorChar = null;
		if (_1.Length > 7)
		{
			int num6 = int.Parse(_1[7]);
			battleActorChar = mainBattle._0024Tdd(num6) as BattleActorChar;
		}
		mainBattle._0024KXA(num, num2, num3, num4, num5, battleActorChar);
		mainBattle._0024jzc(num, num2)?._0024JH()?._0024rfC();
		CommandLineCore.Print("指令执行完毕");
	}

	private void PrintActorProp(string[] _1)
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = int.Parse(_1[2]);
		if (obj.GamePlayer._0024qmD(num) is StaticActor staticActor)
		{
			int num2 = int.Parse(_1[3]);
			DebugUtility._0024qdb(staticActor._0024koB((PropertiesId)num2));
		}
	}

	private void PeakArenaPublicBoxReq(string[] _1)
	{
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPeakArenaPublicBoxCharacterInfosReq();
	}

	private void PeakArenaSelectBox(string[] _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		List<string> list = _1[2].Split('-').ToList();
		List<string> list2 = _1[3].Split('-').ToList();
		List<int> selfCharIds = new List<int>();
		list.ForEach((string s) =>
		{
			selfCharIds.Add(int.Parse(s));
		});
		List<int> publicCharIds = new List<int>();
		list2.ForEach((string s) =>
		{
			publicCharIds.Add(int.Parse(s));
		});
		projectUPlayerContext.SendPeakArenaBoxSelectReq(selfCharIds, publicCharIds);
	}

	private void PeakArenaUnequipPublicBoxSkill(string[] _1)
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[3]);
		bool flag = int.Parse(_1[4]) == 1;
		obj.SendPeakArenaPublicBoxUnequipSkillReq(num, num2, flag);
	}

	private void PeakArenaEquipPublicBoxSkill(string[] _1)
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[3]);
		bool flag = int.Parse(_1[4]) == 1;
		obj.SendPeakArenaPublicBoxEquipSkillReq(num, num2, flag);
	}

	private void PeakArenaBanPick(string[] _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ControllerId controllerId = ((int.Parse(_1[2]) != 0) ? ControllerId.ControllerId_DefendPlayer0 : ControllerId.ControllerId_AttackPlayer0);
		int num = int.Parse(_1[3]);
		List<string> list = _1[4].Split('-').ToList();
		List<int> targetCharIds = new List<int>();
		list.ForEach((string s) =>
		{
			targetCharIds.Add(int.Parse(s));
		});
		int _2 = 0;
		projectUPlayerContext.ManualActionCtxBanPick(controllerId, num, targetCharIds, out _2);
	}

	private void PeakArenaSetFirstAction(string[] _1)
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ControllerId controllerId = ((int.Parse(_1[2]) != 0) ? ControllerId.ControllerId_DefendPlayer0 : ControllerId.ControllerId_AttackPlayer0);
		bool flag = int.Parse(_1[3]) > 0;
		obj.SetFirstAction(controllerId, flag, out var _);
	}

	private void PeakArenaUpdatePrepareTeam(string[] _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ControllerId controllerId = ((int.Parse(_1[2]) != 0) ? ControllerId.ControllerId_DefendPlayer0 : ControllerId.ControllerId_AttackPlayer0);
		List<int> boxCharIds = new List<int>();
		if (_1.Length > 3)
		{
			_1[3].Split('-').ToList().ForEach((string s) =>
			{
				boxCharIds.Add(int.Parse(s));
			});
		}
		int _2 = 0;
		projectUPlayerContext.UpdatePrepareTeam(controllerId, boxCharIds, out _2);
	}

	private void PeakArenaBattleLiveRoomJoinReq(string[] _1)
	{
		PeakArenaUtils.WatchBattle(ulong.Parse(_1[2]));
	}

	private void PeakArenaBattleLiveRoomQuitReq(string[] _1)
	{
		PeakArenaUtils.LeaveWatchBattle(ulong.Parse(_1[2]));
	}

	private void PeakArenaBattleLiveRoomMatchInfoGetReq(string[] _1)
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = int.Parse(_1[2]);
		obj.SendPeakArenaBattleLiveRoomMatchInfoReq(num);
	}

	private void PeakArenaHistoricalRankReq(string[] _1)
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = int.Parse(_1[2]);
		obj.SendPeakArenaHistoricalRankReq(num);
	}

	private void PeakArenaClearFlagGuideToSpareTeam(string[] _1)
	{
		PeakArenaUtils.ClearFlagGuideToSpareTeam();
	}

	private void JettonBuyReq(string[] _1)
	{
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendJettonBuyReq();
	}

	private void PeakArenaBetReq(string[] _1)
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		int num = int.Parse(_1[2]);
		string text = _1[3];
		int num2 = int.Parse(_1[4]);
		obj.SendPeakArenaBetReq(num, text, num2);
	}

	private void ConfigCompare(string[] _1)
	{
		CommandLineModule.PrintWarning("Not support: ConfigCompare");
	}

	private void PrcessBattleGMCmd(string[] _1)
	{
		string[] array = new string[_1.Length - 1];
		for (int i = 1; i < _1.Length; i++)
		{
			array[i - 1] = _1[i];
		}
		try
		{
			Singleton<BattleManager>.Instance.mainBattle._0024uwA(array);
			foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActor())
			{
				item._0024ktb();
				ActorDamageParam actorDamageParam = new ActorDamageParam
				{
					m_actorId = item.ActorId,
					m_value = 0,
					m_isDamage = false,
					m_restraint = 0,
					m_isCritical = false
				};
				Singleton<EventManager>.Instance._0024VNb(EventID.SceneBloodValueChange, actorDamageParam);
			}
		}
		catch (BattleGmProcessException ex)
		{
			CommandLineCore.Print(ex.Message);
		}
	}

	private void TestWorldMapEvent(string[] _1)
	{
		if (WorldMapTask.Instance() != null)
		{
			int.Parse(_1[2]);
			int.Parse(_1[3]);
		}
	}

	private void NetworkError(string[] _1)
	{
		switch (int.Parse(_1[2]))
		{
		case 0:
			GameManager.Instance.PlayerContext.OnGameServerError(-99, "Test Error");
			break;
		case 1:
			GameManager.Instance.PlayerContext.OnGameServerDisconnected();
			break;
		case 2:
			GameManager.Instance.PlayerContext.OnGameServerError(-99, "Test Error");
			GameManager.Instance.PlayerContext.OnGameServerDisconnected();
			break;
		case 3:
			GameManager.Instance.PlayerContext.Disconnect();
			break;
		}
	}

	private void Wait(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[3]);
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		BattleGrid battleGrid = mainBattle._0024jzc(num, num2);
		if (battleGrid == null)
		{
			CommandLineCore.Print($"grid:{num},{num2} is not valid");
			return;
		}
		BattleActorChar battleActorChar = null;
		if (_1.Length > 4)
		{
			int num3 = int.Parse(_1[4]);
			battleActorChar = mainBattle._0024Tdd(num3) as BattleActorChar;
			if (battleActorChar == null)
			{
				CommandLineCore.Print($"actor is null, actorId:{num3}");
				return;
			}
		}
		else
		{
			battleActorChar = battleGrid._0024JH();
		}
		if (battleActorChar == null)
		{
			CommandLineCore.Print($"actor is null in grid:{num},{num2}");
			return;
		}
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		mainBattle._0024GWA(ControllerId.ControllerId_AttackPlayer0, battleActorChar._0024AFC());
		obj.ManualActionCtxMakeWait(ControllerId.ControllerId_AttackPlayer0, battleActorChar._0024AFC(), battleGrid._0024DH(), _1: false, out var _2);
		CommandLineCore.Print($"Wait result:{_2}");
	}

	private void CastSkill(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		BattleTeamBase battleTeamBase = mainBattle._0024lUC(ControllerId.ControllerId_AttackPlayer0);
		if (battleTeamBase == null)
		{
			CommandLineCore.Print("no team ControllerId_AttackPlayer0");
			return;
		}
		if (!(battleTeamBase is BattleTeamPlayer))
		{
			CommandLineCore.Print("no BattleTeamPlayer");
			return;
		}
		int num = int.Parse(_1[2]);
		Grid2D grid2D = new Grid2D(int.Parse(_1[3]));
		BattleGrid battleGrid = mainBattle._0024YwA(grid2D);
		if (battleGrid == null)
		{
			CommandLineCore.Print($"actorGrid P3:{grid2D.X},{grid2D.Y} is not valid");
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
		if (battleActorChar == null)
		{
			CommandLineCore.Print($"actor is null in grid:{grid2D.X},{grid2D.Y}");
			return;
		}
		grid2D = new Grid2D(int.Parse(_1[4]));
		BattleGrid battleGrid2 = mainBattle._0024YwA(grid2D);
		if (battleGrid2 == null)
		{
			CommandLineCore.Print($"gridParam1:{grid2D.X},{grid2D.Y} is not valid");
			return;
		}
		BattleGrid battleGrid3 = null;
		if (_1.Length > 5)
		{
			grid2D = new Grid2D(int.Parse(_1[5]));
			battleGrid3 = mainBattle._0024YwA(grid2D);
			if (battleGrid3 == null)
			{
				CommandLineCore.Print($"gridParam2:{grid2D.X},{grid2D.Y} is not valid");
				return;
			}
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		mainBattle._0024GWA(ControllerId.ControllerId_AttackPlayer0, battleActorChar._0024AFC());
		List<int> list = null;
		if (_1.Length > 6)
		{
			list = new List<int>();
			for (int i = 6; i < _1.Length; i++)
			{
				list.Add(int.Parse(_1[i]));
			}
		}
		Grid2D grid2D2 = Grid2D.Null;
		if (battleGrid3 != null)
		{
			grid2D2 = battleGrid3._0024DH();
		}
		projectUPlayerContext.ManualActionCtxMakeCastSkill(ControllerId.ControllerId_AttackPlayer0, battleActorChar._0024AFC(), num, battleGrid._0024DH(), battleGrid2._0024DH(), grid2D2, out var _2, list);
		CommandLineCore.Print($"CastSkill result:{_2}");
	}

	private void CastFaBaoSkill(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		BattleTeamBase battleTeamBase = mainBattle._0024lUC(ControllerId.ControllerId_AttackPlayer0);
		if (battleTeamBase == null)
		{
			CommandLineCore.Print("no team ControllerId_AttackPlayer0");
			return;
		}
		if (!(battleTeamBase is BattleTeamPlayer battleTeamPlayer))
		{
			CommandLineCore.Print("no BattleTeamPlayer");
			return;
		}
		BattleActorBase battleActorBase = battleTeamPlayer._0024JHA(_1: true).FirstOrDefault((BattleActorBase battleActorBase2) => battleActorBase2._0024aFC() == BattleActorType.FaBao);
		if (battleActorBase == null)
		{
			CommandLineCore.Print("no magic weapon");
			return;
		}
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[3]);
		int num3 = int.Parse(_1[4]);
		BattleGrid battleGrid = mainBattle._0024jzc(num2, num3);
		if (battleGrid == null)
		{
			CommandLineCore.Print($"grid:{num2},{num3} is not valid");
			return;
		}
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		mainBattle._0024GWA(ControllerId.ControllerId_AttackPlayer0, battleActorBase._0024AFC());
		obj.ManualActionCtxMakeCastFaBaoSkill(ControllerId.ControllerId_AttackPlayer0, battleActorBase._0024AFC(), num, battleGrid._0024DH(), Grid2D.Null, out var _2);
		CommandLineCore.Print($"CastFaBaoSkill result:{_2}");
	}

	private void SetFaBao(string[] _1)
	{
		if (!BattleStaticVar.isInPrepareState)
		{
			CommandLineCore.Print("请在战斗开始前使用该命令");
			return;
		}
		BattleTeamBase battleTeamBase = Singleton<BattleManager>.Instance.mainBattle._0024lUC(ControllerId.ControllerId_AttackPlayer0);
		if (battleTeamBase == null)
		{
			CommandLineCore.Print("no team ControllerId_AttackPlayer0");
			return;
		}
		if (!(battleTeamBase is BattleTeamPlayer))
		{
			CommandLineCore.Print("no BattleTeamPlayer");
			return;
		}
		int num = int.Parse(_1[2]);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IFaBaoActor faBaoActor = projectUPlayerContext.GamePlayer._0024WsD(num);
		if (faBaoActor == null)
		{
			CommandLineCore.Print($"no FaBaoGetActor for:{num}");
			return;
		}
		int num2 = int.Parse(_1[3]);
		projectUPlayerContext.SetFaBaoActorInFormation(ControllerId.ControllerId_AttackPlayer0, faBaoActor._0024Zpd(), num2, out var _2);
		CommandLineCore.Print($"SetFaBao result:{_2}");
	}

	private void RemoveFaBao(string[] _1)
	{
		if (!BattleStaticVar.isInPrepareState)
		{
			CommandLineCore.Print("请在战斗开始前使用该命令");
			return;
		}
		BattleTeamBase battleTeamBase = Singleton<BattleManager>.Instance.mainBattle._0024lUC(ControllerId.ControllerId_AttackPlayer0);
		if (battleTeamBase == null)
		{
			CommandLineCore.Print("no team ControllerId_AttackPlayer0");
			return;
		}
		if (!(battleTeamBase is BattleTeamPlayer))
		{
			CommandLineCore.Print("no BattleTeamPlayer");
			return;
		}
		int num = int.Parse(_1[2]);
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).RemoveFaBaoActorInFormation(ControllerId.ControllerId_AttackPlayer0, num, out var _2);
		CommandLineCore.Print($"RemoveFaBao result:{_2}");
	}

	private void AddReInforce(string[] _1)
	{
		if (!BattleStaticVar.isInPrepareState)
		{
			CommandLineCore.Print("请在战斗开始前使用该命令");
			return;
		}
		BattleTeamBase battleTeamBase = Singleton<BattleManager>.Instance.mainBattle._0024lUC(ControllerId.ControllerId_AttackPlayer0);
		if (battleTeamBase == null)
		{
			CommandLineCore.Print("no team ControllerId_AttackPlayer0");
			return;
		}
		if (!(battleTeamBase is BattleTeamPlayer))
		{
			CommandLineCore.Print("no BattleTeamPlayer");
			return;
		}
		int num = int.Parse(_1[2]);
		int num2 = 0;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024qmD(num);
		if (staticActor == null)
		{
			return;
		}
		using (Dictionary<int, int>.Enumerator enumerator = staticActor._0024EhC().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				num2 = enumerator.Current.Value;
			}
		}
		if (num2 > 0)
		{
			projectUPlayerContext.SetReInforceActorInFormation(ControllerId.ControllerId_AttackPlayer0, num, num2, staticActor._0024NIC(), staticActor._0024BFC(), out var _2);
			CommandLineCore.Print($"AddReInforce charId:{num} skillId:{num2} result:{_2}");
		}
	}

	private void RemoveReInforce(string[] _1)
	{
		if (!BattleStaticVar.isInPrepareState)
		{
			CommandLineCore.Print("请在战斗开始前使用该命令");
			return;
		}
		BattleTeamBase battleTeamBase = Singleton<BattleManager>.Instance.mainBattle._0024lUC(ControllerId.ControllerId_AttackPlayer0);
		if (battleTeamBase == null)
		{
			CommandLineCore.Print("no team ControllerId_AttackPlayer0");
			return;
		}
		if (!(battleTeamBase is BattleTeamPlayer))
		{
			CommandLineCore.Print("no BattleTeamPlayer");
			return;
		}
		int num = int.Parse(_1[2]);
		int num2 = 0;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024qmD(num);
		if (staticActor == null)
		{
			return;
		}
		using (Dictionary<int, int>.Enumerator enumerator = staticActor._0024EhC().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				num2 = enumerator.Current.Value;
			}
		}
		if (num2 > 0)
		{
			projectUPlayerContext.RemoveReInforceActorInFormation(ControllerId.ControllerId_AttackPlayer0, num, num2, out var _2);
			CommandLineCore.Print($"RemoveReInforce charId:{num} skillId:{num2} result:{_2}");
		}
	}

	private void SummonHuanShou(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[3]);
		int num3 = int.Parse(_1[4]);
		BattleGrid battleGrid = mainBattle._0024jzc(num2, num3);
		if (battleGrid == null)
		{
			CommandLineCore.Print($"grid:{num2},{num3} is not valid");
			return;
		}
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).ManualActionCtxMakeSummonHuanShou(ControllerId.ControllerId_AttackPlayer0, num, battleGrid._0024DH(), out var _2);
		CommandLineCore.Print($"SummonHuanShou result:{_2}");
	}

	private void EndTurn(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		if (!int.TryParse(_1[2], out var result))
		{
			CommandLineCore.Print("参数错误");
			return;
		}
		int result2 = 0;
		if (_1.Length > 3)
		{
			int.TryParse(_1[3], out result2);
		}
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).ManualActionCtxMakeEndTurn((ControllerId)result, result2, out var _);
	}

	private void PlayCard(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		if (!int.TryParse(_1[2], out var result))
		{
			CommandLineCore.Print("参数错误");
			return;
		}
		int.TryParse(_1[3], out var result2);
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		int result3 = 0;
		if (_1.Length > 4)
		{
			int.TryParse(_1[4], out result3);
		}
		int result4 = 0;
		if (_1.Length > 5)
		{
			int.TryParse(_1[5], out result4);
		}
		int result5 = 0;
		if (_1.Length > 6)
		{
			int.TryParse(_1[6], out result5);
		}
		Grid2D grid2D = mainBattle._0024jzc(result3, result4)?._0024DH() ?? Grid2D.Null;
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).ManualActionCtxMakePlayCard((ControllerId)result, result2, result5, grid2D, Grid2D.Null, out var _);
	}

	private void ExchangeHandCard(string[] _1)
	{
		if (BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始前使用该命令");
			return;
		}
		if (!int.TryParse(_1[2], out var result))
		{
			CommandLineCore.Print("参数错误");
			return;
		}
		List<int> list = new List<int>();
		for (int i = 3; i < _1.Length; i++)
		{
			if (int.TryParse(_1[i], out var result2))
			{
				list.Add(result2);
			}
		}
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).ManualActionCtxExchangeHandCard((ControllerId)result, list, 0L, out var _);
	}

	private void MonsterRefinerSpell(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		if (!int.TryParse(_1[2], out var result))
		{
			CommandLineCore.Print("参数错误");
			return;
		}
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		int result2 = 0;
		if (_1.Length > 3)
		{
			int.TryParse(_1[3], out result2);
		}
		int result3 = 0;
		if (_1.Length > 4)
		{
			int.TryParse(_1[4], out result3);
		}
		Grid2D grid2D = mainBattle._0024jzc(result2, result3)?._0024DH() ?? Grid2D.Null;
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).ManualActionCtxMakeCastMonsterRefinerSpell((ControllerId)result, grid2D, Grid2D.Null, 0, out var _);
	}

	private void PutCardIntoHand(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		if (!int.TryParse(_1[2], out var result))
		{
			CommandLineCore.Print("参数错误");
			return;
		}
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (!int.TryParse(_1[3], out var result2))
		{
			CommandLineCore.Print("参数错误");
			return;
		}
		bool flag = mainBattle._0024FVC((ControllerId)result, result2, out var _2);
		CommandLineCore.Print($"PutCardIntoHand, result:{flag}, errCode:{_2}");
	}

	private void CardSetMaxMana(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		if (!int.TryParse(_1[2], out var result))
		{
			CommandLineCore.Print("参数错误");
			return;
		}
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (!int.TryParse(_1[3], out var result2))
		{
			CommandLineCore.Print("参数错误");
		}
		else
		{
			mainBattle._0024gVC((ControllerId)result, result2);
		}
	}

	private void CardSetCurMana(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		if (!int.TryParse(_1[2], out var result))
		{
			CommandLineCore.Print("参数错误");
			return;
		}
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (!int.TryParse(_1[3], out var result2))
		{
			CommandLineCore.Print("参数错误");
		}
		else
		{
			mainBattle._0024GVC((ControllerId)result, result2);
		}
	}

	private void AttachSouShenBuf(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		if (!int.TryParse(_1[2], out var result))
		{
			CommandLineCore.Print("参数错误");
			return;
		}
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (!int.TryParse(_1[3], out var result2))
		{
			CommandLineCore.Print("参数错误");
			return;
		}
		mainBattle._0024hVC((ControllerId)result, result2);
		BattleUITask.GetUITask().RefreshAllHandCardData();
	}

	private void AttachSouShenCustomBuf(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		if (!int.TryParse(_1[2], out var result))
		{
			CommandLineCore.Print("参数错误");
			return;
		}
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		if (!int.TryParse(_1[3], out var result2))
		{
			CommandLineCore.Print("参数错误");
			return;
		}
		mainBattle._0024Xed((ControllerId)result, result2);
		BattleUITask.GetUITask().RefreshAllHandCardData();
	}

	private void AddBattlePlayerEnvSouShenBuf(string[] _1)
	{
		int result;
		if (BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始前使用该命令");
		}
		else if (!int.TryParse(_1[2], out result))
		{
			CommandLineCore.Print("参数错误");
		}
		else
		{
			(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024HEe(result);
		}
	}

	private void BattleGm(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		string text = string.Empty;
		for (int i = 2; i < _1.Length; i++)
		{
			text = text + _1[i] + " ";
		}
		BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
		int _2 = 0;
		BattleTeamBase battleTeamBase = mainBattle._0024HDd();
		if (battleTeamBase == null)
		{
			CommandLineCore.Print("请稍后再试");
			return;
		}
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).ManualActionCtxMakeGMCmd(battleTeamBase._0024oHA(), text, out _2);
		if (_2 != 0)
		{
			CommandLineCore.PrintError($"执行失败, errCode={_2}");
		}
		else
		{
			CommandLineCore.Print("指令执行成功");
		}
	}

	private void ChangeMap(string[] _1)
	{
		int result;
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
		}
		else if (!int.TryParse(_1[2], out result))
		{
			CommandLineCore.Print("参数错误");
		}
		else
		{
			Singleton<BattleManager>.Instance.mainBattle._0024Kdd(result);
		}
	}

	private void ChangeTalent(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[3]);
		BattleActorBase battleActorBase = null;
		BattleGrid battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024jzc(num, num2);
		if (battleGrid != null)
		{
			battleActorBase = battleGrid._0024JH();
		}
		if (battleActorBase == null)
		{
			CommandLineCore.Print("找不到actor");
			return;
		}
		int num3 = int.Parse(_1[4]);
		battleActorBase._0024kGC(num3);
		CommandLineCore.Print("指令执行完毕");
	}

	private void SetPlayerActorInFormation(string[] _1)
	{
		if (BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始前使用该命令");
			return;
		}
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[3]);
		int num3 = int.Parse(_1[4]);
		bool flag = int.Parse(_1[5]) > 0;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		Grid2D grid2D = new Grid2D(num, num2);
		CharInstanceInfo charInstanceInfo = null;
		if (flag)
		{
			charInstanceInfo = Singleton<BattleManager>.Instance.mainBattle._0024yXC(num3);
			if (charInstanceInfo == null)
			{
				CommandLineCore.Print($"SetPlayerActorInFormation, charInstanceInfo == null:{num3}");
				return;
			}
		}
		else
		{
			IStaticActor staticActor = projectUPlayerContext.GamePlayer._0024qmD(num3);
			if (staticActor == null)
			{
				CommandLineCore.Print($"SetPlayerActorInFormation, staticActor == null:{num3}");
				return;
			}
			charInstanceInfo = staticActor._0024MLD();
		}
		projectUPlayerContext.SetPlayerActorInFormation(ControllerId.ControllerId_AttackPlayer0, charInstanceInfo, grid2D, out var _2);
		CommandLineCore.Print($"SetPlayerActorInFormation, errCode:{_2}");
	}

	private void ConfirmChoose(string[] _1)
	{
		if (!BattleStaticVar.isInMainBattleState)
		{
			CommandLineCore.Print("请在战斗开始后使用该命令");
			return;
		}
		int num = int.Parse(_1[2]);
		int num2 = ((_1.Length > 3) ? int.Parse(_1[3]) : 0);
		Singleton<BattleManager>.Instance.mainBattle._0024fXA(0, num, num2);
		CommandLineCore.Print($"ConfirmChoose, chooseIndex:{num}");
	}

	private void SetTalismanEffect(string[] _1)
	{
		List<int> list = new List<int>();
		for (int i = 2; i < _1.Length; i++)
		{
			string[] array = _1[i].Split(new char[5] { '-', ',', ';', '|', '/' }, StringSplitOptions.RemoveEmptyEntries);
			for (int j = 0; j < array.Length; j++)
			{
				if (!int.TryParse(array[j], out var result))
				{
					CommandLineCore.Print("参数错误");
					return;
				}
				list.Add(result);
			}
		}
		BattleCompFight4SixXuanXu._0024ipA(list);
		if (list.Count == 0)
		{
			CommandLineCore.Print("已清空玄机符效果GM设置");
			return;
		}
		CommandLineCore.Print(string.Format("设置玄机符效果GM成功:{0}", string.Join(",", list.Select((int num) => num.ToString()).ToArray())));
	}

	private void SetProcessBattleInfo(string[] _1)
	{
		if (_1.Length < 3)
		{
			CommandLineCore.Print("参数错误，示例：setprocessbattleinfo 1 1001 1001");
			return;
		}
		if (!TryParseBattleType(_1[2], out var _2))
		{
			CommandLineCore.Print("战斗类型参数错误");
			return;
		}
		List<int> list = new List<int>();
		for (int i = 3; i < _1.Length; i++)
		{
			string[] array = _1[i].Split(new char[5] { '-', ',', ';', '|', '/' }, StringSplitOptions.RemoveEmptyEntries);
			for (int j = 0; j < array.Length; j++)
			{
				if (!int.TryParse(array[j], out var result))
				{
					CommandLineCore.Print("战斗参数错误");
					return;
				}
				list.Add(result);
			}
		}
		if (PlayerContextBase.GetInstance() is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024JJd(_2, list.ToArray());
			CommandLineCore.Print(string.Format("设置战斗进程参数成功，battleType:{0}, params:{1}", _2, string.Join(",", list.Select((int num) => num.ToString()).ToArray())));
		}
		else
		{
			CommandLineCore.Print("玩家上下文为空");
		}
	}

	private bool TryParseBattleType(string _1, out BattleType _1)
	{
		if (int.TryParse(_1, out var result))
		{
			_1 = (BattleType)result;
			return true;
		}
		try
		{
			_1 = (BattleType)Enum.Parse(typeof(BattleType), _1, ignoreCase: true);
			return true;
		}
		catch
		{
			_1 = BattleType.BattleType_None;
			return false;
		}
	}

	private void ShowDamage(string[] _1)
	{
		if (!Singleton<BattleManager>.HasInstance)
		{
			CommandLineCore.PrintError("需要在战斗触发");
			return;
		}
		if (_1.Length < 10)
		{
			CommandLineCore.PrintError("参数个数错误, 需要9个参数, 例：showdamage 0 7 6 300 1 0 0 0\n数字参数说明：\n第一个：类型，0表示默认，1表示国风玩法新增\n第二个,第三个：格子坐标\n第四个：伤害值\n第五个：伤害还是加血，0表示伤害，1表示加血\n第六个：加血情况下是护甲还是治疗，0表示治疗，1表示护甲\n第七个：是否爆击，0表示不是爆击，1表示爆击\n第八个：压制情况，可以输入-1,0,1");
			return;
		}
		int num = int.Parse(_1[2]);
		num = ((num > 1) ? 1 : num);
		int num2 = int.Parse(_1[3]);
		int num3 = int.Parse(_1[4]);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(new Grid2D(num2, num3), ActorType.Actor);
		if (sceneActor == null)
		{
			CommandLineCore.PrintError("坐标错误, 找不到角色");
			return;
		}
		ActorDamageParam actorDamageParam = new ActorDamageParam();
		actorDamageParam.m_damageType = (ActorDamageParam.DamageType)num;
		if (actorDamageParam.m_damageType == ActorDamageParam.DamageType.Exp)
		{
			actorDamageParam.m_grid = new Grid2D(num2, num3);
		}
		else
		{
			actorDamageParam.m_actorId = sceneActor.ActorId;
		}
		actorDamageParam.m_value = int.Parse(_1[5]);
		actorDamageParam.m_isDamage = int.Parse(_1[6]) == 0;
		actorDamageParam.m_shieldRestore = int.Parse(_1[7]) > 0;
		actorDamageParam.m_isCritical = int.Parse(_1[8]) > 0;
		actorDamageParam.m_restraint = int.Parse(_1[9]);
		Singleton<EventManager>.Instance._0024VNb(EventID.SceneBloodValueChange, actorDamageParam);
	}

	private void ShowCombatDamage(string[] _1)
	{
		PlayerPrefs.SetString("nextCombatParam", string.Empty);
		PlayerPrefs.Save();
		if (!Singleton<BattleManager>.HasInstance)
		{
			CommandLineCore.PrintError("需要在战斗触发");
			return;
		}
		if (_1.Length < 6)
		{
			CommandLineCore.PrintError("参数个数错误, 需要6个参数, 例：showcombatdamage 7 13 300 1\n数字参数说明：\n第一个,第二个：格子坐标\n第三个：伤害值\n第四个：是否爆击\n");
			return;
		}
		int num = int.Parse(_1[2]);
		int num2 = int.Parse(_1[3]);
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(new Grid2D(num, num2), ActorType.Actor);
		if (sceneActor == null)
		{
			CommandLineCore.PrintError("坐标错误, 找不到角色");
			return;
		}
		int num3 = int.Parse(_1[4]);
		int num4 = int.Parse(_1[5]);
		string text = $"{sceneActor.ActorId}|{num3}|{num4}";
		PlayerPrefs.SetString("nextCombatParam", text);
		PlayerPrefs.Save();
		CommandLineCore.PrintSuccess("设置成功，参数为" + text);
	}

	private void SetExtraActionTimesOfEachTurnForEachActor(string[] _1)
	{
		if (!Singleton<BattleManager>.HasInstance)
		{
			CommandLineCore.PrintError("需要在战斗触发");
			return;
		}
		int num = int.Parse(_1[2]);
		Singleton<BattleManager>.Instance.mainBattle._0024QCd()._0024NeC(num);
	}

	private void CompleteBattle(string[] _1)
	{
		int num = 1;
		if (_1.Length > 2)
		{
			num = int.Parse(_1[2]);
		}
		string text = ((num == 1) ? "win" : "lose");
		CompleteBattle(text);
	}

	private void Relogin(string[] _1)
	{
		DebugGUI.Relogin();
	}

	private void StartBattle(string[] _1)
	{
		string text = string.Empty;
		if (_1.Length > 2)
		{
			text = _1[2];
		}
		DebugGUI.StartBattle(text);
	}

	private void OpenGuideGmUI(string[] _1)
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(GuideGMUITask).Name);
		if (uITaskBase == null || uITaskBase.State == Task.TaskState.Paused || uITaskBase.State == Task.TaskState.Stopped)
		{
			GuideGMUITask.StartTask();
			return;
		}
		Singleton<GuideManager>.Instance.SetBlockEnableInput(_1: false);
		uITaskBase.Pause();
	}

	private void OpenGmUI(string[] _1)
	{
		GmUITask.StartTask();
	}

	private void CloseDebugGui(string[] _1)
	{
		int num = 0;
		if (_1.Length > 2)
		{
			num = int.Parse(_1[2]);
		}
		DebugGUI.isRootOn = num == 1;
	}
}
