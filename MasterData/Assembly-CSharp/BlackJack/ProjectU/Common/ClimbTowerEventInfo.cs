using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerEventInfo
{
	[CompilerGenerated]
	private int _0024bDA;

	[CompilerGenerated]
	private bool _0024BDA;

	public List<int> TreasureCardDropCards = new List<int>();

	public List<int> TreasureCardStoreItems = new List<int>();

	public List<int> TreasureCardStoreItemsForSale = new List<int>();

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024bDA;
		}
		[CompilerGenerated]
		set
		{
			_0024bDA = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024BDA;
		}
		[CompilerGenerated]
		set
		{
			_0024BDA = value;
		}
	}
}
