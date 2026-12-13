using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using Google.Protobuf.Collections;
using ProjectU.LogicBase.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class GodDemonUIUtil
{
	public static bool IsGodDemon(ActorSign _1)
	{
		if (_1 != ActorSign.ActorSign_Demon)
		{
			return _1 == ActorSign.ActorSign_God;
		}
		return true;
	}

	public static bool IsGodDemon(int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null)
		{
			return IsGodDemon(configDataCharacterInfo.ActorSign);
		}
		return false;
	}

	public static bool IsAttackSlot(ActorSign _1, int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)_1)?.AttackLinkSlotIds.Contains(_1) ?? false;
	}

	public static bool IsAttackSlot(ActorSign _1, ActorSign _1)
	{
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)_1);
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return false;
		}
		for (int i = 0; i < configDataCharacterBaseGodDemonInfo.AttackSign.Count; i++)
		{
			if (configDataCharacterBaseGodDemonInfo.AttackSign.get_Item(i) == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsSlotUnlock(StaticActor _1, int _1)
	{
		if (_1 == null)
		{
			return false;
		}
		bool flag = IsAttackSlot(_1._0024cFC(), _1);
		int _2;
		return _1._0024ViC(flag, _1, out _2);
	}

	public static bool IsSlotUnlock(CharInstanceInfo _1, int _1)
	{
		ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(_1);
		if (configDataCharGodDemonLinkSlotInfo != null)
		{
			return configDataCharGodDemonLinkSlotInfo.UnLockStar <= _1.m_star;
		}
		return false;
	}

	public static bool IsValidSlotSign(StaticActor _1, ActorSign _1, bool _1)
	{
		if (_1 == null)
		{
			return false;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)_1._0024cFC());
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return false;
		}
		ActorSign actorSign = (_1 ? GetAttackSlotAddSign(_1) : GetDefenseSlotAddSign(_1));
		if (actorSign != ActorSign.ActorSign_Unknow && actorSign != _1)
		{
			return false;
		}
		if (actorSign == _1)
		{
			return true;
		}
		foreach (ActorSign item in _1 ? configDataCharacterBaseGodDemonInfo.AttackSign : configDataCharacterBaseGodDemonInfo.DefendSign)
		{
			if (item == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsSlotFull(StaticActor _1, bool _1)
	{
		if (_1 == null)
		{
			return false;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)_1._0024cFC());
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return false;
		}
		RepeatedField<int> repeatedField = (_1 ? configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds : configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds);
		for (int i = 0; i < repeatedField.Count; i++)
		{
			int num = repeatedField.get_Item(i);
			if (IsSlotUnlock(_1, num) && _1._0024wiC(_1, num) == 0)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsSlotFull(CharInstanceInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (!IsGodDemon(_1.m_charId))
		{
			return false;
		}
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in _1.GodDemonInfo.GodDemonAttackLinks)
		{
			if (IsSlotUnlock(_1, godDemonAttackLink.Value.SlotId) && godDemonAttackLink.Value.JoinCharId <= 0)
			{
				return false;
			}
		}
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in _1.GodDemonInfo.GodDemonDefendLinks)
		{
			if (IsSlotUnlock(_1, godDemonDefendLink.Value.SlotId) && godDemonDefendLink.Value.JoinCharId <= 0)
			{
				return false;
			}
		}
		return true;
	}

	public static int GetSlotCharSlotId(StaticActor _1, int _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)_1._0024cFC());
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return 0;
		}
		RepeatedField<int> attackLinkSlotIds = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		for (int i = 0; i < attackLinkSlotIds.Count; i++)
		{
			int num = attackLinkSlotIds.get_Item(i);
			if (_1._0024wiC(_1: true, num) == _1)
			{
				return num;
			}
		}
		attackLinkSlotIds = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		for (int j = 0; j < attackLinkSlotIds.Count; j++)
		{
			int num2 = attackLinkSlotIds.get_Item(j);
			if (_1._0024wiC(_1: false, num2) == _1)
			{
				return num2;
			}
		}
		return 0;
	}

	public static int GetSlotCharSlotId(BattleActorChar _1, int _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)_1._0024cFC());
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return 0;
		}
		RepeatedField<int> attackLinkSlotIds = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		for (int i = 0; i < attackLinkSlotIds.Count; i++)
		{
			int num = attackLinkSlotIds.get_Item(i);
			if (_1._0024wiC(_1: true, num) == _1)
			{
				return num;
			}
		}
		attackLinkSlotIds = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		for (int j = 0; j < attackLinkSlotIds.Count; j++)
		{
			int num2 = attackLinkSlotIds.get_Item(j);
			if (_1._0024wiC(_1: false, num2) == _1)
			{
				return num2;
			}
		}
		return 0;
	}

	public static ActorSign GetAttackSlotAddSign(StaticActor _1)
	{
		ActorSign _2 = ActorSign.ActorSign_Unknow;
		if (_1 == null || !_1._0024xiC(_1: true, out _2))
		{
			return ActorSign.ActorSign_Unknow;
		}
		return _2;
	}

	public static ActorSign GetAttackSlotAddSignRestraint(StaticActor _1)
	{
		return ActorSignMultHelper.GetRestraintActorSign(GetAttackSlotAddSign(_1));
	}

	public static int GetAttackSlotAddCharNum(StaticActor _1)
	{
		return _1?._0024XiC(true) ?? 0;
	}

	public static ActorSign GetAttackSlotAddSign(BattleActorChar _1)
	{
		ActorSign _2 = ActorSign.ActorSign_Unknow;
		if (_1 == null || !_1._0024xiC(_1: true, out _2))
		{
			return ActorSign.ActorSign_Unknow;
		}
		return _2;
	}

	public static ActorSign GetAttackSlotAddSignRestraint(BattleActorChar _1)
	{
		return ActorSignMultHelper.GetRestraintActorSign(GetAttackSlotAddSign(_1));
	}

	public static int GetAttackSlotAddCharNum(BattleActorChar _1)
	{
		return _1?._0024XiC(true) ?? 0;
	}

	public static ActorSign GetAttackSlotAddSign(CharSimpleInfo _1)
	{
		if (_1 == null || _1.GodDemonInfo == null || _1.GodDemonInfo.GodDemonAttackLinks == null)
		{
			return ActorSign.ActorSign_Unknow;
		}
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in _1.GodDemonInfo.GodDemonAttackLinks)
		{
			if (godDemonAttackLink.Value.JoinCharId > 0)
			{
				return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(godDemonAttackLink.Value.JoinCharId).ActorSign;
			}
		}
		return ActorSign.ActorSign_Unknow;
	}

	public static ActorSign GetAttackSlotAddSign(CharInstanceInfo _1)
	{
		if (_1 == null || _1.GodDemonInfo == null || _1.GodDemonInfo.GodDemonAttackLinks == null)
		{
			return ActorSign.ActorSign_Unknow;
		}
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in _1.GodDemonInfo.GodDemonAttackLinks)
		{
			if (godDemonAttackLink.Value.JoinCharId > 0)
			{
				return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(godDemonAttackLink.Value.JoinCharId).ActorSign;
			}
		}
		return ActorSign.ActorSign_Unknow;
	}

	public static ActorSign GetAttackSlotAddSignRestraint(CharSimpleInfo _1)
	{
		return ActorSignMultHelper.GetRestraintActorSign(GetAttackSlotAddSign(_1));
	}

	public static int GetAttackSlotAddCharNum(CharSimpleInfo _1)
	{
		if (_1 == null || _1.GodDemonInfo == null || _1.GodDemonInfo.GodDemonAttackLinks == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in _1.GodDemonInfo.GodDemonAttackLinks)
		{
			num += ((godDemonAttackLink.Value.JoinCharId > 0) ? 1 : 0);
		}
		return num;
	}

	public static ActorSign GetDefenseSlotAddSign(StaticActor _1)
	{
		ActorSign _2 = ActorSign.ActorSign_Unknow;
		if (_1 == null || !_1._0024xiC(_1: false, out _2))
		{
			return ActorSign.ActorSign_Unknow;
		}
		return _2;
	}

	public static ActorSign GetDefenseSlotAddSignRestriant(StaticActor _1)
	{
		return ActorSignMultHelper.GetRestraintActorSign(GetDefenseSlotAddSign(_1));
	}

	public static int GetDefenseSlotAddCharNum(StaticActor _1)
	{
		return _1?._0024XiC(false) ?? 0;
	}

	public static ActorSign GetDefenseSlotAddSign(BattleActorChar _1)
	{
		ActorSign _2 = ActorSign.ActorSign_Unknow;
		if (_1 == null || !_1._0024xiC(_1: false, out _2))
		{
			return ActorSign.ActorSign_Unknow;
		}
		return _2;
	}

	public static ActorSign GetDefenseSlotAddSignRestriant(BattleActorChar _1)
	{
		return ActorSignMultHelper.GetRestraintActorSign(GetDefenseSlotAddSign(_1));
	}

	public static int GetDefenseSlotAddCharNum(BattleActorChar _1)
	{
		return _1?._0024XiC(false) ?? 0;
	}

	public static ActorSign GetDefenseSlotAddSign(CharSimpleInfo _1)
	{
		if (_1 == null || _1.GodDemonInfo == null || _1.GodDemonInfo.GodDemonDefendLinks == null)
		{
			return ActorSign.ActorSign_Unknow;
		}
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in _1.GodDemonInfo.GodDemonDefendLinks)
		{
			if (godDemonDefendLink.Value.JoinCharId > 0)
			{
				return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(godDemonDefendLink.Value.JoinCharId).ActorSign;
			}
		}
		return ActorSign.ActorSign_Unknow;
	}

	public static ActorSign GetDefenseSlotAddSign(CharInstanceInfo _1)
	{
		if (_1 == null || _1.GodDemonInfo == null || _1.GodDemonInfo.GodDemonDefendLinks == null)
		{
			return ActorSign.ActorSign_Unknow;
		}
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in _1.GodDemonInfo.GodDemonDefendLinks)
		{
			if (godDemonDefendLink.Value.JoinCharId > 0)
			{
				return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(godDemonDefendLink.Value.JoinCharId).ActorSign;
			}
		}
		return ActorSign.ActorSign_Unknow;
	}

	public static ActorSign GetDefenseSlotAddSignRestriant(CharSimpleInfo _1)
	{
		return ActorSignMultHelper.GetRestraintActorSign(GetDefenseSlotAddSign(_1));
	}

	public static int GetDefenseSlotAddCharNum(CharSimpleInfo _1)
	{
		if (_1 == null || _1.GodDemonInfo == null || _1.GodDemonInfo.GodDemonDefendLinks == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in _1.GodDemonInfo.GodDemonDefendLinks)
		{
			num += ((godDemonDefendLink.Value.JoinCharId > 0) ? 1 : 0);
		}
		return num;
	}

	public static int GetAttackSlotAddRatio(StaticActor _1, List<int> _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		ActorSign attackSlotAddSignRestraint = GetAttackSlotAddSignRestraint(_1);
		return _1._0024yiC(_1: true, _1, attackSlotAddSignRestraint);
	}

	public static int GetAttackSlotAddRatio(BattleActorChar _1, List<int> _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		ActorSign attackSlotAddSignRestraint = GetAttackSlotAddSignRestraint(_1);
		return _1._0024yiC(_1: true, _1, attackSlotAddSignRestraint);
	}

	public static int GetAttackSlotAddRatio(CharSimpleInfo _1)
	{
		if (_1 == null || _1.GodDemonInfo == null || _1.GodDemonInfo.GodDemonAttackLinks == null)
		{
			return 0;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharId);
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)configDataCharacterInfo.ActorSign);
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in _1.GodDemonInfo.GodDemonAttackLinks)
		{
			if (godDemonAttackLink.Value.SlotRatioId > 0)
			{
				ConfigDataGodDemonLinkSlotRatioInfo configDataGodDemonLinkSlotRatioInfo = ConfigDataLoader.Instance.GetConfigDataGodDemonLinkSlotRatioInfo(godDemonAttackLink.Value.SlotRatioId);
				num += configDataGodDemonLinkSlotRatioInfo?.Ratio ?? 0;
				num2 += ((configDataGodDemonLinkSlotRatioInfo != null) ? 1 : 0);
			}
		}
		if (num2 >= configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds.Count)
		{
			ActorSign attackSlotAddSign = GetAttackSlotAddSign(_1);
			foreach (LinkExtInfo attackLinkExtRatio in configDataCharacterBaseGodDemonInfo.AttackLinkExtRatioes)
			{
				if (attackLinkExtRatio.Sign == attackSlotAddSign)
				{
					num += attackLinkExtRatio.Ratio;
				}
			}
		}
		return num;
	}

	public static int GetDefenseSlotAddRatio(StaticActor _1, List<int> _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		ActorSign defenseSlotAddSignRestriant = GetDefenseSlotAddSignRestriant(_1);
		return -_1._0024yiC(_1: false, _1, defenseSlotAddSignRestriant);
	}

	public static int GetDefenseSlotAddRatio(BattleActorChar _1, List<int> _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		ActorSign defenseSlotAddSignRestriant = GetDefenseSlotAddSignRestriant(_1);
		return -_1._0024yiC(_1: false, _1, defenseSlotAddSignRestriant);
	}

	public static int GetDefenseSlotAddRatio(CharSimpleInfo _1)
	{
		if (_1 == null || _1.GodDemonInfo == null || _1.GodDemonInfo.GodDemonDefendLinks == null)
		{
			return 0;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharId);
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)configDataCharacterInfo.ActorSign);
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in _1.GodDemonInfo.GodDemonDefendLinks)
		{
			if (godDemonDefendLink.Value.SlotRatioId > 0)
			{
				ConfigDataGodDemonLinkSlotRatioInfo configDataGodDemonLinkSlotRatioInfo = ConfigDataLoader.Instance.GetConfigDataGodDemonLinkSlotRatioInfo(godDemonDefendLink.Value.SlotRatioId);
				num += configDataGodDemonLinkSlotRatioInfo?.Ratio ?? 0;
				num2 += ((configDataGodDemonLinkSlotRatioInfo != null) ? 1 : 0);
			}
		}
		if (num2 >= configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds.Count)
		{
			ActorSign defenseSlotAddSign = GetDefenseSlotAddSign(_1);
			foreach (LinkExtInfo defendLinkExtRatio in configDataCharacterBaseGodDemonInfo.DefendLinkExtRatioes)
			{
				if (defendLinkExtRatio.Sign == defenseSlotAddSign)
				{
					num += defendLinkExtRatio.Ratio;
				}
			}
		}
		return -num;
	}

	public static int GetAttackValue(ActorSign _1, ActorSign _1)
	{
		return (int)(long)ActorSignMultHelper.GetActorSignRestrainedMult(_1, _1);
	}

	public static string GetAttackPercent(ActorSign _1, ActorSign _1)
	{
		return GetPercentValue((int)(long)ActorSignMultHelper.GetActorSignRestrainedMult(_1, _1));
	}

	public static int GetAttackValue(StaticActor _1, ActorSign _1, List<int> _1 = null)
	{
		if (_1 == null)
		{
			return 0;
		}
		bool flag = IsGodDemon(_1._0024cFC());
		Fix64 actorSignRestrainedMult = ActorSignMultHelper.GetActorSignRestrainedMult(_1._0024cFC(), _1);
		if (!flag)
		{
			return (int)(long)actorSignRestrainedMult;
		}
		bool flag2 = GetAttackSlotAddSignRestraint(_1) == _1;
		int num = 0;
		if (flag2)
		{
			num = GetAttackSlotAddRatio(_1, _1);
		}
		return (int)(long)actorSignRestrainedMult + num;
	}

	public static int GetAttackValue(ActorSign _1, StaticActor _1, List<int> _1 = null)
	{
		if (_1 == null)
		{
			return 0;
		}
		bool flag = IsGodDemon(_1._0024cFC());
		Fix64 actorSignRestrainedMult = ActorSignMultHelper.GetActorSignRestrainedMult(_1, _1._0024cFC());
		if (!flag)
		{
			return (int)(long)actorSignRestrainedMult;
		}
		bool flag2 = GetDefenseSlotAddSignRestriant(_1) == _1;
		int num = 0;
		if (flag2)
		{
			num = GetDefenseSlotAddRatio(_1, _1);
		}
		return (int)(long)actorSignRestrainedMult + num;
	}

	public static string GetAttackPercent(BattleActorInfo _1, BattleActorInfo _1, int _1 = 0)
	{
		if (_1 == null || _1 == null)
		{
			return string.Empty;
		}
		ActorSkillBase actorSkillBase = ((_1 > 0) ? _1.BattleActor._0024thC(_1) : null);
		actorSkillBase = actorSkillBase ?? _1.BattleActor._0024thC(_1.NormalSkillId);
		if (actorSkillBase == null)
		{
			return string.Empty;
		}
		Fix64 fix = actorSkillBase._0024uCA(_1.BattleActor);
		return string.Format((Fix64.Sign(fix) < 0) ? "{0:f2}%" : "+{0:f2}%", fix / Formula.Fix64_100);
	}

	public static string GetPercentValue(int _1, bool _1 = true)
	{
		int num = Mathf.Abs(_1);
		float num2 = (float)num / 100f;
		string format = ((_1 < 0) ? "-{0}%" : "+{0}%");
		string format2 = ((_1 < 0) ? "-{0:f2}%" : "+{0:f2}%");
		if (!_1)
		{
			format = ((_1 < 0) ? "-{0}%" : "{0}%");
			format2 = ((_1 < 0) ? "-{0:f2}%" : "{0:f2}%");
		}
		if (num % 100 > 0)
		{
			return string.Format(format2, num2);
		}
		return string.Format(format, num2);
	}

	public static void ShowFormationTips(StaticActor _1, List<int> _1, Func<int, StaticActor> _1)
	{
		if (_1 == null)
		{
			return;
		}
		int num = _1._0024bFC();
		int num2 = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_FormaitonPlayerLevel_WeaponStoneNotEquipped);
		int num3 = ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_FormationPlayerLevel_EquipNotEquipped);
		int num4 = 0;
		int num5 = 0;
		if (_1 != null)
		{
			foreach (CharacterEquipType value in Enum.GetValues(typeof(CharacterEquipType)))
			{
				if (_1._0024DLd(value) != null && ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(_1._0024DLd(value).ScrollId) != null)
				{
					num4++;
				}
			}
			if (_1._0024SNd() != null && _1._0024SNd()._0024gMd() != null)
			{
				KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = _1._0024SNd()._0024gMd();
				foreach (KeyValuePair<WeaponSlotStatus, SoulItemInfo> keyValuePair in array)
				{
					if (keyValuePair.Value != null)
					{
						num5++;
					}
				}
			}
		}
		if (num4 < 4 && num >= num2 && num5 < 3 && num >= num3)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FormationTip_WeaponStoneAndEquipNotEquipped), ConfigDataUtils._0024MGb(_1._0024Old().NameStrKey)), TipWindowUITask.TipType.Loop);
		}
		else if (num4 < 4 && num >= num3)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FormationTip_EquipNotEquipped), ConfigDataUtils._0024MGb(_1._0024Old().NameStrKey)), TipWindowUITask.TipType.Loop);
		}
		else if (num5 < 3 && num >= num2)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_FormationTip_WeaponStoneNotEquipped), ConfigDataUtils._0024MGb(_1._0024Old().NameStrKey)), TipWindowUITask.TipType.Loop);
		}
		if (IsFormationGodDemonConflict(_1, _1, _1, out var _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Loop);
		}
		if (IsGodDemon(_1._0024MIC()) && (!IsSlotFull(_1, _1: true) || !IsSlotFull(_1, _1: false)))
		{
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_GodDemonNotFull.GetString(), _1._0024Old().Name), TipWindowUITask.TipType.Loop);
		}
	}

	public static bool IsFormationGodDemonConflict(StaticActor _1, List<int> _1, Func<int, StaticActor> _1, out string _1)
	{
		_1 = string.Empty;
		if (_1 == null || _1 == null || _1 == null)
		{
			return false;
		}
		bool flag = false;
		int num = _1._0024MIC();
		bool flag2 = IsGodDemon(num);
		StringBuilder stringBuilder = new StringBuilder();
		string arg = string.Empty;
		if (flag2)
		{
			arg = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num).Name;
			IEnumerable<int> source = _1._0024BIC();
			for (int i = 0; i < _1.Count; i++)
			{
				int num2 = _1.get_Item(i);
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num2);
				if (configDataCharacterInfo != null && source.Contains(num2))
				{
					flag = true;
					if (stringBuilder.Length > 0 && i < _1.Count - 1)
					{
						stringBuilder.Append('、');
					}
					stringBuilder.Append(configDataCharacterInfo.Name);
				}
			}
		}
		else
		{
			foreach (int item in _1)
			{
				if (IsGodDemon(item))
				{
					StaticActor staticActor = _1(item);
					if (staticActor != null && staticActor._0024BIC().Contains(num))
					{
						flag = true;
						arg = staticActor._0024Old().Name;
						stringBuilder.Append(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num).Name);
					}
				}
			}
		}
		if (flag)
		{
			_1 = string.Format(StringTableId.StringTableId_GodDemonConflict.GetString(), stringBuilder.ToString(), arg);
		}
		return flag;
	}
}
