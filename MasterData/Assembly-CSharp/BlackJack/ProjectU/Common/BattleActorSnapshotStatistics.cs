using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleActorSnapshotStatistics : IEquatable<BattleActorSnapshotStatistics>
{
	[CompilerGenerated]
	private int _0024taA;

	[CompilerGenerated]
	private int _0024TaA;

	[CompilerGenerated]
	private int _0024uaA;

	[CompilerGenerated]
	private int _0024UaA;

	[CompilerGenerated]
	private Grid2D _0024vaA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024taA;
		}
		[CompilerGenerated]
		set
		{
			_0024taA = value;
		}
	}

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024TaA;
		}
		[CompilerGenerated]
		set
		{
			_0024TaA = value;
		}
	}

	public int Hp
	{
		[CompilerGenerated]
		get
		{
			return _0024uaA;
		}
		[CompilerGenerated]
		set
		{
			_0024uaA = value;
		}
	}

	public int Shield
	{
		[CompilerGenerated]
		get
		{
			return _0024UaA;
		}
		[CompilerGenerated]
		set
		{
			_0024UaA = value;
		}
	}

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024vaA;
		}
		[CompilerGenerated]
		set
		{
			_0024vaA = value;
		}
	}

	public bool Equals(BattleActorSnapshotStatistics p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (this == p1)
		{
			return true;
		}
		if (CharId == p1.CharId && ActorId == p1.ActorId && Hp == p1.Hp && Shield == p1.Shield)
		{
			return Location.Equals(p1.Location);
		}
		return false;
	}

	public override bool Equals(object p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (this == p1)
		{
			return true;
		}
		if (p1.GetType() != GetType())
		{
			return false;
		}
		return Equals((BattleActorSnapshotStatistics)p1);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
