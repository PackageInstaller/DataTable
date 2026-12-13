using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterFastUpgradeInfo
{
	[CompilerGenerated]
	private int _0024TcA;

	[CompilerGenerated]
	private int _0024ucA;

	[CompilerGenerated]
	private int _0024UcA;

	[CompilerGenerated]
	private int _0024vcA;

	[CompilerGenerated]
	private CharFastUpgradeLevelUnitInfo _0024VcA;

	[CompilerGenerated]
	private CharFastUpgradeMainInnerUnitInfo _0024wcA;

	[CompilerGenerated]
	private CharFastUpgradeWeaponUnitInfo _0024WcA;

	[CompilerGenerated]
	private CharFastUpgradeWeaponGradeUnitInfo _0024xcA;

	[CompilerGenerated]
	private CharFastUpgradeEquipSectionUnitInfo _0024XcA;

	[CompilerGenerated]
	private CharFastUpgradeStargazingUnitInfo _0024ycA;

	[CompilerGenerated]
	private CharFastUpgradeDivineWeaponUnitInfo _0024YcA;

	[CompilerGenerated]
	private CharFastUpgradeInnerForceRefineUnitInfo _0024zcA;

	private List<CharFastUpgradeUnitBaseInfo> _0024ZcA = new List<CharFastUpgradeUnitBaseInfo>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024TcA;
		}
		[CompilerGenerated]
		set
		{
			_0024TcA = value;
		}
	}

	public int LevelGroup
	{
		[CompilerGenerated]
		get
		{
			return _0024ucA;
		}
		[CompilerGenerated]
		set
		{
			_0024ucA = value;
		}
	}

	public int CurLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024UcA;
		}
		[CompilerGenerated]
		set
		{
			_0024UcA = value;
		}
	}

	public int TargetLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024vcA;
		}
		[CompilerGenerated]
		set
		{
			_0024vcA = value;
		}
	}

	public CharFastUpgradeLevelUnitInfo LevelUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024VcA;
		}
		[CompilerGenerated]
		private set
		{
			_0024VcA = value;
		}
	}

	public CharFastUpgradeMainInnerUnitInfo MainInnerUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024wcA;
		}
		[CompilerGenerated]
		private set
		{
			_0024wcA = value;
		}
	}

	public CharFastUpgradeWeaponUnitInfo WeaponUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024WcA;
		}
		[CompilerGenerated]
		private set
		{
			_0024WcA = value;
		}
	}

	public CharFastUpgradeWeaponGradeUnitInfo WeaponGradeUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024xcA;
		}
		[CompilerGenerated]
		private set
		{
			_0024xcA = value;
		}
	}

	public CharFastUpgradeEquipSectionUnitInfo EquipSectionUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024XcA;
		}
		[CompilerGenerated]
		private set
		{
			_0024XcA = value;
		}
	}

	public CharFastUpgradeStargazingUnitInfo StargazingUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ycA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ycA = value;
		}
	}

	public CharFastUpgradeDivineWeaponUnitInfo DivineWeaponUnitInfo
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

	public CharFastUpgradeInnerForceRefineUnitInfo InnerForceRefineUnitInfo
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

	public ConfigDataCharacterFastUpgradeInfo CurLevelConf => ConfigDataLoader.Instance.GetConfigDataCharacterFastUpgradeInfo(CurLevel);

	public ConfigDataCharacterFastUpgradeInfo TargetLevelConf => ConfigDataLoader.Instance.GetConfigDataCharacterFastUpgradeInfo(TargetLevel);

	public static CharacterFastUpgradeInfo _0024Egb(int _1, int _1, int _1, int _1)
	{
		CharacterFastUpgradeInfo characterFastUpgradeInfo = new CharacterFastUpgradeInfo
		{
			CharId = _1,
			LevelGroup = _1,
			CurLevel = _1,
			TargetLevel = _1
		};
		characterFastUpgradeInfo.LevelUnitInfo = new CharFastUpgradeLevelUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024ZcA.Add(characterFastUpgradeInfo.LevelUnitInfo);
		characterFastUpgradeInfo.MainInnerUnitInfo = new CharFastUpgradeMainInnerUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024ZcA.Add(characterFastUpgradeInfo.MainInnerUnitInfo);
		characterFastUpgradeInfo.WeaponUnitInfo = new CharFastUpgradeWeaponUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024ZcA.Add(characterFastUpgradeInfo.WeaponUnitInfo);
		characterFastUpgradeInfo.WeaponGradeUnitInfo = new CharFastUpgradeWeaponGradeUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024ZcA.Add(characterFastUpgradeInfo.WeaponGradeUnitInfo);
		characterFastUpgradeInfo.EquipSectionUnitInfo = new CharFastUpgradeEquipSectionUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024ZcA.Add(characterFastUpgradeInfo.EquipSectionUnitInfo);
		characterFastUpgradeInfo.StargazingUnitInfo = new CharFastUpgradeStargazingUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024ZcA.Add(characterFastUpgradeInfo.StargazingUnitInfo);
		characterFastUpgradeInfo.DivineWeaponUnitInfo = new CharFastUpgradeDivineWeaponUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024ZcA.Add(characterFastUpgradeInfo.DivineWeaponUnitInfo);
		characterFastUpgradeInfo.InnerForceRefineUnitInfo = new CharFastUpgradeInnerForceRefineUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024ZcA.Add(characterFastUpgradeInfo.InnerForceRefineUnitInfo);
		return characterFastUpgradeInfo;
	}

	public bool _0024fgb()
	{
		foreach (CharFastUpgradeUnitBaseInfo item in _0024ZcA)
		{
			if (item._0024OCd())
			{
				return true;
			}
		}
		return false;
	}

	public Dictionary<int, int> _0024Fgb()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (CharFastUpgradeUnitBaseInfo item in _0024ZcA)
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
