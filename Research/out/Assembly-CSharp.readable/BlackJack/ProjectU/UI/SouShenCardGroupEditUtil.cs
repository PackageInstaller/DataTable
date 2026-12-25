using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class SouShenCardGroupEditUtil
{
	public static string GetGroupName(SouShenCardGroupInfo p1)
	{
		if (p1 == null)
		{
			return string.Empty;
		}
		if (!string.IsNullOrEmpty(p1.GroupName))
		{
			return p1.GroupName;
		}
		if (p1.MonsterRefinerId > 0)
		{
			ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p1.MonsterRefinerId);
			int p2 = ((configDataSouShenMonsterRefinerInfo != null) ? ((configDataSouShenMonsterRefinerInfo.CharacterId > 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId) : 0);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
			if (configDataCharacterInfo == null)
			{
				return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardGroupEditTip3), UIUtility.GetChineseNumbers(p1.SortId));
			}
			return $"{configDataCharacterInfo.Name}·{UIUtility.GetChineseNumbers(p1.SortId)}";
		}
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardGroupEditTip3), UIUtility.GetChineseNumbers(p1.SortId));
	}

	public static int GetGroupCardCount(SouShenCardGroupInfo p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		int num = p1.CharacterCards.Count;
		foreach (KeyValuePair<int, int> monsterCardId in p1.MonsterCardIds)
		{
			num += monsterCardId.Value;
		}
		foreach (KeyValuePair<int, int> spellCardId in p1.SpellCardIds)
		{
			num += spellCardId.Value;
		}
		return num;
	}

	public static bool HaveCard(int p1, ENSouShenCardGroupCardType p2)
	{
		return GetCardNum(p1, p2) > 0;
	}

	public static int GetCardNum(int p1, ENSouShenCardGroupCardType p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		if (p2 == ENSouShenCardGroupCardType.Character || p2 == ENSouShenCardGroupCardType.Refiner)
		{
			if (projectUPlayerContext.GamePlayer._0024snD(p1) == null)
			{
				return 0;
			}
			return 1;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = projectUPlayerContext.GamePlayer._0024DFe();
		if (souShenGuildHallInfo == null)
		{
			return 0;
		}
		Dictionary<int, int> dictionary = ((p2 == ENSouShenCardGroupCardType.Monster) ? souShenGuildHallInfo.MonsterCardIds : souShenGuildHallInfo.SpellCardIds);
		if (!dictionary.ContainsKey(p1))
		{
			return 0;
		}
		return dictionary.get_Item(p1);
	}

	public static int GetCardCost(int p1, ENSouShenCardGroupCardType p2, int p3 = 0)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		switch (p2)
		{
		case ENSouShenCardGroupCardType.Monster:
		case ENSouShenCardGroupCardType.Spell:
			if (configDataSouShenCardInfo == null)
			{
				return 0;
			}
			return configDataSouShenCardInfo.InitCost / 100;
		case ENSouShenCardGroupCardType.Refiner:
		{
			int refinerCnfIdByCardId = GetRefinerCnfIdByCardId(p1);
			return ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(refinerCnfIdByCardId)?.MonsterRefinerSpellCost ?? 0;
		}
		default:
		{
			SouShenCardGroupInfo souShenCardGroupInfo = projectUPlayerContext.GamePlayer._0024IFe(p3);
			bool num = souShenCardGroupInfo?.CharacterCards.ContainsKey(p1) ?? false;
			int num2 = configDataSouShenCardInfo.InitCost;
			if (num)
			{
				num2 += souShenCardGroupInfo.CharacterCards.get_Item(p1)._0024Jmb() * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
			}
			else
			{
				foreach (int item in Singleton<SouShenLocalDataManager>.Instance.GetLocalCharCardSkill(p1))
				{
					num2 += GetSkillCost(item);
				}
			}
			return num2 / 100;
		}
		}
	}

	public static int GetCardCost(int p1, ENSouShenCardGroupCardType p2, SouShenCardGroupInfo p3)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1);
		switch (p2)
		{
		case ENSouShenCardGroupCardType.Monster:
		case ENSouShenCardGroupCardType.Spell:
			if (configDataSouShenCardInfo == null)
			{
				return 0;
			}
			return configDataSouShenCardInfo.InitCost / 100;
		case ENSouShenCardGroupCardType.Refiner:
		{
			int refinerCnfIdByCardId = GetRefinerCnfIdByCardId(p1);
			return ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(refinerCnfIdByCardId)?.MonsterRefinerSpellCost ?? 0;
		}
		default:
		{
			bool num = p3?.CharacterCards.ContainsKey(p1) ?? false;
			int num2 = configDataSouShenCardInfo.InitCost;
			if (num)
			{
				num2 += p3.CharacterCards.get_Item(p1)._0024Jmb() * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
			}
			return num2 / 100;
		}
		}
	}

	public static int GetSkillCost(int p1)
	{
		int num = 0;
		if (p1 < 64100001)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
			if (configDataSkillInfo != null)
			{
				num += configDataSkillInfo.SkillPointsCost;
			}
			else
			{
				ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
				if (configDataPassiveSkillInfo != null)
				{
					num += configDataPassiveSkillInfo.SkillPointsCost;
				}
			}
		}
		else
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
			if (configDataPassiveSkillInfo2 != null)
			{
				num += configDataPassiveSkillInfo2.SkillPointsCost;
			}
			else
			{
				ConfigDataSkillInfo configDataSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
				if (configDataSkillInfo2 != null)
				{
					num += configDataSkillInfo2.SkillPointsCost;
				}
			}
		}
		return num * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
	}

	public static int GetSkillCost(List<int> p1)
	{
		if (p1 == null || p1.Count < 1)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in p1)
		{
			num += GetSkillCost(item);
		}
		return num;
	}

	public static int GetSouShenCardCost(int p1, List<int> p2, List<int> p3)
	{
		return ((ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1)?.InitCost ?? 0) + GetSkillCost(p2) + GetSkillCost(p3)) / 100;
	}

	public static int GetSouShenCardCost(int p1, params int[] p2)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1)?.InitCost ?? 0;
		for (int i = 0; i < p2.Length; i++)
		{
			num += GetSkillCost(p2[i]);
		}
		return num / 100;
	}

	public static void GetCardIdList(ENSouShenCardGroupCardType p1, ref List<int> p2, ENSouShenCardGroupViewType p3)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		if (p2 == null)
		{
			p2 = new List<int>();
		}
		p2.Clear();
		SouShenGuildHallInfo souShenGuildHallInfo = projectUPlayerContext.GamePlayer._0024DFe();
		switch (p3)
		{
		case ENSouShenCardGroupViewType.All:
			switch (p1)
			{
			case ENSouShenCardGroupCardType.Refiner:
				p2.AddRange(projectUPlayerContext.GamePlayer._0024RcD());
				break;
			case ENSouShenCardGroupCardType.Character:
				p2.AddRange(projectUPlayerContext.GamePlayer._0024ScD());
				break;
			case ENSouShenCardGroupCardType.Monster:
				p2.AddRange(projectUPlayerContext.GamePlayer._0024TcD());
				break;
			case ENSouShenCardGroupCardType.Spell:
				p2.AddRange(projectUPlayerContext.GamePlayer._0024UcD());
				break;
			}
			return;
		case ENSouShenCardGroupViewType.Have:
			switch (p1)
			{
			case ENSouShenCardGroupCardType.Refiner:
			{
				foreach (int item in projectUPlayerContext.GamePlayer._0024RcD())
				{
					if (projectUPlayerContext.GamePlayer._0024snD(item) != null)
					{
						p2.Add(item);
					}
				}
				break;
			}
			case ENSouShenCardGroupCardType.Character:
			{
				foreach (int item2 in projectUPlayerContext.GamePlayer._0024ScD())
				{
					if (projectUPlayerContext.GamePlayer._0024snD(item2) != null)
					{
						p2.Add(item2);
					}
				}
				break;
			}
			case ENSouShenCardGroupCardType.Monster:
				if (souShenGuildHallInfo == null)
				{
					break;
				}
				{
					foreach (KeyValuePair<int, int> monsterCardId in souShenGuildHallInfo.MonsterCardIds)
					{
						if (monsterCardId.Value > 0)
						{
							p2.Add(monsterCardId.Key);
						}
					}
					break;
				}
			case ENSouShenCardGroupCardType.Spell:
				if (souShenGuildHallInfo == null)
				{
					break;
				}
				{
					foreach (KeyValuePair<int, int> spellCardId in souShenGuildHallInfo.SpellCardIds)
					{
						if (spellCardId.Value > 0)
						{
							p2.Add(spellCardId.Key);
						}
					}
					break;
				}
			}
			return;
		}
		switch (p1)
		{
		case ENSouShenCardGroupCardType.Refiner:
		{
			foreach (int item3 in projectUPlayerContext.GamePlayer._0024RcD())
			{
				if (projectUPlayerContext.GamePlayer._0024snD(item3) == null)
				{
					p2.Add(item3);
				}
			}
			break;
		}
		case ENSouShenCardGroupCardType.Character:
		{
			foreach (int item4 in projectUPlayerContext.GamePlayer._0024ScD())
			{
				if (projectUPlayerContext.GamePlayer._0024snD(item4) == null)
				{
					p2.Add(item4);
				}
			}
			break;
		}
		case ENSouShenCardGroupCardType.Monster:
		{
			foreach (int item5 in projectUPlayerContext.GamePlayer._0024TcD())
			{
				if (souShenGuildHallInfo == null || !souShenGuildHallInfo.MonsterCardIds.ContainsKey(item5))
				{
					p2.Add(item5);
				}
			}
			break;
		}
		case ENSouShenCardGroupCardType.Spell:
		{
			foreach (int item6 in projectUPlayerContext.GamePlayer._0024UcD())
			{
				if (souShenGuildHallInfo == null || !souShenGuildHallInfo.SpellCardIds.ContainsKey(item6))
				{
					p2.Add(item6);
				}
			}
			break;
		}
		}
	}

	public static int GetRefinerCnfIdByCardId(int p1)
	{
		return ConfigDataSouShenMonsterRefinerInfo.GetCharRefinerByCharId(p1)?.ID ?? 0;
	}

	public static bool IsCardInGroup(int p1, int p2, ENSouShenCardGroupCardType p3)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = projectUPlayerContext.GamePlayer._0024IFe(p2);
		if (souShenCardGroupInfo == null)
		{
			return false;
		}
		return p3 switch
		{
			ENSouShenCardGroupCardType.Refiner => souShenCardGroupInfo.MonsterRefinerId == p1, 
			ENSouShenCardGroupCardType.Character => souShenCardGroupInfo.CharacterCards.ContainsKey(p1), 
			ENSouShenCardGroupCardType.Monster => souShenCardGroupInfo.MonsterCardIds.ContainsKey(p1), 
			ENSouShenCardGroupCardType.Spell => souShenCardGroupInfo.SpellCardIds.ContainsKey(p1), 
			_ => false, 
		};
	}

	public static int GetCardNumInGroup(int p1, int p2, ENSouShenCardGroupCardType p3)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = projectUPlayerContext.GamePlayer._0024IFe(p2);
		if (souShenCardGroupInfo == null)
		{
			return 0;
		}
		switch (p3)
		{
		case ENSouShenCardGroupCardType.Refiner:
			return 1;
		case ENSouShenCardGroupCardType.Character:
			return 1;
		case ENSouShenCardGroupCardType.Monster:
			if (!souShenCardGroupInfo.MonsterCardIds.ContainsKey(p1))
			{
				return 0;
			}
			return souShenCardGroupInfo.MonsterCardIds.get_Item(p1);
		case ENSouShenCardGroupCardType.Spell:
			if (!souShenCardGroupInfo.SpellCardIds.ContainsKey(p1))
			{
				return 0;
			}
			return souShenCardGroupInfo.SpellCardIds.get_Item(p1);
		default:
			return 0;
		}
	}

	public static Rarity GetCardRarity(int p1, ENSouShenCardGroupCardType p2)
	{
		if (p2 == ENSouShenCardGroupCardType.Refiner)
		{
			return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1)?.Rarity ?? Rarity.Rarity_N;
		}
		return ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(p1)?.Rarity ?? Rarity.Rarity_R;
	}

	public static void SendRenameReq(int p1, string p2, Action<bool> p3 = null)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		SouShenCardGroupInfo souShenCardGroupInfo = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024IFe(p1) : null);
		p2 = p2.Trim();
		string groupName = GetGroupName(souShenCardGroupInfo);
		if (souShenCardGroupInfo == null || p2 == groupName || string.IsNullOrEmpty(p2) || !projectUPlayerContext.GamePlayer._0024GFe(p1, p2, out var _))
		{
			if (p3 != null)
			{
				p3(obj: false);
			}
			return;
		}
		SouShenRenameCardGroupReqNetWork souShenRenameCardGroupReqNetWork = new SouShenRenameCardGroupReqNetWork(p1, p2);
		souShenRenameCardGroupReqNetWork.EventOnStop += (Task task) =>
		{
			SouShenRenameCardGroupReqNetWork souShenRenameCardGroupReqNetWork2 = task as SouShenRenameCardGroupReqNetWork;
			if (souShenRenameCardGroupReqNetWork2.Result == 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SaveSucceed);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(souShenRenameCardGroupReqNetWork2.Result);
			}
			if (p3 != null)
			{
				p3(souShenRenameCardGroupReqNetWork2.Result == 0);
			}
		};
		souShenRenameCardGroupReqNetWork.Start();
	}

	public static void SendCreateGroupReq(Action<bool, int> p1 = null)
	{
		if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024fFe(out var p2))
		{
			CommonUtility.ShowErrorCodeStringInfo(p2);
			return;
		}
		SouShenSaveCardGroupReqNetWork souShenSaveCardGroupReqNetWork = new SouShenSaveCardGroupReqNetWork();
		souShenSaveCardGroupReqNetWork.EventOnStop += (Task task) =>
		{
			SouShenSaveCardGroupReqNetWork souShenSaveCardGroupReqNetWork2 = task as SouShenSaveCardGroupReqNetWork;
			if (souShenSaveCardGroupReqNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(souShenSaveCardGroupReqNetWork2.Result);
			}
			if (p1 != null)
			{
				p1(souShenSaveCardGroupReqNetWork2.Result == 0, souShenSaveCardGroupReqNetWork2.GroupId);
			}
		};
		souShenSaveCardGroupReqNetWork.Start();
	}

	public static void DelGroup(int p1, Action<bool> p2 = null)
	{
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardGroupEditTip4), () =>
		{
			SendDelGroupReq(p1, p2);
		}, null, MessageBoxType.Normal, p5: true);
	}

	private static void SendDelGroupReq(int p1, Action<bool> p2 = null)
	{
		SouShenDelCardGroupReqNetWork souShenDelCardGroupReqNetWork = new SouShenDelCardGroupReqNetWork(p1);
		souShenDelCardGroupReqNetWork.EventOnStop += (Task task) =>
		{
			SouShenDelCardGroupReqNetWork souShenDelCardGroupReqNetWork2 = task as SouShenDelCardGroupReqNetWork;
			if (souShenDelCardGroupReqNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(souShenDelCardGroupReqNetWork2.Result);
			}
			if (p2 != null)
			{
				p2(souShenDelCardGroupReqNetWork2.Result == 0);
			}
		};
		souShenDelCardGroupReqNetWork.Start();
	}

	public static void ExportGroupCode(int p1, Action<bool, string> p2 = null, bool p3 = false)
	{
		if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024mFe(p1, out var p4))
		{
			CommonUtility.ShowErrorCodeStringInfo(p4);
			return;
		}
		SouShenExportCardGroupReqNetWork souShenExportCardGroupReqNetWork = new SouShenExportCardGroupReqNetWork(p1);
		souShenExportCardGroupReqNetWork.EventOnStop += (Task task) =>
		{
			SouShenExportCardGroupReqNetWork souShenExportCardGroupReqNetWork2 = task as SouShenExportCardGroupReqNetWork;
			if (souShenExportCardGroupReqNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(souShenExportCardGroupReqNetWork2.Result);
			}
			if (p2 != null)
			{
				p2(souShenExportCardGroupReqNetWork2.Result == 0, souShenExportCardGroupReqNetWork2.ExportCode);
			}
			if ((souShenExportCardGroupReqNetWork2.Result == 0) & p3)
			{
				UniClipboard.SetText(souShenExportCardGroupReqNetWork2.ExportCode);
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SouShenCardGroupEditTip14);
			}
		};
		souShenExportCardGroupReqNetWork.Start();
	}

	public static void CreateGroupByCode(Action<bool, int> p1 = null)
	{
		string exportkey = UniClipboard.GetText();
		if (string.IsNullOrEmpty(exportkey))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SouShenCardGroupEditTip1);
			return;
		}
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardGroupEditTip2), () =>
		{
			GetExportInfo(exportkey, (bool flag, SouShenCardGroupExportInfo p2, bool flag2) =>
			{
				if (flag)
				{
					SendCreateGroupReq((bool flag3, int p3) =>
					{
						if (flag3)
						{
							SendReplaceReq(p3, p2, (bool flag4, int arg) =>
							{
								if (flag4)
								{
									TipWindowUITask.ShowTipWindow(flag2 ? StringTableId.StringTableId_SouShenCardGroupEditTip5 : StringTableId.StringTableId_SouShenCardGroupEditTip6);
								}
								if (p1 != null)
								{
									p1(flag4, arg);
								}
							});
						}
					});
				}
			});
		}, null, MessageBoxType.Normal, p5: true);
	}

	public static void ReplaceGroupByCode(int p1, Action<bool, int> p2 = null)
	{
		string exportkey = UniClipboard.GetText();
		if (string.IsNullOrEmpty(exportkey))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SouShenCardGroupEditTip1);
			return;
		}
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_SouShenCardGroupEditTip12), () =>
		{
			GetExportInfo(exportkey, (bool flag, SouShenCardGroupExportInfo p4, bool flag2) =>
			{
				int p3 = p1;
				if (flag)
				{
					SendReplaceReq(p3, p4, (bool flag3, int arg) =>
					{
						if (flag3)
						{
							TipWindowUITask.ShowTipWindow(flag2 ? StringTableId.StringTableId_SouShenCardGroupEditTip5 : StringTableId.StringTableId_SouShenCardGroupEditTip6);
						}
						if (p2 != null)
						{
							p2(flag3, arg);
						}
					});
				}
			});
		}, null, MessageBoxType.Normal, p5: true);
	}

	private static void GetExportInfo(string p1, Action<bool, SouShenCardGroupExportInfo, bool> p2 = null)
	{
		SouShenGetExportInfoReqNetWork souShenGetExportInfoReqNetWork = new SouShenGetExportInfoReqNetWork(p1);
		souShenGetExportInfoReqNetWork.EventOnStop += (Task task) =>
		{
			SouShenGetExportInfoReqNetWork souShenGetExportInfoReqNetWork2 = task as SouShenGetExportInfoReqNetWork;
			if (souShenGetExportInfoReqNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(souShenGetExportInfoReqNetWork2.Result);
			}
			if (p2 != null)
			{
				p2(souShenGetExportInfoReqNetWork2.Result == 0, souShenGetExportInfoReqNetWork2.ExportInfo, souShenGetExportInfoReqNetWork2.IsPartValid);
			}
		};
		souShenGetExportInfoReqNetWork.Start();
	}

	private static void SendReplaceReq(int p1, SouShenCardGroupExportInfo p2, Action<bool, int> p3 = null)
	{
		SouShenCardGroupReplaceReqNetWork souShenCardGroupReplaceReqNetWork = new SouShenCardGroupReplaceReqNetWork(p1, p2);
		souShenCardGroupReplaceReqNetWork.EventOnStop += (Task task) =>
		{
			SouShenCardGroupReplaceReqNetWork souShenCardGroupReplaceReqNetWork2 = task as SouShenCardGroupReplaceReqNetWork;
			if (souShenCardGroupReplaceReqNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(souShenCardGroupReplaceReqNetWork2.Result);
			}
			if (p3 != null)
			{
				p3(souShenCardGroupReplaceReqNetWork2.Result == 0, souShenCardGroupReplaceReqNetWork2.GroupId);
			}
		};
		souShenCardGroupReplaceReqNetWork.Start();
	}

	public static bool HaveRedPoint(ENSouShenCardGroupCardType p1, int p2)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return !projectUPlayerContext.GamePlayer._0024EAD(GameFunctionType.GameFunctionType_SouShenCardGroup, (int)p1, p2);
	}

	public static void RemoveRedPoint(ENSouShenCardGroupCardType p1, int p2)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024eAD(GameFunctionType.GameFunctionType_SouShenCardGroup, (int)p1, p2);
		}
	}
}
