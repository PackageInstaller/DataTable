using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BaoQingTianQuestionInfo
{
	[CompilerGenerated]
	private int _0024dz;

	[CompilerGenerated]
	private bool _0024Dz;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024dz;
		}
		[CompilerGenerated]
		set
		{
			_0024dz = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024Dz;
		}
		[CompilerGenerated]
		set
		{
			_0024Dz = value;
		}
	}

	public BaoQingTianQuestionInfo()
	{
	}

	public BaoQingTianQuestionInfo(int _1)
	{
		Id = _1;
		IsCompleted = false;
	}
}
