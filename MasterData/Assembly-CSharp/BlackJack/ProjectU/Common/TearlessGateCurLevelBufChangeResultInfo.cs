using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateCurLevelBufChangeResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private bool _0024PtA;

	[CompilerGenerated]
	private int _0024qtA;

	public bool IsAdd
	{
		[CompilerGenerated]
		get
		{
			return _0024PtA;
		}
		[CompilerGenerated]
		set
		{
			_0024PtA = value;
		}
	}

	public int BufId
	{
		[CompilerGenerated]
		get
		{
			return _0024qtA;
		}
		[CompilerGenerated]
		set
		{
			_0024qtA = value;
		}
	}

	public TearlessGateCurLevelBufChangeResultInfo()
		: base(TearlessGateResultType.CurLevelBuf, Grid2D.Null)
	{
	}
}
