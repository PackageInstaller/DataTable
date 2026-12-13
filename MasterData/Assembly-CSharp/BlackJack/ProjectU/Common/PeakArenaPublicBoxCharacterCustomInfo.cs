using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaPublicBoxCharacterCustomInfo
{
	[CompilerGenerated]
	private readonly int _0024vmA;

	[CompilerGenerated]
	private readonly List<int> _0024VmA;

	[CompilerGenerated]
	private readonly List<int> _0024wmA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024vmA;
		}
	}

	public List<int> SelectedActiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024VmA;
		}
	}

	public List<int> SelectedPassiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024wmA;
		}
	}

	public PeakArenaPublicBoxCharacterCustomInfo(int _1)
	{
		_0024vmA = _1;
		_0024VmA = new List<int>();
		_0024wmA = new List<int>();
	}
}
