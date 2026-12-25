using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GiftStoreCollectionItemCustomParams
{
	public List<int> SelectIndexes = new List<int>();

	[CompilerGenerated]
	private long _0024MHA;

	[CompilerGenerated]
	private string _0024nHA;

	public long InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024MHA;
		}
		[CompilerGenerated]
		set
		{
			_0024MHA = value;
		}
	}

	public string chargeId
	{
		[CompilerGenerated]
		get
		{
			return _0024nHA;
		}
		[CompilerGenerated]
		set
		{
			_0024nHA = value;
		}
	}
}
