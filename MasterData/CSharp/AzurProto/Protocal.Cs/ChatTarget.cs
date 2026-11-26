using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ChatTarget : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__tid;

	private uint? __pbn__chatType;

	private bool? __pbn__shield;

	[ProtoMember(1, Name = "tid")]
	public ulong tid
	{
		get
		{
			return __pbn__tid.GetValueOrDefault();
		}
		set
		{
			__pbn__tid = value;
		}
	}

	[ProtoMember(2, Name = "chat_type")]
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

	[ProtoMember(3, Name = "shield")]
	public bool shield
	{
		get
		{
			return __pbn__shield == true;
		}
		set
		{
			__pbn__shield = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTid(ulong tid)
	{
		if (!ProtoPoolBase.CheckDefault(tid))
		{
			this.tid = tid;
		}
	}

	public bool ShouldSerializeTid()
	{
		return __pbn__tid.HasValue;
	}

	public void ResetTid()
	{
		__pbn__tid = null;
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

	public void SetShield(bool shield)
	{
		if (!ProtoPoolBase.CheckDefault(shield))
		{
			this.shield = shield;
		}
	}

	public bool ShouldSerializeShield()
	{
		return __pbn__shield.HasValue;
	}

	public void ResetShield()
	{
		__pbn__shield = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTid();
		ResetChatType();
		ResetShield();
	}
}
