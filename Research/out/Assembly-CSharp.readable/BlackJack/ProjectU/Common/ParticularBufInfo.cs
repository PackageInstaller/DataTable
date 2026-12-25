using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ParticularBufInfo
{
	[CompilerGenerated]
	private int _0024YaA;

	[CompilerGenerated]
	private BufSrcType _0024zaA;

	[CompilerGenerated]
	private int _0024ZaA;

	[CompilerGenerated]
	private Grid2D _0024aAA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024YaA;
		}
		[CompilerGenerated]
		set
		{
			_0024YaA = value;
		}
	}

	public BufSrcType BufSrcType
	{
		[CompilerGenerated]
		get
		{
			return _0024zaA;
		}
		[CompilerGenerated]
		set
		{
			_0024zaA = value;
		}
	}

	public int BufId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZaA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZaA = value;
		}
	}

	public Grid2D Pos
	{
		[CompilerGenerated]
		get
		{
			return _0024aAA;
		}
		[CompilerGenerated]
		set
		{
			_0024aAA = value;
		}
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is ParticularBufInfo particularBufInfo))
		{
			return false;
		}
		if (CharId == particularBufInfo.CharId && BufId == particularBufInfo.BufId && BufSrcType == particularBufInfo.BufSrcType && Grid2D._0024hFb(Pos, particularBufInfo.Pos))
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
