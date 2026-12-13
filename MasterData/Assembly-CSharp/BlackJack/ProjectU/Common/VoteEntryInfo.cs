using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class VoteEntryInfo
{
	[CompilerGenerated]
	private int _0024duA;

	[CompilerGenerated]
	private bool _0024DuA;

	[CompilerGenerated]
	private int _0024euA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024duA;
		}
		[CompilerGenerated]
		set
		{
			_0024duA = value;
		}
	}

	public bool HasVotePoint
	{
		[CompilerGenerated]
		get
		{
			return _0024DuA;
		}
		[CompilerGenerated]
		set
		{
			_0024DuA = value;
		}
	}

	public int VoteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024euA;
		}
		[CompilerGenerated]
		set
		{
			_0024euA = value;
		}
	}
}
