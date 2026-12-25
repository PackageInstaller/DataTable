using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class CharacterInfo
{
	[CompilerGenerated]
	private int _0024vCA;

	[CompilerGenerated]
	private int _0024VCA;

	[CompilerGenerated]
	private int _0024wCA;

	[CompilerGenerated]
	private int _0024WCA;

	[CompilerGenerated]
	private int _0024xCA;

	[CompilerGenerated]
	private int _0024XCA;

	[CompilerGenerated]
	private int _0024yCA;

	[CompilerGenerated]
	private int _0024YCA;

	public HashSet<int> OwnedSkin = new HashSet<int>();

	[CompilerGenerated]
	private int _0024zCA;

	public HashSet<int> OwnedSkillEffect = new HashSet<int>();

	public List<int> SelectedActiveSkillIds = new List<int>();

	public List<int> SelectedPassiveSkillIds = new List<int>();

	public List<int> ReInforceIds = new List<int>();

	public Dictionary<CharacterEquipType, CharacterEquipInfo> EquipInfos = new Dictionary<CharacterEquipType, CharacterEquipInfo>();

	[CompilerGenerated]
	private WeaponInfo _0024ZCA;

	public CharacterInnerPowerInfo InnerPowerInfo = new CharacterInnerPowerInfo();

	public CharacterListStarInfo m_listStarInfo = new CharacterListStarInfo();

	public CharacterDivineWeaponInfo m_divineWeaponInfo = new CharacterDivineWeaponInfo();

	[CompilerGenerated]
	private CharacterGodDemonRefInfo _0024adA;

	[CompilerGenerated]
	private int _0024AdA;

	public List<CharacterFetterInfo> m_fetterInfos = new List<CharacterFetterInfo>();

	public CharacterStarCrystalInfo m_starCrystalInfo = new CharacterStarCrystalInfo();

	[CompilerGenerated]
	private int _0024bdA;

	[CompilerGenerated]
	private int _0024BdA;

	[CompilerGenerated]
	private ConfigDataCharacterInfo _0024cdA;

	[CompilerGenerated]
	private ConfigDataCharacterBaseInfo _0024CdA;

	public int TalentSkillId => _0024TGb(CharId, Star);

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024vCA;
		}
		[CompilerGenerated]
		private set
		{
			_0024vCA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024VCA;
		}
		[CompilerGenerated]
		set
		{
			_0024VCA = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024wCA;
		}
		[CompilerGenerated]
		set
		{
			_0024wCA = value;
		}
	}

	public int Exp
	{
		[CompilerGenerated]
		get
		{
			return _0024WCA;
		}
		[CompilerGenerated]
		set
		{
			_0024WCA = value;
		}
	}

	public int OugiSkillId
	{
		[CompilerGenerated]
		get
		{
			return _0024xCA;
		}
		[CompilerGenerated]
		set
		{
			_0024xCA = value;
		}
	}

	public int BattlePower
	{
		[CompilerGenerated]
		get
		{
			return _0024XCA;
		}
		[CompilerGenerated]
		set
		{
			_0024XCA = value;
		}
	}

	public int CurrentKillEffectId
	{
		[CompilerGenerated]
		get
		{
			return _0024yCA;
		}
		[CompilerGenerated]
		set
		{
			_0024yCA = value;
		}
	}

	public int CurrentSkin
	{
		[CompilerGenerated]
		get
		{
			return _0024YCA;
		}
		[CompilerGenerated]
		set
		{
			_0024YCA = value;
		}
	}

	public int CurrentSkillEffectId
	{
		[CompilerGenerated]
		get
		{
			return _0024zCA;
		}
		[CompilerGenerated]
		set
		{
			_0024zCA = value;
		}
	}

	public WeaponInfo Weapon
	{
		[CompilerGenerated]
		get
		{
			return _0024ZCA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZCA = value;
		}
	}

	public CharacterGodDemonRefInfo GodDemonInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024adA;
		}
		[CompilerGenerated]
		set
		{
			_0024adA = value;
		}
	}

	public int PVPBloodTitleId
	{
		[CompilerGenerated]
		get
		{
			return _0024AdA;
		}
		[CompilerGenerated]
		set
		{
			_0024AdA = value;
		}
	}

	public int TopLevelFixPropGroupIdRT
	{
		[CompilerGenerated]
		get
		{
			return _0024bdA;
		}
		[CompilerGenerated]
		set
		{
			_0024bdA = value;
		}
	}

	public int SouShenCostPropsFixRT
	{
		[CompilerGenerated]
		get
		{
			return _0024BdA;
		}
		[CompilerGenerated]
		set
		{
			_0024BdA = value;
		}
	}

	public ConfigDataCharacterInfo CharacterData
	{
		[CompilerGenerated]
		get
		{
			return _0024cdA;
		}
		[CompilerGenerated]
		set
		{
			_0024cdA = value;
		}
	}

	public ConfigDataCharacterBaseInfo CharBaseConfig
	{
		[CompilerGenerated]
		get
		{
			return _0024CdA;
		}
		[CompilerGenerated]
		set
		{
			_0024CdA = value;
		}
	}

	public CharacterInfo(int p1)
	{
		CharId = p1;
		Level = 1;
		Exp = 0;
		Star = 1;
		OugiSkillId = 0;
		CharacterData = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		CharBaseConfig = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		OwnedSkin.Add(CharacterData.CharacterShowId);
		GodDemonInfo = new CharacterGodDemonRefInfo();
		TopLevelFixPropGroupIdRT = 0;
		SouShenCostPropsFixRT = 0;
		PVPBloodTitleId = 0;
	}

	public void _0024PGb()
	{
		CharacterInfo characterInfo = _0024rGb(CharId);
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

	public bool _0024qGb()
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

	public CharacterInfo _0024QGb()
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
			characterInfo.m_fetterInfos.Add(fetterInfo._0024YGb());
		}
		characterInfo.Weapon = Weapon.Copy();
		characterInfo.BattlePower = BattlePower;
		characterInfo.CurrentKillEffectId = CurrentKillEffectId;
		characterInfo.CurrentSkin = CurrentSkin;
		foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in EquipInfos)
		{
			characterInfo.EquipInfos.set_Item(equipInfo.Key, equipInfo.Value._0024wGb());
		}
		characterInfo.m_listStarInfo = m_listStarInfo._0024zGb();
		foreach (int item in OwnedSkin)
		{
			characterInfo.OwnedSkin.Add(item);
		}
		characterInfo.CurrentSkillEffectId = CurrentSkillEffectId;
		foreach (int item2 in OwnedSkillEffect)
		{
			characterInfo.OwnedSkillEffect.Add(item2);
		}
		characterInfo.InnerPowerInfo = InnerPowerInfo._0024fhb();
		characterInfo.m_divineWeaponInfo = m_divineWeaponInfo.Copy();
		characterInfo.m_starCrystalInfo = m_starCrystalInfo._0024ghb();
		if (GodDemonInfo == null)
		{
			characterInfo.GodDemonInfo = new CharacterGodDemonRefInfo();
		}
		else
		{
			characterInfo.GodDemonInfo = GodDemonInfo._0024ihb();
		}
		characterInfo.TopLevelFixPropGroupIdRT = TopLevelFixPropGroupIdRT;
		characterInfo.SouShenCostPropsFixRT = SouShenCostPropsFixRT;
		characterInfo.PVPBloodTitleId = PVPBloodTitleId;
		return characterInfo;
	}

	public static CharacterInfo _0024rGb(int p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		if (configDataCharacterInfo == null || configDataCharacterBaseInfo == null)
		{
			return null;
		}
		CharacterInfo characterInfo = new CharacterInfo(configDataCharacterInfo.ID);
		characterInfo.Star = configDataCharacterInfo.InitStar;
		characterInfo.OugiSkillId = configDataCharacterInfo.DefaultOugiSkillId;
		characterInfo.CurrentSkin = configDataCharacterInfo.CharacterShowId;
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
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
		characterInfo.Weapon = new WeaponInfo(p1);
		foreach (KeyValuePair<CharacterEquipType, ConfigDataCharacterEquipInfo> equipType2Info in configDataCharacterBaseInfo.EquipType2Infos)
		{
			characterInfo.EquipInfos.set_Item(equipType2Info.Key, new CharacterEquipInfo(p1, equipType2Info.Key));
		}
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(p1);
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
		foreach (int item3 in ConfigDataLoader.Instance.GetCharacterFootprintAchievementListByLevel(p1, 1))
		{
			characterInfo.m_listStarInfo.AchievementInfos.Add(new CharacterAchievementInfo
			{
				AchievementId = item3
			});
		}
		characterInfo.m_divineWeaponInfo = new CharacterDivineWeaponInfo(configDataCharacterBaseInfo.Weapon.DivineWeaponInfo);
		characterInfo.m_divineWeaponInfo.InitData();
		characterInfo.m_starCrystalInfo = new CharacterStarCrystalInfo(p1);
		return characterInfo;
	}

	public static CharacterInfo _0024RGb(int p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		if (configDataCharacterInfo == null || configDataCharacterBaseInfo == null)
		{
			return null;
		}
		CharacterInfo characterInfo = new CharacterInfo(configDataCharacterInfo.ID);
		characterInfo.Level = ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
		characterInfo.Star = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(p1).UpStarCounts.Count + 1;
		characterInfo.OugiSkillId = configDataCharacterInfo.DefaultOugiSkillId;
		characterInfo.CurrentSkin = configDataCharacterInfo.CharacterShowId;
		characterInfo.SelectedActiveSkillIds.AddRange(configDataCharacterInfo.InitSkillIdList);
		characterInfo.SelectedPassiveSkillIds.AddRange(configDataCharacterInfo.InitPassiveSkillIdList);
		characterInfo.InnerPowerInfo = CharacterInnerPowerInfo._0024dhb(p1);
		characterInfo.Weapon = WeaponInfo.BuildMaxed(p1);
		foreach (KeyValuePair<CharacterEquipType, ConfigDataCharacterEquipInfo> equipType2Info in configDataCharacterBaseInfo.EquipType2Infos)
		{
			characterInfo.EquipInfos.set_Item(equipType2Info.Key, CharacterEquipInfo._0024vGb(p1, equipType2Info.Key));
		}
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(p1);
		if (configDataCharacterStargazingInfo != null)
		{
			foreach (int item in configDataCharacterStargazingInfo.StepKey)
			{
				characterInfo.m_listStarInfo.StargazingInfos.Add(CharacterStargazingStepInfo._0024xGb(item));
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
		characterInfo.m_starCrystalInfo = new CharacterStarCrystalInfo(p1);
		return characterInfo;
	}

	public static CharacterInfo _0024sGb(int p1, int p2)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		if (configDataCharacterInfo == null || configDataCharacterBaseInfo == null)
		{
			return null;
		}
		CharacterInfo characterInfo = new CharacterInfo(configDataCharacterInfo.ID);
		characterInfo.Level = p2;
		characterInfo.Star = 1;
		characterInfo.OugiSkillId = configDataCharacterInfo.DefaultOugiSkillId;
		characterInfo.CurrentSkin = configDataCharacterInfo.CharacterShowId;
		characterInfo.InnerPowerInfo = new CharacterInnerPowerInfo();
		characterInfo.Weapon = new WeaponInfo(p1);
		foreach (KeyValuePair<CharacterEquipType, ConfigDataCharacterEquipInfo> equipType2Info in configDataCharacterBaseInfo.EquipType2Infos)
		{
			characterInfo.EquipInfos.set_Item(equipType2Info.Key, new CharacterEquipInfo(p1, equipType2Info.Key));
		}
		characterInfo.m_divineWeaponInfo = new CharacterDivineWeaponInfo(configDataCharacterBaseInfo.Weapon.DivineWeaponInfo);
		characterInfo.m_divineWeaponInfo.InitData();
		return characterInfo;
	}

	public static CharacterInfo _0024SGb(int p1, int p2, bool p3 = false)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo == null)
		{
			return null;
		}
		CharacterInfo characterInfo = new CharacterInfo(configDataCharacterInfo.ID);
		characterInfo.Level = p2;
		characterInfo.Star = configDataCharacterInfo.InitStar;
		characterInfo.OugiSkillId = configDataCharacterInfo.DefaultOugiSkillId;
		characterInfo.CurrentSkin = configDataCharacterInfo.CharacterShowId;
		characterInfo.SelectedActiveSkillIds.AddRange(configDataCharacterInfo.InitSkillIdList);
		characterInfo.SelectedPassiveSkillIds.AddRange(configDataCharacterInfo.InitPassiveSkillIdList);
		characterInfo.InnerPowerInfo = new CharacterInnerPowerInfo();
		if (p3)
		{
			characterInfo.InnerPowerInfo._0024Ehb();
		}
		characterInfo.Weapon = new WeaponInfo(p1, p2: true);
		return characterInfo;
	}

	public static CharacterInfo _0024tGb(CharInstanceInfo p1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.m_charId);
		if (configDataCharacterInfo == null)
		{
			return null;
		}
		CharacterInfo charInfo = new CharacterInfo(configDataCharacterInfo.ID);
		charInfo.Star = p1.m_star;
		charInfo.Level = p1.m_level;
		charInfo.OugiSkillId = p1.m_ougiSkillId;
		charInfo.BattlePower = p1.m_battlePower;
		charInfo.CurrentKillEffectId = p1.m_currentKillEffectId;
		charInfo.CurrentSkin = p1.m_currentSkin;
		charInfo.CurrentSkillEffectId = p1.m_currentSkillEffectId;
		charInfo.SelectedActiveSkillIds.AddRange(p1.m_selectedSkillIds);
		charInfo.SelectedPassiveSkillIds.AddRange(p1.m_selectedPassiveSkillIds);
		charInfo.ReInforceIds.AddRange(p1.m_reinforceIds);
		foreach (CharacterEquipInstanceInfo equip in p1.m_equips)
		{
			charInfo.EquipInfos.Add(equip.m_equipType, CharacterEquipInfo._0024VGb(equip));
		}
		charInfo.Weapon = WeaponInfo.BuildFromInstance(p1.m_weapon);
		charInfo.InnerPowerInfo = CharacterInnerPowerInfo._0024Dhb(p1.m_innerPowerInfo);
		charInfo.m_listStarInfo = CharacterListStarInfo._0024ZGb(p1.m_stargazingInfos, p1.m_bigStarStepInfos, p1.m_selectBigStarStepId);
		p1.m_fettersInfos.ForEach((CharacterFetterInfo characterFetterInfo) =>
		{
			charInfo.m_fetterInfos.Add(characterFetterInfo._0024YGb());
		});
		charInfo.m_starCrystalInfo = CharacterStarCrystalInfo._0024Ghb(p1.m_starCrystalInfo);
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(configDataCharacterInfo.ID);
		if (configDataCharacterBaseInfo != null)
		{
			ConfigDataDivineWeaponInfo divineWeaponInfo = configDataCharacterBaseInfo.Weapon.DivineWeaponInfo;
			charInfo.m_divineWeaponInfo = CharacterDivineWeaponInfo.BuildFromInstance(divineWeaponInfo, p1.m_divineWeaponUnitInfo);
		}
		charInfo.GodDemonInfo = CharacterGodDemonRefInfo._0024Hhb(p1.GodDemonInfo);
		charInfo.PVPBloodTitleId = p1.PVPBloodTitleId;
		return charInfo;
	}

	public static int _0024TGb(int p1, int p2)
	{
		if (p2 < 1)
		{
			DebugUtility._0024WDb("star count less than one");
			return 0;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo == null)
		{
			DebugUtility._0024WDb("cant find character info by id:{0}", p1);
			return 0;
		}
		if (configDataCharacterInfo.StarSkillIdList.Count <= 0)
		{
			return 0;
		}
		if (configDataCharacterInfo.StarSkillIdList.Count < p2)
		{
			return configDataCharacterInfo.StarSkillIdList.get_Item(configDataCharacterInfo.StarSkillIdList.Count - 1);
		}
		return configDataCharacterInfo.StarSkillIdList.get_Item(p2 - 1);
	}

	public CharacterEquipInfo _0024uGb(CharacterEquipType p1)
	{
		if (EquipInfos.ContainsKey(p1))
		{
			return EquipInfos.get_Item(p1);
		}
		return null;
	}
}
