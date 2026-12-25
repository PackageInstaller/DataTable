using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class MountainEventInfo
{
	[CompilerGenerated]
	private MountainEventNodeType _0024ZKA;

	[CompilerGenerated]
	private int _0024alA;

	public List<int> ShopItemIndexes = new List<int>();

	[CompilerGenerated]
	private int _0024AlA;

	public List<sbyte> DialogRewardIndexes = new List<sbyte>();

	public MountainEventNodeType EventType
	{
		[CompilerGenerated]
		get
		{
			return _0024ZKA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZKA = value;
		}
	}

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024alA;
		}
		[CompilerGenerated]
		set
		{
			_0024alA = value;
		}
	}

	public int PrayBuffId
	{
		[CompilerGenerated]
		get
		{
			return _0024AlA;
		}
		[CompilerGenerated]
		set
		{
			_0024AlA = value;
		}
	}
}
