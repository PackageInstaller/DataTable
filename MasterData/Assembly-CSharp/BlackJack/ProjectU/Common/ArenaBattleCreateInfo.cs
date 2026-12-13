using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ArenaBattleCreateInfo
{
	[CompilerGenerated]
	private int _0024hz;

	[CompilerGenerated]
	private bool _0024Hz;

	public int ArenaBattleId
	{
		[CompilerGenerated]
		get
		{
			return _0024hz;
		}
		[CompilerGenerated]
		set
		{
			_0024hz = value;
		}
	}

	public bool IsAutoBattle
	{
		[CompilerGenerated]
		get
		{
			return _0024Hz;
		}
		[CompilerGenerated]
		set
		{
			_0024Hz = value;
		}
	}
}
