using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class MajorBattleFieldGridOwnerChangeInfo
{
	[CompilerGenerated]
	private int _0024vjb;

	[CompilerGenerated]
	private int _0024iKA;

	[CompilerGenerated]
	private MajorBattleFieldInitialOwner _0024IKA;

	[CompilerGenerated]
	private MajorBattleFieldInitialOwner _0024jKA;

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024vjb;
		}
		[CompilerGenerated]
		set
		{
			_0024vjb = value;
		}
	}

	public int GridId
	{
		[CompilerGenerated]
		get
		{
			return _0024iKA;
		}
		[CompilerGenerated]
		set
		{
			_0024iKA = value;
		}
	}

	public MajorBattleFieldInitialOwner OldOwner
	{
		[CompilerGenerated]
		get
		{
			return _0024IKA;
		}
		[CompilerGenerated]
		set
		{
			_0024IKA = value;
		}
	}

	public MajorBattleFieldInitialOwner NewOwner
	{
		[CompilerGenerated]
		get
		{
			return _0024jKA;
		}
		[CompilerGenerated]
		set
		{
			_0024jKA = value;
		}
	}
}
