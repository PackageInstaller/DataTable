using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GiftStoreCollectionItemCustomParams
{
	public List<int> SelectIndexes = new List<int>();

	[CompilerGenerated]
	private long _0024UhA;

	[CompilerGenerated]
	private string _0024vhA;

	public long InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024UhA;
		}
		[CompilerGenerated]
		set
		{
			_0024UhA = value;
		}
	}

	public string chargeId
	{
		[CompilerGenerated]
		get
		{
			return _0024vhA;
		}
		[CompilerGenerated]
		set
		{
			_0024vhA = value;
		}
	}
}
