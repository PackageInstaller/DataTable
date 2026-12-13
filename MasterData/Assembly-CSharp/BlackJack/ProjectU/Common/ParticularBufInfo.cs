using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ParticularBufInfo
{
	[CompilerGenerated]
	private int _0024GaA;

	[CompilerGenerated]
	private BufSrcType _0024haA;

	[CompilerGenerated]
	private int _0024HaA;

	[CompilerGenerated]
	private Grid2D _0024iaA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024GaA;
		}
		[CompilerGenerated]
		set
		{
			_0024GaA = value;
		}
	}

	public BufSrcType BufSrcType
	{
		[CompilerGenerated]
		get
		{
			return _0024haA;
		}
		[CompilerGenerated]
		set
		{
			_0024haA = value;
		}
	}

	public int BufId
	{
		[CompilerGenerated]
		get
		{
			return _0024HaA;
		}
		[CompilerGenerated]
		set
		{
			_0024HaA = value;
		}
	}

	public Grid2D Pos
	{
		[CompilerGenerated]
		get
		{
			return _0024iaA;
		}
		[CompilerGenerated]
		set
		{
			_0024iaA = value;
		}
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is ParticularBufInfo particularBufInfo))
		{
			return false;
		}
		if (CharId == particularBufInfo.CharId && BufId == particularBufInfo.BufId && BufSrcType == particularBufInfo.BufSrcType && Grid2D._0024bfb(Pos, particularBufInfo.Pos))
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
