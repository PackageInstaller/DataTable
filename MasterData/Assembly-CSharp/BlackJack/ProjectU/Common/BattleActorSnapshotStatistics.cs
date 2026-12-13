using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleActorSnapshotStatistics : IEquatable<BattleActorSnapshotStatistics>
{
	[CompilerGenerated]
	private int _0024baA;

	[CompilerGenerated]
	private int _0024BaA;

	[CompilerGenerated]
	private int _0024caA;

	[CompilerGenerated]
	private int _0024CaA;

	[CompilerGenerated]
	private Grid2D _0024daA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024baA;
		}
		[CompilerGenerated]
		set
		{
			_0024baA = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024BaA;
		}
		[CompilerGenerated]
		set
		{
			_0024BaA = value;
		}
	}

	public int Hp
	{
		[CompilerGenerated]
		get
		{
			return _0024caA;
		}
		[CompilerGenerated]
		set
		{
			_0024caA = value;
		}
	}

	public int Shield
	{
		[CompilerGenerated]
		get
		{
			return _0024CaA;
		}
		[CompilerGenerated]
		set
		{
			_0024CaA = value;
		}
	}

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024daA;
		}
		[CompilerGenerated]
		set
		{
			_0024daA = value;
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
