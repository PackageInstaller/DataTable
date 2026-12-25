using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WayPointChapterInfo
{
	[CompilerGenerated]
	private int _0024TwA;

	[CompilerGenerated]
	private bool _0024uwA;

	[CompilerGenerated]
	private bool _0024UwA;

	[CompilerGenerated]
	private bool _0024vwA;

	public int ChapterId
	{
		[CompilerGenerated]
		get
		{
			return _0024TwA;
		}
		[CompilerGenerated]
		set
		{
			_0024TwA = value;
		}
	}

	public bool OnceUnlock
	{
		[CompilerGenerated]
		get
		{
			return _0024uwA;
		}
		[CompilerGenerated]
		set
		{
			_0024uwA = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024UwA;
		}
		[CompilerGenerated]
		set
		{
			_0024UwA = value;
		}
	}

	public bool IsRewardReceived
	{
		[CompilerGenerated]
		get
		{
			return _0024vwA;
		}
		[CompilerGenerated]
		set
		{
			_0024vwA = value;
		}
	}

	public WayPointChapterInfo()
	{
		OnceUnlock = false;
		IsCompleted = false;
		IsRewardReceived = false;
	}
}
