using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterFastUpgradeInfo
{
	[CompilerGenerated]
	private int _0024WcA;

	[CompilerGenerated]
	private int _0024xcA;

	[CompilerGenerated]
	private int _0024XcA;

	[CompilerGenerated]
	private int _0024ycA;

	[CompilerGenerated]
	private CharFastUpgradeLevelUnitInfo _0024YcA;

	[CompilerGenerated]
	private CharFastUpgradeMainInnerUnitInfo _0024zcA;

	[CompilerGenerated]
	private CharFastUpgradeWeaponUnitInfo _0024ZcA;

	[CompilerGenerated]
	private CharFastUpgradeWeaponGradeUnitInfo _0024aCA;

	[CompilerGenerated]
	private CharFastUpgradeEquipSectionUnitInfo _0024ACA;

	[CompilerGenerated]
	private CharFastUpgradeStargazingUnitInfo _0024bCA;

	[CompilerGenerated]
	private CharFastUpgradeDivineWeaponUnitInfo _0024BCA;

	[CompilerGenerated]
	private CharFastUpgradeInnerForceRefineUnitInfo _0024cCA;

	private List<CharFastUpgradeUnitBaseInfo> _0024CCA = new List<CharFastUpgradeUnitBaseInfo>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024WcA;
		}
		[CompilerGenerated]
		set
		{
			_0024WcA = value;
		}
	}

	public int LevelGroup
	{
		[CompilerGenerated]
		get
		{
			return _0024xcA;
		}
		[CompilerGenerated]
		set
		{
			_0024xcA = value;
		}
	}

	public int CurLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024XcA;
		}
		[CompilerGenerated]
		set
		{
			_0024XcA = value;
		}
	}

	public int TargetLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024ycA;
		}
		[CompilerGenerated]
		set
		{
			_0024ycA = value;
		}
	}

	public CharFastUpgradeLevelUnitInfo LevelUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024YcA;
		}
		[CompilerGenerated]
		private set
		{
			_0024YcA = value;
		}
	}

	public CharFastUpgradeMainInnerUnitInfo MainInnerUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024zcA;
		}
		[CompilerGenerated]
		private set
		{
			_0024zcA = value;
		}
	}

	public CharFastUpgradeWeaponUnitInfo WeaponUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ZcA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ZcA = value;
		}
	}

	public CharFastUpgradeWeaponGradeUnitInfo WeaponGradeUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024aCA;
		}
		[CompilerGenerated]
		private set
		{
			_0024aCA = value;
		}
	}

	public CharFastUpgradeEquipSectionUnitInfo EquipSectionUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ACA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ACA = value;
		}
	}

	public CharFastUpgradeStargazingUnitInfo StargazingUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024bCA;
		}
		[CompilerGenerated]
		private set
		{
			_0024bCA = value;
		}
	}

	public CharFastUpgradeDivineWeaponUnitInfo DivineWeaponUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024BCA;
		}
		[CompilerGenerated]
		private set
		{
			_0024BCA = value;
		}
	}

	public CharFastUpgradeInnerForceRefineUnitInfo InnerForceRefineUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024cCA;
		}
		[CompilerGenerated]
		private set
		{
			_0024cCA = value;
		}
	}

	public ConfigDataCharacterFastUpgradeInfo CurLevelConf => ConfigDataLoader.Instance.GetConfigDataCharacterFastUpgradeInfo(CurLevel);

	public ConfigDataCharacterFastUpgradeInfo TargetLevelConf => ConfigDataLoader.Instance.GetConfigDataCharacterFastUpgradeInfo(TargetLevel);

	public static CharacterFastUpgradeInfo _0024hgb(int _1, int _1, int _1, int _1)
	{
		CharacterFastUpgradeInfo characterFastUpgradeInfo = new CharacterFastUpgradeInfo
		{
			CharId = _1,
			LevelGroup = _1,
			CurLevel = _1,
			TargetLevel = _1
		};
		characterFastUpgradeInfo.LevelUnitInfo = new CharFastUpgradeLevelUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024CCA.Add(characterFastUpgradeInfo.LevelUnitInfo);
		characterFastUpgradeInfo.MainInnerUnitInfo = new CharFastUpgradeMainInnerUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024CCA.Add(characterFastUpgradeInfo.MainInnerUnitInfo);
		characterFastUpgradeInfo.WeaponUnitInfo = new CharFastUpgradeWeaponUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024CCA.Add(characterFastUpgradeInfo.WeaponUnitInfo);
		characterFastUpgradeInfo.WeaponGradeUnitInfo = new CharFastUpgradeWeaponGradeUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024CCA.Add(characterFastUpgradeInfo.WeaponGradeUnitInfo);
		characterFastUpgradeInfo.EquipSectionUnitInfo = new CharFastUpgradeEquipSectionUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024CCA.Add(characterFastUpgradeInfo.EquipSectionUnitInfo);
		characterFastUpgradeInfo.StargazingUnitInfo = new CharFastUpgradeStargazingUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024CCA.Add(characterFastUpgradeInfo.StargazingUnitInfo);
		characterFastUpgradeInfo.DivineWeaponUnitInfo = new CharFastUpgradeDivineWeaponUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024CCA.Add(characterFastUpgradeInfo.DivineWeaponUnitInfo);
		characterFastUpgradeInfo.InnerForceRefineUnitInfo = new CharFastUpgradeInnerForceRefineUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024CCA.Add(characterFastUpgradeInfo.InnerForceRefineUnitInfo);
		return characterFastUpgradeInfo;
	}

	public bool _0024Hgb()
	{
		foreach (CharFastUpgradeUnitBaseInfo item in _0024CCA)
		{
			if (item._0024Qhd())
			{
				return true;
			}
		}
		return false;
	}

	public Dictionary<int, int> _0024igb()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (CharFastUpgradeUnitBaseInfo item in _0024CCA)
		{
			foreach (KeyValuePair<int, int> needNormalMat in item.NeedNormalMats)
			{
				int value = 0;
				dictionary.TryGetValue(needNormalMat.Key, out value);
				value += needNormalMat.Value;
				dictionary.set_Item(needNormalMat.Key, value);
			}
		}
		return dictionary;
	}
}
