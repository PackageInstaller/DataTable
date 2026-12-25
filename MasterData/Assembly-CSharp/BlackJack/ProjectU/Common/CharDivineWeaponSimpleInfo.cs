using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharDivineWeaponSimpleInfo
{
	[CompilerGenerated]
	private int _0024ICA;

	[CompilerGenerated]
	private int _0024jCA;

	public List<int> UnitIdsForUnlockStarCrystalSlot = new List<int>();

	public int SkillUnitId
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

	public int SkillUnitLevel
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

	public CharDivineWeaponSimpleInfo()
	{
	}

	public CharDivineWeaponSimpleInfo(int p1, int p2)
	{
		SkillUnitId = p1;
		SkillUnitLevel = p2;
	}
}
