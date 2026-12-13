using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateMonsterBufChangeResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private bool _0024OtA;

	[CompilerGenerated]
	private int _0024ptA;

	public bool IsAdd
	{
		[CompilerGenerated]
		get
		{
			return _0024OtA;
		}
		[CompilerGenerated]
		set
		{
			_0024OtA = value;
		}
	}

	public int BufId
	{
		[CompilerGenerated]
		get
		{
			return _0024ptA;
		}
		[CompilerGenerated]
		set
		{
			_0024ptA = value;
		}
	}

	public TearlessGateMonsterBufChangeResultInfo(Grid2D _1)
		: base(TearlessGateResultType.MonsterBuf, _1)
	{
	}
}
