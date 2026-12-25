using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateCurLevelBufChangeResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private bool _0024tuA;

	[CompilerGenerated]
	private int _0024TuA;

	public bool IsAdd
	{
		[CompilerGenerated]
		get
		{
			return _0024tuA;
		}
		[CompilerGenerated]
		set
		{
			_0024tuA = value;
		}
	}

	public int BufId
	{
		[CompilerGenerated]
		get
		{
			return _0024TuA;
		}
		[CompilerGenerated]
		set
		{
			_0024TuA = value;
		}
	}

	public TearlessGateCurLevelBufChangeResultInfo()
		: base(TearlessGateResultType.CurLevelBuf, Grid2D.Null)
	{
	}
}
