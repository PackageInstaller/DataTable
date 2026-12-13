using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public static class InstanceTransformer
{
	public static CharInstanceInfo _0024GSb(CharacterInfo _1, SoulItemInfo[] _1, Dictionary<CharacterEquipType, InstanceBagItem> _1, StaticActorSourceFromType _1 = StaticActorSourceFromType.Character)
	{
		CharInstanceInfo charInstanceInfo = new CharInstanceInfo();
		charInstanceInfo.m_charId = _1.CharId;
		charInstanceInfo.m_level = _1.Level;
		charInstanceInfo.m_star = _1.Star;
		charInstanceInfo.m_battlePower = _1.BattlePower;
		charInstanceInfo.m_currentKillEffectId = _1.CurrentKillEffectId;
		charInstanceInfo.m_currentSkin = _1.CurrentSkin;
		charInstanceInfo.m_currentSkillEffectId = _1.CurrentSkillEffectId;
		charInstanceInfo.m_selectedSkillIds.AddRange(_1.SelectedActiveSkillIds);
		charInstanceInfo.m_selectedPassiveSkillIds.AddRange(_1.SelectedPassiveSkillIds);
		charInstanceInfo.m_reinforceIds.AddRange(_1.ReInforceIds);
		charInstanceInfo.m_innerPowerInfo.Branch2Level = new Dictionary<InnerPowerBranch, int>(_1.InnerPowerInfo.Branch2Level, new InnerPowerBranchComparer());
		charInstanceInfo.m_innerPowerInfo.InnerForceInfo = _0024jSb(_1.InnerPowerInfo.InnerForceInfo);
		if (_1.Weapon != null)
		{
			charInstanceInfo.m_weapon = _0024hSb(_1.Weapon, _1);
		}
		if (_1.EquipInfos != null)
		{
			foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in _1.EquipInfos)
			{
				InstanceBagItem instanceBagItem = (_1.ContainsKey(equipInfo.Key) ? _1.get_Item(equipInfo.Key) : null);
				CharacterEquipInstanceInfo item = new CharacterEquipInstanceInfo(equipInfo.Value, instanceBagItem);
				charInstanceInfo.m_equips.Add(item);
			}
		}
		if (_1.m_listStarInfo.StargazingInfos != null)
		{
			charInstanceInfo.m_stargazingInfos.AddRange(_1.m_listStarInfo.StargazingInfos.Select((CharacterStargazingStepInfo characterStargazingStepInfo) => characterStargazingStepInfo._0024ggb()));
		}
		charInstanceInfo.m_bigStarStepInfos.AddRange(_1.m_listStarInfo.BigStarStepInfos.Select((CharacterStargazingStepInfo characterStargazingStepInfo) => characterStargazingStepInfo._0024ggb()));
		charInstanceInfo.m_selectBigStarStepId = _1.m_listStarInfo.SelectBigStarStepId;
		if (_1.m_fetterInfos != null)
		{
			foreach (CharacterFetterInfo fetterInfo in _1.m_fetterInfos)
			{
				charInstanceInfo.m_fettersInfos.Add(fetterInfo._0024qgb());
			}
		}
		charInstanceInfo.m_starCrystalInfo = _0024iSb(_1.m_starCrystalInfo);
		charInstanceInfo.m_divineWeaponUnitInfo = _0024ISb(_1.m_divineWeaponInfo);
		charInstanceInfo.GodDemonInfo = _0024KSb(_1.GodDemonInfo);
		switch (_1)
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
		charInstanceInfo.PVPBloodTitleId = _1.PVPBloodTitleId;
		return charInstanceInfo;
	}

	public static WeaponInstanceInfo _0024hSb(WeaponInfo _1, SoulItemInfo[] _1)
	{
		WeaponInstanceInfo weaponInstanceInfo = new WeaponInstanceInfo(_1.CharacterId);
		weaponInstanceInfo.EnhanceLevel = _1.EnhanceLevel;
		for (int i = 0; i < _1.Length; i++)
		{
			if (_1[i] != null)
			{
				weaponInstanceInfo.SoulItemInfos[i] = _1[i];
			}
		}
		weaponInstanceInfo.Grade = _1.Grade;
		if (_1.OutSideEnhance != null)
		{
			weaponInstanceInfo.OutSideEnhance = new WeaponOutSideEnhanceInstanceInfo
			{
				Source = _1.OutSideEnhance.Source
			};
			foreach (KeyValuePair<int, int> item in _1.OutSideEnhance.SourceExtInfo)
			{
				weaponInstanceInfo.OutSideEnhance.SourceExtInfo.Add(item.Key, item.Value);
			}
			if (_1.OutSideEnhance.BufIds.Count > 0)
			{
				weaponInstanceInfo.OutSideEnhance.BufIds.AddRange(_1.OutSideEnhance.BufIds);
			}
		}
		return weaponInstanceInfo;
	}

	public static WeaponOutSideEnhanceInstanceInfo _0024HSb(WeaponOutSideEnhanceInfo _1)
	{
		WeaponOutSideEnhanceInstanceInfo weaponOutSideEnhanceInstanceInfo = new WeaponOutSideEnhanceInstanceInfo
		{
			Source = _1.Source
		};
		foreach (KeyValuePair<int, int> item in _1.SourceExtInfo)
		{
			weaponOutSideEnhanceInstanceInfo.SourceExtInfo.Add(item.Key, item.Value);
		}
		if (Enumerable.Count(_1.BufIds) > 0)
		{
			weaponOutSideEnhanceInstanceInfo.BufIds.AddRange(_1.BufIds);
		}
		return weaponOutSideEnhanceInstanceInfo;
	}

	public static CharInstanceStarCrystalInfo _0024iSb(CharacterStarCrystalInfo _1)
	{
		CharInstanceStarCrystalInfo charInstanceStarCrystalInfo = new CharInstanceStarCrystalInfo();
		foreach (KeyValuePair<int, int> item in _1.StarCrystalSlot)
		{
			charInstanceStarCrystalInfo.StarCrystalSlot.set_Item(item.Key, item.Value);
		}
		return charInstanceStarCrystalInfo;
	}

	public static CharInstanceDivineWeaponInfo _0024ISb(CharacterDivineWeaponInfo _1)
	{
		CharInstanceDivineWeaponInfo charInstanceDivineWeaponInfo = new CharInstanceDivineWeaponInfo();
		List<CharacterDivineWeaponEnhanceUnitInfo> enhancedUnitInfos = _1.GetEnhancedUnitInfos();
		for (int i = 0; i < enhancedUnitInfos.Count; i++)
		{
			charInstanceDivineWeaponInfo.UnitInfos.Add(enhancedUnitInfos.get_Item(i).Copy());
		}
		return charInstanceDivineWeaponInfo;
	}

	public static CharInstanceInnerForceInfo _0024jSb(CharacterInnerForceInfo _1)
	{
		CharInstanceInnerForceInfo charInstanceInnerForceInfo = new CharInstanceInnerForceInfo();
		foreach (KeyValuePair<PropertiesId, int> totalProperty in _1.TotalProperties)
		{
			charInstanceInnerForceInfo.TotalProperties.Add(totalProperty.Key, totalProperty.Value);
		}
		charInstanceInnerForceInfo.ActiveArcaneSkillIds.AddRange(_1.ActiveArcaneSkillIds);
		charInstanceInnerForceInfo.PassiveArcaneSkillIds.AddRange(_1.PassiveArcaneSkillIds);
		charInstanceInnerForceInfo.Point = _1.Point;
		return charInstanceInnerForceInfo;
	}

	public static FaBaoInstanceInfo _0024JSb(FaBaoInfo _1)
	{
		FaBaoInstanceInfo faBaoInstanceInfo = new FaBaoInstanceInfo(_1.FaBaoId);
		if (_1.CurLevel != null)
		{
			faBaoInstanceInfo.CurLevel = _1.CurLevel._0024Whb();
		}
		if (_1.SoulSlotInfos != null)
		{
			faBaoInstanceInfo.SoulSlotInfos = new Dictionary<int, FaBaoSoulSlotInfo>();
			foreach (KeyValuePair<int, FaBaoSoulSlotInfo> soulSlotInfo in _1.SoulSlotInfos)
			{
				faBaoInstanceInfo.SoulSlotInfos.Add(soulSlotInfo.Key, soulSlotInfo.Value._0024yhb());
			}
		}
		if (_1.EnchantSlotInfos != null)
		{
			faBaoInstanceInfo.EnchantSlotInfos = new Dictionary<int, FaBaoEnchantSlotInfo>();
			foreach (KeyValuePair<int, FaBaoEnchantSlotInfo> enchantSlotInfo in _1.EnchantSlotInfos)
			{
				faBaoInstanceInfo.EnchantSlotInfos.Add(enchantSlotInfo.Key, enchantSlotInfo.Value._0024zhb());
			}
		}
		faBaoInstanceInfo.Points = _1.Points;
		return faBaoInstanceInfo;
	}

	public static CharacterGodDemonRefInfo _0024kSb(CharInstanceGodDemonRefInfo _1)
	{
		CharacterGodDemonRefInfo characterGodDemonRefInfo = new CharacterGodDemonRefInfo();
		if (_1 == null)
		{
			return characterGodDemonRefInfo;
		}
		if (_1.GodDemonAttackLinks != null)
		{
			characterGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonAttackLink in _1.GodDemonAttackLinks)
			{
				CharacterGodDemonSlotInfo characterGodDemonSlotInfo = _0024lSb(godDemonAttackLink.Value);
				if (characterGodDemonSlotInfo != null)
				{
					characterGodDemonRefInfo.GodDemonAttackLinks.set_Item(godDemonAttackLink.Key, characterGodDemonSlotInfo);
				}
			}
		}
		if (_1.GodDemonDefendLinks != null)
		{
			characterGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharacterGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharInstanceGodDemonSlotInfo> godDemonDefendLink in _1.GodDemonDefendLinks)
			{
				CharacterGodDemonSlotInfo characterGodDemonSlotInfo2 = _0024lSb(godDemonDefendLink.Value);
				if (characterGodDemonSlotInfo2 != null)
				{
					characterGodDemonRefInfo.GodDemonDefendLinks.set_Item(godDemonDefendLink.Key, characterGodDemonSlotInfo2);
				}
			}
		}
		return characterGodDemonRefInfo;
	}

	public static CharInstanceGodDemonRefInfo _0024KSb(CharacterGodDemonRefInfo _1)
	{
		CharInstanceGodDemonRefInfo charInstanceGodDemonRefInfo = new CharInstanceGodDemonRefInfo();
		if (_1 == null)
		{
			return charInstanceGodDemonRefInfo;
		}
		if (_1.GodDemonAttackLinks != null)
		{
			charInstanceGodDemonRefInfo.GodDemonAttackLinks = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> godDemonAttackLink in _1.GodDemonAttackLinks)
			{
				CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo = _0024LSb(godDemonAttackLink.Value);
				if (charInstanceGodDemonSlotInfo != null)
				{
					charInstanceGodDemonRefInfo.GodDemonAttackLinks.set_Item(godDemonAttackLink.Key, charInstanceGodDemonSlotInfo);
				}
			}
		}
		if (_1.GodDemonDefendLinks != null)
		{
			charInstanceGodDemonRefInfo.GodDemonDefendLinks = new Dictionary<int, CharInstanceGodDemonSlotInfo>();
			foreach (KeyValuePair<int, CharacterGodDemonSlotInfo> godDemonDefendLink in _1.GodDemonDefendLinks)
			{
				CharInstanceGodDemonSlotInfo charInstanceGodDemonSlotInfo2 = _0024LSb(godDemonDefendLink.Value);
				if (charInstanceGodDemonSlotInfo2 != null)
				{
					charInstanceGodDemonRefInfo.GodDemonDefendLinks.set_Item(godDemonDefendLink.Key, charInstanceGodDemonSlotInfo2);
				}
			}
		}
		return charInstanceGodDemonRefInfo;
	}

	public static CharacterGodDemonSlotInfo _0024lSb(CharInstanceGodDemonSlotInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new CharacterGodDemonSlotInfo(_1.SlotId)
		{
			JoinCharId = _1.JoinCharId,
			SlotRatioId = _1.SlotRatioId,
			DisplayOrder = _1.DisplayOrder
		};
	}

	public static CharInstanceGodDemonSlotInfo _0024LSb(CharacterGodDemonSlotInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new CharInstanceGodDemonSlotInfo
		{
			SlotId = _1.SlotId,
			JoinCharId = _1.JoinCharId,
			SlotRatioId = _1.SlotRatioId,
			DisplayOrder = _1.DisplayOrder
		};
	}
}
