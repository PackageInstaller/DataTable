using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public static class InstanceTransformer
{
	public static CharInstanceInfo _0024Stb(CharacterInfo p1, SoulItemInfo[] p2, Dictionary<CharacterEquipType, InstanceBagItem> p3, StaticActorSourceFromType p4 = StaticActorSourceFromType.Character)
	{
		CharInstanceInfo charInstanceInfo = new CharInstanceInfo();
		charInstanceInfo.m_charId = p1.CharId;
		charInstanceInfo.m_level = p1.Level;
		charInstanceInfo.m_star = p1.Star;
		charInstanceInfo.m_battlePower = p1.BattlePower;
		charInstanceInfo.m_currentKillEffectId = p1.CurrentKillEffectId;
		charInstanceInfo.m_currentSkin = p1.CurrentSkin;
		charInstanceInfo.m_currentSkillEffectId = p1.CurrentSkillEffectId;
		charInstanceInfo.m_selectedSkillIds.AddRange(p1.SelectedActiveSkillIds);
		charInstanceInfo.m_selectedPassiveSkillIds.AddRange(p1.SelectedPassiveSkillIds);
		charInstanceInfo.m_reinforceIds.AddRange(p1.ReInforceIds);
		charInstanceInfo.m_innerPowerInfo.Branch2Level = new Dictionary<InnerPowerBranch, int>(p1.InnerPowerInfo.Branch2Level, new InnerPowerBranchComparer());
		charInstanceInfo.m_innerPowerInfo.InnerForceInfo = _0024vtb(p1.InnerPowerInfo.InnerForceInfo);
		if (p1.Weapon != null)
		{
			charInstanceInfo.m_weapon = _0024ttb(p1.Weapon, p2);
		}
		if (p1.EquipInfos != null)
		{
			foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in p1.EquipInfos)
			{
				InstanceBagItem p5 = (p3.ContainsKey(equipInfo.Key) ? p3.get_Item(equipInfo.Key) : null);
				CharacterEquipInstanceInfo item = new CharacterEquipInstanceInfo(equipInfo.Value, p5);
				charInstanceInfo.m_equips.Add(item);
			}
		}
		if (p1.m_listStarInfo.StargazingInfos != null)
		{
			charInstanceInfo.m_stargazingInfos.AddRange(p1.m_listStarInfo.StargazingInfos.Select((CharacterStargazingStepInfo p6) => p6._0024OGb()));
		}
		charInstanceInfo.m_bigStarStepInfos.AddRange(p1.m_listStarInfo.BigStarStepInfos.Select((CharacterStargazingStepInfo p6) => p6._0024OGb()));
		charInstanceInfo.m_selectBigStarStepId = p1.m_listStarInfo.SelectBigStarStepId;
		if (p1.m_fetterInfos != null)
		{
			foreach (CharacterFetterInfo fetterInfo in p1.m_fetterInfos)
			{
				charInstanceInfo.m_fettersInfos.Add(fetterInfo._0024YGb());
			}
		}
		charInstanceInfo.m_starCrystalInfo = _0024utb(p1.m_starCrystalInfo);
		charInstanceInfo.m_divineWeaponUnitInfo = _0024Utb(p1.m_divineWeaponInfo);
		charInstanceInfo.GodDemonInfo = _0024Wtb(p1.GodDemonInfo);
		switch (p4)
		{
		case StaticActorSourceFromType.FriendAid:
			charInstanceInfo.SourceFrom = CharInstanceSourceFrom.SourceFrom_FriendAid;
			break;
		case StaticActorSourceFromType.PeakArenaPublicBox:
			charInstanceInfo.SourceFrom = CharInstanceSourceFrom.SourceFrom_PeakArenaPublicBox;
			break;
		case StaticActorSourceFromType.BotGameAid:
			charInstanceInfo.SourceFrom = CharInstanceSourceFrom.SourceFrom_BotGameAid;
			break;
		}
		charInstanceInfo.PVPBloodTitleId = p1.PVPBloodTitleId;
		return charInstanceInfo;
	}

	public static WeaponInstanceInfo _0024ttb(WeaponInfo p1, SoulItemInfo[] p2)
	{
		WeaponInstanceInfo weaponInstanceInfo = new WeaponInstanceInfo(p1.CharacterId);
		weaponInstanceInfo.EnhanceLevel = p1.EnhanceLevel;
		for (int i = 0; i < p2.Length; i++)
		{
			if (p2[i] != null)
			{
				weaponInstanceInfo.SoulItemInfos[i] = p2[i];
			}
		}
		weaponInstanceInfo.Grade = p1.Grade;
		if (p1.OutSideEnhance != null)
		{
			weaponInstanceInfo.OutSideEnhance = new WeaponOutSideEnhanceInstanceInfo
			{
				Source = p1.OutSideEnhance.Source
			};
			foreach (KeyValuePair<int, int> item in p1.OutSideEnhance.SourceExtInfo)
			{
				weaponInstanceInfo.OutSideEnhance.SourceExtInfo.Add(item.Key, item.Value);
			}
			if (p1.OutSideEnhance.BufIds.Count > 0)
			{
				weaponInstanceInfo.OutSideEnhance.BufIds.AddRange(p1.OutSideEnhance.BufIds);
			}
		}
		return weaponInstanceInfo;
	}

	public static WeaponOutSideEnhanceInstanceInfo _0024Ttb(WeaponOutSideEnhanceInfo p1)
	{
		WeaponOutSideEnhanceInstanceInfo weaponOutSideEnhanceInstanceInfo = new WeaponOutSideEnhanceInstanceInfo
		{
			Source = p1.Source
		};
		foreach (KeyValuePair<int, int> item in p1.SourceExtInfo)
		{
			weaponOutSideEnhanceInstanceInfo.SourceExtInfo.Add(item.Key, item.Value);
		}
		if (Enumerable.Count(p1.BufIds) > 0)
		{
			weaponOutSideEnhanceInstanceInfo.BufIds.AddRange(p1.BufIds);
		}
		return weaponOutSideEnhanceInstanceInfo;
	}

	public static CharInstanceStarCrystalInfo _0024utb(CharacterStarCrystalInfo p1)
	{
		CharInstanceStarCrystalInfo charInstanceStarCrystalInfo = new CharInstanceStarCrystalInfo();
		foreach (KeyValuePair<int, int> item in p1.StarCrystalSlot)
		{
			charInstanceStarCrystalInfo.StarCrystalSlot.set_Item(item.Key, item.Value);
		}
		return charInstanceStarCrystalInfo;
	}

	public static CharInstanceDivineWeaponInfo _0024Utb(CharacterDivineWeaponInfo p1)
	{
		CharInstanceDivineWeaponInfo charInstanceDivineWeaponInfo = new CharInstanceDivineWeaponInfo();
		List<CharacterDivineWeaponEnhanceUnitInfo> enhancedUnitInfos = p1.GetEnhancedUnitInfos();
		for (int i = 0; i < enhancedUnitInfos.Count; i++)
		{
			charInstanceDivineWeaponInfo.UnitInfos.Add(enhancedUnitInfos.get_Item(i).Copy());
		}
		return charInstanceDivineWeaponInfo;
	}

	public static CharInstanceInnerForceInfo _0024vtb(CharacterInnerForceInfo p1)
	{
		CharInstanceInnerForceInfo charInstanceInnerForceInfo = new CharInstanceInnerForceInfo();
		foreach (KeyValuePair<PropertiesId, int> totalProperty in p1.TotalProperties)
		{
			charInstanceInnerForceInfo.TotalProperties.Add(totalProperty.Key, totalProperty.Value);
		}
		charInstanceInnerForceInfo.ActiveArcaneSkillIds.AddRange(p1.ActiveArcaneSkillIds);
		charInstanceInnerForceInfo.PassiveArcaneSkillIds.AddRange(p1.PassiveArcaneSkillIds);
		charInstanceInnerForceInfo.Point = p1.Point;
		return charInstanceInnerForceInfo;
	}

	public static FaBaoInstanceInfo _0024Vtb(FaBaoInfo p1)
	{
		FaBaoInstanceInfo faBaoInstanceInfo = new FaBaoInstanceInfo(p1.FaBaoId);
		if (p1.CurLevel != null)
		{
			faBaoInstanceInfo.CurLevel = p1.CurLevel._0024fib();
		}
		if (p1.SoulSlotInfos != null)
		{
			faBaoInstanceInfo.SoulSlotInfos = new Dictionary<int, FaBaoSoulSlotInfo>();
			foreach (KeyValuePair<int, FaBaoSoulSlotInfo> soulSlotInfo in p1.SoulSlotInfos)
			{
				faBaoInstanceInfo.SoulSlotInfos.Add(soulSlotInfo.Key, soulSlotInfo.Value._0024Gib());
			}
		}
		if (p1.EnchantSlotInfos != null)
		{
			faBaoInstanceInfo.EnchantSlotInfos = new Dictionary<int, FaBaoEnchantSlotInfo>();
			foreach (KeyValuePair<int, FaBaoEnchantSlotInfo> enchantSlotInfo in p1.EnchantSlotInfos)
			{
				faBaoInstanceInfo.EnchantSlotInfos.Add(enchantSlotInfo.Key, enchantSlotInfo.Value._0024Hib());
			}
		}
		faBaoInstanceInfo.Points = p1.Points;
		return faBaoInstanceInfo;
	}

	public static CharacterGodDemonRefInfo _0024wtb(CharInstanceGodDemonRefInfo p1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = new CharacterGodDemonRefInfo();
		if (p1 == null)
		{
			return characterGodDemonRefInfo;
		}
		if (p1.GodDemonAttackLinks != null)
		{
			characterGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in p1.GodDemonAttackLinks)
			{
				CharacterGodDemonSlotInfo characterGodDemonSlotInfo = _0024xtb(godDemonAttackLink.Value);
				if (characterGodDemonSlotInfo != null)
				{
					characterGodDemonRefInfo.GodDemonAttackLinks.set_Item(godDemonAttackLink.Key, characterGodDemonSlotInfo);
				}
			}
		}
		if (p1.GodDemonDefendLinks != null)
		{
			characterGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in p1.GodDemonDefendLinks)
			{
				CharacterGodDemonSlotInfo characterGodDemonSlotInfo2 = _0024xtb(godDemonDefendLink.Value);
				if (characterGodDemonSlotInfo2 != null)
				{
					characterGodDemonRefInfo.GodDemonDefendLinks.set_Item(godDemonDefendLink.Key, characterGodDemonSlotInfo2);
				}
			}
		}
		return characterGodDemonRefInfo;
	}

	public static CharInstanceGodDemonRefInfo _0024Wtb(CharacterGodDemonRefInfo p1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = new CharInstanceGodDemonRefInfo();
		if (p1 == null)
		{
			return charInstanceGodDemonRefInfo;
		}
		if (p1.GodDemonAttackLinks != null)
		{
			charInstanceGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> godDemonAttackLink in p1.GodDemonAttackLinks)
			{
				CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo = _0024Xtb(godDemonAttackLink.Value);
				if (charInstanceGodDemonSlotInfo != null)
				{
					charInstanceGodDemonRefInfo.GodDemonAttackLinks.set_Item(godDemonAttackLink.Key, charInstanceGodDemonSlotInfo);
				}
			}
		}
		if (p1.GodDemonDefendLinks != null)
		{
			charInstanceGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> godDemonDefendLink in p1.GodDemonDefendLinks)
			{
				CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo2 = _0024Xtb(godDemonDefendLink.Value);
				if (charInstanceGodDemonSlotInfo2 != null)
				{
					charInstanceGodDemonRefInfo.GodDemonDefendLinks.set_Item(godDemonDefendLink.Key, charInstanceGodDemonSlotInfo2);
				}
			}
		}
		return charInstanceGodDemonRefInfo;
	}

	public static CharacterGodDemonSlotInfo _0024xtb(CharInstanceGodDemonSlotInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new CharacterGodDemonSlotInfo(p1.SlotId)
		{
			JoinCharId = p1.JoinCharId,
			SlotRatioId = p1.SlotRatioId,
			DisplayOrder = p1.DisplayOrder
		};
	}

	public static CharInstanceGodDemonSlotInfo _0024Xtb(CharacterGodDemonSlotInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return new CharInstanceGodDemonSlotInfo
		{
			SlotId = p1.SlotId,
			JoinCharId = p1.JoinCharId,
			SlotRatioId = p1.SlotRatioId,
			DisplayOrder = p1.DisplayOrder
		};
	}
}
