using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaPublicBoxCharacterCustomInfo
{
	[CompilerGenerated]
	private readonly int _0024oMA;

	[CompilerGenerated]
	private readonly List<int> _0024OMA;

	[CompilerGenerated]
	private readonly List<int> _0024pMA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024oMA;
		}
	}

	public List<int> SelectedActiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024OMA;
		}
	}

	public List<int> SelectedPassiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024pMA;
		}
	}

	public PeakArenaPublicBoxCharacterCustomInfo(int p1)
	{
		_0024oMA = p1;
		_0024OMA = new List<int>();
		_0024pMA = new List<int>();
	}
}
