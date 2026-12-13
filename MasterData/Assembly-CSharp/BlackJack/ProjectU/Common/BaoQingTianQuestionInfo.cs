using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BaoQingTianQuestionInfo
{
	[CompilerGenerated]
	private int _0024az;

	[CompilerGenerated]
	private bool _0024Az;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024az;
		}
		[CompilerGenerated]
		set
		{
			_0024az = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024Az;
		}
		[CompilerGenerated]
		set
		{
			_0024Az = value;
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
