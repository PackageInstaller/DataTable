using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CharDivineWeaponSimpleInfo
{
	[CompilerGenerated]
	private int _0024NcA;

	[CompilerGenerated]
	private int _0024ocA;

	public List<int> UnitIdsForUnlockStarCrystalSlot = new List<int>();

	public int SkillUnitId
	{
		[CompilerGenerated]
		get
		{
			return _0024NcA;
		}
		[CompilerGenerated]
		set
		{
			_0024NcA = value;
		}
	}

	public int SkillUnitLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024ocA;
		}
		[CompilerGenerated]
		set
		{
			_0024ocA = value;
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
