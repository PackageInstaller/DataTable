using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCChatRoomSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__chatType;

	private ulong? __pbn__sysId;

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

	[ProtoMember(2)]
	public ulong sysId
	{
		get
		{
			return __pbn__sysId.GetValueOrDefault();
		}
		set
		{
			__pbn__sysId = value;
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

	public void SetSysId(ulong sysId)
	{
		if (!ProtoPoolBase.CheckDefault(sysId))
		{
			this.sysId = sysId;
		}
	}

	public bool ShouldSerializeSysId()
	{
		return __pbn__sysId.HasValue;
	}

	public void ResetSysId()
	{
		__pbn__sysId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetChatType();
		ResetSysId();
	}
}
