using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class MountainEventInfo
{
	[CompilerGenerated]
	private MountainEventNodeType _0024wJA;

	[CompilerGenerated]
	private int _0024WJA;

	public List<int> ShopItemIndexes = new List<int>();

	[CompilerGenerated]
	private int _0024xJA;

	public List<sbyte> DialogRewardIndexes = new List<sbyte>();

	public MountainEventNodeType EventType
	{
		[CompilerGenerated]
		get
		{
			return _0024wJA;
		}
		[CompilerGenerated]
		set
		{
			_0024wJA = value;
		}
	}

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024WJA;
		}
		[CompilerGenerated]
		set
		{
			_0024WJA = value;
		}
	}

	public int PrayBuffId
	{
		[CompilerGenerated]
		get
		{
			return _0024xJA;
		}
		[CompilerGenerated]
		set
		{
			_0024xJA = value;
		}
	}
}
