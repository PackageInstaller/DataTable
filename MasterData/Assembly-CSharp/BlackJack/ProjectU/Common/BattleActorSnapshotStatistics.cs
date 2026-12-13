using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleActorSnapshotStatistics : IEquatable<BattleActorSnapshotStatistics>
{
	[CompilerGenerated]
	private int _0024yZ;

	[CompilerGenerated]
	private int _0024YZ;

	[CompilerGenerated]
	private int _0024zZ;

	[CompilerGenerated]
	private int _0024ZZ;

	[CompilerGenerated]
	private Grid2D _0024aaA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024yZ;
		}
		[CompilerGenerated]
		set
		{
			_0024yZ = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024YZ;
		}
		[CompilerGenerated]
		set
		{
			_0024YZ = value;
		}
	}

	public int Hp
	{
		[CompilerGenerated]
		get
		{
			return _0024zZ;
		}
		[CompilerGenerated]
		set
		{
			_0024zZ = value;
		}
	}

	public int Shield
	{
		[CompilerGenerated]
		get
		{
			return _0024ZZ;
		}
		[CompilerGenerated]
		set
		{
			_0024ZZ = value;
		}
	}

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024aaA;
		}
		[CompilerGenerated]
		set
		{
			_0024aaA = value;
		}
	}

	public bool Equals(BattleActorSnapshotStatistics _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (this == _1)
		{
			return true;
		}
		if (CharId == _1.CharId && ActorId == _1.ActorId && Hp == _1.Hp && Shield == _1.Shield)
		{
			return Location.Equals(_1.Location);
		}
		return false;
	}

	public override bool Equals(object _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (this == _1)
		{
			return true;
		}
		if (_1.GetType() != GetType())
		{
			return false;
		}
		return Equals((BattleActorSnapshotStatistics)_1);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
