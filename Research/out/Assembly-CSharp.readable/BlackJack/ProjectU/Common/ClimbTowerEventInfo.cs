using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerEventInfo
{
	[CompilerGenerated]
	private int _0024tDA;

	[CompilerGenerated]
	private bool _0024TDA;

	public List<int> TreasureCardDropCards = new List<int>();

	public List<int> TreasureCardStoreItems = new List<int>();

	public List<int> TreasureCardStoreItemsForSale = new List<int>();

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024tDA;
		}
		[CompilerGenerated]
		set
		{
			_0024tDA = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024TDA;
		}
		[CompilerGenerated]
		set
		{
			_0024TDA = value;
		}
	}
}
