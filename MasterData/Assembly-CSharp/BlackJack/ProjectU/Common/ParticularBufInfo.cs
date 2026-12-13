using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ParticularBufInfo
{
	[CompilerGenerated]
	private int _0024DaA;

	[CompilerGenerated]
	private BufSrcType _0024eaA;

	[CompilerGenerated]
	private int _0024EaA;

	[CompilerGenerated]
	private Grid2D _0024faA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024DaA;
		}
		[CompilerGenerated]
		set
		{
			_0024DaA = value;
		}
	}

	public BufSrcType BufSrcType
	{
		[CompilerGenerated]
		get
		{
			return _0024eaA;
		}
		[CompilerGenerated]
		set
		{
			_0024eaA = value;
		}
	}

	public int BufId
	{
		[CompilerGenerated]
		get
		{
			return _0024EaA;
		}
		[CompilerGenerated]
		set
		{
			_0024EaA = value;
		}
	}

	public Grid2D Pos
	{
		[CompilerGenerated]
		get
		{
			return _0024faA;
		}
		[CompilerGenerated]
		set
		{
			_0024faA = value;
		}
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is ParticularBufInfo particularBufInfo))
		{
			return false;
		}
		if (CharId == particularBufInfo.CharId && BufId == particularBufInfo.BufId && BufSrcType == particularBufInfo.BufSrcType && Grid2D._0024ZEb(Pos, particularBufInfo.Pos))
		{
			return true;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
