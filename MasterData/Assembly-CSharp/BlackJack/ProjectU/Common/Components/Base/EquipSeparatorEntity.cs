using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Base;

public class EquipSeparatorEntity : IEquipSeparatorEntity
{
	private readonly IESEntityDataContainer _0024Ikb;

	protected IEquipSeparatorEntityEnv m_env;

	private Dictionary<long, int> _0024jkb = new Dictionary<long, int>();

	private Dictionary<long, int> _0024Jkb = new Dictionary<long, int>();

	private Dictionary<int, EquipSeparatorFabaoCache> _0024kkb = new Dictionary<int, EquipSeparatorFabaoCache>();

	private readonly Dictionary<int, int> _0024Kkb = new Dictionary<int, int>();

	public static EquipSeparatorEntity _0024aSB(EquipSeparatorEntityInfo p1, Action<EquipSeparatorEntityInfo> p2, IEquipSeparatorEntityEnv p3)
	{
		if (p1 == null || p2 == null || p3 == null)
		{
			return null;
		}
		ESEntityDataContainer eSEntityDataContainer = new ESEntityDataContainer(p1);
		eSEntityDataContainer.EventOnUpdateESEntity += p2;
		EquipSeparatorEntity equipSeparatorEntity = new EquipSeparatorEntity(eSEntityDataContainer);
		equipSeparatorEntity.m_env = p3;
		equipSeparatorEntity._0024ASB();
		return equipSeparatorEntity;
	}

	private EquipSeparatorEntity(IESEntityDataContainer p1)
	{
		_0024Ikb = p1;
	}

	private void _0024ASB()
	{
		_0024bSB();
		_0024BSB();
	}

	private void _0024bSB()
	{
	}

	private void _0024BSB()
	{
		_0024jkb.Clear();
		_0024Jkb.Clear();
		_0024kkb.Clear();
		foreach (EquipSeparatorCharacterInfo item in _0024Ikb._0024bsD())
		{
			_0024cSB(item._0024CHb());
		}
		_0024CSB();
	}

	private void _0024cSB(EquipSeparatorCharacterInfo p1)
	{
		for (int i = 0; i < p1.SoulInstanceIds.Length; i++)
		{
			long num = p1.SoulInstanceIds[i];
			if (num > 0)
			{
				if (m_env._0024pSD<SoulItemInfo>(num) == null)
				{
					_0024Ikb._0024XRD(p1.CharId, 0L, i);
				}
				else if (_0024eSD(num) > 0)
				{
					_0024Ikb._0024XRD(p1.CharId, 0L, i);
				}
				else
				{
					_0024dSB(num, p1.CharId);
				}
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in p1.EquipInfos)
		{
			long value = equipInfo.Value;
			if (value > 0)
			{
				if (m_env._0024pSD<InstanceBagItem>(value) == null)
				{
					_0024Ikb._0024yRD(p1.CharId, equipInfo.Key, 0L);
				}
				else if (_0024ESD(value) > 0)
				{
					_0024Ikb._0024yRD(p1.CharId, equipInfo.Key, 0L);
				}
				else
				{
					_0024ESB(value, p1.CharId);
				}
			}
		}
		if (p1.EnhanceFabaoId <= 0)
		{
			return;
		}
		EquipSeparatorFabaoCache equipSeparatorFabaoCache = _0024fSB(p1.EnhanceFabaoId);
		if (equipSeparatorFabaoCache == null)
		{
			_0024Ikb._0024YRD(p1.CharId, p1.EnhanceFabaoId);
			return;
		}
		FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = equipSeparatorFabaoCache._0024uSB(p1.EnhanceSlot);
		if (faBaoEnchantSlotInfo == null)
		{
			_0024gSB(p1.CharId, p1.EnhanceFabaoId, p1.EnhanceSlot);
		}
		else if (faBaoEnchantSlotInfo.CharacterId != p1.CharId)
		{
			_0024Ikb._0024zRD(p1.CharId, 0, 0);
		}
	}

	private void _0024CSB()
	{
		_0024Kkb.Clear();
		new List<EquipSeparatorCharacterInfo>();
		foreach (EquipSeparatorCharacterInfo item in _0024Ikb._0024bsD())
		{
			if (!item._0024eHb())
			{
				continue;
			}
			foreach (int item2 in item._0024EHb())
			{
				if (_0024Ikb._0024esD(item2) == null)
				{
					DebugUtility._0024WDb("[ES][GodDemon] esType:{2} godDemon:{0} joinCharId:{1} error, fix it", item.CharId, item2, _0024NsD());
					_0024Ikb._0024LsD(item.CharId, item2);
				}
				else
				{
					_0024Kkb.set_Item(item2, item.CharId);
				}
			}
		}
	}

	public int _0024eSD(long p1)
	{
		if (!_0024jkb.TryGetValue(p1, out var value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024dSB(long p1, int p2)
	{
		_0024jkb.set_Item(p1, p2);
	}

	protected void _0024DSB(long p1)
	{
		_0024jkb.Remove(p1);
	}

	public int _0024ESD(long p1)
	{
		if (!_0024Jkb.TryGetValue(p1, out var value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024eSB(long p1)
	{
		_0024Jkb.Remove(p1);
	}

	protected void _0024ESB(long p1, int p2)
	{
		_0024Jkb.set_Item(p1, p2);
	}

	private EquipSeparatorFabaoCache _0024fSB(int p1)
	{
		if (!_0024kkb.TryGetValue(p1, out var value))
		{
			if (ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p1) == null)
			{
				return null;
			}
			value = new EquipSeparatorFabaoCache(p1);
			_0024kkb.set_Item(value.FabaoId, value);
		}
		return value;
	}

	private void _0024FSB(int p1, int p2)
	{
		EquipSeparatorFabaoCache equipSeparatorFabaoCache = _0024fSB(p2);
		if (equipSeparatorFabaoCache == null)
		{
			return;
		}
		int num = -1;
		foreach (FaBaoEnchantSlotInfo value in equipSeparatorFabaoCache.EnchantSlotInfos.Values)
		{
			if (value.CharacterId == p1)
			{
				num = value.SlotId;
				break;
			}
		}
		if (num != -1)
		{
			equipSeparatorFabaoCache._0024vSB(num);
		}
	}

	private void _0024gSB(int p1, int p2, int p3)
	{
		EquipSeparatorFabaoCache equipSeparatorFabaoCache = _0024fSB(p2);
		if (equipSeparatorFabaoCache != null)
		{
			FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = equipSeparatorFabaoCache._0024uSB(p3);
			if (faBaoEnchantSlotInfo == null)
			{
				equipSeparatorFabaoCache._0024USB(p1, p3);
			}
			else if (faBaoEnchantSlotInfo.CharacterId != p1)
			{
				equipSeparatorFabaoCache._0024vSB(p3);
				equipSeparatorFabaoCache._0024USB(p1, p3);
			}
		}
	}

	public int _0024fSD(int p1, int p2)
	{
		EquipSeparatorFabaoCache equipSeparatorFabaoCache = _0024fSB(p1);
		if (equipSeparatorFabaoCache == null)
		{
			return 0;
		}
		return equipSeparatorFabaoCache._0024uSB(p2)?.CharacterId ?? 0;
	}

	public int _0024FSD(int p1, out int p2)
	{
		p2 = 0;
		foreach (EquipSeparatorFabaoCache value in _0024kkb.Values)
		{
			foreach (FaBaoEnchantSlotInfo value2 in value.EnchantSlotInfos.Values)
			{
				if (value2.CharacterId == p1)
				{
					p2 = value2.SlotId;
					return value.FabaoId;
				}
			}
		}
		return 0;
	}

	public IStaticActor _0024mSD(int p1, int p2, int p3)
	{
		IStaticActor staticActor = m_env._0024NSD(p1);
		if (staticActor == null)
		{
			return null;
		}
		if (_0024Ikb._0024wRD().KongFuConfig == null)
		{
			return null;
		}
		CharInstanceInfo p4 = staticActor._0024OMD();
		StaticActorSourceFromType p5 = StaticActorSourceFromType.ESKongFu;
		if (p2 <= 0)
		{
			p2 = m_env._0024nSD();
		}
		if (!_0024GSB(ref p4, p2))
		{
			return null;
		}
		if (p3 > 0)
		{
			p4.m_star = p3;
		}
		return StaticActor.Builder._0024yOB(p4, null, p5);
	}

	public bool _0024GSD()
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = _0024Ikb._0024wRD();
		if (configDataEquipSeparatorTypeInfo.KongFuConfig == null)
		{
			return false;
		}
		return configDataEquipSeparatorTypeInfo.KongFuConfig.CharacterIds.Count > 0;
	}

	public IEnumerable<int> _0024HSD()
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = _0024Ikb._0024wRD();
		if (configDataEquipSeparatorTypeInfo.KongFuConfig == null)
		{
			yield break;
		}
		foreach (int characterId in configDataEquipSeparatorTypeInfo.KongFuConfig.CharacterIds)
		{
			yield return characterId;
		}
	}

	public bool _0024hSD(int p1)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = _0024Ikb._0024wRD();
		if (configDataEquipSeparatorTypeInfo.KongFuConfig == null)
		{
			return false;
		}
		return configDataEquipSeparatorTypeInfo.KongFuConfig.CharacterIds.Contains(p1);
	}

	private bool _0024GSB(ref CharInstanceInfo p1, int p2)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = _0024Ikb._0024wRD();
		int num = p2;
		if (p2 < ConfigDataCharacterLevelInfo.CharLevelMax)
		{
			num++;
		}
		ConfigDataEquipSeparatorKongFuSetupInfo kongFuSetup = ConfigDataEquipSeparatorKongFuModuleInfo.GetKongFuSetup(configDataEquipSeparatorTypeInfo.KongFuConfig.KongFuGroupId, num);
		if (kongFuSetup == null)
		{
			return false;
		}
		_0024hSB(p1, kongFuSetup);
		return true;
	}

	public ConfigDataEquipSeparatorKongFuSetupInfo _0024iSD(int p1)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = _0024Ikb._0024wRD();
		int num = p1;
		if (p1 < ConfigDataCharacterLevelInfo.CharLevelMax)
		{
			num++;
		}
		return ConfigDataEquipSeparatorKongFuModuleInfo.GetKongFuSetup(configDataEquipSeparatorTypeInfo.KongFuConfig.KongFuGroupId, num);
	}

	private void _0024hSB(CharInstanceInfo p1, ConfigDataEquipSeparatorKongFuSetupInfo p2)
	{
		if (p1 != null && p2 != null)
		{
			int charId = p1.m_charId;
			_0024HSB(p1, p2);
			_0024iSB(charId, p1, p2);
			_0024ISB(charId, p1, p2);
			_0024jSB(charId, p1, p2);
			_0024JSB(charId, p1, p2);
			_0024kSB(charId, p1, p2);
			_0024KSB(charId, p1, p2);
			_0024lSB(charId, p1, p2);
			p1.m_selectedPassiveSkillIds.Clear();
			p1.m_selectedSkillIds.Clear();
		}
	}

	private void _0024HSB(CharInstanceInfo p1, ConfigDataEquipSeparatorKongFuSetupInfo p2)
	{
		p1.m_level = p2.Level;
	}

	private void _0024iSB(int p1, CharInstanceInfo p2, ConfigDataEquipSeparatorKongFuSetupInfo p3)
	{
		if (p3.InnerLevel.Count != 2)
		{
			return;
		}
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo == null)
		{
			return;
		}
		foreach (InnerPowerBranch value2 in Enum.GetValues(typeof(InnerPowerBranch)))
		{
			if (value2 != InnerPowerBranch.InnerPowerBranch_Unknow && configDataInnerPowerInfo.Branch2Units.TryGetValue(value2, out var value) && value.Count != 0)
			{
				int index = 0;
				if (value2 != InnerPowerBranch.InnerPowerBranch_Main)
				{
					index = 1;
				}
				int num = p3.InnerLevel.get_Item(index);
				if (num > 0)
				{
					ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = null;
					configDataInnerPowerUnitInfo = ((num < value.Count) ? value.get_Item(num - 1) : value.get_Item(value.Count - 1));
					p2.m_innerPowerInfo.Branch2Level.set_Item(value2, configDataInnerPowerUnitInfo.NeedCharLevel);
				}
				else
				{
					p2.m_innerPowerInfo.Branch2Level.set_Item(value2, 0);
				}
			}
		}
		int num2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		if (p3.InnerForcePoint < num2)
		{
			num2 = p3.InnerForcePoint;
		}
		p2.m_innerPowerInfo.InnerForceInfo.Point = num2;
	}

	private void _0024ISB(int p1, CharInstanceInfo p2, ConfigDataEquipSeparatorKongFuSetupInfo p3)
	{
		ConfigDataCharacterBaseInfo charConf = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		int num = ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv;
		if (p3.WeaponLevel < num)
		{
			num = p3.WeaponLevel;
		}
		p2.m_weapon.EnhanceLevel = num;
		int num2 = charConf.Weapon.GradeMax;
		if (p3.WeaponGradeLevel < num2)
		{
			num2 = p3.WeaponGradeLevel;
		}
		p2.m_weapon.Grade = num2;
		for (int i = 0; i < p2.m_weapon.SoulItemInfos.Length; i++)
		{
			p2.m_weapon.SoulItemInfos[i] = null;
		}
		int num3 = Enumerable.Count(ConfigDataLoader.Instance.GetAllConfigDataCharacterEquipEnhanceInfo(), (KeyValuePair<int, ConfigDataCharacterEquipEnhanceInfo> keyValuePair) => keyValuePair.Value.EquipId == charConf.EquipIds.FirstOrDefault());
		if (p3.EquipSectionLevel < num3)
		{
			num3 = p3.EquipSectionLevel;
		}
		foreach (CharacterEquipInstanceInfo equip in p2.m_equips)
		{
			equip.m_section = num3;
			equip.m_scrollInfo = null;
		}
	}

	private void _0024jSB(int p1, CharInstanceInfo p2, ConfigDataEquipSeparatorKongFuSetupInfo p3)
	{
		if (p3.SStargazingLevel.Count != 7 || p3.BStargazingLevel.Count != 6)
		{
			return;
		}
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(p1);
		if (configDataCharacterStargazingInfo == null || configDataCharacterStargazingInfo.StepKey.Count != 7 || configDataCharacterStargazingInfo.StarStepKey.Count != 6)
		{
			return;
		}
		p2.m_stargazingInfos.Clear();
		p2.m_bigStarStepInfos.Clear();
		p2.m_selectBigStarStepId = 0;
		for (int i = 0; i < configDataCharacterStargazingInfo.StepKey.Count; i++)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo = CharacterStargazingStepInfo._0024xGb(configDataCharacterStargazingInfo.StepKey.get_Item(i));
			if (characterStargazingStepInfo.Level > p3.SStargazingLevel.get_Item(i))
			{
				characterStargazingStepInfo.Level = p3.SStargazingLevel.get_Item(i);
			}
			p2.m_stargazingInfos.Add(characterStargazingStepInfo);
		}
		for (int j = 0; j < configDataCharacterStargazingInfo.StarStepKey.Count; j++)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo2 = CharacterStargazingStepInfo._0024xGb(configDataCharacterStargazingInfo.StarStepKey.get_Item(j));
			if (characterStargazingStepInfo2.Level > p3.BStargazingLevel.get_Item(j))
			{
				characterStargazingStepInfo2.Level = p3.BStargazingLevel.get_Item(j);
			}
			p2.m_bigStarStepInfos.Add(characterStargazingStepInfo2);
		}
		if (p3.CurBigStar > -1 && p3.CurBigStar < 5)
		{
			p2.m_selectBigStarStepId = configDataCharacterStargazingInfo.StarStepKey.get_Item(p3.CurBigStar);
		}
	}

	private void _0024JSB(int p1, CharInstanceInfo p2, ConfigDataEquipSeparatorKongFuSetupInfo p3)
	{
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return;
		}
		p2.m_divineWeaponUnitInfo = new CharInstanceDivineWeaponInfo();
		Dictionary<int, CharacterDivineWeaponEnhanceUnitInfo> dictionary = new Dictionary<int, CharacterDivineWeaponEnhanceUnitInfo>();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in divineWeaponInfo.EnhanceGroupInfoDic)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = new CharacterDivineWeaponEnhanceUnitInfo(item2.ID, 0);
				p2.m_divineWeaponUnitInfo.UnitInfos.Add(characterDivineWeaponEnhanceUnitInfo);
				dictionary.set_Item(characterDivineWeaponEnhanceUnitInfo.UnitId, characterDivineWeaponEnhanceUnitInfo);
			}
		}
		if (divineWeaponInfo.SkillUnitInfo != null)
		{
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo2 = new CharacterDivineWeaponEnhanceUnitInfo(divineWeaponInfo.SkillUnitInfo.ID, p3.DivineWeaponLevel);
			p2.m_divineWeaponUnitInfo.UnitInfos.Add(characterDivineWeaponEnhanceUnitInfo2);
			dictionary.set_Item(characterDivineWeaponEnhanceUnitInfo2.UnitId, characterDivineWeaponEnhanceUnitInfo2);
		}
		if (p3.DivineWeaponLevel <= 0 || p3.DivineWeapon.Count == 0)
		{
			return;
		}
		foreach (DivineWeaponProcessInfo item3 in p3.DivineWeapon)
		{
			int process = item3.Process;
			if (process <= 0 || !divineWeaponInfo.EnhanceGroupInfoDic.TryGetValue(item3.EnhanceType, out var value))
			{
				continue;
			}
			for (int i = 0; i < value.Count && i < process; i++)
			{
				ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = value.get_Item(i);
				int level = 0;
				int iD = configDataDivineWeaponEnhanceUnitInfo.ID;
				if (configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count > 0)
				{
					level = configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count - 1).Level;
				}
				if (dictionary.TryGetValue(iD, out var value2))
				{
					value2.Level = level;
				}
			}
		}
	}

	private void _0024kSB(int p1, CharInstanceInfo p2, ConfigDataEquipSeparatorKongFuSetupInfo p3)
	{
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return;
		}
		p2.m_starCrystalInfo = new CharInstanceStarCrystalInfo(p1);
		if (!p3.HasStarCrystals())
		{
			return;
		}
		List<ConfigDataDivineWeaponEnhanceUnitInfo> list = new List<ConfigDataDivineWeaponEnhanceUnitInfo>();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in divineWeaponInfo.EnhanceGroupInfoDic)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				if (item2.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit)
				{
					list.Add(item2);
				}
			}
		}
		list.Sort((ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo2, ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo3) => configDataDivineWeaponEnhanceUnitInfo2.ID - configDataDivineWeaponEnhanceUnitInfo3.ID);
		for (int num = 0; num < p3.StarCrystal.Count && num < list.Count; num++)
		{
			int num2 = p3.StarCrystal.get_Item(num);
			if (num2 <= 0)
			{
				continue;
			}
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = list.get_Item(num);
			if (!p2.m_starCrystalInfo.StarCrystalSlot.ContainsKey(configDataDivineWeaponEnhanceUnitInfo.ID))
			{
				continue;
			}
			ConfigDataSBSectStarCrystalFix configDataSBSectStarCrystalFix = ConfigDataLoader.Instance.GetConfigDataSBSectStarCrystalFix((int)configDataDivineWeaponEnhanceUnitInfo.SlotType);
			if (configDataSBSectStarCrystalFix != null && configDataSBSectStarCrystalFix.CrystalIds != null && configDataSBSectStarCrystalFix.CrystalIds.Count >= num2)
			{
				int num3 = configDataSBSectStarCrystalFix.CrystalIds.get_Item(num2 - 1);
				if (ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(num3) != null)
				{
					p2.m_starCrystalInfo.StarCrystalSlot.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, num3);
				}
			}
		}
	}

	private void _0024KSB(int p1, CharInstanceInfo p2, ConfigDataEquipSeparatorKongFuSetupInfo p3)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p1);
		if (configDataInnerForceCharacterInfo == null)
		{
			return;
		}
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId);
		if (configDataInnerForceRefinedTemplateInfo == null)
		{
			return;
		}
		Dictionary<PropertiesId, int> totalProperties = p2.m_innerPowerInfo.InnerForceInfo.TotalProperties;
		totalProperties.Clear();
		foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
		{
			totalProperties.set_Item(totalProperty.Id, totalProperty.Value * p3.InnerForceRefined / 100);
		}
	}

	private void _0024lSB(int p1, CharInstanceInfo p2, ConfigDataEquipSeparatorKongFuSetupInfo p3)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p1);
		if (configDataInnerForceCharacterInfo == null || configDataInnerForceCharacterInfo.ArcaneSkills.Count == 0)
		{
			return;
		}
		p2.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds.Clear();
		p2.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds.Clear();
		foreach (int arcaneSkill in configDataInnerForceCharacterInfo.ArcaneSkills)
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(p1, arcaneSkill);
			if (configDataInnerForceArcaneSkillInfo == null)
			{
				continue;
			}
			int num = 0;
			int num2 = 0;
			if (p3.InnerArcaneSkills == 1)
			{
				if (configDataInnerForceArcaneSkillInfo.IsActive1)
				{
					num = configDataInnerForceArcaneSkillInfo.Skill1;
				}
				else
				{
					num2 = configDataInnerForceArcaneSkillInfo.Skill1;
				}
			}
			else if (p3.InnerArcaneSkills == 2)
			{
				if (configDataInnerForceArcaneSkillInfo.IsActive2)
				{
					num = configDataInnerForceArcaneSkillInfo.Skill2;
				}
				else
				{
					num2 = configDataInnerForceArcaneSkillInfo.Skill2;
				}
			}
			if (num > 0)
			{
				p2.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds.Add(num);
			}
			if (num2 > 0)
			{
				p2.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds.Add(num2);
			}
		}
	}

	private EquipSeparatorCharacterInfo _0024LSB(int p1)
	{
		IStaticActor staticActor = m_env._0024NSD(p1);
		if (staticActor == null)
		{
			return null;
		}
		return _0024mSB(staticActor);
	}

	private EquipSeparatorCharacterInfo _0024mSB(IStaticActor p1)
	{
		CharInstanceInfo charInstanceInfo = p1._0024OMD();
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = new EquipSeparatorCharacterInfo(charInstanceInfo.m_charId);
		_0024qSB(charInstanceInfo.m_charId, charInstanceInfo.m_selectedSkillIds, charInstanceInfo.m_selectedPassiveSkillIds);
		if (charInstanceInfo.m_selectedSkillIds.Count > 0)
		{
			equipSeparatorCharacterInfo.ActiveSkillIds.AddRange(charInstanceInfo.m_selectedSkillIds);
		}
		if (charInstanceInfo.m_selectedPassiveSkillIds.Count > 0)
		{
			equipSeparatorCharacterInfo.PassiveSkillIds.AddRange(charInstanceInfo.m_selectedPassiveSkillIds);
		}
		if (charInstanceInfo.m_weapon != null)
		{
			for (int i = 0; i < equipSeparatorCharacterInfo.SoulInstanceIds.Length; i++)
			{
				if (i < charInstanceInfo.m_weapon.SoulItemInfos.Length && charInstanceInfo.m_weapon.SoulItemInfos[i] != null)
				{
					equipSeparatorCharacterInfo.SoulInstanceIds[i] = charInstanceInfo.m_weapon.SoulItemInfos[i].InstanceId;
				}
			}
			WeaponOutSideEnhanceInstanceInfo outSideEnhance = charInstanceInfo.m_weapon.OutSideEnhance;
			if (outSideEnhance != null)
			{
				outSideEnhance.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_FaBaoId, out var value);
				equipSeparatorCharacterInfo.EnhanceFabaoId = value;
				outSideEnhance.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_EnhanceSlotId, out var value2);
				equipSeparatorCharacterInfo.EnhanceSlot = value2;
			}
		}
		foreach (CharacterEquipInstanceInfo equip in charInstanceInfo.m_equips)
		{
			long value3 = 0L;
			if (equip.m_scrollInfo != null)
			{
				value3 = equip.m_scrollInfo.InstanceId;
			}
			equipSeparatorCharacterInfo.EquipInfos.set_Item(equip.m_equipType, value3);
		}
		equipSeparatorCharacterInfo.BigStarStepId = charInstanceInfo.m_selectBigStarStepId;
		equipSeparatorCharacterInfo.GodDemonInfo = InstanceTransformer._0024wtb(charInstanceInfo.GodDemonInfo);
		return equipSeparatorCharacterInfo;
	}

	private void _0024MSB(ref CharInstanceInfo p1, EquipSeparatorCharacterInfo p2)
	{
		p1.GodDemonInfo = InstanceTransformer._0024Wtb(p2.GodDemonInfo);
	}

	private void _0024nSB(ref CharInstanceInfo p1, EquipSeparatorCharacterInfo p2)
	{
		p1.m_selectedSkillIds.Clear();
		if (p2.ActiveSkillIds.Count > 0)
		{
			p1.m_selectedSkillIds.AddRange(p2.ActiveSkillIds);
		}
		p1.m_selectedPassiveSkillIds.Clear();
		if (p2.PassiveSkillIds.Count > 0)
		{
			p1.m_selectedPassiveSkillIds.AddRange(p2.PassiveSkillIds);
		}
		if (p1.m_weapon != null)
		{
			for (int i = 0; i < p1.m_weapon.SoulItemInfos.Length; i++)
			{
				p1.m_weapon.SoulItemInfos[i] = null;
				if (i >= p2.SoulInstanceIds.Length)
				{
					continue;
				}
				long num = p2.SoulInstanceIds[i];
				if (num > 0)
				{
					SoulItemInfo soulItemInfo = m_env._0024pSD<SoulItemInfo>(num);
					if (soulItemInfo != null)
					{
						SoulItemInfo soulItemInfo2 = (SoulItemInfo)soulItemInfo._0024fid();
						p1.m_weapon.SoulItemInfos[i] = soulItemInfo2;
					}
				}
			}
			p1.m_weapon.OutSideEnhance = null;
			if (p2.EnhanceFabaoId > 0)
			{
				IFaBaoActor faBaoActor = m_env._0024OSD(p2.EnhanceFabaoId);
				if (faBaoActor != null)
				{
					ConfigDataFaBaoLevelInfo levelInfo = faBaoActor._0024Fqd().GetLevelInfo(faBaoActor._0024QOC());
					WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo = WeaponOutSideEnhanceInfo.BuildFromFaBao(p2.EnhanceFabaoId, faBaoActor._0024QOC(), p2.EnhanceSlot);
					weaponOutSideEnhanceInfo.BufIds.AddRange(levelInfo.EnchantBufIds);
					p1.m_weapon.OutSideEnhance = weaponOutSideEnhanceInfo.ToWeaponInstanceInfo();
				}
			}
		}
		for (int j = 0; j < p1.m_equips.Count; j++)
		{
			CharacterEquipInstanceInfo characterEquipInstanceInfo = p1.m_equips.get_Item(j);
			if (characterEquipInstanceInfo == null)
			{
				continue;
			}
			characterEquipInstanceInfo.m_scrollInfo = null;
			if (p2.EquipInfos.TryGetValue(characterEquipInstanceInfo.m_equipType, out var value) && value > 0)
			{
				InstanceBagItem instanceBagItem = m_env._0024pSD<InstanceBagItem>(value);
				if (instanceBagItem != null)
				{
					InstanceBagItem scrollInfo = (InstanceBagItem)instanceBagItem._0024fid();
					characterEquipInstanceInfo.m_scrollInfo = scrollInfo;
				}
			}
		}
		p1.m_selectBigStarStepId = p2.BigStarStepId;
	}

	private IStaticActor _0024NSB(EquipSeparatorCharacterInfo p1)
	{
		IStaticActor staticActor = m_env._0024NSD(p1.CharId);
		if (staticActor == null)
		{
			return null;
		}
		CharInstanceInfo p2 = staticActor._0024OMD();
		_0024MSB(ref p2, p1);
		StaticActorSourceFromType p3 = StaticActorSourceFromType.ESCharacter;
		if (_0024hSD(p1.CharId))
		{
			p3 = StaticActorSourceFromType.ESKongFu;
			if (!_0024GSB(ref p2, m_env._0024nSD()))
			{
				DebugUtility._0024WDb("[ES] BuildStaticActorFromESCharInfo - CharacterBeKongFu:{0} level:{1} failed", p1.CharId, m_env._0024nSD());
				return null;
			}
		}
		_0024nSB(ref p2, p1);
		return StaticActor.Builder._0024yOB(p2, null, p3);
	}

	public EquipSeparatorType _0024NsD()
	{
		return _0024Ikb._0024VRD();
	}

	public bool _0024osD()
	{
		return _0024Ikb._0024WRD();
	}

	public int _0024OsD()
	{
		return _0024Ikb._0024xRD();
	}

	public int _0024psD()
	{
		return _0024Ikb._0024wRD()?.GetBindActivityIdOfNoForeverSave() ?? 0;
	}

	public void _0024PsD()
	{
		List<EquipSeparatorCharacterInfo> list = new List<EquipSeparatorCharacterInfo>();
		foreach (IStaticActor item in m_env._0024oSD())
		{
			EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024mSB(item);
			if (equipSeparatorCharacterInfo != null)
			{
				list.Add(equipSeparatorCharacterInfo);
			}
		}
		_0024Ikb._0024ZRD(list);
		_0024BSB();
		m_env._0024rSD(GameEventIdDefine.EquipSeparator_Reset, _0024NsD(), 0, 0);
	}

	public bool _0024qsD(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024Ikb._0024dsD(p1))
		{
			p2 = 14623;
			return false;
		}
		return true;
	}

	public EquipSeparatorCharacterInfo _0024QsD(int p1, bool p2)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024LSB(p1);
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo2 = _0024Ikb._0024esD(p1);
		if (equipSeparatorCharacterInfo2 == null)
		{
			equipSeparatorCharacterInfo2 = equipSeparatorCharacterInfo._0024CHb();
			equipSeparatorCharacterInfo2._0024dHb();
			_0024Ikb._0024DsD(equipSeparatorCharacterInfo2);
		}
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo3 = equipSeparatorCharacterInfo2._0024CHb();
		_0024qSB(p1, equipSeparatorCharacterInfo.ActiveSkillIds, equipSeparatorCharacterInfo.PassiveSkillIds);
		_0024Ikb._0024hsD(p1, equipSeparatorCharacterInfo.ActiveSkillIds, equipSeparatorCharacterInfo.PassiveSkillIds);
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in equipSeparatorCharacterInfo3.EquipInfos)
		{
			long value = equipInfo.Value;
			if (value > 0)
			{
				_0024Ikb._0024IsD(p1, value);
				_0024eSB(value);
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo2 in equipSeparatorCharacterInfo.EquipInfos)
		{
			long value2 = equipInfo2.Value;
			if (value2 > 0)
			{
				int num = _0024ESD(value2);
				if (num == 0)
				{
					_0024Ikb._0024jsD(p1, equipInfo2.Key, value2);
					_0024ESB(value2, p1);
				}
				else if (num != p1 && p2)
				{
					_0024Ikb._0024IsD(num, value2);
					_0024eSB(value2);
					_0024Ikb._0024jsD(p1, equipInfo2.Key, value2);
					_0024ESB(value2, p1);
				}
			}
		}
		for (int i = 0; i < equipSeparatorCharacterInfo3.SoulInstanceIds.Length; i++)
		{
			long num2 = equipSeparatorCharacterInfo3.SoulInstanceIds[i];
			if (num2 > 0)
			{
				_0024Ikb._0024HsD(p1, num2);
				_0024DSB(num2);
			}
		}
		for (int j = 0; j < equipSeparatorCharacterInfo.SoulInstanceIds.Length; j++)
		{
			long num3 = equipSeparatorCharacterInfo.SoulInstanceIds[j];
			if (num3 > 0)
			{
				int num4 = _0024eSD(num3);
				if (num4 == 0)
				{
					_0024Ikb._0024isD(p1, j, num3);
					_0024dSB(num3, p1);
				}
				else if (num4 != p1 && p2)
				{
					_0024Ikb._0024HsD(num4, num3);
					_0024DSB(num3);
					_0024Ikb._0024isD(p1, j, num3);
					_0024dSB(num3, p1);
				}
			}
		}
		if (equipSeparatorCharacterInfo3.EnhanceFabaoId > 0)
		{
			_0024Ikb._0024JsD(p1, equipSeparatorCharacterInfo3.EnhanceFabaoId);
			_0024FSB(p1, equipSeparatorCharacterInfo3.EnhanceFabaoId);
		}
		if (equipSeparatorCharacterInfo.EnhanceFabaoId > 0)
		{
			EquipSeparatorFabaoCache equipSeparatorFabaoCache = _0024fSB(equipSeparatorCharacterInfo.EnhanceFabaoId);
			if (equipSeparatorFabaoCache == null || equipSeparatorFabaoCache._0024uSB(equipSeparatorCharacterInfo.EnhanceSlot) == null)
			{
				_0024Ikb._0024ksD(p1, equipSeparatorCharacterInfo.EnhanceFabaoId, equipSeparatorCharacterInfo.EnhanceSlot);
				_0024gSB(p1, equipSeparatorCharacterInfo.EnhanceFabaoId, equipSeparatorCharacterInfo.EnhanceSlot);
			}
			else
			{
				FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = equipSeparatorFabaoCache._0024uSB(equipSeparatorCharacterInfo.EnhanceSlot);
				if (p2)
				{
					_0024Ikb._0024JsD(faBaoEnchantSlotInfo.CharacterId, equipSeparatorCharacterInfo.EnhanceFabaoId);
					_0024FSB(faBaoEnchantSlotInfo.CharacterId, equipSeparatorCharacterInfo.EnhanceFabaoId);
					_0024Ikb._0024ksD(p1, equipSeparatorCharacterInfo.EnhanceFabaoId, equipSeparatorCharacterInfo.EnhanceSlot);
					_0024gSB(p1, equipSeparatorCharacterInfo.EnhanceFabaoId, equipSeparatorCharacterInfo.EnhanceSlot);
				}
			}
		}
		_0024Ikb._0024KsD(p1, equipSeparatorCharacterInfo3.BigStarStepId);
		if (equipSeparatorCharacterInfo3._0024eHb())
		{
			foreach (int item in equipSeparatorCharacterInfo3._0024EHb())
			{
				if (item > 0)
				{
					_0024Ikb._0024LsD(equipSeparatorCharacterInfo3.CharId, item);
					_0024Kkb.Remove(item);
				}
			}
			foreach (int item2 in equipSeparatorCharacterInfo._0024EHb())
			{
				if (item2 > 0 && equipSeparatorCharacterInfo._0024fHb(item2, out var p3, out var p4))
				{
					if (!_0024Kkb.TryGetValue(item2, out var value3))
					{
						value3 = 0;
					}
					if (value3 == 0)
					{
						_0024Ikb._0024msD(equipSeparatorCharacterInfo3.CharId, p3, p4.SlotId, p4.JoinCharId, p4.SlotRatioId);
						_0024Kkb.set_Item(item2, equipSeparatorCharacterInfo3.CharId);
					}
					else if (value3 != equipSeparatorCharacterInfo3.CharId && p2)
					{
						_0024Ikb._0024LsD(value3, item2);
						_0024Kkb.Remove(item2);
						_0024Ikb._0024msD(equipSeparatorCharacterInfo3.CharId, p3, p4.SlotId, p4.JoinCharId, p4.SlotRatioId);
						_0024Kkb.set_Item(item2, equipSeparatorCharacterInfo3.CharId);
					}
				}
			}
		}
		m_env._0024rSD(GameEventIdDefine.EquipSeparator_CharChanged, _0024NsD(), p1, 0);
		return _0024Ikb._0024esD(p1);
	}

	public IEnumerable<EquipSeparatorCharacterInfo> _0024rsD()
	{
		List<EquipSeparatorCharacterInfo> list = null;
		foreach (int item in _0024Ikb._0024BsD())
		{
			EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024QsD(item, p2: false);
			if (equipSeparatorCharacterInfo != null)
			{
				if (list == null)
				{
					list = new List<EquipSeparatorCharacterInfo>();
				}
				list.Add(equipSeparatorCharacterInfo);
			}
		}
		_0024Ikb._0024CsD();
		return list;
	}

	public EquipSeparatorCharacterInfo _0024RsD(int p1)
	{
		return _0024Ikb._0024esD(p1);
	}

	public bool _0024ssD(int p1, int p2, bool p3, bool p4, out int p5)
	{
		p5 = 0;
		IStaticActor staticActor = _0024DSD(p1);
		if (staticActor == null)
		{
			p5 = 14623;
			return false;
		}
		if (p4)
		{
			ICustomizedProviderForEquipSeparator customizedProviderForEquipSeparator = _0024oSB(p1);
			if (customizedProviderForEquipSeparator != null)
			{
				return _0024OSB(customizedProviderForEquipSeparator, staticActor, p3, p2, out p5);
			}
			return staticActor._0024Ond(p3, p2, out p5);
		}
		return staticActor._0024qnd(p3, p2, out p5);
	}

	public bool _0024tsD(IStaticActor p1, int p2, bool p3, bool p4, out int p5)
	{
		p5 = 0;
		if (p1 == null)
		{
			p5 = 14623;
			return false;
		}
		if (p4)
		{
			ICustomizedProviderForEquipSeparator customizedProviderForEquipSeparator = _0024oSB(p1._0024IJC());
			if (customizedProviderForEquipSeparator != null)
			{
				return _0024OSB(customizedProviderForEquipSeparator, p1, p3, p2, out p5);
			}
			return p1._0024Ond(p3, p2, out p5);
		}
		return p1._0024qnd(p3, p2, out p5);
	}

	public bool _0024usD(int p1, out int p2, out int p3, out List<int> p4, out List<int> p5)
	{
		ICustomizedProviderForEquipSeparator customizedProviderForEquipSeparator = _0024oSB(p1);
		if (customizedProviderForEquipSeparator == null)
		{
			p2 = 0;
			p3 = 0;
			p4 = new List<int>();
			p5 = new List<int>();
			return false;
		}
		p2 = customizedProviderForEquipSeparator._0024PtD(_0024OsD());
		p3 = customizedProviderForEquipSeparator._0024qtD(_0024OsD(), p1);
		customizedProviderForEquipSeparator._0024QtD(_0024OsD(), p1, out p4, out p5);
		return true;
	}

	public bool _0024UsD(int p1)
	{
		return _0024oSB(p1)?._0024ptD(_0024OsD(), p1) ?? false;
	}

	public void _0024vsD(int p1)
	{
		ICustomizedProviderForEquipSeparator customizedProviderForEquipSeparator = _0024oSB(p1);
		if (customizedProviderForEquipSeparator != null && customizedProviderForEquipSeparator._0024ptD(_0024OsD(), p1) && _0024DSD(p1) != null)
		{
			List<int> p2 = new List<int>();
			List<int> p3 = new List<int>();
			_0024Ikb._0024hsD(p1, p2, p3);
			m_env._0024rSD(GameEventIdDefine.EquipSeparator_CharChanged, _0024NsD(), p1, 0);
		}
	}

	private ICustomizedProviderForEquipSeparator _0024oSB(int p1)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)_0024NsD());
		if (configDataEquipSeparatorTypeInfo == null || configDataEquipSeparatorTypeInfo.CustomizedFunType == GameFunctionType.GameFunctionType_None)
		{
			return null;
		}
		GameFunctionType customizedFunType = configDataEquipSeparatorTypeInfo.CustomizedFunType;
		ICustomizedProviderForEquipSeparator customizedProviderForEquipSeparator = m_env._0024MSD(customizedFunType);
		if (customizedProviderForEquipSeparator == null || !customizedProviderForEquipSeparator._0024ptD(_0024OsD(), p1))
		{
			return null;
		}
		return customizedProviderForEquipSeparator;
	}

	private bool _0024OSB(ICustomizedProviderForEquipSeparator p1, IStaticActor p2, bool p3, int p4, out int p5)
	{
		p5 = 0;
		if (p1 == null || p2 == null)
		{
			p5 = 14628;
			return false;
		}
		List<int> list = new List<int>(p2._0024giC());
		List<int> list2 = new List<int>(p2._0024JiC());
		if (p3)
		{
			if (list.Contains(p4))
			{
				p5 = 3206;
				return false;
			}
		}
		else if (list2.Contains(p4))
		{
			p5 = 3206;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		if (list.Count + list2.Count >= configDataConfigableConstInt)
		{
			p5 = 3210;
			return false;
		}
		List<int> list3 = new List<int>(list);
		list3.AddRange(list2);
		if (_0024SsD(p2._0024IJC(), p4, list3, out p5))
		{
			return false;
		}
		List<int> list4 = new List<int>(p2._0024IiC());
		List<int> list5 = new List<int>(p2._0024MiC());
		p1._0024QtD(_0024OsD(), p2._0024IJC(), out var p6, out var p7);
		if (p6 != null && p6.Count > 0)
		{
			foreach (int item in p6)
			{
				list4.AddUnique(item);
			}
			_0024QSB(list4, p6);
		}
		if (p7 != null && p7.Count > 0)
		{
			foreach (int item2 in p7)
			{
				list5.AddUnique(item2);
			}
			_0024QSB(list5, p7);
		}
		if (p3)
		{
			if (!list4.Contains(p4))
			{
				p5 = 1025;
				return false;
			}
		}
		else if (!list5.Contains(p4))
		{
			p5 = 1025;
			return false;
		}
		int num = p1._0024qtD(_0024OsD(), p2._0024IJC());
		int num2 = p2._0024NiC() + num;
		int num3 = _0024pSB(list, list2);
		if (_0024PSB(p3, p4) + num3 > num2)
		{
			p5 = 3208;
			return false;
		}
		return true;
	}

	public bool _0024SsD(int p1, int p2, List<int> p3, out int p4)
	{
		p4 = 0;
		if (p3.Count == 0)
		{
			return false;
		}
		p4 = 0;
		ConfigDataInnerForceArcaneSkillInfo innerForceArcaneSkillConf = ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(p1, p2);
		if (innerForceArcaneSkillConf == null)
		{
			return false;
		}
		if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(p2))
		{
			if (p3.Contains(innerForceArcaneSkillConf.OriginalSkillId))
			{
				p4 = 11114;
				return true;
			}
			if (p2 == innerForceArcaneSkillConf.Skill1)
			{
				if (p3.Contains(innerForceArcaneSkillConf.Skill2))
				{
					p4 = 11116;
					return true;
				}
			}
			else if (p2 == innerForceArcaneSkillConf.Skill2 && p3.Contains(innerForceArcaneSkillConf.Skill1))
			{
				p4 = 11116;
				return true;
			}
		}
		else if (p3.Contains(innerForceArcaneSkillConf.Skill1) || p3.Contains(innerForceArcaneSkillConf.Skill2))
		{
			p4 = 11116;
			return true;
		}
		return false;
	}

	private int _0024pSB(List<int> p1, List<int> p2)
	{
		int num = 0;
		if (p1 != null)
		{
			foreach (int item in p1)
			{
				num += _0024PSB(p1: true, item);
			}
		}
		if (p2 != null)
		{
			foreach (int item2 in p2)
			{
				num += _0024PSB(p1: false, item2);
			}
		}
		return num;
	}

	private int _0024PSB(bool p1, int p2)
	{
		if (p1)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p2);
			if (configDataSkillInfo == null)
			{
				DebugUtility._0024WDb("GetConfigDataSkillInfo Err skillId:" + p2);
			}
			return configDataSkillInfo.SkillPointsCost;
		}
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p2);
		if (configDataPassiveSkillInfo == null)
		{
			DebugUtility._0024WDb("GetConfigDataPassiveSkillInfo Err skillId:" + p2);
		}
		return configDataPassiveSkillInfo.SkillPointsCost;
	}

	public void _0024TsD(int p1, int p2, bool p3, bool p4)
	{
		_0024Ikb._0024EsD(p1, p2, p3, p4);
		m_env._0024rSD(GameEventIdDefine.EquipSeparator_CharChanged, _0024NsD(), p1, 0);
	}

	public bool _0024VsD(int p1, int p2, long p3, bool p4, out int p5)
	{
		p5 = 0;
		IStaticActor staticActor = _0024DSD(p1);
		if (staticActor == null)
		{
			p5 = 14623;
			return false;
		}
		if (p4)
		{
			InstanceBagItem p6 = m_env._0024pSD<InstanceBagItem>(p3);
			return staticActor._0024EMd(p6, out p5);
		}
		return staticActor._0024kMd((CharacterEquipType)p2, out p5);
	}

	public void _0024wsD(int p1, int p2, long p3, bool p4, out List<int> p5)
	{
		p5 = new List<int>();
		if (p4)
		{
			InstanceBagItem instanceBagItem = m_env._0024pSD<InstanceBagItem>(p3);
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
			int num = _0024ESD(p3);
			if (num > 0)
			{
				_0024Ikb._0024FsD(num, configDataEnchantmentScrollInfo.Equip, 0L, p4: false);
				_0024eSB(p3);
				if (num != p1)
				{
					p5.AddUnique(num);
				}
			}
			long num2 = _0024Ikb._0024fsD(p1, configDataEnchantmentScrollInfo.Equip);
			if (num2 > 0)
			{
				_0024Ikb._0024FsD(p1, configDataEnchantmentScrollInfo.Equip, 0L, p4: false);
				_0024eSB(num2);
			}
			_0024Ikb._0024FsD(p1, configDataEnchantmentScrollInfo.Equip, p3, p4: true);
			_0024ESB(p3, p1);
		}
		else
		{
			long p6 = _0024Ikb._0024fsD(p1, (CharacterEquipType)p2);
			_0024eSB(p6);
			_0024Ikb._0024FsD(p1, (CharacterEquipType)p2, 0L, p4: false);
		}
		m_env._0024rSD(GameEventIdDefine.EquipSeparator_CharChanged, _0024NsD(), p1, 0);
	}

	public bool _0024WsD(int p1, long p2, int p3, bool p4, out int p5)
	{
		p5 = 0;
		IStaticActor staticActor = _0024DSD(p1);
		if (staticActor == null)
		{
			p5 = 14623;
			return false;
		}
		if (p4)
		{
			long num = staticActor._0024INd(p3);
			if (num == int.MinValue)
			{
				p5 = 14624;
				return false;
			}
			if (p2 == num)
			{
				p5 = 3715;
				return false;
			}
			SoulItemInfo p6 = m_env._0024pSD<SoulItemInfo>(p2);
			if (!staticActor._0024gNd(p6, p3, out p5))
			{
				return false;
			}
			if (!staticActor._0024FNd(p6, p3, out p5))
			{
				return false;
			}
			return true;
		}
		return staticActor._0024hNd(p2, out p5);
	}

	public void _0024xsD(int p1, long p2, int p3, bool p4, out List<int> p5)
	{
		p5 = new List<int>();
		if (p4)
		{
			int num = _0024eSD(p2);
			if (num > 0)
			{
				_0024Ikb._0024GsD(num, p2, 0, p4: false);
				_0024DSB(p2);
				if (num != p1)
				{
					p5.AddUnique(num);
				}
			}
			long num2 = _0024Ikb._0024gsD(p1, p3);
			if (num2 > 0)
			{
				_0024Ikb._0024GsD(p1, num2, 0, p4: false);
				_0024DSB(num2);
			}
			_0024Ikb._0024GsD(p1, p2, p3, p4: true);
			_0024dSB(p2, p1);
		}
		else
		{
			_0024Ikb._0024GsD(p1, p2, 0, p4: false);
			_0024DSB(p2);
		}
		m_env._0024rSD(GameEventIdDefine.EquipSeparator_CharChanged, _0024NsD(), p1, 0);
	}

	public bool _0024XsD(int p1, int p2, int p3, bool p4, out int p5)
	{
		p5 = 0;
		IStaticActor staticActor = _0024DSD(p1);
		if (staticActor == null)
		{
			p5 = 14623;
			return false;
		}
		if (!staticActor._0024Tmd())
		{
			p5 = 13036;
			return false;
		}
		if (staticActor._0024JNd().EnhanceLevel < ConfigDataLoader.Instance.GetConfigDataFaBaoEnchantDivineWeaponLevel())
		{
			p5 = 13036;
			return false;
		}
		IFaBaoActor faBaoActor = m_env._0024OSD(p2);
		CareerType item = staticActor._0024ZgC();
		if (!faBaoActor._0024Fqd().CareerTypes.Contains(item))
		{
			p5 = 3222;
			return false;
		}
		int num = _0024fSD(p2, p3);
		if (p4)
		{
			if (num == p1)
			{
				p5 = 14627;
				return false;
			}
		}
		else if (num != p1)
		{
			p5 = 14626;
			return false;
		}
		return true;
	}

	public void _0024ysD(int p1, int p2, int p3, bool p4)
	{
		if (p4)
		{
			int num = _0024FSD(p1, out var _);
			if (num > 0)
			{
				_0024Ikb._0024JsD(p1, num);
				_0024FSB(p1, num);
			}
			int num2 = _0024fSD(p2, p3);
			if (num2 > 0)
			{
				_0024Ikb._0024JsD(num2, p2);
				_0024FSB(num2, p2);
			}
			_0024Ikb._0024ksD(p1, p2, p3);
			_0024gSB(p1, p2, p3);
		}
		else
		{
			_0024Ikb._0024JsD(p1, p2);
			_0024FSB(p1, p2);
		}
		m_env._0024rSD(GameEventIdDefine.EquipSeparator_CharChanged, _0024NsD(), p1, 0);
	}

	public bool _0024YsD(int p1, int p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = _0024DSD(p1);
		if (staticActor == null)
		{
			p3 = 14623;
			return false;
		}
		CharacterStargazingStepInfo characterStargazingStepInfo = staticActor._0024DOC(p2);
		if (characterStargazingStepInfo == null || characterStargazingStepInfo.Level < 0)
		{
			p3 = 14625;
			return false;
		}
		return true;
	}

	public void _0024zsD(int p1, int p2)
	{
		_0024Ikb._0024KsD(p1, p2);
		m_env._0024rSD(GameEventIdDefine.EquipSeparator_CharChanged, _0024NsD(), p1, 0);
	}

	public bool _0024ZsD(int p1, int p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = _0024DSD(p1);
		if (staticActor == null)
		{
			p3 = 14623;
			return false;
		}
		SoulPlanInfo soulPlanInfo = m_env._0024qSD(p2);
		for (int i = 0; i < soulPlanInfo.m_soulInstanceIds.Length; i++)
		{
			long num = soulPlanInfo.m_soulInstanceIds[i];
			if (num > 0)
			{
				SoulItemInfo soulItemInfo = m_env._0024pSD<SoulItemInfo>(num);
				if (soulItemInfo == null)
				{
					p3 = 3003;
					return false;
				}
				if (!staticActor._0024gNd(soulItemInfo, i, out p3))
				{
					return false;
				}
			}
		}
		return true;
	}

	public void _0024aSD(int p1, int p2, out List<int> p3)
	{
		p3 = new List<int>();
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024Ikb._0024esD(p1);
		for (int i = 0; i < equipSeparatorCharacterInfo.SoulInstanceIds.Length; i++)
		{
			long num = equipSeparatorCharacterInfo.SoulInstanceIds[i];
			if (num > 0)
			{
				_0024Ikb._0024HsD(p1, num);
				_0024DSB(num);
			}
		}
		SoulPlanInfo soulPlanInfo = m_env._0024qSD(p2);
		for (int j = 0; j < soulPlanInfo.m_soulInstanceIds.Length; j++)
		{
			long num2 = soulPlanInfo.m_soulInstanceIds[j];
			if (num2 <= 0)
			{
				continue;
			}
			int num3 = _0024eSD(num2);
			if (num3 > 0)
			{
				_0024Ikb._0024HsD(num3, num2);
				_0024DSB(num2);
				if (num3 != p1)
				{
					p3.AddUnique(num3);
				}
			}
			_0024Ikb._0024isD(p1, j, num2);
			_0024dSB(num2, p1);
		}
		m_env._0024rSD(GameEventIdDefine.EquipSeparator_CharChanged, _0024NsD(), p1, 0);
	}

	public bool _0024ASD(int p1, int p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = _0024DSD(p1);
		if (staticActor == null)
		{
			p3 = 14623;
			return false;
		}
		JewelryPlanInfo jewelryPlanInfo = m_env._0024QSD(p1, p2);
		for (int i = 0; i < jewelryPlanInfo.m_jewelryIds.Length; i++)
		{
			if (jewelryPlanInfo.m_jewelryIds[i] > 0)
			{
				List<InstanceBagItem> list = m_env._0024PSD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, jewelryPlanInfo.m_jewelryIds[i]).ToList();
				if (list.Count == 0)
				{
					p3 = 3502;
					return false;
				}
				if (!staticActor._0024EMd(list.get_Item(0), out p3))
				{
					return false;
				}
			}
		}
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in staticActor._0024hMd())
		{
			if (item.Value != null)
			{
				list2.Add(item.Value.m_itemId);
			}
		}
		List<int> list3 = new List<int>();
		int[] jewelryIds = jewelryPlanInfo.m_jewelryIds;
		foreach (int num in jewelryIds)
		{
			if (num != 0)
			{
				list3.Add(num);
			}
		}
		if (list2.Equal(list3, p3: false))
		{
			p3 = 12510;
			return false;
		}
		return true;
	}

	public InstanceBagItem _0024bSD(List<InstanceBagItem> p1)
	{
		if (p1 == null || p1.Count == 0)
		{
			return null;
		}
		p1.Sort((InstanceBagItem instanceBagItem, InstanceBagItem instanceBagItem2) => (int)(instanceBagItem.InstanceId - instanceBagItem2.InstanceId));
		InstanceBagItem result = p1.get_Item(0);
		int num = int.MaxValue;
		foreach (InstanceBagItem item in p1)
		{
			int p2 = _0024ESD(item.InstanceId);
			IStaticActor staticActor = _0024DSD(p2);
			if (staticActor != null)
			{
				int num2 = staticActor._0024AKC();
				if (num2 < num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	public void _0024BSD(int p1, int p2, out List<int> p3)
	{
		p3 = new List<int>();
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024Ikb._0024esD(p1);
		if (equipSeparatorCharacterInfo.EquipInfos.Count > 0)
		{
			long[] array = new long[equipSeparatorCharacterInfo.EquipInfos.Count];
			equipSeparatorCharacterInfo.EquipInfos.Values.CopyTo(array, 0);
			long[] array2 = array;
			foreach (long num in array2)
			{
				if (num > 0)
				{
					_0024Ikb._0024IsD(p1, num);
					_0024eSB(num);
				}
			}
		}
		JewelryPlanInfo jewelryPlanInfo = m_env._0024QSD(p1, p2);
		for (int j = 0; j < jewelryPlanInfo.m_jewelryIds.Length; j++)
		{
			int num2 = jewelryPlanInfo.m_jewelryIds[j];
			if (num2 <= 0)
			{
				continue;
			}
			List<InstanceBagItem> list = m_env._0024PSD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, num2).ToList();
			InstanceBagItem instanceBagItem = null;
			foreach (InstanceBagItem item in list)
			{
				if (_0024ESD(item.InstanceId) == 0)
				{
					instanceBagItem = item;
					break;
				}
			}
			if (instanceBagItem == null)
			{
				instanceBagItem = _0024bSD(list);
			}
			if (instanceBagItem == null)
			{
				continue;
			}
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
			if (configDataEnchantmentScrollInfo == null)
			{
				continue;
			}
			long instanceId = instanceBagItem.InstanceId;
			int num3 = _0024ESD(instanceId);
			if (num3 > 0)
			{
				_0024Ikb._0024IsD(num3, instanceId);
				_0024eSB(instanceId);
				if (num3 != p1)
				{
					p3.AddUnique(num3);
				}
			}
			_0024Ikb._0024jsD(p1, configDataEnchantmentScrollInfo.Equip, instanceId);
			_0024ESB(instanceId, p1);
		}
		m_env._0024rSD(GameEventIdDefine.EquipSeparator_CharChanged, _0024NsD(), p1, 0);
	}

	public bool _0024cSD(int p1, bool p2, ref int p3, int p4, out int p5)
	{
		p5 = 0;
		IStaticActor staticActor = _0024DSD(p1);
		if (staticActor == null || !staticActor._0024QjC())
		{
			p5 = 15151;
			return false;
		}
		int p6 = 0;
		if (p4 > 0)
		{
			IStaticActor staticActor2 = _0024DSD(p4);
			if (staticActor2 == null || staticActor2._0024QjC())
			{
				p5 = 15157;
				return false;
			}
			p6 = staticActor2._0024xgC();
			if (_0024Kkb.TryGetValue(p4, out var value) && value == p1)
			{
				p5 = 15159;
				return false;
			}
			List<int> list = staticActor._0024vjC(p2);
			if (list.Count == 0)
			{
				p5 = 15152;
				return false;
			}
			p3 = list.get_Item(0);
		}
		if (!staticActor._0024wjC(p2, p3, p4, p6, out p5))
		{
			return false;
		}
		return true;
	}

	public void _0024CSD(int p1, bool p2, int p3, int p4, out int p5)
	{
		_0024Ikb._0024esD(p1);
		p5 = 0;
		int num = 0;
		int num2 = 0;
		if (p4 > 0)
		{
			num = _0024DSD(p4)._0024xgC();
			ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(p3);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p4);
			if (configDataCharacterInfo != null && configDataCharGodDemonLinkSlotInfo != null)
			{
				ConfigDataGodDemonLinkSlotRatioInfo ratioByParam = configDataCharGodDemonLinkSlotInfo.GetRatioByParam(configDataCharacterInfo.GetRarity(num), num);
				if (ratioByParam != null)
				{
					num2 = ratioByParam.ID;
				}
			}
			if (num2 == 0)
			{
				DebugUtility._0024WDb("[ES][GodDemon] CharacterGodDemonCharJoinSlot esType:{5} goddemon:{0} bAttackOrDefend:{1} slotId:{2} charId:{3} charStar:{4} not get ratioConf", p1, p2, p3, p4, num, _0024NsD());
			}
			if (_0024Kkb.TryGetValue(p4, out p5) && p5 > 0)
			{
				EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024Ikb._0024esD(p5);
				if (equipSeparatorCharacterInfo != null)
				{
					_0024Ikb._0024LsD(equipSeparatorCharacterInfo.CharId, p4);
				}
				else
				{
					DebugUtility._0024WDb("[ES][GodDemon] CharacterGodDemonCharJoinSlot esType:{0} joinCharId:{1} oldOwnerGodDemonL{2} not find", _0024NsD(), p4, p5);
				}
				_0024Kkb.Remove(p4);
			}
		}
		int num3 = _0024Ikb._0024msD(p1, p2, p3, p4, num2);
		if (num3 > 0)
		{
			_0024Kkb.Remove(num3);
			m_env._0024rSD(GameEventIdDefine.EquipSeparator_CharChanged, _0024NsD(), num3, 0);
		}
		if (p4 > 0)
		{
			_0024Kkb.set_Item(p4, p1);
			m_env._0024rSD(GameEventIdDefine.EquipSeparator_CharChanged, _0024NsD(), p4, 0);
		}
		DebugUtility._0024VDb("[ES][GodDemon] esType:{7} GodDemonId:{0} bAttackOrDefend:{1} slotId:{2} joinCharId:{3} joinCharStar:{4} oldGodDemonId:{5} oldJoinCharId:{6}", p1, p2, p3, p4, num, p5, num3, _0024NsD());
	}

	public int _0024dSD(int p1)
	{
		if (_0024Kkb.TryGetValue(p1, out var value))
		{
			return value;
		}
		return 0;
	}

	public IStaticActor _0024DSD(int p1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024Ikb._0024esD(p1);
		if (equipSeparatorCharacterInfo == null)
		{
			return null;
		}
		return _0024NSB(equipSeparatorCharacterInfo);
	}

	public IEnumerable<int> _0024gSD()
	{
		foreach (EquipSeparatorCharacterInfo item in _0024Ikb._0024bsD())
		{
			yield return item.CharId;
		}
	}

	public bool _0024ISD(int p1, out int p2, out int p3, out int p4)
	{
		p2 = 0;
		p3 = 0;
		p4 = 0;
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024Ikb._0024esD(p1);
		if (equipSeparatorCharacterInfo == null)
		{
			return false;
		}
		p2 = equipSeparatorCharacterInfo._0024DHb();
		long[] soulInstanceIds = equipSeparatorCharacterInfo.SoulInstanceIds;
		for (int i = 0; i < soulInstanceIds.Length; i++)
		{
			if (soulInstanceIds[i] > 0)
			{
				p3++;
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in equipSeparatorCharacterInfo.EquipInfos)
		{
			if (equipInfo.Value > 0)
			{
				p4++;
			}
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		if (p2 < configDataConfigableConstInt || p3 < equipSeparatorCharacterInfo.SoulInstanceIds.Length || p4 < equipSeparatorCharacterInfo.EquipInfos.Count)
		{
			return true;
		}
		return false;
	}

	private void _0024qSB(int p1, List<int> p2, List<int> p3)
	{
		ICustomizedProviderForEquipSeparator customizedProviderForEquipSeparator = _0024oSB(p1);
		if (customizedProviderForEquipSeparator != null)
		{
			customizedProviderForEquipSeparator._0024QtD(_0024OsD(), p1, out var p4, out var p5);
			if (p2 != null && p4 != null && p2.Count > 0 && p4.Count > 0)
			{
				_0024QSB(p2, p4);
			}
			if (p3 != null && p5 != null && p3.Count > 0 && p5.Count > 0)
			{
				_0024QSB(p3, p5);
			}
		}
	}

	private void _0024QSB(List<int> p1, List<int> p2)
	{
		foreach (int item in p2)
		{
			if (!p1.Contains(item) && ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item))
			{
				int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(item);
				if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
				{
					break;
				}
				if (p1.Contains(innerForceArcaneSkillPreSkill))
				{
					p1.Remove(innerForceArcaneSkillPreSkill);
					p1.Add(item);
				}
			}
		}
	}

	public IEnumerable<IStaticActor> _0024jSD()
	{
		foreach (EquipSeparatorCharacterInfo item in _0024Ikb._0024bsD())
		{
			IStaticActor staticActor = _0024NSB(item);
			if (staticActor != null)
			{
				yield return staticActor;
			}
		}
	}

	public void _0024JSD(int p1)
	{
		_0024Ikb._0024asD(p1);
	}

	public void _0024kSD(long p1)
	{
		int num = _0024eSD(p1);
		if (num > 0)
		{
			_0024Ikb._0024HsD(num, p1);
			_0024DSB(p1);
		}
	}

	public void _0024KSD(long p1)
	{
		int num = _0024ESD(p1);
		if (num > 0)
		{
			_0024Ikb._0024IsD(num, p1);
			_0024eSB(p1);
		}
	}

	public void _0024lSD(int p1, int p2, int p3, bool p4)
	{
		_0024Ikb._0024lsD(p1, p2, p3, p4);
	}

	public void _0024LSD(int p1, int p2)
	{
		if (_0024Ikb._0024esD(p1) == null)
		{
			return;
		}
		int value = 0;
		if (!_0024Kkb.TryGetValue(p1, out value) || value <= 0)
		{
			return;
		}
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024Ikb._0024esD(value);
		if (equipSeparatorCharacterInfo == null || !equipSeparatorCharacterInfo._0024eHb())
		{
			DebugUtility._0024WDb("[ES][GodDemon] OnCharacterStarUp esType:{0} godDemon:{1} is null or isnot goddemon", _0024NsD(), value);
			return;
		}
		int num = 0;
		int num2 = 0;
		if (_0024Ikb._0024MsD(value, p1, out var p3, out var p4, out var _))
		{
			ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(p4);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
			if (configDataCharacterInfo != null && configDataCharGodDemonLinkSlotInfo != null)
			{
				ConfigDataGodDemonLinkSlotRatioInfo ratioByParam = configDataCharGodDemonLinkSlotInfo.GetRatioByParam(configDataCharacterInfo.GetRarity(p2), p2);
				if (ratioByParam != null)
				{
					num2 = ratioByParam.ID;
				}
				else
				{
					num = 3101;
				}
			}
			else
			{
				num = 3101;
			}
			_0024Ikb._0024nsD(value, p3, p4, num2);
		}
		else
		{
			num = 15161;
		}
		DebugUtility._0024VDb("[ES][GodDemon] esType:{4} charId:{0} starup trigger godDemonId:{1} update ratio:{2} result:{3}", p1, value, num2, num, _0024NsD());
	}
}
