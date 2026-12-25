using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class MajorBattleFieldTeamBattleInfo
{
	[CompilerGenerated]
	private int _0024dKA;

	[CompilerGenerated]
	private int _0024DKA;

	[CompilerGenerated]
	private List<int> _0024eKA = new List<int>();

	public int FromGridId
	{
		[CompilerGenerated]
		get
		{
			return _0024dKA;
		}
		[CompilerGenerated]
		set
		{
			_0024dKA = value;
		}
	}

	public int TargetGridId
	{
		[CompilerGenerated]
		get
		{
			return _0024DKA;
		}
		[CompilerGenerated]
		set
		{
			_0024DKA = value;
		}
	}

	public List<int> PathGridIds
	{
		[CompilerGenerated]
		get
		{
			return _0024eKA;
		}
		[CompilerGenerated]
		set
		{
			_0024eKA = value;
		}
	}

	public MajorBattleFieldTeamBattleInfo _0024wJb()
	{
		return new MajorBattleFieldTeamBattleInfo
		{
			FromGridId = FromGridId,
			TargetGridId = TargetGridId,
			PathGridIds = new List<int>(PathGridIds)
		};
	}
}
