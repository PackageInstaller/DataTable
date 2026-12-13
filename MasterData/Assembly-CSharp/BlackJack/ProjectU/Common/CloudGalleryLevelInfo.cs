using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CloudGalleryLevelInfo
{
	[CompilerGenerated]
	private int _0024yDA;

	[CompilerGenerated]
	private int _0024YDA;

	[CompilerGenerated]
	private List<int> _0024zDA;

	public int LevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024yDA;
		}
		[CompilerGenerated]
		set
		{
			_0024yDA = value;
		}
	}

	public int ObtainedScore
	{
		[CompilerGenerated]
		get
		{
			return _0024YDA;
		}
		[CompilerGenerated]
		set
		{
			_0024YDA = value;
		}
	}

	public List<int> CompleteCharIdList
	{
		[CompilerGenerated]
		get
		{
			return _0024zDA;
		}
		[CompilerGenerated]
		private set
		{
			_0024zDA = value;
		}
	}

	public CloudGalleryLevelInfo(int _1)
	{
		LevelId = _1;
		CompleteCharIdList = new List<int>();
	}
}
