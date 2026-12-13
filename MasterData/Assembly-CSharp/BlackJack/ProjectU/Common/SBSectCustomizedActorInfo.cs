using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SBSectCustomizedActorInfo
{
	[CompilerGenerated]
	private int _0024BPA;

	[CompilerGenerated]
	private int _0024cPA;

	[CompilerGenerated]
	private int _0024CPA;

	[CompilerGenerated]
	private int _0024dPA;

	[CompilerGenerated]
	private int _0024DPA;

	[CompilerGenerated]
	private int _0024ePA;

	[CompilerGenerated]
	private int _0024EPA;

	[CompilerGenerated]
	private int _0024fPA;

	[CompilerGenerated]
	private int _0024FPA;

	private Dictionary<DivineWeaponEnhanceGroupType, int> _0024gPA = new Dictionary<DivineWeaponEnhanceGroupType, int>(EqualityComparer.s_divineWeaponEnhanceGroupTypeComparer);

	private int[] _0024GPA = new int[6];

	private Dictionary<PropertiesId, int> _0024hPA = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	private List<int> _0024HPA = new List<int>();

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024BPA;
		}
		[CompilerGenerated]
		set
		{
			_0024BPA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024cPA;
		}
		[CompilerGenerated]
		set
		{
			_0024cPA = value;
		}
	}

	public int WeaponLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024CPA;
		}
		[CompilerGenerated]
		set
		{
			_0024CPA = value;
		}
	}

	public int WeaponGradeLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024dPA;
		}
		[CompilerGenerated]
		set
		{
			_0024dPA = value;
		}
	}

	public int EquipSectionLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024DPA;
		}
		[CompilerGenerated]
		set
		{
			_0024DPA = value;
		}
	}

	public int StargazingLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024ePA;
		}
		[CompilerGenerated]
		set
		{
			_0024ePA = value;
		}
	}

	public int InnerMainLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024EPA;
		}
		[CompilerGenerated]
		set
		{
			_0024EPA = value;
		}
	}

	public int InnerForcePoint
	{
		[CompilerGenerated]
		get
		{
			return _0024fPA;
		}
		[CompilerGenerated]
		set
		{
			_0024fPA = value;
		}
	}

	public int DivineWeaponLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024FPA;
		}
		[CompilerGenerated]
		set
		{
			_0024FPA = value;
		}
	}

	public Dictionary<DivineWeaponEnhanceGroupType, int> DivineWeapon => _0024gPA;

	public int[] StarCrystal => _0024GPA;

	public Dictionary<PropertiesId, int> InnerForceRefined => _0024hPA;

	public List<int> InnerArcaneSkills => _0024HPA;

	public static SBSectCustomizedActorInfo _0024flb()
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

	public bool _0024Flb()
	{
		return DivineWeaponLevel > 0;
	}

	public bool _0024glb()
	{
		return _0024hPA.Count > 0;
	}

	public bool _0024Glb()
	{
		return _0024HPA.Count > 0;
	}

	public bool _0024hlb()
	{
		for (int i = 0; i < _0024GPA.Length; i++)
		{
			if (_0024GPA[i] > 0)
			{
				return true;
			}
		}
		return false;
	}

	public int _0024Hlb()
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

	public int _0024ilb()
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

	public int _0024Ilb()
	{
		if (InnerArcaneSkills.Count != 0)
		{
			return InnerArcaneSkills.get_Item(0);
		}
		return 0;
	}
}
