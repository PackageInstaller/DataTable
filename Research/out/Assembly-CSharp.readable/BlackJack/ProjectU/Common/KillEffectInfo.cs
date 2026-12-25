using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class KillEffectInfo
{
	[CompilerGenerated]
	private int _0024YJA;

	[CompilerGenerated]
	private int _0024zJA;

	[CompilerGenerated]
	private int _0024ZJA;

	public int KillEffectId
	{
		[CompilerGenerated]
		get
		{
			return _0024YJA;
		}
		[CompilerGenerated]
		set
		{
			_0024YJA = value;
		}
	}

	public int KillCount
	{
		[CompilerGenerated]
		get
		{
			return _0024zJA;
		}
		[CompilerGenerated]
		set
		{
			_0024zJA = value;
		}
	}

	public int SlotCount
	{
		[CompilerGenerated]
		get
		{
			return _0024ZJA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZJA = value;
		}
	}

	public KillEffectInfo(int p1)
	{
		KillEffectId = p1;
		SlotCount = 1;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object p1)
	{
		if (p1 is KillEffectInfo killEffectInfo)
		{
			return KillEffectId == killEffectInfo.KillEffectId;
		}
		return false;
	}
}
