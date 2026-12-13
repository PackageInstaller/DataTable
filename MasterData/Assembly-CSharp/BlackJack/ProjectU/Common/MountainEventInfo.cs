using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class MountainEventInfo
{
	[CompilerGenerated]
	private MountainEventNodeType _0024GKA;

	[CompilerGenerated]
	private int _0024hKA;

	public List<int> ShopItemIndexes = new List<int>();

	[CompilerGenerated]
	private int _0024HKA;

	public List<sbyte> DialogRewardIndexes = new List<sbyte>();

	public MountainEventNodeType EventType
	{
		[CompilerGenerated]
		get
		{
			return _0024GKA;
		}
		[CompilerGenerated]
		set
		{
			_0024GKA = value;
		}
	}

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024hKA;
		}
		[CompilerGenerated]
		set
		{
			_0024hKA = value;
		}
	}

	public int PrayBuffId
	{
		[CompilerGenerated]
		get
		{
			return _0024HKA;
		}
		[CompilerGenerated]
		set
		{
			_0024HKA = value;
		}
	}
}
