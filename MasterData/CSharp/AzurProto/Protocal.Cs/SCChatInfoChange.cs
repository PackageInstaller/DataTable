using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCChatInfoChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(2, Name = "target")]
	public ChatTarget target { get; set; }

	[ProtoMember(3, Name = "chat")]
	public ChatInfo chat { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (target != null)
		{
			ProtoFactory.Recycle(target);
			target = null;
		}
		if (chat != null)
		{
			ProtoFactory.Recycle(chat);
			chat = null;
		}
	}
}
