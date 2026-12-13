using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CloudGalleryLevelInfo
{
	[CompilerGenerated]
	private int _0024beA;

	[CompilerGenerated]
	private int _0024BeA;

	[CompilerGenerated]
	private List<int> _0024ceA;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024beA;
		}
		[CompilerGenerated]
		set
		{
			_0024beA = value;
		}
	}

	public int ObtainedScore
	{
		[CompilerGenerated]
		get
		{
			return _0024BeA;
		}
		[CompilerGenerated]
		set
		{
			_0024BeA = value;
		}
	}

	public List<int> CompleteCharIdList
	{
		[CompilerGenerated]
		get
		{
			return _0024ceA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ceA = value;
		}
	}

	public CloudGalleryLevelInfo(int _1)
	{
		LevelId = _1;
		CompleteCharIdList = new List<int>();
	}
}
