using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSAnnivStatReport : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "events")]
	public List<AnnivClientEvent> events { get; } = new List<AnnivClientEvent>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (AnnivClientEvent @event in events)
		{
			if (@event != null)
			{
				ProtoFactory.Recycle(@event);
			}
		}
		events.Clear();
	}
}
