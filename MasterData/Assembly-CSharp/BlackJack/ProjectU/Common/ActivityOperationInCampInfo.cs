using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ActivityOperationInCampInfo
{
	[CompilerGenerated]
	private int _0024Dy;

	[CompilerGenerated]
	private sbyte _0024ey;

	[CompilerGenerated]
	private int _0024Ey;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024Dy;
		}
		[CompilerGenerated]
		set
		{
			_0024Dy = value;
		}
	}

	public sbyte SelectIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024ey;
		}
		[CompilerGenerated]
		set
		{
			_0024ey = value;
		}
	}

	public int CharInCampId
	{
		[CompilerGenerated]
		get
		{
			return _0024Ey;
		}
		[CompilerGenerated]
		set
		{
			_0024Ey = value;
		}
	}

	public ActivityOperationInCampInfo(int _1)
	{
		Id = _1;
	}
}
