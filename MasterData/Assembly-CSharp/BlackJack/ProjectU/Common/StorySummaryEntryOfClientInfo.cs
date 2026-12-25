using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class StorySummaryEntryOfClientInfo
{
	[CompilerGenerated]
	private readonly Dictionary<int, StorySummaryCataLogOfClientInfo> _0024htA;

	[CompilerGenerated]
	private readonly Dictionary<int, StorySummaryItemOfClientInfo> _0024HtA;

	public Dictionary<int, StorySummaryCataLogOfClientInfo> FlatCataLogs
	{
		[CompilerGenerated]
		get
		{
			return _0024htA;
		}
	}

	public Dictionary<int, StorySummaryItemOfClientInfo> ItemInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024HtA;
		}
	}

	public StorySummaryEntryOfClientInfo()
	{
		_0024htA = new Dictionary<int, StorySummaryCataLogOfClientInfo>();
		_0024HtA = new Dictionary<int, StorySummaryItemOfClientInfo>();
	}
}
