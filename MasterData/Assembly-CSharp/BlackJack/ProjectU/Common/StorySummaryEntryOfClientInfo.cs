using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class StorySummaryEntryOfClientInfo
{
	[CompilerGenerated]
	private readonly Dictionary<int, StorySummaryCataLogOfClientInfo> _0024oSA;

	[CompilerGenerated]
	private readonly Dictionary<int, StorySummaryItemOfClientInfo> _0024OSA;

	public Dictionary<int, StorySummaryCataLogOfClientInfo> FlatCataLogs
	{
		[CompilerGenerated]
		get
		{
			return _0024oSA;
		}
	}

	public Dictionary<int, StorySummaryItemOfClientInfo> ItemInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024OSA;
		}
	}

	public StorySummaryEntryOfClientInfo()
	{
		_0024oSA = new Dictionary<int, StorySummaryCataLogOfClientInfo>();
		_0024OSA = new Dictionary<int, StorySummaryItemOfClientInfo>();
	}
}
