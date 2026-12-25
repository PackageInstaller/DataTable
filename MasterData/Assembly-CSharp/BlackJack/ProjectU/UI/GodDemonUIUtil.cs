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
	public static bool IsGodDemon(ActorSign p1)
	{
		if (p1 != ActorSign.ActorSign_Demon)
		{
			return p1 == ActorSign.ActorSign_God;
		}
		return true;
	}

	public static bool IsGodDemon(int p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo != null)
		{
			return IsGodDemon(configDataCharacterInfo.ActorSign);
		}
		return false;
	}

	public static bool IsAttackSlot(ActorSign p1, int p2)
	{
		return ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)p1)?.AttackLinkSlotIds.Contains(p2) ?? false;
	}

	public static bool IsAttackSlot(ActorSign p1, ActorSign p2)
	{
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)p1);
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return false;
		}
		for (int i = 0; i < configDataCharacterBaseGodDemonInfo.AttackSign.Count; i++)
		{
			if (configDataCharacterBaseGodDemonInfo.AttackSign.get_Item(i) == p2)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsSlotUnlock(StaticActor p1, int p2)
	{
		if (p1 == null)
		{
			return false;
		}
		bool p3 = IsAttackSlot(p1._0024XgC(), p2);
		int p4;
		return p1._0024RjC(p3, p2, out p4);
	}

	public static bool IsSlotUnlock(CharInstanceInfo p1, int p2)
	{
		ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(p2);
		if (configDataCharGodDemonLinkSlotInfo != null)
		{
			return configDataCharGodDemonLinkSlotInfo.UnLockStar <= p1.m_star;
		}
		return false;
	}

	public static bool IsValidSlotSign(StaticActor p1, ActorSign p2, bool p3)
	{
		if (p1 == null)
		{
			return false;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)p1._0024XgC());
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return false;
		}
		ActorSign actorSign = (p3 ? GetAttackSlotAddSign(p1) : GetDefenseSlotAddSign(p1));
		if (actorSign != ActorSign.ActorSign_Unknow && actorSign != p2)
		{
			return false;
		}
		if (actorSign == p2)
		{
			return true;
		}
		foreach (ActorSign item in p3 ? configDataCharacterBaseGodDemonInfo.AttackSign : configDataCharacterBaseGodDemonInfo.DefendSign)
		{
			if (item == p2)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsSlotFull(StaticActor p1, bool p2)
	{
		if (p1 == null)
		{
			return false;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)p1._0024XgC());
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return false;
		}
		RepeatedField<int> repeatedField = (p2 ? configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds : configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds);
		for (int i = 0; i < repeatedField.Count; i++)
		{
			int p3 = repeatedField.get_Item(i);
			if (IsSlotUnlock(p1, p3) && p1._0024sjC(p2, p3) == 0)
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsSlotFull(CharInstanceInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (!IsGodDemon(p1.m_charId))
		{
			return false;
		}
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in p1.GodDemonInfo.GodDemonAttackLinks)
		{
			if (IsSlotUnlock(p1, godDemonAttackLink.Value.SlotId) && godDemonAttackLink.Value.JoinCharId <= 0)
			{
				return false;
			}
		}
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in p1.GodDemonInfo.GodDemonDefendLinks)
		{
			if (IsSlotUnlock(p1, godDemonDefendLink.Value.SlotId) && godDemonDefendLink.Value.JoinCharId <= 0)
			{
				return false;
			}
		}
		return true;
	}

	public static int GetSlotCharSlotId(StaticActor p1, int p2)
	{
		if (p1 == null)
		{
			return 0;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)p1._0024XgC());
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return 0;
		}
		RepeatedField<int> attackLinkSlotIds = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		for (int i = 0; i < attackLinkSlotIds.Count; i++)
		{
			int num = attackLinkSlotIds.get_Item(i);
			if (p1._0024sjC(p1: true, num) == p2)
			{
				return num;
			}
		}
		attackLinkSlotIds = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		for (int j = 0; j < attackLinkSlotIds.Count; j++)
		{
			int num2 = attackLinkSlotIds.get_Item(j);
			if (p1._0024sjC(p1: false, num2) == p2)
			{
				return num2;
			}
		}
		return 0;
	}

	public static int GetSlotCharSlotId(BattleActorChar p1, int p2)
	{
		if (p1 == null)
		{
			return 0;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)p1._0024XgC());
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return 0;
		}
		RepeatedField<int> attackLinkSlotIds = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		for (int i = 0; i < attackLinkSlotIds.Count; i++)
		{
			int num = attackLinkSlotIds.get_Item(i);
			if (p1._0024sjC(p1: true, num) == p2)
			{
				return num;
			}
		}
		attackLinkSlotIds = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		for (int j = 0; j < attackLinkSlotIds.Count; j++)
		{
			int num2 = attackLinkSlotIds.get_Item(j);
			if (p1._0024sjC(p1: false, num2) == p2)
			{
				return num2;
			}
		}
		return 0;
	}

	public static ActorSign GetAttackSlotAddSign(StaticActor p1)
	{
		ActorSign p2 = ActorSign.ActorSign_Unknow;
		if (p1 == null || !p1._0024tjC(p1: true, out p2))
		{
			return ActorSign.ActorSign_Unknow;
		}
		return p2;
	}

	public static ActorSign GetAttackSlotAddSignRestraint(StaticActor p1)
	{
		return ActorSignMultHelper.GetRestraintActorSign(GetAttackSlotAddSign(p1));
	}

	public static int GetAttackSlotAddCharNum(StaticActor p1)
	{
		return p1?._0024TjC(p1: true) ?? 0;
	}

	public static ActorSign GetAttackSlotAddSign(BattleActorChar p1)
	{
		ActorSign p2 = ActorSign.ActorSign_Unknow;
		if (p1 == null || !p1._0024tjC(p1: true, out p2))
		{
			return ActorSign.ActorSign_Unknow;
		}
		return p2;
	}

	public static ActorSign GetAttackSlotAddSignRestraint(BattleActorChar p1)
	{
		return ActorSignMultHelper.GetRestraintActorSign(GetAttackSlotAddSign(p1));
	}

	public static int GetAttackSlotAddCharNum(BattleActorChar p1)
	{
		return p1?._0024TjC(p1: true) ?? 0;
	}

	public static ActorSign GetAttackSlotAddSign(CharSimpleInfo p1)
	{
		if (p1 == null || p1.GodDemonInfo == null || p1.GodDemonInfo.GodDemonAttackLinks == null)
		{
			return ActorSign.ActorSign_Unknow;
		}
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in p1.GodDemonInfo.GodDemonAttackLinks)
		{
			if (godDemonAttackLink.Value.JoinCharId > 0)
			{
				return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(godDemonAttackLink.Value.JoinCharId).ActorSign;
			}
		}
		return ActorSign.ActorSign_Unknow;
	}

	public static ActorSign GetAttackSlotAddSign(CharInstanceInfo p1)
	{
		if (p1 == null || p1.GodDemonInfo == null || p1.GodDemonInfo.GodDemonAttackLinks == null)
		{
			return ActorSign.ActorSign_Unknow;
		}
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in p1.GodDemonInfo.GodDemonAttackLinks)
		{
			if (godDemonAttackLink.Value.JoinCharId > 0)
			{
				return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(godDemonAttackLink.Value.JoinCharId).ActorSign;
			}
		}
		return ActorSign.ActorSign_Unknow;
	}

	public static ActorSign GetAttackSlotAddSignRestraint(CharSimpleInfo p1)
	{
		return ActorSignMultHelper.GetRestraintActorSign(GetAttackSlotAddSign(p1));
	}

	public static int GetAttackSlotAddCharNum(CharSimpleInfo p1)
	{
		if (p1 == null || p1.GodDemonInfo == null || p1.GodDemonInfo.GodDemonAttackLinks == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in p1.GodDemonInfo.GodDemonAttackLinks)
		{
			num += ((godDemonAttackLink.Value.JoinCharId > 0) ? 1 : 0);
		}
		return num;
	}

	public static ActorSign GetDefenseSlotAddSign(StaticActor p1)
	{
		ActorSign p2 = ActorSign.ActorSign_Unknow;
		if (p1 == null || !p1._0024tjC(p1: false, out p2))
		{
			return ActorSign.ActorSign_Unknow;
		}
		return p2;
	}

	public static ActorSign GetDefenseSlotAddSignRestriant(StaticActor p1)
	{
		return ActorSignMultHelper.GetRestraintActorSign(GetDefenseSlotAddSign(p1));
	}

	public static int GetDefenseSlotAddCharNum(StaticActor p1)
	{
		return p1?._0024TjC(p1: false) ?? 0;
	}

	public static ActorSign GetDefenseSlotAddSign(BattleActorChar p1)
	{
		ActorSign p2 = ActorSign.ActorSign_Unknow;
		if (p1 == null || !p1._0024tjC(p1: false, out p2))
		{
			return ActorSign.ActorSign_Unknow;
		}
		return p2;
	}

	public static ActorSign GetDefenseSlotAddSignRestriant(BattleActorChar p1)
	{
		return ActorSignMultHelper.GetRestraintActorSign(GetDefenseSlotAddSign(p1));
	}

	public static int GetDefenseSlotAddCharNum(BattleActorChar p1)
	{
		return p1?._0024TjC(p1: false) ?? 0;
	}

	public static ActorSign GetDefenseSlotAddSign(CharSimpleInfo p1)
	{
		if (p1 == null || p1.GodDemonInfo == null || p1.GodDemonInfo.GodDemonDefendLinks == null)
		{
			return ActorSign.ActorSign_Unknow;
		}
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in p1.GodDemonInfo.GodDemonDefendLinks)
		{
			if (godDemonDefendLink.Value.JoinCharId > 0)
			{
				return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(godDemonDefendLink.Value.JoinCharId).ActorSign;
			}
		}
		return ActorSign.ActorSign_Unknow;
	}

	public static ActorSign GetDefenseSlotAddSign(CharInstanceInfo p1)
	{
		if (p1 == null || p1.GodDemonInfo == null || p1.GodDemonInfo.GodDemonDefendLinks == null)
		{
			return ActorSign.ActorSign_Unknow;
		}
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in p1.GodDemonInfo.GodDemonDefendLinks)
		{
			if (godDemonDefendLink.Value.JoinCharId > 0)
			{
				return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(godDemonDefendLink.Value.JoinCharId).ActorSign;
			}
		}
		return ActorSign.ActorSign_Unknow;
	}

	public static ActorSign GetDefenseSlotAddSignRestriant(CharSimpleInfo p1)
	{
		return ActorSignMultHelper.GetRestraintActorSign(GetDefenseSlotAddSign(p1));
	}

	public static int GetDefenseSlotAddCharNum(CharSimpleInfo p1)
	{
		if (p1 == null || p1.GodDemonInfo == null || p1.GodDemonInfo.GodDemonDefendLinks == null)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in p1.GodDemonInfo.GodDemonDefendLinks)
		{
			num += ((godDemonDefendLink.Value.JoinCharId > 0) ? 1 : 0);
		}
		return num;
	}

	public static int GetAttackSlotAddRatio(StaticActor p1, List<int> p2)
	{
		if (p1 == null)
		{
			return 0;
		}
		ActorSign attackSlotAddSignRestraint = GetAttackSlotAddSignRestraint(p1);
		return p1._0024ujC(p1: true, p2, attackSlotAddSignRestraint);
	}

	public static int GetAttackSlotAddRatio(BattleActorChar p1, List<int> p2)
	{
		if (p1 == null)
		{
			return 0;
		}
		ActorSign attackSlotAddSignRestraint = GetAttackSlotAddSignRestraint(p1);
		return p1._0024ujC(p1: true, p2, attackSlotAddSignRestraint);
	}

	public static int GetAttackSlotAddRatio(CharSimpleInfo p1)
	{
		if (p1 == null || p1.GodDemonInfo == null || p1.GodDemonInfo.GodDemonAttackLinks == null)
		{
			return 0;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)configDataCharacterInfo.ActorSign);
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in p1.GodDemonInfo.GodDemonAttackLinks)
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
			ActorSign attackSlotAddSign = GetAttackSlotAddSign(p1);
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

	public static int GetDefenseSlotAddRatio(StaticActor p1, List<int> p2)
	{
		if (p1 == null)
		{
			return 0;
		}
		ActorSign defenseSlotAddSignRestriant = GetDefenseSlotAddSignRestriant(p1);
		return -p1._0024ujC(p1: false, p2, defenseSlotAddSignRestriant);
	}

	public static int GetDefenseSlotAddRatio(BattleActorChar p1, List<int> p2)
	{
		if (p1 == null)
		{
			return 0;
		}
		ActorSign defenseSlotAddSignRestriant = GetDefenseSlotAddSignRestriant(p1);
		return -p1._0024ujC(p1: false, p2, defenseSlotAddSignRestriant);
	}

	public static int GetDefenseSlotAddRatio(CharSimpleInfo p1)
	{
		if (p1 == null || p1.GodDemonInfo == null || p1.GodDemonInfo.GodDemonDefendLinks == null)
		{
			return 0;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)configDataCharacterInfo.ActorSign);
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in p1.GodDemonInfo.GodDemonDefendLinks)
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
			ActorSign defenseSlotAddSign = GetDefenseSlotAddSign(p1);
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

	public static int GetAttackValue(ActorSign p1, ActorSign p2)
	{
		return (int)(long)ActorSignMultHelper.GetActorSignRestrainedMult(p1, p2);
	}

	public static string GetAttackPercent(ActorSign p1, ActorSign p2)
	{
		return GetPercentValue((int)(long)ActorSignMultHelper.GetActorSignRestrainedMult(p1, p2));
	}

	public static int GetAttackValue(StaticActor p1, ActorSign p2, List<int> p3 = null)
	{
		if (p1 == null)
		{
			return 0;
		}
		bool flag = IsGodDemon(p1._0024XgC());
		Fix64 actorSignRestrainedMult = ActorSignMultHelper.GetActorSignRestrainedMult(p1._0024XgC(), p2);
		if (!flag)
		{
			return (int)(long)actorSignRestrainedMult;
		}
		bool flag2 = GetAttackSlotAddSignRestraint(p1) == p2;
		int num = 0;
		if (flag2)
		{
			num = GetAttackSlotAddRatio(p1, p3);
		}
		return (int)(long)actorSignRestrainedMult + num;
	}

	public static int GetAttackValue(ActorSign p1, StaticActor p2, List<int> p3 = null)
	{
		if (p2 == null)
		{
			return 0;
		}
		bool flag = IsGodDemon(p2._0024XgC());
		Fix64 actorSignRestrainedMult = ActorSignMultHelper.GetActorSignRestrainedMult(p1, p2._0024XgC());
		if (!flag)
		{
			return (int)(long)actorSignRestrainedMult;
		}
		bool flag2 = GetDefenseSlotAddSignRestriant(p2) == p1;
		int num = 0;
		if (flag2)
		{
			num = GetDefenseSlotAddRatio(p2, p3);
		}
		return (int)(long)actorSignRestrainedMult + num;
	}

	public static string GetAttackPercent(BattleActorInfo p1, BattleActorInfo p2, int p3 = 0)
	{
		if (p1 == null || p2 == null)
		{
			return string.Empty;
		}
		ActorSkillBase actorSkillBase = ((p3 > 0) ? p1.BattleActor._0024piC(p3) : null);
		actorSkillBase = actorSkillBase ?? p1.BattleActor._0024piC(p1.NormalSkillId);
		if (actorSkillBase == null)
		{
			return string.Empty;
		}
		Fix64 fix = actorSkillBase._0024zCA(p2.BattleActor);
		return string.Format((Fix64.Sign(fix) < 0) ? "{0:f2}%" : "+{0:f2}%", fix / Formula.Fix64_100);
	}

	public static string GetPercentValue(int p1, bool p2 = true)
	{
		int num = Mathf.Abs(p1);
		float num2 = (float)num / 100f;
		string format = ((p1 < 0) ? "-{0}%" : "+{0}%");
		string format2 = ((p1 < 0) ? "-{0:f2}%" : "+{0:f2}%");
		if (!p2)
		{
			format = ((p1 < 0) ? "-{0}%" : "{0}%");
			format2 = ((p1 < 0) ? "-{0:f2}%" : "{0:f2}%");
		}
		if (num % 100 > 0)
		{
			return string.Format(format2, num2);
		}
		return string.Format(format, num2);
	}

	public static void ShowFormationTips(StaticActor p1, List<int> p2, Func<int, StaticActor> p3)
	{
		if (p1 == null)
		{
			return;
		}
		int num = p1._0024WgC();
		int num2 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_FormaitonPlayerLevel_WeaponStoneNotEquipped);
		int num3 = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_FormationPlayerLevel_EquipNotEquipped);
		int num4 = 0;
		int num5 = 0;
		if (p1 != null)
		{
			foreach (CharacterEquipType value in Enum.GetValues(typeof(CharacterEquipType)))
			{
				if (p1._0024FMd(value) != null && ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(p1._0024FMd(value).ScrollId) != null)
				{
					num4++;
				}
			}
			if (p1._0024UOd() != null && p1._0024UOd()._0024iNd() != null)
			{
				KeyValuePair<WeaponSlotStatus, SoulItemInfo>[] array = p1._0024UOd()._0024iNd();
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
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_FormationTip_WeaponStoneAndEquipNotEquipped), ConfigDataUtils._0024Shb(p1._0024Qmd().NameStrKey)), TipWindowUITask.TipType.Loop);
		}
		else if (num4 < 4 && num >= num3)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_FormationTip_EquipNotEquipped), ConfigDataUtils._0024Shb(p1._0024Qmd().NameStrKey)), TipWindowUITask.TipType.Loop);
		}
		else if (num5 < 3 && num >= num2)
		{
			TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_FormationTip_WeaponStoneNotEquipped), ConfigDataUtils._0024Shb(p1._0024Qmd().NameStrKey)), TipWindowUITask.TipType.Loop);
		}
		if (IsFormationGodDemonConflict(p1, p2, p3, out var p5))
		{
			TipWindowUITask.ShowTipWindow(p5, TipWindowUITask.TipType.Loop);
		}
		if (IsGodDemon(p1._0024IJC()) && (!IsSlotFull(p1, p2: true) || !IsSlotFull(p1, p2: false)))
		{
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_GodDemonNotFull.GetString(), p1._0024Qmd().Name), TipWindowUITask.TipType.Loop);
		}
	}

	public static bool IsFormationGodDemonConflict(StaticActor p1, List<int> p2, Func<int, StaticActor> p3, out string p4)
	{
		p4 = string.Empty;
		if (p1 == null || p2 == null || p3 == null)
		{
			return false;
		}
		bool flag = false;
		int num = p1._0024IJC();
		bool flag2 = IsGodDemon(num);
		StringBuilder stringBuilder = new StringBuilder();
		string arg = string.Empty;
		if (flag2)
		{
			arg = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num).Name;
			IEnumerable<int> source = p1._0024XjC();
			for (int i = 0; i < p2.Count; i++)
			{
				int num2 = p2.get_Item(i);
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num2);
				if (configDataCharacterInfo != null && source.Contains(num2))
				{
					flag = true;
					if (stringBuilder.Length > 0 && i < p2.Count - 1)
					{
						stringBuilder.Append('、');
					}
					stringBuilder.Append(configDataCharacterInfo.Name);
				}
			}
		}
		else
		{
			foreach (int item in p2)
			{
				if (IsGodDemon(item))
				{
					StaticActor staticActor = p3(item);
					if (staticActor != null && staticActor._0024XjC().Contains(num))
					{
						flag = true;
						arg = staticActor._0024Qmd().Name;
						stringBuilder.Append(ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num).Name);
					}
				}
			}
		}
		if (flag)
		{
			p4 = string.Format(StringTableId.StringTableId_GodDemonConflict.GetString(), stringBuilder.ToString(), arg);
		}
		return flag;
	}
}
