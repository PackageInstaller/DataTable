using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ActivityOperationInCampInfo
{
	[CompilerGenerated]
	private int _0024Gy;

	[CompilerGenerated]
	private sbyte _0024hy;

	[CompilerGenerated]
	private int _0024Hy;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024Gy;
		}
		[CompilerGenerated]
		set
		{
			_0024Gy = value;
		}
	}

	public sbyte SelectIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024hy;
		}
		[CompilerGenerated]
		set
		{
			_0024hy = value;
		}
	}

	public int CharInCampId
	{
		[CompilerGenerated]
		get
		{
			return _0024Hy;
		}
		[CompilerGenerated]
		set
		{
			_0024Hy = value;
		}
	}

	public ActivityOperationInCampInfo(int _1)
	{
		Id = _1;
	}
}
