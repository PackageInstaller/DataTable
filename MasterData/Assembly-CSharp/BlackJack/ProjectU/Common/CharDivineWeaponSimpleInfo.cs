using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharDivineWeaponSimpleInfo
{
	[CompilerGenerated]
	private int _0024QcA;

	[CompilerGenerated]
	private int _0024rcA;

	public List<int> UnitIdsForUnlockStarCrystalSlot = new List<int>();

	public int SkillUnitId
	{
		[CompilerGenerated]
		get
		{
			return _0024QcA;
		}
		[CompilerGenerated]
		set
		{
			_0024QcA = value;
		}
	}

	public int SkillUnitLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024rcA;
		}
		[CompilerGenerated]
		set
		{
			_0024rcA = value;
		}
	}

	public CharDivineWeaponSimpleInfo()
	{
	}

	public CharDivineWeaponSimpleInfo(int _1, int _1)
	{
		SkillUnitId = _1;
		SkillUnitLevel = _1;
	}
}
