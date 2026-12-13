using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WayPointChapterInfo
{
	[CompilerGenerated]
	private int _0024huA;

	[CompilerGenerated]
	private bool _0024HuA;

	[CompilerGenerated]
	private bool _0024iuA;

	[CompilerGenerated]
	private bool _0024IuA;

	public int ChapterId
	{
		[CompilerGenerated]
		get
		{
			return _0024huA;
		}
		[CompilerGenerated]
		set
		{
			_0024huA = value;
		}
	}

	public bool OnceUnlock
	{
		[CompilerGenerated]
		get
		{
			return _0024HuA;
		}
		[CompilerGenerated]
		set
		{
			_0024HuA = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024iuA;
		}
		[CompilerGenerated]
		set
		{
			_0024iuA = value;
		}
	}

	public bool IsRewardReceived
	{
		[CompilerGenerated]
		get
		{
			return _0024IuA;
		}
		[CompilerGenerated]
		set
		{
			_0024IuA = value;
		}
	}

	public WayPointChapterInfo()
	{
		OnceUnlock = false;
		IsCompleted = false;
		IsRewardReceived = false;
	}
}
