using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectCustomizedActorInfo
{
	[CompilerGenerated]
	private int _0024rOA;

	[CompilerGenerated]
	private int _0024ROA;

	[CompilerGenerated]
	private int _0024sOA;

	[CompilerGenerated]
	private int _0024SOA;

	[CompilerGenerated]
	private int _0024tOA;

	[CompilerGenerated]
	private int _0024TOA;

	[CompilerGenerated]
	private int _0024uOA;

	[CompilerGenerated]
	private int _0024UOA;

	[CompilerGenerated]
	private int _0024vOA;

	private Dictionary<DivineWeaponEnhanceGroupType, int> _0024VOA = new Dictionary<DivineWeaponEnhanceGroupType, int>(EqualityComparer.s_divineWeaponEnhanceGroupTypeComparer);

	private int[] _0024wOA = new int[6];

	private Dictionary<PropertiesId, int> _0024WOA = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	private List<int> _0024xOA = new List<int>();

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024rOA;
		}
		[CompilerGenerated]
		set
		{
			_0024rOA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024ROA;
		}
		[CompilerGenerated]
		set
		{
			_0024ROA = value;
		}
	}

	public int WeaponLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024sOA;
		}
		[CompilerGenerated]
		set
		{
			_0024sOA = value;
		}
	}

	public int WeaponGradeLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024SOA;
		}
		[CompilerGenerated]
		set
		{
			_0024SOA = value;
		}
	}

	public int EquipSectionLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024tOA;
		}
		[CompilerGenerated]
		set
		{
			_0024tOA = value;
		}
	}

	public int StargazingLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024TOA;
		}
		[CompilerGenerated]
		set
		{
			_0024TOA = value;
		}
	}

	public int InnerMainLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024uOA;
		}
		[CompilerGenerated]
		set
		{
			_0024uOA = value;
		}
	}

	public int InnerForcePoint
	{
		[CompilerGenerated]
		get
		{
			return _0024UOA;
		}
		[CompilerGenerated]
		set
		{
			_0024UOA = value;
		}
	}

	public int DivineWeaponLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024vOA;
		}
		[CompilerGenerated]
		set
		{
			_0024vOA = value;
		}
	}

	public Dictionary<DivineWeaponEnhanceGroupType, int> DivineWeapon => _0024VOA;

	public int[] StarCrystal => _0024wOA;

	public Dictionary<PropertiesId, int> InnerForceRefined => _0024WOA;

	public List<int> InnerArcaneSkills => _0024xOA;

	public static SBSectCustomizedActorInfo _0024Blb()
	{
		SBSectCustomizedActorInfo sBSectCustomizedActorInfo = new SBSectCustomizedActorInfo();
		sBSectCustomizedActorInfo.Level = 66;
		sBSectCustomizedActorInfo.Star = 4;
		sBSectCustomizedActorInfo.WeaponLevel = 70;
		sBSectCustomizedActorInfo.WeaponGradeLevel = 4;
		sBSectCustomizedActorInfo.EquipSectionLevel = 15;
		sBSectCustomizedActorInfo.StargazingLevel = 50;
		sBSectCustomizedActorInfo.InnerMainLevel = 10;
		sBSectCustomizedActorInfo.InnerForcePoint = 5;
		sBSectCustomizedActorInfo.DivineWeaponLevel = 1;
		sBSectCustomizedActorInfo.DivineWeapon.set_Item(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Attack, 3);
		sBSectCustomizedActorInfo.DivineWeapon.set_Item(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Defense, 4);
		sBSectCustomizedActorInfo.DivineWeapon.set_Item(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_HP, 5);
		sBSectCustomizedActorInfo.StarCrystal[0] = 0;
		sBSectCustomizedActorInfo.StarCrystal[1] = 5;
		sBSectCustomizedActorInfo.StarCrystal[2] = 7;
		sBSectCustomizedActorInfo.StarCrystal[3] = 12;
		sBSectCustomizedActorInfo.StarCrystal[4] = 13;
		sBSectCustomizedActorInfo.StarCrystal[5] = 4;
		sBSectCustomizedActorInfo.InnerForceRefined.set_Item(PropertiesId.PropertiesId_HpAdditional_S, 30);
		sBSectCustomizedActorInfo.InnerForceRefined.set_Item(PropertiesId.PropertiesId_PhysicDefendAdditional_S, 30);
		sBSectCustomizedActorInfo.InnerForceRefined.set_Item(PropertiesId.PropertiesId_MagicDefendAdditional_S, 30);
		sBSectCustomizedActorInfo.InnerForceRefined.set_Item(PropertiesId.PropertiesId_SpiritAdditional_S, 30);
		sBSectCustomizedActorInfo.InnerArcaneSkills.Add(1);
		sBSectCustomizedActorInfo.InnerArcaneSkills.Add(2);
		sBSectCustomizedActorInfo.InnerArcaneSkills.Add(1);
		return sBSectCustomizedActorInfo;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is SBSectCustomizedActorInfo sBSectCustomizedActorInfo))
		{
			return false;
		}
		if (Level != sBSectCustomizedActorInfo.Level || Star != sBSectCustomizedActorInfo.Star || WeaponLevel != sBSectCustomizedActorInfo.WeaponLevel || WeaponGradeLevel != sBSectCustomizedActorInfo.WeaponGradeLevel || EquipSectionLevel != sBSectCustomizedActorInfo.EquipSectionLevel || StargazingLevel != sBSectCustomizedActorInfo.StargazingLevel || InnerMainLevel != sBSectCustomizedActorInfo.InnerMainLevel || InnerForcePoint != sBSectCustomizedActorInfo.InnerForcePoint)
		{
			return false;
		}
		if (DivineWeaponLevel != sBSectCustomizedActorInfo.DivineWeaponLevel || DivineWeapon.Count != sBSectCustomizedActorInfo.DivineWeapon.Count || StarCrystal.Length != sBSectCustomizedActorInfo.StarCrystal.Length)
		{
			return false;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, int> item in DivineWeapon)
		{
			if (!sBSectCustomizedActorInfo.DivineWeapon.TryGetValue(item.Key, out var value))
			{
				return false;
			}
			if (value != item.Value)
			{
				return false;
			}
		}
		for (int i = 0; i < StarCrystal.Length; i++)
		{
			if (StarCrystal[i] != sBSectCustomizedActorInfo.StarCrystal[i])
			{
				return false;
			}
		}
		if (InnerForceRefined.Count != sBSectCustomizedActorInfo.InnerForceRefined.Count || InnerArcaneSkills.Count != sBSectCustomizedActorInfo.InnerArcaneSkills.Count)
		{
			return false;
		}
		foreach (KeyValuePair<PropertiesId, int> item2 in InnerForceRefined)
		{
			if (!sBSectCustomizedActorInfo.InnerForceRefined.TryGetValue(item2.Key, out var value2))
			{
				return false;
			}
			if (value2 != item2.Value)
			{
				return false;
			}
		}
		for (int j = 0; j < InnerArcaneSkills.Count; j++)
		{
			if (InnerArcaneSkills.get_Item(j) != sBSectCustomizedActorInfo.InnerArcaneSkills.get_Item(j))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024clb()
	{
		return DivineWeaponLevel > 0;
	}

	public bool _0024Clb()
	{
		return _0024WOA.Count > 0;
	}

	public bool _0024dlb()
	{
		return _0024xOA.Count > 0;
	}

	public bool _0024Dlb()
	{
		for (int i = 0; i < _0024wOA.Length; i++)
		{
			if (_0024wOA[i] > 0)
			{
				return true;
			}
		}
		return false;
	}

	public int _0024elb()
	{
		int num = 0;
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, int> item in DivineWeapon)
		{
			if (item.Key != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
			{
				num += item.Value;
			}
		}
		return num * 100 / 18;
	}

	public int _0024Elb()
	{
		int num = 0;
		foreach (int value in InnerForceRefined.Values)
		{
			num += value;
		}
		if (InnerForceRefined.Count != 0)
		{
			return num / InnerForceRefined.Count;
		}
		return 0;
	}

	public int _0024flb()
	{
		if (InnerArcaneSkills.Count != 0)
		{
			return InnerArcaneSkills.get_Item(0);
		}
		return 0;
	}
}
