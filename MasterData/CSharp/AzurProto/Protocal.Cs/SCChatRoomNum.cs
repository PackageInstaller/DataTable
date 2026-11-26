using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCChatRoomNum : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__chatType;

	private uint? __pbn__count;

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

	[ProtoMember(2, Name = "count")]
	public uint count
	{
		get
		{
			return __pbn__count.GetValueOrDefault();
		}
		set
		{
			__pbn__count = value;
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

	public void SetCount(uint count)
	{
		if (!ProtoPoolBase.CheckDefault(count))
		{
			this.count = count;
		}
	}

	public bool ShouldSerializeCount()
	{
		return __pbn__count.HasValue;
	}

	public void ResetCount()
	{
		__pbn__count = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetChatType();
		ResetCount();
	}
}
