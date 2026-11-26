using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCHistoryReport : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "info")]
	public List<HistoryReportBase> infoes { get; } = new List<HistoryReportBase>();

	[ProtoMember(2, Name = "extra_info")]
	public ExchangeExtraAward extraInfo { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (HistoryReportBase info in infoes)
		{
			if (info != null)
			{
				ProtoFactory.Recycle(info);
			}
		}
		infoes.Clear();
		if (extraInfo != null)
		{
			ProtoFactory.Recycle(extraInfo);
			extraInfo = null;
		}
	}
}
