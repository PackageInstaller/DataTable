using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSChatRoomNum : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__chatType;

	[ProtoMember(1, Name = "chat_type")]
	public uint chatType
	{
		get
		{
			return __pbn__chatType.GetValueOrDefault();
		}
		set
		{
			__pbn__chatType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetChatType(uint chatType)
	{
		if (!ProtoPoolBase.CheckDefault(chatType))
		{
			this.chatType = chatType;
		}
	}

	public bool ShouldSerializeChatType()
	{
		return __pbn__chatType.HasValue;
	}

	public void ResetChatType()
	{
		__pbn__chatType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetChatType();
	}
}
