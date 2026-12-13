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
	public static void GetSoulFilterItems(ref List<SoulItemInfo> _1, Dictionary<uint, byte> _1, IEnumerable<int> _1 = null, IEnumerable<SoulItemInfo> _1 = null)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		if (_1 == null)
		{
			_1 = new List<SoulItemInfo>();
		}
		foreach (SoulItemInfo item in (_1 != null) ? _1 : projectUPlayerContext.GamePlayer._0024McD<SoulItemInfo>())
		{
			if (MatchSoulFilterPlan(item, _1, _1) && !_1.Contains(item))
			{
				_1.Add(item);
			}
		}
	}

	public static bool MatchSoulFilterPlan(SoulItemInfo _1, Dictionary<uint, byte> _1, IEnumerable<int> _1 = null)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (_1 == null || _1.ItemConfig == null || _1.Config == null)
		{
			return false;
		}
		bool flag = _1 != null && _1.Count > 0;
		if (_1 != null && _1.Count() > 0 && !_1.Contains(_1.Config.SoulNameId))
		{
			return false;
		}
		if (!flag)
		{
			return true;
		}
		if (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Part) && !_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Part, _1.Config.SoulType.StoneType2FValue()))
		{
			return false;
		}
		if (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Rarity) && !_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Rarity, _1.ItemConfig.Rarity.Rarity2FValue()))
		{
			return false;
		}
		if (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Lock) && !_1.EqualFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Lock, 3) && (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Lock, 2) ^ _1.IsLocked))
		{
			return false;
		}
		if (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Discard) && !_1.EqualFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Discard, 3) && (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Discard, 2) ^ _1.PreDiscard))
		{
			return false;
		}
		if (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Equip) && !_1.EqualFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Equip, 3))
		{
			bool flag2 = _1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Equip, 2);
			bool flag3 = projectUPlayerContext.GamePlayer._0024zCD(_1.InstanceId);
			if (flag2 ^ flag3)
			{
				return false;
			}
		}
		if (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_FixSoulProp) && !_1.EqualFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_FixSoulProp, 3))
		{
			bool flag4 = _1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_FixSoulProp, 1);
			bool flag5 = SoulUIUtil.IsFixSoul(_1.m_itemId);
			if (flag4 ^ flag5)
			{
				return false;
			}
		}
		if (!MatchFilterLabel((SoulStoneLabel)_1.Label, _1))
		{
			return false;
		}
		if (!MatchFilterProps(_1, _1))
		{
			return false;
		}
		return true;
	}

	public static bool HaveFilterValue(this Dictionary<uint, byte> _1, SoulFilterPlanKey _1, byte _1)
	{
		if (!_1.HaveFilterValue(_1))
		{
			return false;
		}
		return (_1.get_Item((uint)_1) & _1) != 0;
	}

	public static bool EqualFilterValue(this Dictionary<uint, byte> _1, SoulFilterPlanKey _1, byte _1)
	{
		if (!_1.HaveFilterValue(_1))
		{
			return false;
		}
		return _1.get_Item((uint)_1) == _1;
	}

	public static bool HaveFilterValue(this Dictionary<uint, byte> _1, SoulFilterPlanKey _1)
	{
		if (_1 == null || !_1.ContainsKey((uint)_1))
		{
			return false;
		}
		return _1.get_Item((uint)_1) != 0;
	}

	public static byte GetMaxFlagValue(this byte _1)
	{
		byte result = 0;
		for (uint num = 1u; num != 0; num <<= 1)
		{
			if ((num & _1) != 0)
			{
				result = (byte)num;
			}
		}
		return result;
	}

	public static bool MatchFilterLabel(SoulStoneLabel _1, Dictionary<uint, byte> _1)
	{
		if (_1 == null)
		{
			return true;
		}
		if (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Mark, 2) && _1 != SoulStoneLabel.SoulStoneLabel_None)
		{
			return true;
		}
		if (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Mark, 1) && _1 == SoulStoneLabel.SoulStoneLabel_None)
		{
			return true;
		}
		if (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_MarkLabel))
		{
			return _1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_MarkLabel, _1.StoneLabel2FValue());
		}
		return !_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Mark);
	}

	public static void GetFilterKeepPropIds(Dictionary<uint, byte> _1, ref List<int> _1)
	{
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		_1.Clear();
		if (_1 == null)
		{
			return;
		}
		for (SoulFilterPlanKey soulFilterPlanKey = SoulFilterPlanKey.SoulFilterPlanKey_PropPhyAtt; soulFilterPlanKey < SoulFilterPlanKey.SoulFilterPlanKey_PropCount; soulFilterPlanKey++)
		{
			if (_1.HaveFilterValue(soulFilterPlanKey, 1))
			{
				GetPropIds(soulFilterPlanKey, out var _2, out var _3, out var _4);
				if (_4 >= 1)
				{
					_1.Add((int)_2);
				}
				if (_4 >= 2)
				{
					_1.Add((int)_3);
				}
			}
		}
	}

	public static bool MatchFilterProps(SoulItemInfo _1, Dictionary<uint, byte> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == null)
		{
			return true;
		}
		if (_1.AdvanceProperties == null)
		{
			return true;
		}
		if (ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(_1.Level) == null)
		{
			return true;
		}
		int num = 0;
		bool flag = false;
		for (SoulFilterPlanKey soulFilterPlanKey = SoulFilterPlanKey.SoulFilterPlanKey_PropPhyAtt; soulFilterPlanKey < SoulFilterPlanKey.SoulFilterPlanKey_PropCount; soulFilterPlanKey++)
		{
			if (_1.HaveFilterValue(soulFilterPlanKey))
			{
				flag = true;
				num += (MatchFilterProp(_1, soulFilterPlanKey, _1.HaveFilterValue(soulFilterPlanKey, 1)) ? 1 : 0);
			}
		}
		if (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_PropCount))
		{
			if (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_PropCount, 1))
			{
				return num < 2;
			}
			int num2 = 1;
			if (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_PropCount, 4))
			{
				num2 = 2;
			}
			else if (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_PropCount, 8))
			{
				num2 = 3;
			}
			else if (_1.HaveFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_PropCount, 16))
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

	public static bool MatchFilterProp(SoulItemInfo _1, SoulFilterPlanKey _1, bool _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.AdvanceProperties == null)
		{
			return !_1;
		}
		bool flag = false;
		foreach (CommonPropertyInfo advanceProperty in _1.AdvanceProperties)
		{
			GetPropIds(_1, out var _2, out var _3, out var _);
			flag |= advanceProperty.Id == _2 || advanceProperty.Id == _3;
		}
		return _1 == flag;
	}

	private static void GetPropIds(SoulFilterPlanKey _1, out PropertiesId _1, out PropertiesId _1, out int _1)
	{
		_1 = (_1 = PropertiesId.PropertiesId_Level);
		if (_1 == SoulFilterPlanKey.SoulFilterPlanKey_PropPhyAtt)
		{
			_1 = PropertiesId.PropertiesId_AttackMult_S;
			_1 = PropertiesId.PropertiesId_AttackAdditional_S;
		}
		if (_1 == SoulFilterPlanKey.SoulFilterPlanKey_PropMagAtt)
		{
			_1 = PropertiesId.PropertiesId_SpiritMult_S;
			_1 = PropertiesId.PropertiesId_SpiritAdditional_S;
		}
		if (_1 == SoulFilterPlanKey.SoulFilterPlanKey_PropHp)
		{
			_1 = PropertiesId.PropertiesId_HpMaxMult_S;
			_1 = PropertiesId.PropertiesId_HpAdditional_S;
		}
		if (_1 == SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDmg)
		{
			_1 = PropertiesId.PropertiesId_PhysicDamageAdditionalAdd_S;
		}
		if (_1 == SoulFilterPlanKey.SoulFilterPlanKey_PropMagDmg)
		{
			_1 = PropertiesId.PropertiesId_MagicDamageAdditionalAdd_S;
		}
		if (_1 == SoulFilterPlanKey.SoulFilterPlanKey_PropPhyIgnore)
		{
			_1 = PropertiesId.PropertiesId_PhysicDefendBreakThroughAdditional_S;
		}
		if (_1 == SoulFilterPlanKey.SoulFilterPlanKey_PropMagIgnore)
		{
			_1 = PropertiesId.PropertiesId_MagicDefendBreakThroughAdditional_S;
		}
		if (_1 == SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDmgSub)
		{
			_1 = PropertiesId.PropertiesId_PhysicDamageAdditionalSub_S;
		}
		if (_1 == SoulFilterPlanKey.SoulFilterPlanKey_PropMagDmgSub)
		{
			_1 = PropertiesId.PropertiesId_MagicDamageAdditionalSub_S;
		}
		if (_1 == SoulFilterPlanKey.SoulFilterPlanKey_PropPhyDef)
		{
			_1 = PropertiesId.PropertiesId_PhysicDefendMult_S;
		}
		if (_1 == SoulFilterPlanKey.SoulFilterPlanKey_PropMagDef)
		{
			_1 = PropertiesId.PropertiesId_MagicDefendMult_S;
		}
		if (_1 == SoulFilterPlanKey.SoulFilterPlanKey_PropCrRate)
		{
			_1 = PropertiesId.PropertiesId_RealCriticalRate_D;
		}
		if (_1 == SoulFilterPlanKey.SoulFilterPlanKey_PropCrResist)
		{
			_1 = PropertiesId.PropertiesId_CriticalRateSub_S;
		}
		if (_1 == SoulFilterPlanKey.SoulFilterPlanKey_PropFBDmg)
		{
			_1 = PropertiesId.PropertiesId_FightbackAttackDamageMult_S;
		}
		_1 = 0;
		_1 += ((_1 != PropertiesId.PropertiesId_Level) ? 1 : 0);
		_1 += ((_1 != PropertiesId.PropertiesId_Level) ? 1 : 0);
	}

	public static byte GetSortType(SoulFilterPlanUIData _1)
	{
		if (_1 == null || !_1.HaveFilterType(SoulFilterPlanKey.SoulFilterPlanKey_Sort))
		{
			return 1;
		}
		return _1.GetFilterValue(SoulFilterPlanKey.SoulFilterPlanKey_Sort);
	}

	public static int SoulTongCompareFunc(SoulItemInfo _1, SoulItemInfo _1, List<SoulItemInfo> _1)
	{
		bool num = _1 != null && SoulUIUtil.IsActiveSoulSuit(_1, _1);
		bool flag = _1 != null && SoulUIUtil.IsActiveSoulSuit(_1, _1);
		return CompareBool(num, flag);
	}

	public static int SoulTongCompareFunc(SoulItemInfo _1, SoulItemInfo _1, List<SoulItemInfo> _1, List<int> _1)
	{
		int num = SoulTongCompareFunc(_1, _1, _1);
		if (num != 0)
		{
			return num;
		}
		bool num2 = _1?.Contains(_1.Config.SuitGroupId) ?? false;
		bool flag = _1?.Contains(_1.Config.SuitGroupId) ?? false;
		return CompareBool(num2, flag);
	}

	public static int SoulListItemCompare(SoulItemInfo _1, SoulItemInfo _1, byte _1, int _1 = 1, Func<SoulItemInfo, SoulItemInfo, int> _1 = null, bool _1 = false)
	{
		int num = _1?.Invoke(_1, _1) ?? 0;
		int num2 = _1.Level - _1.Level;
		int num3 = _1.ItemConfig.Rarity - _1.ItemConfig.Rarity;
		long num4 = _1.InstanceId - _1.InstanceId;
		int num5 = ((num4 != 0L) ? ((num4 > 0) ? 1 : (-1)) : 0);
		int num6 = _1.Config.SoulNameId - _1.Config.SoulNameId;
		int num7 = _1.Config.SoulType - _1.Config.SoulType;
		ConfigDataSoulSuitInfo configDataSoulSuitInfo = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(_1.Config.SoulNameId);
		ConfigDataSoulSuitInfo configDataSoulSuitInfo2 = ConfigDataLoader.Instance.GetConfigDataSoulSuitInfo(_1.Config.SoulNameId);
		int num8 = configDataSoulSuitInfo?.SortPriority ?? 0;
		int num9 = configDataSoulSuitInfo2?.SortPriority ?? 0;
		num6 = num8 - num9;
		switch (_1)
		{
		case 1:
			if (num != 0)
			{
				return _1 * num;
			}
			if (num2 != 0)
			{
				return _1 * num2;
			}
			if (num3 != 0)
			{
				return _1 * num3;
			}
			if (num6 != 0)
			{
				return _1 * num6;
			}
			if (num7 != 0)
			{
				return _1 * num7;
			}
			if (_1)
			{
				int num10 = GetSoulSortWeight(_1) - GetSoulSortWeight(_1);
				if (num10 != 0)
				{
					return _1 * num10;
				}
			}
			break;
		case 2:
			if (num5 != 0)
			{
				return _1 * num5;
			}
			if (num2 != 0)
			{
				return _1 * num2;
			}
			if (num3 != 0)
			{
				return _1 * num3;
			}
			if (num6 != 0)
			{
				return _1 * num6;
			}
			if (num7 != 0)
			{
				return _1 * num7;
			}
			break;
		case 4:
			if (num2 != 0)
			{
				return _1 * num2;
			}
			if (num6 != 0)
			{
				return _1 * num6;
			}
			if (num7 != 0)
			{
				return _1 * num7;
			}
			if (num3 != 0)
			{
				return _1 * num3;
			}
			break;
		case 8:
			if (num != 0)
			{
				return _1 * num;
			}
			if (num6 != 0)
			{
				return _1 * num6;
			}
			if (num7 != 0)
			{
				return _1 * num7;
			}
			if (num3 != 0)
			{
				return _1 * num3;
			}
			if (num2 != 0)
			{
				return _1 * num2;
			}
			break;
		case 16:
			if (num3 != 0)
			{
				return _1 * num3;
			}
			if (num2 != 0)
			{
				return _1 * num2;
			}
			if (num6 != 0)
			{
				return _1 * num6;
			}
			if (num7 != 0)
			{
				return _1 * num7;
			}
			break;
		case 32:
			if (num7 != 0)
			{
				return _1 * num7;
			}
			if (num2 != 0)
			{
				return _1 * num2;
			}
			if (num3 != 0)
			{
				return _1 * num3;
			}
			if (num6 != 0)
			{
				return _1 * num6;
			}
			break;
		}
		if (num8 != num9)
		{
			return _1 * (num8 - num9);
		}
		int num11 = _1.m_itemId - _1.m_itemId;
		if (num11 != 0)
		{
			return num11;
		}
		return _1 * num5;
	}

	private static int GetSoulSortWeight(SoulItemInfo _1)
	{
		if (_1 == null || _1.Config == null || _1.AdvanceProperties == null || _1.AdvanceProperties.Count == 0)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < _1.AdvanceProperties.Count; i++)
		{
			CommonPropertyInfo commonPropertyInfo = _1.AdvanceProperties.get_Item(i);
			if (commonPropertyInfo != null)
			{
				num += ConfigDataSoulSortWeightInfo.GetPropertySortWeight(_1.Config.SuitGroupId, commonPropertyInfo.Id);
			}
		}
		return num;
	}

	public static int CompareBool(bool _1, bool _1)
	{
		if (_1)
		{
			if (!_1)
			{
				return -1;
			}
		}
		else if (_1 && !_1)
		{
			return 1;
		}
		return 0;
	}

	public static string GetNameEx(this SoulFilterPlanInfo _1)
	{
		if (_1 == null || string.IsNullOrEmpty(_1.Name))
		{
			return ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulFilterPlanTip3);
		}
		return _1.Name;
	}

	public static bool IsSoulFilterPlanFull(int _1, bool _1 = true)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return true;
		}
		int num = projectUPlayerContext.GamePlayer._0024jXd().Count();
		int num2 = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_SoulFilterPlanMaxCount);
		if (num + _1 > num2)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulFilterPlanTip2), num, num2));
			}
			return true;
		}
		return false;
	}
}
