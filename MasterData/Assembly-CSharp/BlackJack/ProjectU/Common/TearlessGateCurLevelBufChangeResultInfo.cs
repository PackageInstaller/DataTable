using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateCurLevelBufChangeResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private bool _0024auA;

	[CompilerGenerated]
	private int _0024AuA;

	public bool IsAdd
	{
		[CompilerGenerated]
		get
		{
			return _0024auA;
		}
		[CompilerGenerated]
		set
		{
			_0024auA = value;
		}
	}

	public int BufId
	{
		[CompilerGenerated]
		get
		{
			return _0024AuA;
		}
		[CompilerGenerated]
		set
		{
			_0024AuA = value;
		}
	}

	public TearlessGateCurLevelBufChangeResultInfo()
		: base(TearlessGateResultType.CurLevelBuf, Grid2D.Null)
	{
	}
}
