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
	public static string GetGroupName(SouShenCardGroupInfo _1)
	{
		if (_1 == null)
		{
			return string.Empty;
		}
		if (!string.IsNullOrEmpty(_1.GroupName))
		{
			return _1.GroupName;
		}
		if (_1.MonsterRefinerId > 0)
		{
			ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(_1.MonsterRefinerId);
			int num = ((configDataSouShenMonsterRefinerInfo != null) ? ((configDataSouShenMonsterRefinerInfo.CharacterId > 0) ? configDataSouShenMonsterRefinerInfo.CharacterId : configDataSouShenMonsterRefinerInfo.NPCCharId) : 0);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
			if (configDataCharacterInfo == null)
			{
				return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SouShenCardGroupEditTip3), UIUtility.GetChineseNumbers(_1.SortId));
			}
			return $"{configDataCharacterInfo.Name}·{UIUtility.GetChineseNumbers(_1.SortId)}";
		}
		return string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SouShenCardGroupEditTip3), UIUtility.GetChineseNumbers(_1.SortId));
	}

	public static int GetGroupCardCount(SouShenCardGroupInfo _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		int num = _1.CharacterCards.Count;
		foreach (KeyValuePair<int, int> monsterCardId in _1.MonsterCardIds)
		{
			num += monsterCardId.Value;
		}
		foreach (KeyValuePair<int, int> spellCardId in _1.SpellCardIds)
		{
			num += spellCardId.Value;
		}
		return num;
	}

	public static bool HaveCard(int _1, ENSouShenCardGroupCardType _1)
	{
		return GetCardNum(_1, _1) > 0;
	}

	public static int GetCardNum(int _1, ENSouShenCardGroupCardType _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		if (_1 == ENSouShenCardGroupCardType.Character || _1 == ENSouShenCardGroupCardType.Refiner)
		{
			if (projectUPlayerContext.GamePlayer._0024ahD(_1) == null)
			{
				return 0;
			}
			return 1;
		}
		SouShenGuildHallInfo souShenGuildHallInfo = projectUPlayerContext.GamePlayer._0024xYD();
		if (souShenGuildHallInfo == null)
		{
			return 0;
		}
		Dictionary<int, int> dictionary = ((_1 == ENSouShenCardGroupCardType.Monster) ? souShenGuildHallInfo.MonsterCardIds : souShenGuildHallInfo.SpellCardIds);
		if (!dictionary.ContainsKey(_1))
		{
			return 0;
		}
		return dictionary.get_Item(_1);
	}

	public static int GetCardCost(int _1, ENSouShenCardGroupCardType _1, int _1 = 0)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		switch (_1)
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
			int refinerCnfIdByCardId = GetRefinerCnfIdByCardId(_1);
			return ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(refinerCnfIdByCardId)?.MonsterRefinerSpellCost ?? 0;
		}
		default:
		{
			SouShenCardGroupInfo souShenCardGroupInfo = projectUPlayerContext.GamePlayer._0024czD(_1);
			bool num = souShenCardGroupInfo?.CharacterCards.ContainsKey(_1) ?? false;
			int num2 = configDataSouShenCardInfo.InitCost;
			if (num)
			{
				num2 += souShenCardGroupInfo.CharacterCards.get_Item(_1)._0024aLb() * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
			}
			else
			{
				foreach (int item in Singleton<SouShenLocalDataManager>.Instance.GetLocalCharCardSkill(_1))
				{
					num2 += GetSkillCost(item);
				}
			}
			return num2 / 100;
		}
		}
	}

	public static int GetCardCost(int _1, ENSouShenCardGroupCardType _1, SouShenCardGroupInfo _1)
	{
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1);
		switch (_1)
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
			int refinerCnfIdByCardId = GetRefinerCnfIdByCardId(_1);
			return ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(refinerCnfIdByCardId)?.MonsterRefinerSpellCost ?? 0;
		}
		default:
		{
			bool num = _1?.CharacterCards.ContainsKey(_1) ?? false;
			int num2 = configDataSouShenCardInfo.InitCost;
			if (num)
			{
				num2 += _1.CharacterCards.get_Item(_1)._0024aLb() * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
			}
			return num2 / 100;
		}
		}
	}

	public static int GetSkillCost(int _1)
	{
		int num = 0;
		if (_1 < 64100001)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			if (configDataSkillInfo != null)
			{
				num += configDataSkillInfo.SkillPointsCost;
			}
			else
			{
				ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
				if (configDataPassiveSkillInfo != null)
				{
					num += configDataPassiveSkillInfo.SkillPointsCost;
				}
			}
		}
		else
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			if (configDataPassiveSkillInfo2 != null)
			{
				num += configDataPassiveSkillInfo2.SkillPointsCost;
			}
			else
			{
				ConfigDataSkillInfo configDataSkillInfo2 = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
				if (configDataSkillInfo2 != null)
				{
					num += configDataSkillInfo2.SkillPointsCost;
				}
			}
		}
		return num * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
	}

	public static int GetSkillCost(List<int> _1)
	{
		if (_1 == null || _1.Count < 1)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in _1)
		{
			num += GetSkillCost(item);
		}
		return num;
	}

	public static int GetSouShenCardCost(int _1, List<int> _1, List<int> _1)
	{
		return ((ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1)?.InitCost ?? 0) + GetSkillCost(_1) + GetSkillCost(_1)) / 100;
	}

	public static int GetSouShenCardCost(int _1, params int[] _1)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1)?.InitCost ?? 0;
		for (int i = 0; i < _1.Length; i++)
		{
			num += GetSkillCost(_1[i]);
		}
		return num / 100;
	}

	public static void GetCardIdList(ENSouShenCardGroupCardType _1, ref List<int> _1, ENSouShenCardGroupViewType _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		_1.Clear();
		SouShenGuildHallInfo souShenGuildHallInfo = projectUPlayerContext.GamePlayer._0024xYD();
		switch (_1)
		{
		case ENSouShenCardGroupViewType.All:
			switch (_1)
			{
			case ENSouShenCardGroupCardType.Refiner:
				_1.AddRange(projectUPlayerContext.GamePlayer._0024FWd());
				break;
			case ENSouShenCardGroupCardType.Character:
				_1.AddRange(projectUPlayerContext.GamePlayer._0024GWd());
				break;
			case ENSouShenCardGroupCardType.Monster:
				_1.AddRange(projectUPlayerContext.GamePlayer._0024HWd());
				break;
			case ENSouShenCardGroupCardType.Spell:
				_1.AddRange(projectUPlayerContext.GamePlayer._0024IWd());
				break;
			}
			return;
		case ENSouShenCardGroupViewType.Have:
			switch (_1)
			{
			case ENSouShenCardGroupCardType.Refiner:
			{
				foreach (int item in projectUPlayerContext.GamePlayer._0024FWd())
				{
					if (projectUPlayerContext.GamePlayer._0024ahD(item) != null)
					{
						_1.Add(item);
					}
				}
				break;
			}
			case ENSouShenCardGroupCardType.Character:
			{
				foreach (int item2 in projectUPlayerContext.GamePlayer._0024GWd())
				{
					if (projectUPlayerContext.GamePlayer._0024ahD(item2) != null)
					{
						_1.Add(item2);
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
							_1.Add(monsterCardId.Key);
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
							_1.Add(spellCardId.Key);
						}
					}
					break;
				}
			}
			return;
		}
		switch (_1)
		{
		case ENSouShenCardGroupCardType.Refiner:
		{
			foreach (int item3 in projectUPlayerContext.GamePlayer._0024FWd())
			{
				if (projectUPlayerContext.GamePlayer._0024ahD(item3) == null)
				{
					_1.Add(item3);
				}
			}
			break;
		}
		case ENSouShenCardGroupCardType.Character:
		{
			foreach (int item4 in projectUPlayerContext.GamePlayer._0024GWd())
			{
				if (projectUPlayerContext.GamePlayer._0024ahD(item4) == null)
				{
					_1.Add(item4);
				}
			}
			break;
		}
		case ENSouShenCardGroupCardType.Monster:
		{
			foreach (int item5 in projectUPlayerContext.GamePlayer._0024HWd())
			{
				if (souShenGuildHallInfo == null || !souShenGuildHallInfo.MonsterCardIds.ContainsKey(item5))
				{
					_1.Add(item5);
				}
			}
			break;
		}
		case ENSouShenCardGroupCardType.Spell:
		{
			foreach (int item6 in projectUPlayerContext.GamePlayer._0024IWd())
			{
				if (souShenGuildHallInfo == null || !souShenGuildHallInfo.SpellCardIds.ContainsKey(item6))
				{
					_1.Add(item6);
				}
			}
			break;
		}
		}
	}

	public static int GetRefinerCnfIdByCardId(int _1)
	{
		return ConfigDataSouShenMonsterRefinerInfo.GetCharRefinerByCharId(_1)?.ID ?? 0;
	}

	public static bool IsCardInGroup(int _1, int _1, ENSouShenCardGroupCardType _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = projectUPlayerContext.GamePlayer._0024czD(_1);
		if (souShenCardGroupInfo == null)
		{
			return false;
		}
		return _1 switch
		{
			ENSouShenCardGroupCardType.Refiner => souShenCardGroupInfo.MonsterRefinerId == _1, 
			ENSouShenCardGroupCardType.Character => souShenCardGroupInfo.CharacterCards.ContainsKey(_1), 
			ENSouShenCardGroupCardType.Monster => souShenCardGroupInfo.MonsterCardIds.ContainsKey(_1), 
			ENSouShenCardGroupCardType.Spell => souShenCardGroupInfo.SpellCardIds.ContainsKey(_1), 
			_ => false, 
		};
	}

	public static int GetCardNumInGroup(int _1, int _1, ENSouShenCardGroupCardType _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return 0;
		}
		SouShenCardGroupInfo souShenCardGroupInfo = projectUPlayerContext.GamePlayer._0024czD(_1);
		if (souShenCardGroupInfo == null)
		{
			return 0;
		}
		switch (_1)
		{
		case ENSouShenCardGroupCardType.Refiner:
			return 1;
		case ENSouShenCardGroupCardType.Character:
			return 1;
		case ENSouShenCardGroupCardType.Monster:
			if (!souShenCardGroupInfo.MonsterCardIds.ContainsKey(_1))
			{
				return 0;
			}
			return souShenCardGroupInfo.MonsterCardIds.get_Item(_1);
		case ENSouShenCardGroupCardType.Spell:
			if (!souShenCardGroupInfo.SpellCardIds.ContainsKey(_1))
			{
				return 0;
			}
			return souShenCardGroupInfo.SpellCardIds.get_Item(_1);
		default:
			return 0;
		}
	}

	public static Rarity GetCardRarity(int _1, ENSouShenCardGroupCardType _1)
	{
		if (_1 == ENSouShenCardGroupCardType.Refiner)
		{
			return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1)?.Rarity ?? Rarity.Rarity_N;
		}
		return ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(_1)?.Rarity ?? Rarity.Rarity_R;
	}

	public static void SendRenameReq(int _1, string _1, Action<bool> _1 = null)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		SouShenCardGroupInfo souShenCardGroupInfo = ((projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null) ? projectUPlayerContext.GamePlayer._0024czD(_1) : null);
		_1 = _1.Trim();
		string groupName = GetGroupName(souShenCardGroupInfo);
		if (souShenCardGroupInfo == null || _1 == groupName || string.IsNullOrEmpty(_1) || !projectUPlayerContext.GamePlayer._0024azD(_1, _1, out var _))
		{
			if (_1 != null)
			{
				_1(obj: false);
			}
			return;
		}
		SouShenRenameCardGroupReqNetWork souShenRenameCardGroupReqNetWork = new SouShenRenameCardGroupReqNetWork(_1, _1);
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
			if (_1 != null)
			{
				_1(souShenRenameCardGroupReqNetWork2.Result == 0);
			}
		};
		souShenRenameCardGroupReqNetWork.Start();
	}

	public static void SendCreateGroupReq(Action<bool, int> _1 = null)
	{
		if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024YYD(out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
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
			if (_1 != null)
			{
				_1(souShenSaveCardGroupReqNetWork2.Result == 0, souShenSaveCardGroupReqNetWork2.GroupId);
			}
		};
		souShenSaveCardGroupReqNetWork.Start();
	}

	public static void DelGroup(int _1, Action<bool> _1 = null)
	{
		MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SouShenCardGroupEditTip4), () =>
		{
			SendDelGroupReq(_1, _1);
		}, null, MessageBoxType.Normal, _1: true);
	}

	private static void SendDelGroupReq(int _1, Action<bool> _1 = null)
	{
		SouShenDelCardGroupReqNetWork souShenDelCardGroupReqNetWork = new SouShenDelCardGroupReqNetWork(_1);
		souShenDelCardGroupReqNetWork.EventOnStop += (Task task) =>
		{
			SouShenDelCardGroupReqNetWork souShenDelCardGroupReqNetWork2 = task as SouShenDelCardGroupReqNetWork;
			if (souShenDelCardGroupReqNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(souShenDelCardGroupReqNetWork2.Result);
			}
			if (_1 != null)
			{
				_1(souShenDelCardGroupReqNetWork2.Result == 0);
			}
		};
		souShenDelCardGroupReqNetWork.Start();
	}

	public static void ExportGroupCode(int _1, Action<bool, string> _1 = null, bool _1 = false)
	{
		if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024FzD(_1, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		SouShenExportCardGroupReqNetWork souShenExportCardGroupReqNetWork = new SouShenExportCardGroupReqNetWork(_1);
		souShenExportCardGroupReqNetWork.EventOnStop += (Task task) =>
		{
			SouShenExportCardGroupReqNetWork souShenExportCardGroupReqNetWork2 = task as SouShenExportCardGroupReqNetWork;
			if (souShenExportCardGroupReqNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(souShenExportCardGroupReqNetWork2.Result);
			}
			if (_1 != null)
			{
				_1(souShenExportCardGroupReqNetWork2.Result == 0, souShenExportCardGroupReqNetWork2.ExportCode);
			}
			if ((souShenExportCardGroupReqNetWork2.Result == 0) & _1)
			{
				UniClipboard.SetText(souShenExportCardGroupReqNetWork2.ExportCode);
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SouShenCardGroupEditTip14);
			}
		};
		souShenExportCardGroupReqNetWork.Start();
	}

	public static void CreateGroupByCode(Action<bool, int> _1 = null)
	{
		string exportkey = UniClipboard.GetText();
		if (string.IsNullOrEmpty(exportkey))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SouShenCardGroupEditTip1);
			return;
		}
		MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SouShenCardGroupEditTip2), () =>
		{
			GetExportInfo(exportkey, (bool flag, SouShenCardGroupExportInfo souShenCardGroupExportInfo, bool flag2) =>
			{
				if (flag)
				{
					SendCreateGroupReq((bool flag3, int num) =>
					{
						if (flag3)
						{
							SendReplaceReq(num, souShenCardGroupExportInfo, (bool flag4, int arg) =>
							{
								if (flag4)
								{
									TipWindowUITask.ShowTipWindow(flag2 ? StringTableId.StringTableId_SouShenCardGroupEditTip5 : StringTableId.StringTableId_SouShenCardGroupEditTip6);
								}
								if (_1 != null)
								{
									_1(flag4, arg);
								}
							});
						}
					});
				}
			});
		}, null, MessageBoxType.Normal, _1: true);
	}

	public static void ReplaceGroupByCode(int _1, Action<bool, int> _1 = null)
	{
		string exportkey = UniClipboard.GetText();
		if (string.IsNullOrEmpty(exportkey))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SouShenCardGroupEditTip1);
			return;
		}
		MessageBox.Show(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SouShenCardGroupEditTip12), () =>
		{
			GetExportInfo(exportkey, (bool flag, SouShenCardGroupExportInfo souShenCardGroupExportInfo, bool flag2) =>
			{
				int num = _1;
				if (flag)
				{
					SendReplaceReq(num, souShenCardGroupExportInfo, (bool flag3, int arg) =>
					{
						if (flag3)
						{
							TipWindowUITask.ShowTipWindow(flag2 ? StringTableId.StringTableId_SouShenCardGroupEditTip5 : StringTableId.StringTableId_SouShenCardGroupEditTip6);
						}
						if (_1 != null)
						{
							_1(flag3, arg);
						}
					});
				}
			});
		}, null, MessageBoxType.Normal, _1: true);
	}

	private static void GetExportInfo(string _1, Action<bool, SouShenCardGroupExportInfo, bool> _1 = null)
	{
		SouShenGetExportInfoReqNetWork souShenGetExportInfoReqNetWork = new SouShenGetExportInfoReqNetWork(_1);
		souShenGetExportInfoReqNetWork.EventOnStop += (Task task) =>
		{
			SouShenGetExportInfoReqNetWork souShenGetExportInfoReqNetWork2 = task as SouShenGetExportInfoReqNetWork;
			if (souShenGetExportInfoReqNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(souShenGetExportInfoReqNetWork2.Result);
			}
			if (_1 != null)
			{
				_1(souShenGetExportInfoReqNetWork2.Result == 0, souShenGetExportInfoReqNetWork2.ExportInfo, souShenGetExportInfoReqNetWork2.IsPartValid);
			}
		};
		souShenGetExportInfoReqNetWork.Start();
	}

	private static void SendReplaceReq(int _1, SouShenCardGroupExportInfo _1, Action<bool, int> _1 = null)
	{
		SouShenCardGroupReplaceReqNetWork souShenCardGroupReplaceReqNetWork = new SouShenCardGroupReplaceReqNetWork(_1, _1);
		souShenCardGroupReplaceReqNetWork.EventOnStop += (Task task) =>
		{
			SouShenCardGroupReplaceReqNetWork souShenCardGroupReplaceReqNetWork2 = task as SouShenCardGroupReplaceReqNetWork;
			if (souShenCardGroupReplaceReqNetWork2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(souShenCardGroupReplaceReqNetWork2.Result);
			}
			if (_1 != null)
			{
				_1(souShenCardGroupReplaceReqNetWork2.Result == 0, souShenCardGroupReplaceReqNetWork2.GroupId);
			}
		};
		souShenCardGroupReplaceReqNetWork.Start();
	}

	public static bool HaveRedPoint(ENSouShenCardGroupCardType _1, int _1)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		return !projectUPlayerContext.GamePlayer._0024SUd(GameFunctionType.GameFunctionType_SouShenCardGroup, (int)_1, _1);
	}

	public static void RemoveRedPoint(ENSouShenCardGroupCardType _1, int _1)
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			projectUPlayerContext.GamePlayer._0024sUd(GameFunctionType.GameFunctionType_SouShenCardGroup, (int)_1, _1);
		}
	}
}
