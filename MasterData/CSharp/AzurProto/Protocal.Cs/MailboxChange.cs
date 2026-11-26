using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MailboxChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private MailboxChangeType? __pbn__type;

	private ulong? __pbn__mailId;

	[ProtoMember(1, Name = "type")]
	[DefaultValue(MailboxChangeType.MailboxChangeTypeUnspecified)]
	public MailboxChangeType type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(2, Name = "mail_id")]
	public ulong mailId
	{
		get
		{
			return __pbn__mailId.GetValueOrDefault();
		}
		set
		{
			__pbn__mailId = value;
		}
	}

	[ProtoMember(3, Name = "mail")]
	public MailView mail { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(MailboxChangeType type)
	{
		if (!ProtoPoolBase.CheckDefault(in type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetMailId(ulong mailId)
	{
		if (!ProtoPoolBase.CheckDefault(mailId))
		{
			this.mailId = mailId;
		}
	}

	public bool ShouldSerializeMailId()
	{
		return __pbn__mailId.HasValue;
	}

	public void ResetMailId()
	{
		__pbn__mailId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetMailId();
		if (mail != null)
		{
			ProtoFactory.Recycle(mail);
			mail = null;
		}
	}
}
