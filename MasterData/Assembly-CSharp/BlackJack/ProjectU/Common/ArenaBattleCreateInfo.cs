using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaBattleCreateInfo
{
	[CompilerGenerated]
	private int _0024Xz;

	[CompilerGenerated]
	private bool _0024yz;

	public int ArenaBattleId
	{
		[CompilerGenerated]
		get
		{
			return _0024Xz;
		}
		[CompilerGenerated]
		set
		{
			_0024Xz = value;
		}
	}

	public bool IsAutoBattle
	{
		[CompilerGenerated]
		get
		{
			return _0024yz;
		}
		[CompilerGenerated]
		set
		{
			_0024yz = value;
		}
	}
}
