using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class VoteEntryInfo
{
	[CompilerGenerated]
	private int _0024uVA;

	[CompilerGenerated]
	private bool _0024UVA;

	[CompilerGenerated]
	private int _0024vVA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024uVA;
		}
		[CompilerGenerated]
		set
		{
			_0024uVA = value;
		}
	}

	public bool HasVotePoint
	{
		[CompilerGenerated]
		get
		{
			return _0024UVA;
		}
		[CompilerGenerated]
		set
		{
			_0024UVA = value;
		}
	}

	public int VoteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024vVA;
		}
		[CompilerGenerated]
		set
		{
			_0024vVA = value;
		}
	}
}
