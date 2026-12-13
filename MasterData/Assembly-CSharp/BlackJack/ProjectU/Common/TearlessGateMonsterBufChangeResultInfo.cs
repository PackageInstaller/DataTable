using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateMonsterBufChangeResultInfo : TearlessGateResultInfo
{
	[CompilerGenerated]
	private bool _0024zTA;

	[CompilerGenerated]
	private int _0024ZTA;

	public bool IsAdd
	{
		[CompilerGenerated]
		get
		{
			return _0024zTA;
		}
		[CompilerGenerated]
		set
		{
			_0024zTA = value;
		}
	}

	public int BufId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZTA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZTA = value;
		}
	}

	public TearlessGateMonsterBufChangeResultInfo(Grid2D _1)
		: base(TearlessGateResultType.MonsterBuf, _1)
	{
	}
}
