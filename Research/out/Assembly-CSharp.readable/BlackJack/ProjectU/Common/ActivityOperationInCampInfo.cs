using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ActivityOperationInCampInfo
{
	[CompilerGenerated]
	private int _0024xy;

	[CompilerGenerated]
	private sbyte _0024Xy;

	[CompilerGenerated]
	private int _0024yy;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024xy;
		}
		[CompilerGenerated]
		set
		{
			_0024xy = value;
		}
	}

	public sbyte SelectIndex
	{
		[CompilerGenerated]
		get
		{
			return _0024Xy;
		}
		[CompilerGenerated]
		set
		{
			_0024Xy = value;
		}
	}

	public int CharInCampId
	{
		[CompilerGenerated]
		get
		{
			return _0024yy;
		}
		[CompilerGenerated]
		set
		{
			_0024yy = value;
		}
	}

	public ActivityOperationInCampInfo(int p1)
	{
		Id = p1;
	}
}
