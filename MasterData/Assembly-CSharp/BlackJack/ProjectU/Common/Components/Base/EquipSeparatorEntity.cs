using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Base;

public class EquipSeparatorEntity : IEquipSeparatorEntity
{
	private readonly IESEntityDataContainer _0024lJb;

	protected IEquipSeparatorEntityEnv m_env;

	private Dictionary<long, int> _0024LJb = new Dictionary<long, int>();

	private Dictionary<long, int> _0024mJb = new Dictionary<long, int>();

	private Dictionary<int, EquipSeparatorFabaoCache> _0024MJb = new Dictionary<int, EquipSeparatorFabaoCache>();

	private readonly Dictionary<int, int> _0024nJb = new Dictionary<int, int>();

	public static EquipSeparatorEntity _0024RRB(EquipSeparatorEntityInfo _1, Action<EquipSeparatorEntityInfo> _1, IEquipSeparatorEntityEnv _1)
	{
		if (_1 == null || _1 == null || _1 == null)
		{
			return null;
		}
		ESEntityDataContainer eSEntityDataContainer = new ESEntityDataContainer(_1);
		eSEntityDataContainer.EventOnUpdateESEntity += _1;
		EquipSeparatorEntity equipSeparatorEntity = new EquipSeparatorEntity(eSEntityDataContainer);
		equipSeparatorEntity.m_env = _1;
		equipSeparatorEntity._0024sRB();
		return equipSeparatorEntity;
	}

	private EquipSeparatorEntity(IESEntityDataContainer _1)
	{
		_0024lJb = _1;
	}

	private void _0024sRB()
	{
		_0024SRB();
		_0024tRB();
	}

	private void _0024SRB()
	{
	}

	private void _0024tRB()
	{
		_0024LJb.Clear();
		_0024mJb.Clear();
		_0024MJb.Clear();
		foreach (EquipSeparatorCharacterInfo item in _0024lJb._0024zQD())
		{
			_0024TRB(item._0024WGb());
		}
		_0024uRB();
	}

	private void _0024TRB(EquipSeparatorCharacterInfo _1)
	{
		for (int i = 0; i < _1.SoulInstanceIds.Length; i++)
		{
			long num = _1.SoulInstanceIds[i];
			if (num > 0)
			{
				if (m_env._0024nRD<SoulItemInfo>(num) == null)
				{
					_0024lJb._0024VQD(_1.CharId, 0L, i);
				}
				else if (_0024cRD(num) > 0)
				{
					_0024lJb._0024VQD(_1.CharId, 0L, i);
				}
				else
				{
					_0024URB(num, _1.CharId);
				}
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in _1.EquipInfos)
		{
			long value = equipInfo.Value;
			if (value > 0)
			{
				if (m_env._0024nRD<InstanceBagItem>(value) == null)
				{
					_0024lJb._0024wQD(_1.CharId, equipInfo.Key, 0L);
				}
				else if (_0024CRD(value) > 0)
				{
					_0024lJb._0024wQD(_1.CharId, equipInfo.Key, 0L);
				}
				else
				{
					_0024wRB(value, _1.CharId);
				}
			}
		}
		if (_1.EnhanceFabaoId <= 0)
		{
			return;
		}
		EquipSeparatorFabaoCache equipSeparatorFabaoCache = _0024WRB(_1.EnhanceFabaoId);
		if (equipSeparatorFabaoCache == null)
		{
			_0024lJb._0024WQD(_1.CharId, _1.EnhanceFabaoId);
			return;
		}
		FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = equipSeparatorFabaoCache._0024LsB(_1.EnhanceSlot);
		if (faBaoEnchantSlotInfo == null)
		{
			_0024XRB(_1.CharId, _1.EnhanceFabaoId, _1.EnhanceSlot);
		}
		else if (faBaoEnchantSlotInfo.CharacterId != _1.CharId)
		{
			_0024lJb._0024xQD(_1.CharId, 0, 0);
		}
	}

	private void _0024uRB()
	{
		_0024nJb.Clear();
		new List<EquipSeparatorCharacterInfo>();
		foreach (EquipSeparatorCharacterInfo item in _0024lJb._0024zQD())
		{
			if (!item._0024yGb())
			{
				continue;
			}
			foreach (int item2 in item._0024YGb())
			{
				if (_0024lJb._0024crD(item2) == null)
				{
					DebugUtility._0024rdb("[ES][GodDemon] esType:{2} godDemon:{0} joinCharId:{1} error, fix it", item.CharId, item2, _0024LrD());
					_0024lJb._0024JrD(item.CharId, item2);
				}
				else
				{
					_0024nJb.set_Item(item2, item.CharId);
				}
			}
		}
	}

	public int _0024cRD(long _1)
	{
		if (!_0024LJb.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024URB(long _1, int _1)
	{
		_0024LJb.set_Item(_1, _1);
	}

	protected void _0024vRB(long _1)
	{
		_0024LJb.Remove(_1);
	}

	public int _0024CRD(long _1)
	{
		if (!_0024mJb.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024VRB(long _1)
	{
		_0024mJb.Remove(_1);
	}

	protected void _0024wRB(long _1, int _1)
	{
		_0024mJb.set_Item(_1, _1);
	}

	private EquipSeparatorFabaoCache _0024WRB(int _1)
	{
		if (!_0024MJb.TryGetValue(_1, out var value))
		{
			if (ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1) == null)
			{
				return null;
			}
			value = new EquipSeparatorFabaoCache(_1);
			_0024MJb.set_Item(value.FabaoId, value);
		}
		return value;
	}

	private void _0024xRB(int _1, int _1)
	{
		EquipSeparatorFabaoCache equipSeparatorFabaoCache = _0024WRB(_1);
		if (equipSeparatorFabaoCache == null)
		{
			return;
		}
		int num = -1;
		foreach (FaBaoEnchantSlotInfo value in equipSeparatorFabaoCache.EnchantSlotInfos.Values)
		{
			if (value.CharacterId == _1)
			{
				num = value.SlotId;
				break;
			}
		}
		if (num != -1)
		{
			equipSeparatorFabaoCache._0024MsB(num);
		}
	}

	private void _0024XRB(int _1, int _1, int _1)
	{
		EquipSeparatorFabaoCache equipSeparatorFabaoCache = _0024WRB(_1);
		if (equipSeparatorFabaoCache != null)
		{
			FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = equipSeparatorFabaoCache._0024LsB(_1);
			if (faBaoEnchantSlotInfo == null)
			{
				equipSeparatorFabaoCache._0024msB(_1, _1);
			}
			else if (faBaoEnchantSlotInfo.CharacterId != _1)
			{
				equipSeparatorFabaoCache._0024MsB(_1);
				equipSeparatorFabaoCache._0024msB(_1, _1);
			}
		}
	}

	public int _0024dRD(int _1, int _1)
	{
		EquipSeparatorFabaoCache equipSeparatorFabaoCache = _0024WRB(_1);
		if (equipSeparatorFabaoCache == null)
		{
			return 0;
		}
		return equipSeparatorFabaoCache._0024LsB(_1)?.CharacterId ?? 0;
	}

	public int _0024DRD(int _1, out int _1)
	{
		_1 = 0;
		foreach (EquipSeparatorFabaoCache value in _0024MJb.Values)
		{
			foreach (FaBaoEnchantSlotInfo value2 in value.EnchantSlotInfos.Values)
			{
				if (value2.CharacterId == _1)
				{
					_1 = value2.SlotId;
					return value.FabaoId;
				}
			}
		}
		return 0;
	}

	public IStaticActor _0024kRD(int _1, int _1, int _1)
	{
		IStaticActor staticActor = m_env._0024LRD(_1);
		if (staticActor == null)
		{
			return null;
		}
		if (_0024lJb._0024uQD().KongFuConfig == null)
		{
			return null;
		}
		CharInstanceInfo _2 = staticActor._0024MLD();
		StaticActorSourceFromType staticActorSourceFromType = StaticActorSourceFromType.ESKongFu;
		if (_1 <= 0)
		{
			_1 = m_env._0024lRD();
		}
		if (!_0024yRB(ref _2, _1))
		{
			return null;
		}
		if (_1 > 0)
		{
			_2.m_star = _1;
		}
		return StaticActor.Builder._0024PoB(_2, null, staticActorSourceFromType);
	}

	public bool _0024ERD()
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = _0024lJb._0024uQD();
		if (configDataEquipSeparatorTypeInfo.KongFuConfig == null)
		{
			return false;
		}
		return configDataEquipSeparatorTypeInfo.KongFuConfig.CharacterIds.Count > 0;
	}

	public IEnumerable<int> _0024FRD()
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = _0024lJb._0024uQD();
		if (configDataEquipSeparatorTypeInfo.KongFuConfig == null)
		{
			yield break;
		}
		foreach (int characterId in configDataEquipSeparatorTypeInfo.KongFuConfig.CharacterIds)
		{
			yield return characterId;
		}
	}

	public bool _0024fRD(int _1)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = _0024lJb._0024uQD();
		if (configDataEquipSeparatorTypeInfo.KongFuConfig == null)
		{
			return false;
		}
		return configDataEquipSeparatorTypeInfo.KongFuConfig.CharacterIds.Contains(_1);
	}

	private bool _0024yRB(ref CharInstanceInfo _1, int _1)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = _0024lJb._0024uQD();
		int num = _1;
		if (_1 < ConfigDataCharacterLevelInfo.CharLevelMax)
		{
			num++;
		}
		ConfigDataEquipSeparatorKongFuSetupInfo kongFuSetup = ConfigDataEquipSeparatorKongFuModuleInfo.GetKongFuSetup(configDataEquipSeparatorTypeInfo.KongFuConfig.KongFuGroupId, num);
		if (kongFuSetup == null)
		{
			return false;
		}
		_0024YRB(_1, kongFuSetup);
		return true;
	}

	public ConfigDataEquipSeparatorKongFuSetupInfo _0024gRD(int _1)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = _0024lJb._0024uQD();
		int num = _1;
		if (_1 < ConfigDataCharacterLevelInfo.CharLevelMax)
		{
			num++;
		}
		return ConfigDataEquipSeparatorKongFuModuleInfo.GetKongFuSetup(configDataEquipSeparatorTypeInfo.KongFuConfig.KongFuGroupId, num);
	}

	private void _0024YRB(CharInstanceInfo _1, ConfigDataEquipSeparatorKongFuSetupInfo _1)
	{
		if (_1 != null && _1 != null)
		{
			int charId = _1.m_charId;
			_0024zRB(_1, _1);
			_0024ZRB(charId, _1, _1);
			_0024asB(charId, _1, _1);
			_0024AsB(charId, _1, _1);
			_0024bsB(charId, _1, _1);
			_0024BsB(charId, _1, _1);
			_0024csB(charId, _1, _1);
			_0024CsB(charId, _1, _1);
			_1.m_selectedPassiveSkillIds.Clear();
			_1.m_selectedSkillIds.Clear();
		}
	}

	private void _0024zRB(CharInstanceInfo _1, ConfigDataEquipSeparatorKongFuSetupInfo _1)
	{
		_1.m_level = _1.Level;
	}

	private void _0024ZRB(int _1, CharInstanceInfo _1, ConfigDataEquipSeparatorKongFuSetupInfo _1)
	{
		if (_1.InnerLevel.Count != 2)
		{
			return;
		}
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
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
				int num = _1.InnerLevel.get_Item(index);
				if (num > 0)
				{
					ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = null;
					configDataInnerPowerUnitInfo = ((num < value.Count) ? value.get_Item(num - 1) : value.get_Item(value.Count - 1));
					_1.m_innerPowerInfo.Branch2Level.set_Item(value2, configDataInnerPowerUnitInfo.NeedCharLevel);
				}
				else
				{
					_1.m_innerPowerInfo.Branch2Level.set_Item(value2, 0);
				}
			}
		}
		int num2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_InnerForcePointMax);
		if (_1.InnerForcePoint < num2)
		{
			num2 = _1.InnerForcePoint;
		}
		_1.m_innerPowerInfo.InnerForceInfo.Point = num2;
	}

	private void _0024asB(int _1, CharInstanceInfo _1, ConfigDataEquipSeparatorKongFuSetupInfo _1)
	{
		ConfigDataCharacterBaseInfo charConf = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		int num = ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv;
		if (_1.WeaponLevel < num)
		{
			num = _1.WeaponLevel;
		}
		_1.m_weapon.EnhanceLevel = num;
		int num2 = charConf.Weapon.GradeMax;
		if (_1.WeaponGradeLevel < num2)
		{
			num2 = _1.WeaponGradeLevel;
		}
		_1.m_weapon.Grade = num2;
		for (int i = 0; i < _1.m_weapon.SoulItemInfos.Length; i++)
		{
			_1.m_weapon.SoulItemInfos[i] = null;
		}
		int num3 = Enumerable.Count(ConfigDataLoader.Instance.GetAllConfigDataCharacterEquipEnhanceInfo(), (KeyValuePair<int, ConfigDataCharacterEquipEnhanceInfo> keyValuePair) => keyValuePair.Value.EquipId == charConf.EquipIds.FirstOrDefault());
		if (_1.EquipSectionLevel < num3)
		{
			num3 = _1.EquipSectionLevel;
		}
		foreach (CharacterEquipInstanceInfo equip in _1.m_equips)
		{
			equip.m_section = num3;
			equip.m_scrollInfo = null;
		}
	}

	private void _0024AsB(int _1, CharInstanceInfo _1, ConfigDataEquipSeparatorKongFuSetupInfo _1)
	{
		if (_1.SStargazingLevel.Count != 7 || _1.BStargazingLevel.Count != 6)
		{
			return;
		}
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(_1);
		if (configDataCharacterStargazingInfo == null || configDataCharacterStargazingInfo.StepKey.Count != 7 || configDataCharacterStargazingInfo.StarStepKey.Count != 6)
		{
			return;
		}
		_1.m_stargazingInfos.Clear();
		_1.m_bigStarStepInfos.Clear();
		_1.m_selectBigStarStepId = 0;
		for (int i = 0; i < configDataCharacterStargazingInfo.StepKey.Count; i++)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo = CharacterStargazingStepInfo._0024rgb(configDataCharacterStargazingInfo.StepKey.get_Item(i));
			if (characterStargazingStepInfo.Level > _1.SStargazingLevel.get_Item(i))
			{
				characterStargazingStepInfo.Level = _1.SStargazingLevel.get_Item(i);
			}
			_1.m_stargazingInfos.Add(characterStargazingStepInfo);
		}
		for (int j = 0; j < configDataCharacterStargazingInfo.StarStepKey.Count; j++)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo2 = CharacterStargazingStepInfo._0024rgb(configDataCharacterStargazingInfo.StarStepKey.get_Item(j));
			if (characterStargazingStepInfo2.Level > _1.BStargazingLevel.get_Item(j))
			{
				characterStargazingStepInfo2.Level = _1.BStargazingLevel.get_Item(j);
			}
			_1.m_bigStarStepInfos.Add(characterStargazingStepInfo2);
		}
		if (_1.CurBigStar > -1 && _1.CurBigStar < 5)
		{
			_1.m_selectBigStarStepId = configDataCharacterStargazingInfo.StarStepKey.get_Item(_1.CurBigStar);
		}
	}

	private void _0024bsB(int _1, CharInstanceInfo _1, ConfigDataEquipSeparatorKongFuSetupInfo _1)
	{
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return;
		}
		_1.m_divineWeaponUnitInfo = new CharInstanceDivineWeaponInfo();
		Dictionary<int, CharacterDivineWeaponEnhanceUnitInfo> dictionary = new Dictionary<int, CharacterDivineWeaponEnhanceUnitInfo>();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in divineWeaponInfo.EnhanceGroupInfoDic)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitInfo item2 in item.Value)
			{
				CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = new CharacterDivineWeaponEnhanceUnitInfo(item2.ID, 0);
				_1.m_divineWeaponUnitInfo.UnitInfos.Add(characterDivineWeaponEnhanceUnitInfo);
				dictionary.set_Item(characterDivineWeaponEnhanceUnitInfo.UnitId, characterDivineWeaponEnhanceUnitInfo);
			}
		}
		if (divineWeaponInfo.SkillUnitInfo != null)
		{
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo2 = new CharacterDivineWeaponEnhanceUnitInfo(divineWeaponInfo.SkillUnitInfo.ID, _1.DivineWeaponLevel);
			_1.m_divineWeaponUnitInfo.UnitInfos.Add(characterDivineWeaponEnhanceUnitInfo2);
			dictionary.set_Item(characterDivineWeaponEnhanceUnitInfo2.UnitId, characterDivineWeaponEnhanceUnitInfo2);
		}
		if (_1.DivineWeaponLevel <= 0 || _1.DivineWeapon.Count == 0)
		{
			return;
		}
		foreach (DivineWeaponProcessInfo item3 in _1.DivineWeapon)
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

	private void _0024BsB(int _1, CharInstanceInfo _1, ConfigDataEquipSeparatorKongFuSetupInfo _1)
	{
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return;
		}
		_1.m_starCrystalInfo = new CharInstanceStarCrystalInfo(_1);
		if (!_1.HasStarCrystals())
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
		for (int num = 0; num < _1.StarCrystal.Count && num < list.Count; num++)
		{
			int num2 = _1.StarCrystal.get_Item(num);
			if (num2 <= 0)
			{
				continue;
			}
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = list.get_Item(num);
			if (!_1.m_starCrystalInfo.StarCrystalSlot.ContainsKey(configDataDivineWeaponEnhanceUnitInfo.ID))
			{
				continue;
			}
			ConfigDataSBSectStarCrystalFix configDataSBSectStarCrystalFix = ConfigDataLoader.Instance.GetConfigDataSBSectStarCrystalFix((int)configDataDivineWeaponEnhanceUnitInfo.SlotType);
			if (configDataSBSectStarCrystalFix != null && configDataSBSectStarCrystalFix.CrystalIds != null && configDataSBSectStarCrystalFix.CrystalIds.Count >= num2)
			{
				int num3 = configDataSBSectStarCrystalFix.CrystalIds.get_Item(num2 - 1);
				if (ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(num3) != null)
				{
					_1.m_starCrystalInfo.StarCrystalSlot.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, num3);
				}
			}
		}
	}

	private void _0024csB(int _1, CharInstanceInfo _1, ConfigDataEquipSeparatorKongFuSetupInfo _1)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_1);
		if (configDataInnerForceCharacterInfo == null)
		{
			return;
		}
		ConfigDataInnerForceRefinedTemplateInfo configDataInnerForceRefinedTemplateInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceRefinedTemplateInfo(configDataInnerForceCharacterInfo.RefinedTemplateId);
		if (configDataInnerForceRefinedTemplateInfo == null)
		{
			return;
		}
		Dictionary<PropertiesId, int> totalProperties = _1.m_innerPowerInfo.InnerForceInfo.TotalProperties;
		totalProperties.Clear();
		foreach (CommonPropertyInfo totalProperty in configDataInnerForceRefinedTemplateInfo.TotalProperties)
		{
			totalProperties.set_Item(totalProperty.Id, totalProperty.Value * _1.InnerForceRefined / 100);
		}
	}

	private void _0024CsB(int _1, CharInstanceInfo _1, ConfigDataEquipSeparatorKongFuSetupInfo _1)
	{
		ConfigDataInnerForceCharacterInfo configDataInnerForceCharacterInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_1);
		if (configDataInnerForceCharacterInfo == null || configDataInnerForceCharacterInfo.ArcaneSkills.Count == 0)
		{
			return;
		}
		_1.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds.Clear();
		_1.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds.Clear();
		foreach (int arcaneSkill in configDataInnerForceCharacterInfo.ArcaneSkills)
		{
			ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = ConfigDataLoader.Instance.GetConfigDataInnerForceArcaneSkillInfo(_1, arcaneSkill);
			if (configDataInnerForceArcaneSkillInfo == null)
			{
				continue;
			}
			int num = 0;
			int num2 = 0;
			if (_1.InnerArcaneSkills == 1)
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
			else if (_1.InnerArcaneSkills == 2)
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
				_1.m_innerPowerInfo.InnerForceInfo.ActiveArcaneSkillIds.Add(num);
			}
			if (num2 > 0)
			{
				_1.m_innerPowerInfo.InnerForceInfo.PassiveArcaneSkillIds.Add(num2);
			}
		}
	}

	private EquipSeparatorCharacterInfo _0024dsB(int _1)
	{
		IStaticActor staticActor = m_env._0024LRD(_1);
		if (staticActor == null)
		{
			return null;
		}
		return _0024DsB(staticActor);
	}

	private EquipSeparatorCharacterInfo _0024DsB(IStaticActor _1)
	{
		CharInstanceInfo charInstanceInfo = _1._0024MLD();
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = new EquipSeparatorCharacterInfo(charInstanceInfo.m_charId);
		_0024HsB(charInstanceInfo.m_charId, charInstanceInfo.m_selectedSkillIds, charInstanceInfo.m_selectedPassiveSkillIds);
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
		equipSeparatorCharacterInfo.GodDemonInfo = InstanceTransformer._0024OSb(charInstanceInfo.GodDemonInfo);
		return equipSeparatorCharacterInfo;
	}

	private void _0024esB(ref CharInstanceInfo _1, EquipSeparatorCharacterInfo _1)
	{
		_1.GodDemonInfo = InstanceTransformer._0024pSb(_1.GodDemonInfo);
	}

	private void _0024EsB(ref CharInstanceInfo _1, EquipSeparatorCharacterInfo _1)
	{
		_1.m_selectedSkillIds.Clear();
		if (_1.ActiveSkillIds.Count > 0)
		{
			_1.m_selectedSkillIds.AddRange(_1.ActiveSkillIds);
		}
		_1.m_selectedPassiveSkillIds.Clear();
		if (_1.PassiveSkillIds.Count > 0)
		{
			_1.m_selectedPassiveSkillIds.AddRange(_1.PassiveSkillIds);
		}
		if (_1.m_weapon != null)
		{
			for (int i = 0; i < _1.m_weapon.SoulItemInfos.Length; i++)
			{
				_1.m_weapon.SoulItemInfos[i] = null;
				if (i >= _1.SoulInstanceIds.Length)
				{
					continue;
				}
				long num = _1.SoulInstanceIds[i];
				if (num > 0)
				{
					SoulItemInfo soulItemInfo = m_env._0024nRD<SoulItemInfo>(num);
					if (soulItemInfo != null)
					{
						SoulItemInfo soulItemInfo2 = (SoulItemInfo)soulItemInfo._0024dhd();
						_1.m_weapon.SoulItemInfos[i] = soulItemInfo2;
					}
				}
			}
			_1.m_weapon.OutSideEnhance = null;
			if (_1.EnhanceFabaoId > 0)
			{
				IFaBaoActor faBaoActor = m_env._0024MRD(_1.EnhanceFabaoId);
				if (faBaoActor != null)
				{
					ConfigDataFaBaoLevelInfo levelInfo = faBaoActor._0024Dpd().GetLevelInfo(faBaoActor._0024sNC());
					WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo = WeaponOutSideEnhanceInfo.BuildFromFaBao(_1.EnhanceFabaoId, faBaoActor._0024sNC(), _1.EnhanceSlot);
					weaponOutSideEnhanceInfo.BufIds.AddRange(levelInfo.EnchantBufIds);
					_1.m_weapon.OutSideEnhance = weaponOutSideEnhanceInfo.ToWeaponInstanceInfo();
				}
			}
		}
		for (int j = 0; j < _1.m_equips.Count; j++)
		{
			CharacterEquipInstanceInfo characterEquipInstanceInfo = _1.m_equips.get_Item(j);
			if (characterEquipInstanceInfo == null)
			{
				continue;
			}
			characterEquipInstanceInfo.m_scrollInfo = null;
			if (_1.EquipInfos.TryGetValue(characterEquipInstanceInfo.m_equipType, out var value) && value > 0)
			{
				InstanceBagItem instanceBagItem = m_env._0024nRD<InstanceBagItem>(value);
				if (instanceBagItem != null)
				{
					InstanceBagItem scrollInfo = (InstanceBagItem)instanceBagItem._0024dhd();
					characterEquipInstanceInfo.m_scrollInfo = scrollInfo;
				}
			}
		}
		_1.m_selectBigStarStepId = _1.BigStarStepId;
	}

	private IStaticActor _0024fsB(EquipSeparatorCharacterInfo _1)
	{
		IStaticActor staticActor = m_env._0024LRD(_1.CharId);
		if (staticActor == null)
		{
			return null;
		}
		CharInstanceInfo _2 = staticActor._0024MLD();
		_0024esB(ref _2, _1);
		StaticActorSourceFromType staticActorSourceFromType = StaticActorSourceFromType.ESCharacter;
		if (_0024fRD(_1.CharId))
		{
			staticActorSourceFromType = StaticActorSourceFromType.ESKongFu;
			if (!_0024yRB(ref _2, m_env._0024lRD()))
			{
				DebugUtility._0024rdb("[ES] BuildStaticActorFromESCharInfo - CharacterBeKongFu:{0} level:{1} failed", _1.CharId, m_env._0024lRD());
				return null;
			}
		}
		_0024EsB(ref _2, _1);
		return StaticActor.Builder._0024PoB(_2, null, staticActorSourceFromType);
	}

	public EquipSeparatorType _0024LrD()
	{
		return _0024lJb._0024TQD();
	}

	public bool _0024mrD()
	{
		return _0024lJb._0024UQD();
	}

	public int _0024MrD()
	{
		return _0024lJb._0024vQD();
	}

	public int _0024nrD()
	{
		return _0024lJb._0024uQD()?.GetBindActivityIdOfNoForeverSave() ?? 0;
	}

	public void _0024NrD()
	{
		List<EquipSeparatorCharacterInfo> list = new List<EquipSeparatorCharacterInfo>();
		foreach (IStaticActor item in m_env._0024mRD())
		{
			EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024DsB(item);
			if (equipSeparatorCharacterInfo != null)
			{
				list.Add(equipSeparatorCharacterInfo);
			}
		}
		_0024lJb._0024XQD(list);
		_0024tRB();
		m_env._0024pRD(GameEventIdDefine.EquipSeparator_Reset, _0024LrD(), 0, 0);
	}

	public bool _0024orD(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024lJb._0024brD(_1))
		{
			_1 = 14623;
			return false;
		}
		return true;
	}

	public EquipSeparatorCharacterInfo _0024OrD(int _1, bool _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024dsB(_1);
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo2 = _0024lJb._0024crD(_1);
		if (equipSeparatorCharacterInfo2 == null)
		{
			equipSeparatorCharacterInfo2 = equipSeparatorCharacterInfo._0024WGb();
			equipSeparatorCharacterInfo2._0024xGb();
			_0024lJb._0024BrD(equipSeparatorCharacterInfo2);
		}
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo3 = equipSeparatorCharacterInfo2._0024WGb();
		_0024HsB(_1, equipSeparatorCharacterInfo.ActiveSkillIds, equipSeparatorCharacterInfo.PassiveSkillIds);
		_0024lJb._0024frD(_1, equipSeparatorCharacterInfo.ActiveSkillIds, equipSeparatorCharacterInfo.PassiveSkillIds);
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in equipSeparatorCharacterInfo3.EquipInfos)
		{
			long value = equipInfo.Value;
			if (value > 0)
			{
				_0024lJb._0024GrD(_1, value);
				_0024VRB(value);
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo2 in equipSeparatorCharacterInfo.EquipInfos)
		{
			long value2 = equipInfo2.Value;
			if (value2 > 0)
			{
				int num = _0024CRD(value2);
				if (num == 0)
				{
					_0024lJb._0024hrD(_1, equipInfo2.Key, value2);
					_0024wRB(value2, _1);
				}
				else if (num != _1 && _1)
				{
					_0024lJb._0024GrD(num, value2);
					_0024VRB(value2);
					_0024lJb._0024hrD(_1, equipInfo2.Key, value2);
					_0024wRB(value2, _1);
				}
			}
		}
		for (int i = 0; i < equipSeparatorCharacterInfo3.SoulInstanceIds.Length; i++)
		{
			long num2 = equipSeparatorCharacterInfo3.SoulInstanceIds[i];
			if (num2 > 0)
			{
				_0024lJb._0024FrD(_1, num2);
				_0024vRB(num2);
			}
		}
		for (int j = 0; j < equipSeparatorCharacterInfo.SoulInstanceIds.Length; j++)
		{
			long num3 = equipSeparatorCharacterInfo.SoulInstanceIds[j];
			if (num3 > 0)
			{
				int num4 = _0024cRD(num3);
				if (num4 == 0)
				{
					_0024lJb._0024grD(_1, j, num3);
					_0024URB(num3, _1);
				}
				else if (num4 != _1 && _1)
				{
					_0024lJb._0024FrD(num4, num3);
					_0024vRB(num3);
					_0024lJb._0024grD(_1, j, num3);
					_0024URB(num3, _1);
				}
			}
		}
		if (equipSeparatorCharacterInfo3.EnhanceFabaoId > 0)
		{
			_0024lJb._0024HrD(_1, equipSeparatorCharacterInfo3.EnhanceFabaoId);
			_0024xRB(_1, equipSeparatorCharacterInfo3.EnhanceFabaoId);
		}
		if (equipSeparatorCharacterInfo.EnhanceFabaoId > 0)
		{
			EquipSeparatorFabaoCache equipSeparatorFabaoCache = _0024WRB(equipSeparatorCharacterInfo.EnhanceFabaoId);
			if (equipSeparatorFabaoCache == null || equipSeparatorFabaoCache._0024LsB(equipSeparatorCharacterInfo.EnhanceSlot) == null)
			{
				_0024lJb._0024irD(_1, equipSeparatorCharacterInfo.EnhanceFabaoId, equipSeparatorCharacterInfo.EnhanceSlot);
				_0024XRB(_1, equipSeparatorCharacterInfo.EnhanceFabaoId, equipSeparatorCharacterInfo.EnhanceSlot);
			}
			else
			{
				FaBaoEnchantSlotInfo faBaoEnchantSlotInfo = equipSeparatorFabaoCache._0024LsB(equipSeparatorCharacterInfo.EnhanceSlot);
				if (_1)
				{
					_0024lJb._0024HrD(faBaoEnchantSlotInfo.CharacterId, equipSeparatorCharacterInfo.EnhanceFabaoId);
					_0024xRB(faBaoEnchantSlotInfo.CharacterId, equipSeparatorCharacterInfo.EnhanceFabaoId);
					_0024lJb._0024irD(_1, equipSeparatorCharacterInfo.EnhanceFabaoId, equipSeparatorCharacterInfo.EnhanceSlot);
					_0024XRB(_1, equipSeparatorCharacterInfo.EnhanceFabaoId, equipSeparatorCharacterInfo.EnhanceSlot);
				}
			}
		}
		_0024lJb._0024IrD(_1, equipSeparatorCharacterInfo3.BigStarStepId);
		if (equipSeparatorCharacterInfo3._0024yGb())
		{
			foreach (int item in equipSeparatorCharacterInfo3._0024YGb())
			{
				if (item > 0)
				{
					_0024lJb._0024JrD(equipSeparatorCharacterInfo3.CharId, item);
					_0024nJb.Remove(item);
				}
			}
			foreach (int item2 in equipSeparatorCharacterInfo._0024YGb())
			{
				if (item2 > 0 && equipSeparatorCharacterInfo._0024zGb(item2, out var _2, out var _3))
				{
					if (!_0024nJb.TryGetValue(item2, out var value3))
					{
						value3 = 0;
					}
					if (value3 == 0)
					{
						_0024lJb._0024krD(equipSeparatorCharacterInfo3.CharId, _2, _3.SlotId, _3.JoinCharId, _3.SlotRatioId);
						_0024nJb.set_Item(item2, equipSeparatorCharacterInfo3.CharId);
					}
					else if (value3 != equipSeparatorCharacterInfo3.CharId && _1)
					{
						_0024lJb._0024JrD(value3, item2);
						_0024nJb.Remove(item2);
						_0024lJb._0024krD(equipSeparatorCharacterInfo3.CharId, _2, _3.SlotId, _3.JoinCharId, _3.SlotRatioId);
						_0024nJb.set_Item(item2, equipSeparatorCharacterInfo3.CharId);
					}
				}
			}
		}
		m_env._0024pRD(GameEventIdDefine.EquipSeparator_CharChanged, _0024LrD(), _1, 0);
		return _0024lJb._0024crD(_1);
	}

	public IEnumerable<EquipSeparatorCharacterInfo> _0024prD()
	{
		List<EquipSeparatorCharacterInfo> list = null;
		foreach (int item in _0024lJb._0024ZQD())
		{
			EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024OrD(item, _1: false);
			if (equipSeparatorCharacterInfo != null)
			{
				if (list == null)
				{
					list = new List<EquipSeparatorCharacterInfo>();
				}
				list.Add(equipSeparatorCharacterInfo);
			}
		}
		_0024lJb._0024ArD();
		return list;
	}

	public EquipSeparatorCharacterInfo _0024PrD(int _1)
	{
		return _0024lJb._0024crD(_1);
	}

	public bool _0024qrD(int _1, int _1, bool _1, bool _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024BRD(_1);
		if (staticActor == null)
		{
			_1 = 14623;
			return false;
		}
		if (_1)
		{
			ICustomizedProviderForEquipSeparator customizedProviderForEquipSeparator = _0024FsB(_1);
			if (customizedProviderForEquipSeparator != null)
			{
				return _0024gsB(customizedProviderForEquipSeparator, staticActor, _1, _1, out _1);
			}
			return staticActor._0024Mmd(_1, _1, out _1);
		}
		return staticActor._0024omd(_1, _1, out _1);
	}

	public bool _0024rrD(IStaticActor _1, int _1, bool _1, bool _1, out int _1)
	{
		_1 = 0;
		if (_1 == null)
		{
			_1 = 14623;
			return false;
		}
		if (_1)
		{
			ICustomizedProviderForEquipSeparator customizedProviderForEquipSeparator = _0024FsB(_1._0024MIC());
			if (customizedProviderForEquipSeparator != null)
			{
				return _0024gsB(customizedProviderForEquipSeparator, _1, _1, _1, out _1);
			}
			return _1._0024Mmd(_1, _1, out _1);
		}
		return _1._0024omd(_1, _1, out _1);
	}

	public bool _0024srD(int _1, out int _1, out int _1, out List<int> _1, out List<int> _1)
	{
		ICustomizedProviderForEquipSeparator customizedProviderForEquipSeparator = _0024FsB(_1);
		if (customizedProviderForEquipSeparator == null)
		{
			_1 = 0;
			_1 = 0;
			_1 = new List<int>();
			_1 = new List<int>();
			return false;
		}
		_1 = customizedProviderForEquipSeparator._0024NsD(_0024MrD());
		_1 = customizedProviderForEquipSeparator._0024osD(_0024MrD(), _1);
		customizedProviderForEquipSeparator._0024OsD(_0024MrD(), _1, out _1, out _1);
		return true;
	}

	public bool _0024SrD(int _1)
	{
		return _0024FsB(_1)?._0024nsD(_0024MrD(), _1) ?? false;
	}

	public void _0024trD(int _1)
	{
		ICustomizedProviderForEquipSeparator customizedProviderForEquipSeparator = _0024FsB(_1);
		if (customizedProviderForEquipSeparator != null && customizedProviderForEquipSeparator._0024nsD(_0024MrD(), _1) && _0024BRD(_1) != null)
		{
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			_0024lJb._0024frD(_1, list, list2);
			m_env._0024pRD(GameEventIdDefine.EquipSeparator_CharChanged, _0024LrD(), _1, 0);
		}
	}

	private ICustomizedProviderForEquipSeparator _0024FsB(int _1)
	{
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)_0024LrD());
		if (configDataEquipSeparatorTypeInfo == null || configDataEquipSeparatorTypeInfo.CustomizedFunType == GameFunctionType.GameFunctionType_None)
		{
			return null;
		}
		GameFunctionType customizedFunType = configDataEquipSeparatorTypeInfo.CustomizedFunType;
		ICustomizedProviderForEquipSeparator customizedProviderForEquipSeparator = m_env._0024KRD(customizedFunType);
		if (customizedProviderForEquipSeparator == null || !customizedProviderForEquipSeparator._0024nsD(_0024MrD(), _1))
		{
			return null;
		}
		return customizedProviderForEquipSeparator;
	}

	private bool _0024gsB(ICustomizedProviderForEquipSeparator _1, IStaticActor _1, bool _1, int _1, out int _1)
	{
		_1 = 0;
		if (_1 == null || _1 == null)
		{
			_1 = 14628;
			return false;
		}
		List<int> list = new List<int>(_1._0024khC());
		List<int> list2 = new List<int>(_1._0024NhC());
		if (_1)
		{
			if (list.Contains(_1))
			{
				_1 = 3206;
				return false;
			}
		}
		else if (list2.Contains(_1))
		{
			_1 = 3206;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		if (list.Count + list2.Count >= configDataConfigableConstInt)
		{
			_1 = 3210;
			return false;
		}
		List<int> list3 = new List<int>(list);
		list3.AddRange(list2);
		if (_0024QrD(_1._0024MIC(), _1, list3, out _1))
		{
			return false;
		}
		List<int> list4 = new List<int>(_1._0024MhC());
		List<int> list5 = new List<int>(_1._0024QhC());
		_1._0024OsD(_0024MrD(), _1._0024MIC(), out var _2, out var _3);
		if (_2 != null && _2.Count > 0)
		{
			foreach (int item in _2)
			{
				list4.AddUnique(item);
			}
			_0024isB(list4, _2);
		}
		if (_3 != null && _3.Count > 0)
		{
			foreach (int item2 in _3)
			{
				list5.AddUnique(item2);
			}
			_0024isB(list5, _3);
		}
		if (_1)
		{
			if (!list4.Contains(_1))
			{
				_1 = 1025;
				return false;
			}
		}
		else if (!list5.Contains(_1))
		{
			_1 = 1025;
			return false;
		}
		int num = _1._0024osD(_0024MrD(), _1._0024MIC());
		int num2 = _1._0024RhC() + num;
		int num3 = _0024GsB(list, list2);
		if (_0024hsB(_1, _1) + num3 > num2)
		{
			_1 = 3208;
			return false;
		}
		return true;
	}

	public bool _0024QrD(int _1, int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (_1.Count == 0)
		{
			return false;
		}
		_1 = 0;
		ConfigDataInnerForceArcaneSkillInfo innerForceArcaneSkillConf = ConfigDataLoader.Instance.GetInnerForceArcaneSkillConf(_1, _1);
		if (innerForceArcaneSkillConf == null)
		{
			return false;
		}
		if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(_1))
		{
			if (_1.Contains(innerForceArcaneSkillConf.OriginalSkillId))
			{
				_1 = 11114;
				return true;
			}
			if (_1 == innerForceArcaneSkillConf.Skill1)
			{
				if (_1.Contains(innerForceArcaneSkillConf.Skill2))
				{
					_1 = 11116;
					return true;
				}
			}
			else if (_1 == innerForceArcaneSkillConf.Skill2 && _1.Contains(innerForceArcaneSkillConf.Skill1))
			{
				_1 = 11116;
				return true;
			}
		}
		else if (_1.Contains(innerForceArcaneSkillConf.Skill1) || _1.Contains(innerForceArcaneSkillConf.Skill2))
		{
			_1 = 11116;
			return true;
		}
		return false;
	}

	private int _0024GsB(List<int> _1, List<int> _1)
	{
		int num = 0;
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				num += _0024hsB(_1: true, item);
			}
		}
		if (_1 != null)
		{
			foreach (int item2 in _1)
			{
				num += _0024hsB(_1: false, item2);
			}
		}
		return num;
	}

	private int _0024hsB(bool _1, int _1)
	{
		if (_1)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			if (configDataSkillInfo == null)
			{
				DebugUtility._0024rdb("GetConfigDataSkillInfo Err skillId:" + _1);
			}
			return configDataSkillInfo.SkillPointsCost;
		}
		ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
		if (configDataPassiveSkillInfo == null)
		{
			DebugUtility._0024rdb("GetConfigDataPassiveSkillInfo Err skillId:" + _1);
		}
		return configDataPassiveSkillInfo.SkillPointsCost;
	}

	public void _0024RrD(int _1, int _1, bool _1, bool _1)
	{
		_0024lJb._0024CrD(_1, _1, _1, _1);
		m_env._0024pRD(GameEventIdDefine.EquipSeparator_CharChanged, _0024LrD(), _1, 0);
	}

	public bool _0024TrD(int _1, int _1, long _1, bool _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024BRD(_1);
		if (staticActor == null)
		{
			_1 = 14623;
			return false;
		}
		if (_1)
		{
			InstanceBagItem instanceBagItem = m_env._0024nRD<InstanceBagItem>(_1);
			return staticActor._0024CLd(instanceBagItem, out _1);
		}
		return staticActor._0024iLd((CharacterEquipType)_1, out _1);
	}

	public void _0024urD(int _1, int _1, long _1, bool _1, out List<int> _1)
	{
		_1 = new List<int>();
		if (_1)
		{
			InstanceBagItem instanceBagItem = m_env._0024nRD<InstanceBagItem>(_1);
			ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
			int num = _0024CRD(_1);
			if (num > 0)
			{
				_0024lJb._0024DrD(num, configDataEnchantmentScrollInfo.Equip, 0L, _1: false);
				_0024VRB(_1);
				if (num != _1)
				{
					_1.AddUnique(num);
				}
			}
			long num2 = _0024lJb._0024drD(_1, configDataEnchantmentScrollInfo.Equip);
			if (num2 > 0)
			{
				_0024lJb._0024DrD(_1, configDataEnchantmentScrollInfo.Equip, 0L, _1: false);
				_0024VRB(num2);
			}
			_0024lJb._0024DrD(_1, configDataEnchantmentScrollInfo.Equip, _1, _1: true);
			_0024wRB(_1, _1);
		}
		else
		{
			long num3 = _0024lJb._0024drD(_1, (CharacterEquipType)_1);
			_0024VRB(num3);
			_0024lJb._0024DrD(_1, (CharacterEquipType)_1, 0L, _1: false);
		}
		m_env._0024pRD(GameEventIdDefine.EquipSeparator_CharChanged, _0024LrD(), _1, 0);
	}

	public bool _0024UrD(int _1, long _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024BRD(_1);
		if (staticActor == null)
		{
			_1 = 14623;
			return false;
		}
		if (_1)
		{
			long num = staticActor._0024GMd(_1);
			if (num == int.MinValue)
			{
				_1 = 14624;
				return false;
			}
			if (_1 == num)
			{
				_1 = 3715;
				return false;
			}
			SoulItemInfo soulItemInfo = m_env._0024nRD<SoulItemInfo>(_1);
			if (!staticActor._0024eMd(soulItemInfo, _1, out _1))
			{
				return false;
			}
			if (!staticActor._0024DMd(soulItemInfo, _1, out _1))
			{
				return false;
			}
			return true;
		}
		return staticActor._0024fMd(_1, out _1);
	}

	public void _0024vrD(int _1, long _1, int _1, bool _1, out List<int> _1)
	{
		_1 = new List<int>();
		if (_1)
		{
			int num = _0024cRD(_1);
			if (num > 0)
			{
				_0024lJb._0024ErD(num, _1, 0, _1: false);
				_0024vRB(_1);
				if (num != _1)
				{
					_1.AddUnique(num);
				}
			}
			long num2 = _0024lJb._0024erD(_1, _1);
			if (num2 > 0)
			{
				_0024lJb._0024ErD(_1, num2, 0, _1: false);
				_0024vRB(num2);
			}
			_0024lJb._0024ErD(_1, _1, _1, _1: true);
			_0024URB(_1, _1);
		}
		else
		{
			_0024lJb._0024ErD(_1, _1, 0, _1: false);
			_0024vRB(_1);
		}
		m_env._0024pRD(GameEventIdDefine.EquipSeparator_CharChanged, _0024LrD(), _1, 0);
	}

	public bool _0024VrD(int _1, int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024BRD(_1);
		if (staticActor == null)
		{
			_1 = 14623;
			return false;
		}
		if (!staticActor._0024Rld())
		{
			_1 = 13036;
			return false;
		}
		if (staticActor._0024HMd().EnhanceLevel < ConfigDataLoader.Instance.GetConfigDataFaBaoEnchantDivineWeaponLevel())
		{
			_1 = 13036;
			return false;
		}
		IFaBaoActor faBaoActor = m_env._0024MRD(_1);
		CareerType item = staticActor._0024eFC();
		if (!faBaoActor._0024Dpd().CareerTypes.Contains(item))
		{
			_1 = 3222;
			return false;
		}
		int num = _0024dRD(_1, _1);
		if (_1)
		{
			if (num == _1)
			{
				_1 = 14627;
				return false;
			}
		}
		else if (num != _1)
		{
			_1 = 14626;
			return false;
		}
		return true;
	}

	public void _0024wrD(int _1, int _1, int _1, bool _1)
	{
		if (_1)
		{
			int num = _0024DRD(_1, out var _);
			if (num > 0)
			{
				_0024lJb._0024HrD(_1, num);
				_0024xRB(_1, num);
			}
			int num2 = _0024dRD(_1, _1);
			if (num2 > 0)
			{
				_0024lJb._0024HrD(num2, _1);
				_0024xRB(num2, _1);
			}
			_0024lJb._0024irD(_1, _1, _1);
			_0024XRB(_1, _1, _1);
		}
		else
		{
			_0024lJb._0024HrD(_1, _1);
			_0024xRB(_1, _1);
		}
		m_env._0024pRD(GameEventIdDefine.EquipSeparator_CharChanged, _0024LrD(), _1, 0);
	}

	public bool _0024WrD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024BRD(_1);
		if (staticActor == null)
		{
			_1 = 14623;
			return false;
		}
		CharacterStargazingStepInfo characterStargazingStepInfo = staticActor._0024fNC(_1);
		if (characterStargazingStepInfo == null || characterStargazingStepInfo.Level < 0)
		{
			_1 = 14625;
			return false;
		}
		return true;
	}

	public void _0024xrD(int _1, int _1)
	{
		_0024lJb._0024IrD(_1, _1);
		m_env._0024pRD(GameEventIdDefine.EquipSeparator_CharChanged, _0024LrD(), _1, 0);
	}

	public bool _0024XrD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024BRD(_1);
		if (staticActor == null)
		{
			_1 = 14623;
			return false;
		}
		SoulPlanInfo soulPlanInfo = m_env._0024oRD(_1);
		for (int i = 0; i < soulPlanInfo.m_soulInstanceIds.Length; i++)
		{
			long num = soulPlanInfo.m_soulInstanceIds[i];
			if (num > 0)
			{
				SoulItemInfo soulItemInfo = m_env._0024nRD<SoulItemInfo>(num);
				if (soulItemInfo == null)
				{
					_1 = 3003;
					return false;
				}
				if (!staticActor._0024eMd(soulItemInfo, i, out _1))
				{
					return false;
				}
			}
		}
		return true;
	}

	public void _0024yrD(int _1, int _1, out List<int> _1)
	{
		_1 = new List<int>();
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024lJb._0024crD(_1);
		for (int i = 0; i < equipSeparatorCharacterInfo.SoulInstanceIds.Length; i++)
		{
			long num = equipSeparatorCharacterInfo.SoulInstanceIds[i];
			if (num > 0)
			{
				_0024lJb._0024FrD(_1, num);
				_0024vRB(num);
			}
		}
		SoulPlanInfo soulPlanInfo = m_env._0024oRD(_1);
		for (int j = 0; j < soulPlanInfo.m_soulInstanceIds.Length; j++)
		{
			long num2 = soulPlanInfo.m_soulInstanceIds[j];
			if (num2 <= 0)
			{
				continue;
			}
			int num3 = _0024cRD(num2);
			if (num3 > 0)
			{
				_0024lJb._0024FrD(num3, num2);
				_0024vRB(num2);
				if (num3 != _1)
				{
					_1.AddUnique(num3);
				}
			}
			_0024lJb._0024grD(_1, j, num2);
			_0024URB(num2, _1);
		}
		m_env._0024pRD(GameEventIdDefine.EquipSeparator_CharChanged, _0024LrD(), _1, 0);
	}

	public bool _0024YrD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024BRD(_1);
		if (staticActor == null)
		{
			_1 = 14623;
			return false;
		}
		JewelryPlanInfo jewelryPlanInfo = m_env._0024ORD(_1, _1);
		for (int i = 0; i < jewelryPlanInfo.m_jewelryIds.Length; i++)
		{
			if (jewelryPlanInfo.m_jewelryIds[i] > 0)
			{
				List<InstanceBagItem> list = m_env._0024NRD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, jewelryPlanInfo.m_jewelryIds[i]).ToList();
				if (list.Count == 0)
				{
					_1 = 3502;
					return false;
				}
				if (!staticActor._0024CLd(list.get_Item(0), out _1))
				{
					return false;
				}
			}
		}
		List<int> list2 = new List<int>();
		foreach (KeyValuePair<CharacterEquipType, InstanceBagItem> item in staticActor._0024fLd())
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
		if (list2.Equal(list3, _1: false))
		{
			_1 = 12510;
			return false;
		}
		return true;
	}

	public InstanceBagItem _0024zrD(List<InstanceBagItem> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return null;
		}
		_1.Sort((InstanceBagItem instanceBagItem, InstanceBagItem instanceBagItem2) => (int)(instanceBagItem.InstanceId - instanceBagItem2.InstanceId));
		InstanceBagItem result = _1.get_Item(0);
		int num = int.MaxValue;
		foreach (InstanceBagItem item in _1)
		{
			int num2 = _0024CRD(item.InstanceId);
			IStaticActor staticActor = _0024BRD(num2);
			if (staticActor != null)
			{
				int num3 = staticActor._0024dJC();
				if (num3 < num)
				{
					num = num3;
					result = item;
				}
			}
		}
		return result;
	}

	public void _0024ZrD(int _1, int _1, out List<int> _1)
	{
		_1 = new List<int>();
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024lJb._0024crD(_1);
		if (equipSeparatorCharacterInfo.EquipInfos.Count > 0)
		{
			long[] array = new long[equipSeparatorCharacterInfo.EquipInfos.Count];
			equipSeparatorCharacterInfo.EquipInfos.Values.CopyTo(array, 0);
			long[] array2 = array;
			foreach (long num in array2)
			{
				if (num > 0)
				{
					_0024lJb._0024GrD(_1, num);
					_0024VRB(num);
				}
			}
		}
		JewelryPlanInfo jewelryPlanInfo = m_env._0024ORD(_1, _1);
		for (int j = 0; j < jewelryPlanInfo.m_jewelryIds.Length; j++)
		{
			int num2 = jewelryPlanInfo.m_jewelryIds[j];
			if (num2 <= 0)
			{
				continue;
			}
			List<InstanceBagItem> list = m_env._0024NRD<InstanceBagItem>(ItemType.ItemType_EnchantmentScroll, num2).ToList();
			InstanceBagItem instanceBagItem = null;
			foreach (InstanceBagItem item in list)
			{
				if (_0024CRD(item.InstanceId) == 0)
				{
					instanceBagItem = item;
					break;
				}
			}
			if (instanceBagItem == null)
			{
				instanceBagItem = _0024zrD(list);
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
			int num3 = _0024CRD(instanceId);
			if (num3 > 0)
			{
				_0024lJb._0024GrD(num3, instanceId);
				_0024VRB(instanceId);
				if (num3 != _1)
				{
					_1.AddUnique(num3);
				}
			}
			_0024lJb._0024hrD(_1, configDataEnchantmentScrollInfo.Equip, instanceId);
			_0024wRB(instanceId, _1);
		}
		m_env._0024pRD(GameEventIdDefine.EquipSeparator_CharChanged, _0024LrD(), _1, 0);
	}

	public bool _0024aRD(int _1, bool _1, ref int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024BRD(_1);
		if (staticActor == null || !staticActor._0024UiC())
		{
			_1 = 15151;
			return false;
		}
		int num = 0;
		if (_1 > 0)
		{
			IStaticActor staticActor2 = _0024BRD(_1);
			if (staticActor2 == null || staticActor2._0024UiC())
			{
				_1 = 15157;
				return false;
			}
			num = staticActor2._0024BFC();
			if (_0024nJb.TryGetValue(_1, out var value) && value == _1)
			{
				_1 = 15159;
				return false;
			}
			List<int> list = staticActor._0024ziC(_1);
			if (list.Count == 0)
			{
				_1 = 15152;
				return false;
			}
			_1 = list.get_Item(0);
		}
		if (!staticActor._0024aIC(_1, _1, _1, num, out _1))
		{
			return false;
		}
		return true;
	}

	public void _0024ARD(int _1, bool _1, int _1, int _1, out int _1)
	{
		_0024lJb._0024crD(_1);
		_1 = 0;
		int num = 0;
		int num2 = 0;
		if (_1 > 0)
		{
			num = _0024BRD(_1)._0024BFC();
			ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(_1);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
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
				DebugUtility._0024rdb("[ES][GodDemon] CharacterGodDemonCharJoinSlot esType:{5} goddemon:{0} bAttackOrDefend:{1} slotId:{2} charId:{3} charStar:{4} not get ratioConf", _1, _1, _1, _1, num, _0024LrD());
			}
			if (_0024nJb.TryGetValue(_1, out _1) && _1 > 0)
			{
				EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024lJb._0024crD(_1);
				if (equipSeparatorCharacterInfo != null)
				{
					_0024lJb._0024JrD(equipSeparatorCharacterInfo.CharId, _1);
				}
				else
				{
					DebugUtility._0024rdb("[ES][GodDemon] CharacterGodDemonCharJoinSlot esType:{0} joinCharId:{1} oldOwnerGodDemonL{2} not find", _0024LrD(), _1, _1);
				}
				_0024nJb.Remove(_1);
			}
		}
		int num3 = _0024lJb._0024krD(_1, _1, _1, _1, num2);
		if (num3 > 0)
		{
			_0024nJb.Remove(num3);
			m_env._0024pRD(GameEventIdDefine.EquipSeparator_CharChanged, _0024LrD(), num3, 0);
		}
		if (_1 > 0)
		{
			_0024nJb.set_Item(_1, _1);
			m_env._0024pRD(GameEventIdDefine.EquipSeparator_CharChanged, _0024LrD(), _1, 0);
		}
		DebugUtility._0024qdb("[ES][GodDemon] esType:{7} GodDemonId:{0} bAttackOrDefend:{1} slotId:{2} joinCharId:{3} joinCharStar:{4} oldGodDemonId:{5} oldJoinCharId:{6}", _1, _1, _1, _1, num, _1, num3, _0024LrD());
	}

	public int _0024bRD(int _1)
	{
		if (_0024nJb.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0;
	}

	public IStaticActor _0024BRD(int _1)
	{
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024lJb._0024crD(_1);
		if (equipSeparatorCharacterInfo == null)
		{
			return null;
		}
		return _0024fsB(equipSeparatorCharacterInfo);
	}

	public IEnumerable<int> _0024eRD()
	{
		foreach (EquipSeparatorCharacterInfo item in _0024lJb._0024zQD())
		{
			yield return item.CharId;
		}
	}

	public bool _0024GRD(int _1, out int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = 0;
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024lJb._0024crD(_1);
		if (equipSeparatorCharacterInfo == null)
		{
			return false;
		}
		_1 = equipSeparatorCharacterInfo._0024XGb();
		long[] soulInstanceIds = equipSeparatorCharacterInfo.SoulInstanceIds;
		for (int i = 0; i < soulInstanceIds.Length; i++)
		{
			if (soulInstanceIds[i] > 0)
			{
				_1++;
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> equipInfo in equipSeparatorCharacterInfo.EquipInfos)
		{
			if (equipInfo.Value > 0)
			{
				_1++;
			}
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		if (_1 < configDataConfigableConstInt || _1 < equipSeparatorCharacterInfo.SoulInstanceIds.Length || _1 < equipSeparatorCharacterInfo.EquipInfos.Count)
		{
			return true;
		}
		return false;
	}

	private void _0024HsB(int _1, List<int> _1, List<int> _1)
	{
		ICustomizedProviderForEquipSeparator customizedProviderForEquipSeparator = _0024FsB(_1);
		if (customizedProviderForEquipSeparator != null)
		{
			customizedProviderForEquipSeparator._0024OsD(_0024MrD(), _1, out var _2, out var _3);
			if (_1 != null && _2 != null && _1.Count > 0 && _2.Count > 0)
			{
				_0024isB(_1, _2);
			}
			if (_1 != null && _3 != null && _1.Count > 0 && _3.Count > 0)
			{
				_0024isB(_1, _3);
			}
		}
	}

	private void _0024isB(List<int> _1, List<int> _1)
	{
		foreach (int item in _1)
		{
			if (!_1.Contains(item) && ConfigDataLoader.Instance.IsInnerForceArcaneSkill(item))
			{
				int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(item);
				if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
				{
					break;
				}
				if (_1.Contains(innerForceArcaneSkillPreSkill))
				{
					_1.Remove(innerForceArcaneSkillPreSkill);
					_1.Add(item);
				}
			}
		}
	}

	public IEnumerable<IStaticActor> _0024hRD()
	{
		foreach (EquipSeparatorCharacterInfo item in _0024lJb._0024zQD())
		{
			IStaticActor staticActor = _0024fsB(item);
			if (staticActor != null)
			{
				yield return staticActor;
			}
		}
	}

	public void _0024HRD(int _1)
	{
		_0024lJb._0024yQD(_1);
	}

	public void _0024iRD(long _1)
	{
		int num = _0024cRD(_1);
		if (num > 0)
		{
			_0024lJb._0024FrD(num, _1);
			_0024vRB(_1);
		}
	}

	public void _0024IRD(long _1)
	{
		int num = _0024CRD(_1);
		if (num > 0)
		{
			_0024lJb._0024GrD(num, _1);
			_0024VRB(_1);
		}
	}

	public void _0024jRD(int _1, int _1, int _1, bool _1)
	{
		_0024lJb._0024jrD(_1, _1, _1, _1);
	}

	public void _0024JRD(int _1, int _1)
	{
		if (_0024lJb._0024crD(_1) == null)
		{
			return;
		}
		int value = 0;
		if (!_0024nJb.TryGetValue(_1, out value) || value <= 0)
		{
			return;
		}
		EquipSeparatorCharacterInfo equipSeparatorCharacterInfo = _0024lJb._0024crD(value);
		if (equipSeparatorCharacterInfo == null || !equipSeparatorCharacterInfo._0024yGb())
		{
			DebugUtility._0024rdb("[ES][GodDemon] OnCharacterStarUp esType:{0} godDemon:{1} is null or isnot goddemon", _0024LrD(), value);
			return;
		}
		int num = 0;
		int num2 = 0;
		if (_0024lJb._0024KrD(value, _1, out var _2, out var _3, out var _))
		{
			ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(_3);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo != null && configDataCharGodDemonLinkSlotInfo != null)
			{
				ConfigDataGodDemonLinkSlotRatioInfo ratioByParam = configDataCharGodDemonLinkSlotInfo.GetRatioByParam(configDataCharacterInfo.GetRarity(_1), _1);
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
			_0024lJb._0024lrD(value, _2, _3, num2);
		}
		else
		{
			num = 15161;
		}
		DebugUtility._0024qdb("[ES][GodDemon] esType:{4} charId:{0} starup trigger godDemonId:{1} update ratio:{2} result:{3}", _1, value, num2, num, _0024LrD());
	}
}
