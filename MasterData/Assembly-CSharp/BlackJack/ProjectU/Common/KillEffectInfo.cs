using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class KillEffectInfo
{
	[CompilerGenerated]
	private int _0024GJA;

	[CompilerGenerated]
	private int _0024hJA;

	[CompilerGenerated]
	private int _0024HJA;

	public int KillEffectId
	{
		[CompilerGenerated]
		get
		{
			return _0024GJA;
		}
		[CompilerGenerated]
		set
		{
			_0024GJA = value;
		}
	}

	public int KillCount
	{
		[CompilerGenerated]
		get
		{
			return _0024hJA;
		}
		[CompilerGenerated]
		set
		{
			_0024hJA = value;
		}
	}

	public int SlotCount
	{
		[CompilerGenerated]
		get
		{
			return _0024HJA;
		}
		[CompilerGenerated]
		set
		{
			_0024HJA = value;
		}
	}

	public KillEffectInfo(int _1)
	{
		KillEffectId = _1;
		SlotCount = 1;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object _1)
	{
		if (_1 is KillEffectInfo killEffectInfo)
		{
			return KillEffectId == killEffectInfo.KillEffectId;
		}
		return false;
	}
}
