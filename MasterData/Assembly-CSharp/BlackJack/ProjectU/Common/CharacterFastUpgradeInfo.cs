using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterFastUpgradeInfo
{
	[CompilerGenerated]
	private int _0024OCA;

	[CompilerGenerated]
	private int _0024pCA;

	[CompilerGenerated]
	private int _0024PCA;

	[CompilerGenerated]
	private int _0024qCA;

	[CompilerGenerated]
	private CharFastUpgradeLevelUnitInfo _0024QCA;

	[CompilerGenerated]
	private CharFastUpgradeMainInnerUnitInfo _0024rCA;

	[CompilerGenerated]
	private CharFastUpgradeWeaponUnitInfo _0024RCA;

	[CompilerGenerated]
	private CharFastUpgradeWeaponGradeUnitInfo _0024sCA;

	[CompilerGenerated]
	private CharFastUpgradeEquipSectionUnitInfo _0024SCA;

	[CompilerGenerated]
	private CharFastUpgradeStargazingUnitInfo _0024tCA;

	[CompilerGenerated]
	private CharFastUpgradeDivineWeaponUnitInfo _0024TCA;

	[CompilerGenerated]
	private CharFastUpgradeInnerForceRefineUnitInfo _0024uCA;

	private List<CharFastUpgradeUnitBaseInfo> _0024UCA = new List<CharFastUpgradeUnitBaseInfo>();

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024OCA;
		}
		[CompilerGenerated]
		set
		{
			_0024OCA = value;
		}
	}

	public int LevelGroup
	{
		[CompilerGenerated]
		get
		{
			return _0024pCA;
		}
		[CompilerGenerated]
		set
		{
			_0024pCA = value;
		}
	}

	public int CurLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024PCA;
		}
		[CompilerGenerated]
		set
		{
			_0024PCA = value;
		}
	}

	public int TargetLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024qCA;
		}
		[CompilerGenerated]
		set
		{
			_0024qCA = value;
		}
	}

	public CharFastUpgradeLevelUnitInfo LevelUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024QCA;
		}
		[CompilerGenerated]
		private set
		{
			_0024QCA = value;
		}
	}

	public CharFastUpgradeMainInnerUnitInfo MainInnerUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024rCA;
		}
		[CompilerGenerated]
		private set
		{
			_0024rCA = value;
		}
	}

	public CharFastUpgradeWeaponUnitInfo WeaponUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024RCA;
		}
		[CompilerGenerated]
		private set
		{
			_0024RCA = value;
		}
	}

	public CharFastUpgradeWeaponGradeUnitInfo WeaponGradeUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024sCA;
		}
		[CompilerGenerated]
		private set
		{
			_0024sCA = value;
		}
	}

	public CharFastUpgradeEquipSectionUnitInfo EquipSectionUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024SCA;
		}
		[CompilerGenerated]
		private set
		{
			_0024SCA = value;
		}
	}

	public CharFastUpgradeStargazingUnitInfo StargazingUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024tCA;
		}
		[CompilerGenerated]
		private set
		{
			_0024tCA = value;
		}
	}

	public CharFastUpgradeDivineWeaponUnitInfo DivineWeaponUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024TCA;
		}
		[CompilerGenerated]
		private set
		{
			_0024TCA = value;
		}
	}

	public CharFastUpgradeInnerForceRefineUnitInfo InnerForceRefineUnitInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024uCA;
		}
		[CompilerGenerated]
		private set
		{
			_0024uCA = value;
		}
	}

	public ConfigDataCharacterFastUpgradeInfo CurLevelConf => ConfigDataLoader.Instance.GetConfigDataCharacterFastUpgradeInfo(CurLevel);

	public ConfigDataCharacterFastUpgradeInfo TargetLevelConf => ConfigDataLoader.Instance.GetConfigDataCharacterFastUpgradeInfo(TargetLevel);

	public static CharacterFastUpgradeInfo _0024nGb(int p1, int p2, int p3, int p4)
	{
		CharacterFastUpgradeInfo characterFastUpgradeInfo = new CharacterFastUpgradeInfo
		{
			CharId = p1,
			LevelGroup = p4,
			CurLevel = p2,
			TargetLevel = p3
		};
		characterFastUpgradeInfo.LevelUnitInfo = new CharFastUpgradeLevelUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024UCA.Add(characterFastUpgradeInfo.LevelUnitInfo);
		characterFastUpgradeInfo.MainInnerUnitInfo = new CharFastUpgradeMainInnerUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024UCA.Add(characterFastUpgradeInfo.MainInnerUnitInfo);
		characterFastUpgradeInfo.WeaponUnitInfo = new CharFastUpgradeWeaponUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024UCA.Add(characterFastUpgradeInfo.WeaponUnitInfo);
		characterFastUpgradeInfo.WeaponGradeUnitInfo = new CharFastUpgradeWeaponGradeUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024UCA.Add(characterFastUpgradeInfo.WeaponGradeUnitInfo);
		characterFastUpgradeInfo.EquipSectionUnitInfo = new CharFastUpgradeEquipSectionUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024UCA.Add(characterFastUpgradeInfo.EquipSectionUnitInfo);
		characterFastUpgradeInfo.StargazingUnitInfo = new CharFastUpgradeStargazingUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024UCA.Add(characterFastUpgradeInfo.StargazingUnitInfo);
		characterFastUpgradeInfo.DivineWeaponUnitInfo = new CharFastUpgradeDivineWeaponUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024UCA.Add(characterFastUpgradeInfo.DivineWeaponUnitInfo);
		characterFastUpgradeInfo.InnerForceRefineUnitInfo = new CharFastUpgradeInnerForceRefineUnitInfo(characterFastUpgradeInfo);
		characterFastUpgradeInfo._0024UCA.Add(characterFastUpgradeInfo.InnerForceRefineUnitInfo);
		return characterFastUpgradeInfo;
	}

	public bool _0024NGb()
	{
		foreach (CharFastUpgradeUnitBaseInfo item in _0024UCA)
		{
			if (item._0024Sid())
			{
				return true;
			}
		}
		return false;
	}

	public Dictionary<int, int> _0024oGb()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (CharFastUpgradeUnitBaseInfo item in _0024UCA)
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
