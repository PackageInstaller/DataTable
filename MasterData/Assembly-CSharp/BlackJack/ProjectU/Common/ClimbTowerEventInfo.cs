using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerEventInfo
{
	[CompilerGenerated]
	private int _0024ydA;

	[CompilerGenerated]
	private bool _0024YdA;

	public List<int> TreasureCardDropCards = new List<int>();

	public List<int> TreasureCardStoreItems = new List<int>();

	public List<int> TreasureCardStoreItemsForSale = new List<int>();

	public int EventId
	{
		[CompilerGenerated]
		get
		{
			return _0024ydA;
		}
		[CompilerGenerated]
		set
		{
			_0024ydA = value;
		}
	}

	public bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return _0024YdA;
		}
		[CompilerGenerated]
		set
		{
			_0024YdA = value;
		}
	}
}
