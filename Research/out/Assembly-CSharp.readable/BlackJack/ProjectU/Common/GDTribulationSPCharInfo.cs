using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GDTribulationSPCharInfo
{
	[CompilerGenerated]
	private readonly int _0024DGA;

	[CompilerGenerated]
	private int _0024eGA;

	[CompilerGenerated]
	private readonly List<int> _0024EGA;

	[CompilerGenerated]
	private readonly List<int> _0024fGA;

	[CompilerGenerated]
	private int _0024FGA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024DGA;
		}
	}

	public int UpInnerCosts
	{
		[CompilerGenerated]
		get
		{
			return _0024eGA;
		}
		[CompilerGenerated]
		set
		{
			_0024eGA = value;
		}
	}

	public List<int> Study3CActiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024EGA;
		}
	}

	public List<int> Study3CPassiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024fGA;
		}
	}

	public int TreasureIdEquiped
	{
		[CompilerGenerated]
		get
		{
			return _0024FGA;
		}
		[CompilerGenerated]
		set
		{
			_0024FGA = value;
		}
	}

	public GDTribulationSPCharInfo(int p1)
	{
		_0024DGA = p1;
		UpInnerCosts = 0;
		_0024EGA = new List<int>();
		_0024fGA = new List<int>();
		TreasureIdEquiped = 0;
	}

	public void _0024hjb()
	{
		UpInnerCosts = 0;
		Study3CActiveSkillIds.Clear();
		Study3CPassiveSkillIds.Clear();
		TreasureIdEquiped = 0;
	}
}
