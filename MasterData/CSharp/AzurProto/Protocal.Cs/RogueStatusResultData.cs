using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueStatusResultData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "events")]
	public List<RogueStatusResultInfo> events { get; } = new List<RogueStatusResultInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (RogueStatusResultInfo @event in events)
		{
			if (@event != null)
			{
				ProtoFactory.Recycle(@event);
			}
		}
		events.Clear();
	}
}
