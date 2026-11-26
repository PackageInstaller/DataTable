using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCHomeExchangeInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "history")]
	public SCHistoryReport history { get; set; }

	[ProtoMember(2, Name = "order_board")]
	public SCExchangeOrderBoard orderBoard { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (history != null)
		{
			ProtoFactory.Recycle(history);
			history = null;
		}
		if (orderBoard != null)
		{
			ProtoFactory.Recycle(orderBoard);
			orderBoard = null;
		}
	}
}
