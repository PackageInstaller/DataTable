using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class SoulFilterPlanFilterUIUtil
{
	public static void GetSoulFilterItems(ref List<SoulItemInfo> p1, Dictionary<uint, byte> p2, IEnumerable<int> p3 = null, IEnumerable<SoulItemInfo> p4 = null)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		if (p1 == null)
		{
			p1 = new List<SoulItemInfo>();
		}
		foreach (SoulItemInfo item in (p4 != null) ? p4 : projectUPlayerContext.GamePlayer._0024niD<SoulItemInfo>())
		{
			if (MatchSoulFilterPlan(item, p2, p3) && !p1.Contains(item))
			{
				p1.Add(item);
			}
		}
	}

	public static bool MatchSoulFilterPlan(SoulItemInfo p1, Dictionary<uint, byte> p2, IEnumerable<int> p3 = null)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (p1 == null || p1.ItemConfig == null || p1.Config == null)
		{
			return false;
		}
		bool flag = p2 != null && p2.Count > 0;
		if (p3 != null && p3.Count() > 0 && !p3.Contains(p1.Config.SoulNameId))
		{
			return false;
		}
		if (!flag)
		{
			return true;
		}
		if (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Part) && !p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Part, p1.Config.SoulType.StoneType2FValue()))
		{
			return false;
		}
		if (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Rarity) && !p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Rarity, p1.ItemConfig.Rarity.Rarity2FValue()))
		{
			return false;
		}
		if (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Lock) && !p2.EqualFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Lock, 3) && (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Lock, 2) ^ p1.IsLocked))
		{
			return false;
		}
		if (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Discard) && !p2.EqualFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Discard, 3) && (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Discard, 2) ^ p1.PreDiscard))
		{
			return false;
		}
		if (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Equip) && !p2.EqualFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Equip, 3))
		{
			bool flag2 = p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Equip, 2);
			bool flag3 = projectUPlayerContext.GamePlayer._0024ZID(p1.InstanceId);
			if (flag2 ^ flag3)
			{
				return false;
			}
		}
		if (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_FixSoulProp) && !p2.EqualFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_FixSoulProp, 3))
		{
			bool flag4 = p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_FixSoulProp, 1);
			bool flag5 = SoulUIUtil.IsFixSoul(p1.m_itemId);
			if (flag4 ^ flag5)
			{
				return false;
			}
		}
		if (!MatchFilterLabel((SoulStoneLabel)p1.Label, p2))
		{
			return false;
		}
		if (!MatchFilterProps(p1, p2))
		{
			return false;
		}
		return true;
	}

	public static bool HaveFilterValue(this Dictionary<uint, byte> p1, SoulFilterPlanKey p2, byte p3)
	{
		if (!p1.HaveFilterValue(p2))
		{
			return false;
		}
		return (p1.get_Item((uint)p2) & p3) != 0;
	}

	public static bool EqualFilterValue(this Dictionary<uint, byte> p1, SoulFilterPlanKey p2, byte p3)
	{
		if (!p1.HaveFilterValue(p2))
		{
			return false;
		}
		return p1.get_Item((uint)p2) == p3;
	}

	public static bool HaveFilterValue(this Dictionary<uint, byte> p1, SoulFilterPlanKey p2)
	{
		if (p1 == null || !p1.ContainsKey((uint)p2))
		{
			return false;
		}
		return p1.get_Item((uint)p2) != 0;
	}

	public static byte GetMaxFlagValue(this byte p1)
	{
		byte result = 0;
		for (uint num = 1u; num != 0; num <<= 1)
		{
			if ((num & p1) != 0)
			{
				result = (byte)num;
			}
		}
		return result;
	}

	public static bool MatchFilterLabel(SoulStoneLabel p1, Dictionary<uint, byte> p2)
	{
		if (p2 == null)
		{
			return true;
		}
		if (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Mark, 2) && p1 != SoulStoneLabel.SoulStoneLabel_None)
		{
			return true;
		}
		if (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Mark, 1) && p1 == SoulStoneLabel.SoulStoneLabel_None)
		{
			return true;
		}
		if (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_MarkLabel))
		{
			return p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_MarkLabel, p1.StoneLabel2FValue());
		}
		return !p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Mark);
	}

	public static void GetFilterKeepPropIds(Dictionary<uint, byte> p1, ref List<int> p2)
	{
		if (p2 == null)
		{
			p2 = new List<int>();
		}
		p2.Clear();
		if (p1 == null)
		{
			return;
		}
		for (SoulFilterPlanKey soulFilterPlanKey = SoulFilterPlanKey.SoulFilterPlanKey_PropPhyAtt; soulFilterPlanKey < SoulFilterPlanKey.SoulFilterPlanKey_PropCount; soulFilterPlanKey++)
		{
			if (p1.HaveFilterValue(soulFilterPlanKey, 1))
			{
				GetPropIds(soulFilterPlanKey, out var p3, out var p4, out var p5);
				if (p5 >= 1)
				{
					p2.Add((int)p3);
				}
				if (p5 >= 2)
				{
					p2.Add((int)p4);
				}
			}
		}
	}

	public static bool MatchFilterProps(SoulItemInfo p1, Dictionary<uint, byte> p2)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p2 == null)
		{
			return true;
		}
		if (p1.AdvanceProperties == null)
		{
			return true;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(p1.Level) == null)
		{
			return true;
		}
		int num = 0;
		bool flag = false;
		for (SoulFilterPlanKey soulFilterPlanKey = SoulFilterPlanKey.SoulFilterPlanKey_PropPhyAtt; soulFilterPlanKey < SoulFilterPlanKey.SoulFilterPlanKey_PropCount; soulFilterPlanKey++)
		{
			if (p2.HaveFilterValue(soulFilterPlanKey))
			{
				flag = true;
				num += (MatchFilterProp(p1, soulFilterPlanKey, p2.HaveFilterValue(soulFilterPlanKey, 1)) ? 1 : 0);
			}
		}
		if (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_PropCount))
		{
			if (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_PropCount, 1))
			{
				return num < 2;
			}
			int num2 = 1;
			if (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_PropCount, 4))
			{
				num2 = 2;
			}
			else if (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_PropCount, 8))
			{
				num2 = 3;
			}
			else if (p2.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_PropCount, 16))
			{
				num2 = 4;
			}
			return num >= num2;
		}
		if (!flag)
		{
			return true;
		}
		return num > 0;
	}

	public static bool MatchFilterProp(SoulItemInfo p1, SoulFilterPlanKey p2, bool p3)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.AdvanceProperties == null)
		{
			return !p3;
		}
		bool flag = false;
		foreach (CommonPropertyInfo advanceProperty in p1.AdvanceProperties)
		{
			GetPropIds(p2, out var p4, out var p5, out var _);
			flag |= advanceProperty.Id == p4 || advanceProperty.Id == p5;
		}
		return p3 == flag;
	}

	private static void GetPropIds(SoulFilterPlanKey p1, out PropertiesId p2, out PropertiesId p3, out int p4)
	{
		p2 = (p3 = PropertiesId.PropertiesId_Level);
		if (p1 == SoulFilterPlanKey.SoulFilterPlanKey_PropPhyAtt)
		{
			p2 = PropertiesId.PropertiesId_AttackMult_S;
			p3 = PropertiesId.PropertiesId_AttackAdditional_S;
		}
		if (p1 == SoulFilterPlanKey.SoulFilterPlanKey_PropMagAtt)
		{
			p2 = PropertiesId.PropertiesId_SpiritMult_S;
			p3 = PropertiesId.PropertiesId_SpiritAdditional_S;
		}
		if (p1 == SoulFilterPlanKey.SoulFilterPlanKey_PropHp)
		{
			p2 = PropertiesId.PropertiesId_HpMaxMult_S;
			p3 = PropertiesId.PropertiesId_HpAdditional_S;
		}
		if (p1 == SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDmg)
		{
			p2 = PropertiesId.PropertiesId_PhysicDamageAdditionalAdd_S;
		}
		if (p1 == SoulFilterPlanKey.SoulFilterPlanKey_PropMagDmg)
		{
			p2 = PropertiesId.PropertiesId_MagicDamageAdditionalAdd_S;
		}
		if (p1 == SoulFilterPlanKey.SoulFilterPlanKey_PropPhyIgnore)
		{
			p2 = PropertiesId.PropertiesId_PhysicDefendBreakThroughAdditional_S;
		}
		if (p1 == SoulFilterPlanKey.SoulFilterPlanKey_PropMagIgnore)
		{
			p2 = PropertiesId.PropertiesId_MagicDefendBreakThroughAdditional_S;
		}
		if (p1 == SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDmgSub)
		{
			p2 = PropertiesId.PropertiesId_PhysicDamageAdditionalSub_S;
		}
		if (p1 == SoulFilterPlanKey.SoulFilterPlanKey_PropMagDmgSub)
		{
			p2 = PropertiesId.PropertiesId_MagicDamageAdditionalSub_S;
		}
		if (p1 == SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDef)
		{
			p2 = PropertiesId.PropertiesId_PhysicDefendMult_S;
		}
		if (p1 == SoulFilterPlanKey.SoulFilterPlanKey_PropMagDef)
		{
			p2 = PropertiesId.PropertiesId_MagicDefendMult_S;
		}
		if (p1 == SoulFilterPlanKey.SoulFilterPlanKey_PropCrRate)
		{
			p2 = PropertiesId.PropertiesId_RealCriticalRate_D;
		}
		if (p1 == SoulFilterPlanKey.SoulFilterPlanKey_PropCrResist)
		{
			p2 = PropertiesId.PropertiesId_CriticalRateSub_S;
		}
		if (p1 == SoulFilterPlanKey.SoulFilterPlanKey_PropFBDmg)
		{
			p2 = PropertiesId.PropertiesId_FightbackAttackDamageMult_S;
		}
		p4 = 0;
		p4 += ((p2 != PropertiesId.PropertiesId_Level) ? 1 : 0);
		p4 += ((p3 != PropertiesId.PropertiesId_Level) ? 1 : 0);
	}

	public static byte GetSortType(SoulFilterPlanUIData p1)
	{
		if (p1 == null || !p1.HaveFilterType(SoulFilterPlanKey.SoulFilterPlanKey_Sort))
		{
			return 1;
		}
		return p1.GetFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Sort);
	}

	public static int SoulTongCompareFunc(SoulItemInfo p1, SoulItemInfo p2, List<SoulItemInfo> p3)
	{
		bool p4 = p3 != null && SoulUIUtil.IsActiveSoulSuit(p3, p1);
		bool p5 = p3 != null && SoulUIUtil.IsActiveSoulSuit(p3, p2);
		return CompareBool(p4, p5);
	}

	public static int SoulTongCompareFunc(SoulItemInfo p1, SoulItemInfo p2, List<SoulItemInfo> p3, List<int> p4)
	{
		int num = SoulTongCompareFunc(p1, p2, p3);
		if (num != 0)
		{
			return num;
		}
		bool p5 = p4?.Contains(p1.Config.SuitGroupId) ?? false;
		bool p6 = p4?.Contains(p2.Config.SuitGroupId) ?? false;
		return CompareBool(p5, p6);
	}

	public static int SoulListItemCompare(SoulItemInfo p1, SoulItemInfo p2, byte p3, int p4 = 1, Func<SoulItemInfo, SoulItemInfo, int> p5 = null, bool p6 = false)
	{
		int num = p5?.Invoke(p1, p2) ?? 0;
		int num2 = p2.Level - p1.Level;
		int num3 = p2.ItemConfig.Rarity - p1.ItemConfig.Rarity;
		long num4 = p2.InstanceId - p1.InstanceId;
		int num5 = ((num4 != 0L) ? ((num4 > 0) ? 1 : (-1)) : 0);
		int num6 = p1.Config.SoulNameId - p2.Config.SoulNameId;
		int num7 = p1.Config.SoulType - p2.Config.SoulType;
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(p1.Config.SoulNameId);
		ConfigDataSoulSuitInfo configDataSoulSuitInfo2 = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(p2.Config.SoulNameId);
		int num8 = configDataSoulSuitInfo?.SortPriority ?? 0;
		int num9 = configDataSoulSuitInfo2?.SortPriority ?? 0;
		num6 = num8 - num9;
		switch (p3)
		{
		case 1:
			if (num != 0)
			{
				return p4 * num;
			}
			if (num2 != 0)
			{
				return p4 * num2;
			}
			if (num3 != 0)
			{
				return p4 * num3;
			}
			if (num6 != 0)
			{
				return p4 * num6;
			}
			if (num7 != 0)
			{
				return p4 * num7;
			}
			if (p6)
			{
				int num10 = GetSoulSortWeight(p2) - GetSoulSortWeight(p1);
				if (num10 != 0)
				{
					return p4 * num10;
				}
			}
			break;
		case 2:
			if (num5 != 0)
			{
				return p4 * num5;
			}
			if (num2 != 0)
			{
				return p4 * num2;
			}
			if (num3 != 0)
			{
				return p4 * num3;
			}
			if (num6 != 0)
			{
				return p4 * num6;
			}
			if (num7 != 0)
			{
				return p4 * num7;
			}
			break;
		case 4:
			if (num2 != 0)
			{
				return p4 * num2;
			}
			if (num6 != 0)
			{
				return p4 * num6;
			}
			if (num7 != 0)
			{
				return p4 * num7;
			}
			if (num3 != 0)
			{
				return p4 * num3;
			}
			break;
		case 8:
			if (num != 0)
			{
				return p4 * num;
			}
			if (num6 != 0)
			{
				return p4 * num6;
			}
			if (num7 != 0)
			{
				return p4 * num7;
			}
			if (num3 != 0)
			{
				return p4 * num3;
			}
			if (num2 != 0)
			{
				return p4 * num2;
			}
			break;
		case 16:
			if (num3 != 0)
			{
				return p4 * num3;
			}
			if (num2 != 0)
			{
				return p4 * num2;
			}
			if (num6 != 0)
			{
				return p4 * num6;
			}
			if (num7 != 0)
			{
				return p4 * num7;
			}
			break;
		case 32:
			if (num7 != 0)
			{
				return p4 * num7;
			}
			if (num2 != 0)
			{
				return p4 * num2;
			}
			if (num3 != 0)
			{
				return p4 * num3;
			}
			if (num6 != 0)
			{
				return p4 * num6;
			}
			break;
		}
		if (num8 != num9)
		{
			return p4 * (num8 - num9);
		}
		int num11 = p1.m_itemId - p2.m_itemId;
		if (num11 != 0)
		{
			return num11;
		}
		return p4 * num5;
	}

	private static int GetSoulSortWeight(SoulItemInfo p1)
	{
		if (p1 == null || p1.Config == null || p1.AdvanceProperties == null || p1.AdvanceProperties.Count == 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < p1.AdvanceProperties.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = p1.AdvanceProperties.get_Item(i);
			if (commonPropertyInfo != null)
			{
				num += ConfigDataSoulSortWeightInfo.GetPropertySortWeight(p1.Config.SuitGroupId, commonPropertyInfo.Id);
			}
		}
		return num;
	}

	public static int CompareBool(bool p1, bool p2)
	{
		if (p1)
		{
			if (!p2)
			{
				return -1;
			}
		}
		else if (p2 && !p1)
		{
			return 1;
		}
		return 0;
	}

	public static string GetNameEx(this SoulFilterPlanInfo p1)
	{
		if (p1 == null || string.IsNullOrEmpty(p1.Name))
		{
			return ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulFilterPlanTip3);
		}
		return p1.Name;
	}

	public static bool IsSoulFilterPlanFull(int p1, bool p2 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return true;
		}
		int num = projectUPlayerContext.GamePlayer._0024vdD().Count();
		int num2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SoulFilterPlanMaxCount);
		if (num + p1 > num2)
		{
			if (p2)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulFilterPlanTip2), num, num2));
			}
			return true;
		}
		return false;
	}
}
