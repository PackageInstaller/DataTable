using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WayPointChapterInfo
{
	[CompilerGenerated]
	private int _0024yVA;

	[CompilerGenerated]
	private bool _0024YVA;

	[CompilerGenerated]
	private bool _0024zVA;

	[CompilerGenerated]
	private bool _0024ZVA;

	public int ChapterId
	{
		[CompilerGenerated]
		get
		{
			return _0024yVA;
		}
		[CompilerGenerated]
		set
		{
			_0024yVA = value;
		}
	}

	public bool OnceUnlock
	{
		[CompilerGenerated]
		get
		{
			return _0024YVA;
		}
		[CompilerGenerated]
		set
		{
			_0024YVA = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024zVA;
		}
		[CompilerGenerated]
		set
		{
			_0024zVA = value;
		}
	}

	public bool IsRewardReceived
	{
		[CompilerGenerated]
		get
		{
			return _0024ZVA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZVA = value;
		}
	}

	public WayPointChapterInfo()
	{
		OnceUnlock = false;
		IsCompleted = false;
		IsRewardReceived = false;
	}
}
