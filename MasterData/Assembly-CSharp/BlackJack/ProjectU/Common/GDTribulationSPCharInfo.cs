using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationSPCharInfo
{
	[CompilerGenerated]
	private readonly int _0024LgA;

	[CompilerGenerated]
	private int _0024mgA;

	[CompilerGenerated]
	private readonly List<int> _0024MgA;

	[CompilerGenerated]
	private readonly List<int> _0024ngA;

	[CompilerGenerated]
	private int _0024NgA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024LgA;
		}
	}

	public int UpInnerCosts
	{
		[CompilerGenerated]
		get
		{
			return _0024mgA;
		}
		[CompilerGenerated]
		set
		{
			_0024mgA = value;
		}
	}

	public List<int> Study3CActiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024MgA;
		}
	}

	public List<int> Study3CPassiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024ngA;
		}
	}

	public int TreasureIdEquiped
	{
		[CompilerGenerated]
		get
		{
			return _0024NgA;
		}
		[CompilerGenerated]
		set
		{
			_0024NgA = value;
		}
	}

	public GDTribulationSPCharInfo(int _1)
	{
		_0024LgA = _1;
		UpInnerCosts = 0;
		_0024MgA = new List<int>();
		_0024ngA = new List<int>();
		TreasureIdEquiped = 0;
	}

	public void _0024bIb()
	{
		UpInnerCosts = 0;
		Study3CActiveSkillIds.Clear();
		Study3CPassiveSkillIds.Clear();
		TreasureIdEquiped = 0;
	}
}
