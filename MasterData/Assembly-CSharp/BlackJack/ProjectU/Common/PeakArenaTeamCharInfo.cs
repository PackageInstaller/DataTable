using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaTeamCharInfo
{
	[CompilerGenerated]
	private int _0024PMA;

	[CompilerGenerated]
	private int _0024qMA;

	[CompilerGenerated]
	private int _0024QMA;

	[CompilerGenerated]
	private PeakArenaSpecialTag _0024rMA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024PMA;
		}
		[CompilerGenerated]
		set
		{
			_0024PMA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024qMA;
		}
		[CompilerGenerated]
		set
		{
			_0024qMA = value;
		}
	}

	public int KillNum
	{
		[CompilerGenerated]
		get
		{
			return _0024QMA;
		}
		[CompilerGenerated]
		set
		{
			_0024QMA = value;
		}
	}

	public PeakArenaSpecialTag SpecialTag
	{
		[CompilerGenerated]
		get
		{
			return _0024rMA;
		}
		[CompilerGenerated]
		set
		{
			_0024rMA = value;
		}
	}

	public override string ToString()
	{
		return $"TeamChar: CharId={CharId}, SkinId={SkinId}, KillNum={KillNum}, Tag={SpecialTag}";
	}
}
