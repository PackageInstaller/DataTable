using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class CelebrityStoryEventInfo
{
	[CompilerGenerated]
	private int _0024nBA;

	[CompilerGenerated]
	private int _0024NBA;

	[CompilerGenerated]
	private int _0024oBA;

	[CompilerGenerated]
	private int _0024OBA;

	[CompilerGenerated]
	private int _0024pBA;

	public List<int> DoneEffectIds = new List<int>();

	public int StartAge
	{
		[CompilerGenerated]
		get
		{
			return _0024nBA;
		}
		[CompilerGenerated]
		set
		{
			_0024nBA = value;
		}
	}

	public int EndAge
	{
		[CompilerGenerated]
		get
		{
			return _0024NBA;
		}
		[CompilerGenerated]
		set
		{
			_0024NBA = value;
		}
	}

	public int RealEndAge
	{
		[CompilerGenerated]
		get
		{
			return _0024oBA;
		}
		[CompilerGenerated]
		set
		{
			_0024oBA = value;
		}
	}

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024OBA;
		}
		[CompilerGenerated]
		set
		{
			_0024OBA = value;
		}
	}

	public int RandomSeed
	{
		[CompilerGenerated]
		get
		{
			return _0024pBA;
		}
		[CompilerGenerated]
		set
		{
			_0024pBA = value;
		}
	}
}
