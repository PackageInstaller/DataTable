using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCRogueLikeEventSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "event_data")]
	public RogueLikeEvent eventData { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (eventData != null)
		{
			ProtoFactory.Recycle(eventData);
			eventData = null;
		}
	}
}
