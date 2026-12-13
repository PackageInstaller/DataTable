using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaPublicBoxCharacterCustomInfo
{
	[CompilerGenerated]
	private readonly int _0024KLA;

	[CompilerGenerated]
	private readonly List<int> _0024lLA;

	[CompilerGenerated]
	private readonly List<int> _0024LLA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024KLA;
		}
	}

	public List<int> SelectedActiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024lLA;
		}
	}

	public List<int> SelectedPassiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024LLA;
		}
	}

	public PeakArenaPublicBoxCharacterCustomInfo(int _1)
	{
		_0024KLA = _1;
		_0024lLA = new List<int>();
		_0024LLA = new List<int>();
	}
}
