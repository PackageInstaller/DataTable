using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PeakArenaTeamCharInfo
{
	[CompilerGenerated]
	private int _0024fmA;

	[CompilerGenerated]
	private int _0024FmA;

	[CompilerGenerated]
	private int _0024gmA;

	[CompilerGenerated]
	private PeakArenaSpecialTag _0024GmA;

	public int CharId
	{
		[CompilerGenerated]
		get
		{
			return _0024fmA;
		}
		[CompilerGenerated]
		set
		{
			_0024fmA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024FmA;
		}
		[CompilerGenerated]
		set
		{
			_0024FmA = value;
		}
	}

	public int KillNum
	{
		[CompilerGenerated]
		get
		{
			return _0024gmA;
		}
		[CompilerGenerated]
		set
		{
			_0024gmA = value;
		}
	}

	public PeakArenaSpecialTag SpecialTag
	{
		[CompilerGenerated]
		get
		{
			return _0024GmA;
		}
		[CompilerGenerated]
		set
		{
			_0024GmA = value;
		}
	}

	public override string ToString()
	{
		return $"TeamChar: CharId={CharId}, SkinId={SkinId}, KillNum={KillNum}, Tag={SpecialTag}";
	}
}
