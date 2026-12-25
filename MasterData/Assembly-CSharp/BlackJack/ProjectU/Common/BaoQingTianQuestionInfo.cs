using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BaoQingTianQuestionInfo
{
	[CompilerGenerated]
	private int _0024Tz;

	[CompilerGenerated]
	private bool _0024uz;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024Tz;
		}
		[CompilerGenerated]
		set
		{
			_0024Tz = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024uz;
		}
		[CompilerGenerated]
		set
		{
			_0024uz = value;
		}
	}

	public BaoQingTianQuestionInfo()
	{
	}

	public BaoQingTianQuestionInfo(int p1)
	{
		Id = p1;
		IsCompleted = false;
	}
}
