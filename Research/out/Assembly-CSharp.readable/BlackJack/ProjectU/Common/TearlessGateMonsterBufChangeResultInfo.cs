using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateMonsterBufChangeResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private bool _0024suA;

	[CompilerGenerated]
	private int _0024SuA;

	public bool IsAdd
	{
		[CompilerGenerated]
		get
		{
			return _0024suA;
		}
		[CompilerGenerated]
		set
		{
			_0024suA = value;
		}
	}

	public int BufId
	{
		[CompilerGenerated]
		get
		{
			return _0024SuA;
		}
		[CompilerGenerated]
		set
		{
			_0024SuA = value;
		}
	}

	public TearlessGateMonsterBufChangeResultInfo(Grid2D p1)
		: base(TearlessGateResultType.MonsterBuf, p1)
	{
	}
}
