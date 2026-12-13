using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class KillEffectInfo
{
	[CompilerGenerated]
	private int _0024DJA;

	[CompilerGenerated]
	private int _0024eJA;

	[CompilerGenerated]
	private int _0024EJA;

	public int KillEffectId
	{
		[CompilerGenerated]
		get
		{
			return _0024DJA;
		}
		[CompilerGenerated]
		set
		{
			_0024DJA = value;
		}
	}

	public int KillCount
	{
		[CompilerGenerated]
		get
		{
			return _0024eJA;
		}
		[CompilerGenerated]
		set
		{
			_0024eJA = value;
		}
	}

	public int SlotCount
	{
		[CompilerGenerated]
		get
		{
			return _0024EJA;
		}
		[CompilerGenerated]
		set
		{
			_0024EJA = value;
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
