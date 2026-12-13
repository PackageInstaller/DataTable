using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GiftStoreCollectionItemCustomParams
{
	public List<int> SelectIndexes = new List<int>();

	[CompilerGenerated]
	private long _0024RhA;

	[CompilerGenerated]
	private string _0024shA;

	public long InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024RhA;
		}
		[CompilerGenerated]
		set
		{
			_0024RhA = value;
		}
	}

	public string chargeId
	{
		[CompilerGenerated]
		get
		{
			return _0024shA;
		}
		[CompilerGenerated]
		set
		{
			_0024shA = value;
		}
	}
}
