using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class MajorBattleFieldEnemyInfo
{
	[CompilerGenerated]
	private int _0024BKA;

	[CompilerGenerated]
	private int _0024cKA;

	[CompilerGenerated]
	private bool _0024CKA;

	public int EnemyId
	{
		[CompilerGenerated]
		get
		{
			return _0024BKA;
		}
		[CompilerGenerated]
		set
		{
			_0024BKA = value;
		}
	}

	public int GridId
	{
		[CompilerGenerated]
		get
		{
			return _0024cKA;
		}
		[CompilerGenerated]
		set
		{
			_0024cKA = value;
		}
	}

	public bool IsDefeated
	{
		[CompilerGenerated]
		get
		{
			return _0024CKA;
		}
		[CompilerGenerated]
		set
		{
			_0024CKA = value;
		}
	}
}
