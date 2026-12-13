using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class StorySummaryEntryOfClientInfo
{
	[CompilerGenerated]
	private readonly Dictionary<int, StorySummaryCataLogOfClientInfo> _0024DsA;

	[CompilerGenerated]
	private readonly Dictionary<int, StorySummaryItemOfClientInfo> _0024esA;

	public Dictionary<int, StorySummaryCataLogOfClientInfo> FlatCataLogs
	{
		[CompilerGenerated]
		get
		{
			return _0024DsA;
		}
	}

	public Dictionary<int, StorySummaryItemOfClientInfo> ItemInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024esA;
		}
	}

	public StorySummaryEntryOfClientInfo()
	{
		_0024DsA = new Dictionary<int, StorySummaryCataLogOfClientInfo>();
		_0024esA = new Dictionary<int, StorySummaryItemOfClientInfo>();
	}
}
