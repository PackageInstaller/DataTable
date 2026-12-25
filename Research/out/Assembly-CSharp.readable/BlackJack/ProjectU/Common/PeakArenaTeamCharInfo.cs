using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaTeamCharInfo
{
	[CompilerGenerated]
	private int _0024InA;

	[CompilerGenerated]
	private int _0024jnA;

	[CompilerGenerated]
	private int _0024JnA;

	[CompilerGenerated]
	private PeakArenaSpecialTag _0024knA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024InA;
		}
		[CompilerGenerated]
		set
		{
			_0024InA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024jnA;
		}
		[CompilerGenerated]
		set
		{
			_0024jnA = value;
		}
	}

	public int KillNum
	{
		[CompilerGenerated]
		get
		{
			return _0024JnA;
		}
		[CompilerGenerated]
		set
		{
			_0024JnA = value;
		}
	}

	public PeakArenaSpecialTag SpecialTag
	{
		[CompilerGenerated]
		get
		{
			return _0024knA;
		}
		[CompilerGenerated]
		set
		{
			_0024knA = value;
		}
	}

	public override string ToString()
	{
		return $"TeamChar: CharId={CharId}, SkinId={SkinId}, KillNum={KillNum}, Tag={SpecialTag}";
	}
}
