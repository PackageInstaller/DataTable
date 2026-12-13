using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class CharacterInfo
{
	[CompilerGenerated]
	private int _0024dCA;

	[CompilerGenerated]
	private int _0024DCA;

	[CompilerGenerated]
	private int _0024eCA;

	[CompilerGenerated]
	private int _0024ECA;

	[CompilerGenerated]
	private int _0024fCA;

	[CompilerGenerated]
	private int _0024FCA;

	[CompilerGenerated]
	private int _0024gCA;

	[CompilerGenerated]
	private int _0024GCA;

	public HashSet<int> OwnedSkin = new HashSet<int>();

	[CompilerGenerated]
	private int _0024hCA;

	public HashSet<int> OwnedSkillEffect = new HashSet<int>();

	public List<int> SelectedActiveSkillIds = new List<int>();

	public List<int> SelectedPassiveSkillIds = new List<int>();

	public List<int> ReInforceIds = new List<int>();

	public Dictionary<CharacterEquipType, CharacterEquipInfo> EquipInfos = new Dictionary<CharacterEquipType, CharacterEquipInfo>();

	[CompilerGenerated]
	private WeaponInfo _0024HCA;

	public CharacterInnerPowerInfo InnerPowerInfo = new CharacterInnerPowerInfo();

	public CharacterListStarInfo m_listStarInfo = new CharacterListStarInfo();

	public CharacterDivineWeaponInfo m_divineWeaponInfo = new CharacterDivineWeaponInfo();

	[CompilerGenerated]
	private CharacterGodDemonRefInfo _0024iCA;

	[CompilerGenerated]
	private int _0024ICA;

	public List<CharacterFetterInfo> m_fetterInfos = new List<CharacterFetterInfo>();

	public CharacterStarCrystalInfo m_starCrystalInfo = new CharacterStarCrystalInfo();

	[CompilerGenerated]
	private int _0024jCA;

	[CompilerGenerated]
	private int _0024JCA;

	[CompilerGenerated]
	private ConfigDataCharacterInfo _0024kCA;

	[CompilerGenerated]
	private ConfigDataCharacterBaseInfo _0024KCA;

	public int TalentSkillId => _0024Ngb(CharId, Star);

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024dCA;
		}
		[CompilerGenerated]
		private set
		{
			_0024dCA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024DCA;
		}
		[CompilerGenerated]
		set
		{
			_0024DCA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024eCA;
		}
		[CompilerGenerated]
		set
		{
			_0024eCA = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024ECA;
		}
		[CompilerGenerated]
		set
		{
			_0024ECA = value;
		}
	}

	public int OugiSkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024fCA;
		}
		[CompilerGenerated]
		set
		{
			_0024fCA = value;
		}
	}

	public int BattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024FCA;
		}
		[CompilerGenerated]
		set
		{
			_0024FCA = value;
		}
	}

	public int CurrentKillEffectId
	{
		[CompilerGenerated]
		get
		{
			return _0024gCA;
		}
		[CompilerGenerated]
		set
		{
			_0024gCA = value;
		}
	}

	public int CurrentSkin
	{
		[CompilerGenerated]
		get
		{
			return _0024GCA;
		}
		[CompilerGenerated]
		set
		{
			_0024GCA = value;
		}
	}

	public int CurrentSkillEffectId
	{
		[CompilerGenerated]
		get
		{
			return _0024hCA;
		}
		[CompilerGenerated]
		set
		{
			_0024hCA = value;
		}
	}

	public WeaponInfo Weapon
	{
		[CompilerGenerated]
		get
		{
			return _0024HCA;
		}
		[CompilerGenerated]
		set
		{
			_0024HCA = value;
		}
	}

	public CharacterGodDemonRefInfo GodDemonInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024iCA;
		}
		[CompilerGenerated]
		set
		{
			_0024iCA = value;
		}
	}

	public int PVPBloodTitleId
	{
		[CompilerGenerated]
		get
		{
			return _0024ICA;
		}
		[CompilerGenerated]
		set
		{
			_0024ICA = value;
		}
	}

	public int TopLevelFixPropGroupIdRT
	{
		[CompilerGenerated]
		get
		{
			return _0024jCA;
		}
		[CompilerGenerated]
		set
		{
			_0024jCA = value;
		}
	}

	public int SouShenCostPropsFixRT
	{
		[CompilerGenerated]
		get
		{
			return _0024JCA;
		}
		[CompilerGenerated]
		set
		{
			_0024JCA = value;
		}
	}

	public ConfigDataCharacterInfo CharacterData
	{
		[CompilerGenerated]
		get
		{
			return _0024kCA;
		}
		[CompilerGenerated]
		set
		{
			_0024kCA = value;
		}
	}

	public ConfigDataCharacterBaseInfo CharBaseConfig
	{
		[CompilerGenerated]
		get
		{
			return _0024KCA;
		}
		[CompilerGenerated]
		set
		{
			_0024KCA = value;
		}
	}

	public CharacterInfo(int _1)
	{
		CharId = _1;
		Level = 1;
		Exp = 0;
		Star = 1;
		OugiSkillId = 0;
		CharacterData = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		CharBaseConfig = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		OwnedSkin.Add(CharacterData.CharacterShowId);
		GodDemonInfo = new CharacterGodDemonRefInfo();
		TopLevelFixPropGroupIdRT = 0;
		SouShenCostPropsFixRT = 0;
		PVPBloodTitleId = 0;
	}

	public void _0024Jgb()
	{
		CharacterInfo characterInfo = _0024lgb(CharId);
		Level = characterInfo.Level;
		Exp = characterInfo.Exp;
		Star = characterInfo.Star;
		OugiSkillId = characterInfo.OugiSkillId;
		InnerPowerInfo = characterInfo.InnerPowerInfo;
		SelectedActiveSkillIds = characterInfo.SelectedActiveSkillIds;
		SelectedPassiveSkillIds = characterInfo.SelectedPassiveSkillIds;
		ReInforceIds = characterInfo.ReInforceIds;
		EquipInfos = characterInfo.EquipInfos;
		Weapon = characterInfo.Weapon;
		BattlePower = characterInfo.BattlePower;
		m_listStarInfo = characterInfo.m_listStarInfo;
		m_divineWeaponInfo = characterInfo.m_divineWeaponInfo;
		m_starCrystalInfo = characterInfo.m_starCrystalInfo;
		GodDemonInfo = characterInfo.GodDemonInfo;
		PVPBloodTitleId = characterInfo.PVPBloodTitleId;
	}

	public bool _0024kgb()
	{
		if (CharacterData == null)
		{
			return false;
		}
		if (CharacterData.ActorSign != ActorSign.ActorSign_God)
		{
			return CharacterData.ActorSign == ActorSign.ActorSign_Demon;
		}
		return true;
	}

	public CharacterInfo _0024Kgb()
	{
		CharacterInfo characterInfo = new CharacterInfo(CharBaseConfig.ID);
		characterInfo.CharId = CharId;
		characterInfo.Level = Level;
		characterInfo.Star = Star;
		characterInfo.OugiSkillId = OugiSkillId;
		characterInfo.SelectedActiveSkillIds.AddRange(SelectedActiveSkillIds);
		characterInfo.SelectedPassiveSkillIds.AddRange(SelectedPassiveSkillIds);
		characterInfo.ReInforceIds.AddRange(ReInforceIds);
		characterInfo.Exp = Exp;
		foreach (CharacterFetterInfo fetterInfo in m_fetterInfos)
		{
			characterInfo.m_fetterInfos.Add(fetterInfo._0024Sgb());
		}
		characterInfo.Weapon = Weapon.Copy();
		characterInfo.BattlePower = BattlePower;
		characterInfo.CurrentKillEffectId = CurrentKillEffectId;
		characterInfo.CurrentSkin = CurrentSkin;
		foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in EquipInfos)
		{
			characterInfo.EquipInfos.set_Item(equipInfo.Key, equipInfo.Value._0024qgb());
		}
		characterInfo.m_listStarInfo = m_listStarInfo._0024tgb();
		foreach (int item in OwnedSkin)
		{
			characterInfo.OwnedSkin.Add(item);
		}
		characterInfo.CurrentSkillEffectId = CurrentSkillEffectId;
		foreach (int item2 in OwnedSkillEffect)
		{
			characterInfo.OwnedSkillEffect.Add(item2);
		}
		characterInfo.InnerPowerInfo = InnerPowerInfo._0024zgb();
		characterInfo.m_divineWeaponInfo = m_divineWeaponInfo.Copy();
		characterInfo.m_starCrystalInfo = m_starCrystalInfo._0024aGb();
		if (GodDemonInfo == null)
		{
			characterInfo.GodDemonInfo = new CharacterGodDemonRefInfo();
		}
		else
		{
			characterInfo.GodDemonInfo = GodDemonInfo._0024cGb();
		}
		characterInfo.TopLevelFixPropGroupIdRT = TopLevelFixPropGroupIdRT;
		characterInfo.SouShenCostPropsFixRT = SouShenCostPropsFixRT;
		characterInfo.PVPBloodTitleId = PVPBloodTitleId;
		return characterInfo;
	}

	public static CharacterInfo _0024lgb(int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		if (configDataCharacterInfo == null || configDataCharacterBaseInfo == null)
		{
			return null;
		}
		CharacterInfo characterInfo = new CharacterInfo(configDataCharacterInfo.ID);
		characterInfo.Star = configDataCharacterInfo.InitStar;
		characterInfo.OugiSkillId = configDataCharacterInfo.DefaultOugiSkillId;
		characterInfo.CurrentSkin = configDataCharacterInfo.CharacterShowId;
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo != null)
		{
			foreach (InnerPowerSkillInfo skill in configDataInnerPowerInfo.Skills)
			{
				if (skill.Main == 0 && skill.S1 == 0 && skill.S2 == 0)
				{
					if (skill.IsActive)
					{
						characterInfo.SelectedActiveSkillIds.Add(skill.Id);
					}
					else
					{
						characterInfo.SelectedPassiveSkillIds.Add(skill.Id);
					}
				}
			}
		}
		characterInfo.Weapon = new WeaponInfo(_1);
		foreach (KeyValuePair<CharacterEquipType, ConfigDataCharacterEquipInfo> equipType2Info in configDataCharacterBaseInfo.EquipType2Infos)
		{
			characterInfo.EquipInfos.set_Item(equipType2Info.Key, new CharacterEquipInfo(_1, equipType2Info.Key));
		}
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(_1);
		if (configDataCharacterStargazingInfo != null)
		{
			foreach (int item2 in configDataCharacterStargazingInfo.StepKey)
			{
				CharacterStargazingStepInfo item = new CharacterStargazingStepInfo
				{
					Level = -1,
					StepId = item2
				};
				characterInfo.m_listStarInfo.StargazingInfos.Add(item);
			}
		}
		foreach (int item3 in ConfigDataLoader.Instance.GetCharacterFootprintAchievementListByLevel(_1, 1))
		{
			characterInfo.m_listStarInfo.AchievementInfos.Add(new CharacterAchievementInfo
			{
				AchievementId = item3
			});
		}
		characterInfo.m_divineWeaponInfo = new CharacterDivineWeaponInfo(configDataCharacterBaseInfo.Weapon.DivineWeaponInfo);
		characterInfo.m_divineWeaponInfo.InitData();
		characterInfo.m_starCrystalInfo = new CharacterStarCrystalInfo(_1);
		return characterInfo;
	}

	public static CharacterInfo _0024Lgb(int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		if (configDataCharacterInfo == null || configDataCharacterBaseInfo == null)
		{
			return null;
		}
		CharacterInfo characterInfo = new CharacterInfo(configDataCharacterInfo.ID);
		characterInfo.Level = ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
		characterInfo.Star = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1).UpStarCounts.Count + 1;
		characterInfo.OugiSkillId = configDataCharacterInfo.DefaultOugiSkillId;
		characterInfo.CurrentSkin = configDataCharacterInfo.CharacterShowId;
		characterInfo.SelectedActiveSkillIds.AddRange(configDataCharacterInfo.InitSkillIdList);
		characterInfo.SelectedPassiveSkillIds.AddRange(configDataCharacterInfo.InitPassiveSkillIdList);
		characterInfo.InnerPowerInfo = CharacterInnerPowerInfo._0024xgb(_1);
		characterInfo.Weapon = WeaponInfo.BuildMaxed(_1);
		foreach (KeyValuePair<CharacterEquipType, ConfigDataCharacterEquipInfo> equipType2Info in configDataCharacterBaseInfo.EquipType2Infos)
		{
			characterInfo.EquipInfos.set_Item(equipType2Info.Key, CharacterEquipInfo._0024pgb(_1, equipType2Info.Key));
		}
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(_1);
		if (configDataCharacterStargazingInfo != null)
		{
			foreach (int item in configDataCharacterStargazingInfo.StepKey)
			{
				characterInfo.m_listStarInfo.StargazingInfos.Add(CharacterStargazingStepInfo._0024rgb(item));
			}
		}
		characterInfo.m_divineWeaponInfo = CharacterDivineWeaponInfo.BuildMaxed(configDataCharacterBaseInfo.Weapon.DivineWeaponInfo);
		if (characterInfo.m_divineWeaponInfo.HaveDivineWeapon())
		{
			foreach (int achievement in characterInfo.m_divineWeaponInfo.Config.Achievements)
			{
				if (achievement != 0)
				{
					characterInfo.m_listStarInfo.AchievementInfos.Add(new CharacterAchievementInfo
					{
						AchievementId = achievement,
						IsCompleted = true,
						IsGetReward = true
					});
				}
			}
		}
		characterInfo.m_starCrystalInfo = new CharacterStarCrystalInfo(_1);
		return characterInfo;
	}

	public static CharacterInfo _0024mgb(int _1, int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		if (configDataCharacterInfo == null || configDataCharacterBaseInfo == null)
		{
			return null;
		}
		CharacterInfo characterInfo = new CharacterInfo(configDataCharacterInfo.ID);
		characterInfo.Level = _1;
		characterInfo.Star = 1;
		characterInfo.OugiSkillId = configDataCharacterInfo.DefaultOugiSkillId;
		characterInfo.CurrentSkin = configDataCharacterInfo.CharacterShowId;
		characterInfo.InnerPowerInfo = new CharacterInnerPowerInfo();
		characterInfo.Weapon = new WeaponInfo(_1);
		foreach (KeyValuePair<CharacterEquipType, ConfigDataCharacterEquipInfo> equipType2Info in configDataCharacterBaseInfo.EquipType2Infos)
		{
			characterInfo.EquipInfos.set_Item(equipType2Info.Key, new CharacterEquipInfo(_1, equipType2Info.Key));
		}
		characterInfo.m_divineWeaponInfo = new CharacterDivineWeaponInfo(configDataCharacterBaseInfo.Weapon.DivineWeaponInfo);
		characterInfo.m_divineWeaponInfo.InitData();
		return characterInfo;
	}

	public static CharacterInfo _0024Mgb(int _1, int _1, bool _1 = false)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return null;
		}
		CharacterInfo characterInfo = new CharacterInfo(configDataCharacterInfo.ID);
		characterInfo.Level = _1;
		characterInfo.Star = configDataCharacterInfo.InitStar;
		characterInfo.OugiSkillId = configDataCharacterInfo.DefaultOugiSkillId;
		characterInfo.CurrentSkin = configDataCharacterInfo.CharacterShowId;
		characterInfo.SelectedActiveSkillIds.AddRange(configDataCharacterInfo.InitSkillIdList);
		characterInfo.SelectedPassiveSkillIds.AddRange(configDataCharacterInfo.InitPassiveSkillIdList);
		characterInfo.InnerPowerInfo = new CharacterInnerPowerInfo();
		if (_1)
		{
			characterInfo.InnerPowerInfo._0024Ygb();
		}
		characterInfo.Weapon = new WeaponInfo(_1, _1: true);
		return characterInfo;
	}

	public static CharacterInfo _0024ngb(CharInstanceInfo _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.m_charId);
		if (configDataCharacterInfo == null)
		{
			return null;
		}
		CharacterInfo charInfo = new CharacterInfo(configDataCharacterInfo.ID);
		charInfo.Star = _1.m_star;
		charInfo.Level = _1.m_level;
		charInfo.OugiSkillId = _1.m_ougiSkillId;
		charInfo.BattlePower = _1.m_battlePower;
		charInfo.CurrentKillEffectId = _1.m_currentKillEffectId;
		charInfo.CurrentSkin = _1.m_currentSkin;
		charInfo.CurrentSkillEffectId = _1.m_currentSkillEffectId;
		charInfo.SelectedActiveSkillIds.AddRange(_1.m_selectedSkillIds);
		charInfo.SelectedPassiveSkillIds.AddRange(_1.m_selectedPassiveSkillIds);
		charInfo.ReInforceIds.AddRange(_1.m_reinforceIds);
		foreach (CharacterEquipInstanceInfo equip in _1.m_equips)
		{
			charInfo.EquipInfos.Add(equip.m_equipType, CharacterEquipInfo._0024Pgb(equip));
		}
		charInfo.Weapon = WeaponInfo.BuildFromInstance(_1.m_weapon);
		charInfo.InnerPowerInfo = CharacterInnerPowerInfo._0024Xgb(_1.m_innerPowerInfo);
		charInfo.m_listStarInfo = CharacterListStarInfo._0024Tgb(_1.m_stargazingInfos, _1.m_bigStarStepInfos, _1.m_selectBigStarStepId);
		_1.m_fettersInfos.ForEach((CharacterFetterInfo characterFetterInfo) =>
		{
			charInfo.m_fetterInfos.Add(characterFetterInfo._0024Sgb());
		});
		charInfo.m_starCrystalInfo = CharacterStarCrystalInfo._0024AGb(_1.m_starCrystalInfo);
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(configDataCharacterInfo.ID);
		if (configDataCharacterBaseInfo != null)
		{
			ConfigDataDivineWeaponInfo divineWeaponInfo = configDataCharacterBaseInfo.Weapon.DivineWeaponInfo;
			charInfo.m_divineWeaponInfo = CharacterDivineWeaponInfo.BuildFromInstance(divineWeaponInfo, _1.m_divineWeaponUnitInfo);
		}
		charInfo.GodDemonInfo = CharacterGodDemonRefInfo._0024BGb(_1.GodDemonInfo);
		charInfo.PVPBloodTitleId = _1.PVPBloodTitleId;
		return charInfo;
	}

	public static int _0024Ngb(int _1, int _1)
	{
		if (_1 < 1)
		{
			DebugUtility._0024rdb("star count less than one");
			return 0;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024rdb("cant find character info by id:{0}", _1);
			return 0;
		}
		if (configDataCharacterInfo.StarSkillIdList.Count <= 0)
		{
			return 0;
		}
		if (configDataCharacterInfo.StarSkillIdList.Count < _1)
		{
			return configDataCharacterInfo.StarSkillIdList.get_Item(configDataCharacterInfo.StarSkillIdList.Count - 1);
		}
		return configDataCharacterInfo.StarSkillIdList.get_Item(_1 - 1);
	}

	public CharacterEquipInfo _0024ogb(CharacterEquipType _1)
	{
		if (EquipInfos.ContainsKey(_1))
		{
			return EquipInfos.get_Item(_1);
		}
		return null;
	}
}
