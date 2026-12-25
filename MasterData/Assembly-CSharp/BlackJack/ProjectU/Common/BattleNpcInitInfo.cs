using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class BattleNpcInitInfo
{
	[CompilerGenerated]
	private int _0024bZ;

	[CompilerGenerated]
	private int _0024BZ;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024bZ;
		}
		[CompilerGenerated]
		set
		{
			_0024bZ = value;
		}
	}

	public int Level
	{
		[CompilerGenerated]
		get
		{
			return _0024BZ;
		}
		[CompilerGenerated]
		set
		{
			_0024BZ = value;
		}
	}

	public BattleNpcInitInfo _0024tEb()
	{
		return new BattleNpcInitInfo
		{
			CharId = CharId,
			Level = Level
		};
	}
}
