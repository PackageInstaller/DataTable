using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationSPCharInfo
{
	[CompilerGenerated]
	private readonly int _0024IgA;

	[CompilerGenerated]
	private int _0024jgA;

	[CompilerGenerated]
	private readonly List<int> _0024JgA;

	[CompilerGenerated]
	private readonly List<int> _0024kgA;

	[CompilerGenerated]
	private int _0024KgA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024IgA;
		}
	}

	public int UpInnerCosts
	{
		[CompilerGenerated]
		get
		{
			return _0024jgA;
		}
		[CompilerGenerated]
		set
		{
			_0024jgA = value;
		}
	}

	public List<int> Study3CActiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024JgA;
		}
	}

	public List<int> Study3CPassiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024kgA;
		}
	}

	public int TreasureIdEquiped
	{
		[CompilerGenerated]
		get
		{
			return _0024KgA;
		}
		[CompilerGenerated]
		set
		{
			_0024KgA = value;
		}
	}

	public GDTribulationSPCharInfo(int _1)
	{
		_0024IgA = _1;
		UpInnerCosts = 0;
		_0024JgA = new List<int>();
		_0024kgA = new List<int>();
		TreasureIdEquiped = 0;
	}

	public void _0024Yib()
	{
		UpInnerCosts = 0;
		Study3CActiveSkillIds.Clear();
		Study3CPassiveSkillIds.Clear();
		TreasureIdEquiped = 0;
	}
}
