using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CloudGalleryLevelInfo
{
	[CompilerGenerated]
	private int _0024teA;

	[CompilerGenerated]
	private int _0024TeA;

	[CompilerGenerated]
	private List<int> _0024ueA;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024teA;
		}
		[CompilerGenerated]
		set
		{
			_0024teA = value;
		}
	}

	public int ObtainedScore
	{
		[CompilerGenerated]
		get
		{
			return _0024TeA;
		}
		[CompilerGenerated]
		set
		{
			_0024TeA = value;
		}
	}

	public List<int> CompleteCharIdList
	{
		[CompilerGenerated]
		get
		{
			return _0024ueA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ueA = value;
		}
	}

	public CloudGalleryLevelInfo(int p1)
	{
		LevelId = p1;
		CompleteCharIdList = new List<int>();
	}
}
