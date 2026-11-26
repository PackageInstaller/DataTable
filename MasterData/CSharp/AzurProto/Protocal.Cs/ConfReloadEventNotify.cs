using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ConfReloadEventNotify : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "esc_bg")]
	public ConfReloadEventEscBg escBg { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (escBg != null)
		{
			ProtoFactory.Recycle(escBg);
			escBg = null;
		}
	}
}
