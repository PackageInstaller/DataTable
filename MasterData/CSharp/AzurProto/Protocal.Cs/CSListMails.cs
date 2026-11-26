using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSListMails : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private MailListType? __pbn__listType;

	private byte[] __pbn__cursor;

	private uint? __pbn__limit;

	private ulong? __pbn__knownMailboxVersion;

	[ProtoMember(1, Name = "list_type")]
	[DefaultValue(MailListType.MailListTypeUnspecified)]
	public MailListType listType
	{
		get
		{
			return __pbn__listType.GetValueOrDefault();
		}
		set
		{
			__pbn__listType = value;
		}
	}

	[ProtoMember(2, Name = "cursor")]
	public byte[] cursor
	{
		get
		{
			return __pbn__cursor;
		}
		set
		{
			__pbn__cursor = value;
		}
	}

	[ProtoMember(3, Name = "limit")]
	public uint limit
	{
		get
		{
			return __pbn__limit.GetValueOrDefault();
		}
		set
		{
			__pbn__limit = value;
		}
	}

	[ProtoMember(4, Name = "known_mailbox_version")]
	public ulong knownMailboxVersion
	{
		get
		{
			return __pbn__knownMailboxVersion.GetValueOrDefault();
		}
		set
		{
			__pbn__knownMailboxVersion = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetListType(MailListType listType)
	{
		if (!ProtoPoolBase.CheckDefault(in listType))
		{
			this.listType = listType;
		}
	}

	public bool ShouldSerializeListType()
	{
		return __pbn__listType.HasValue;
	}

	public void ResetListType()
	{
		__pbn__listType = null;
	}

	public void SetCursor(byte[] cursor)
	{
		if (!ProtoPoolBase.CheckDefault(cursor))
		{
			this.cursor = cursor;
		}
	}

	public bool ShouldSerializeCursor()
	{
		return __pbn__cursor != null;
	}

	public void ResetCursor()
	{
		__pbn__cursor = null;
	}

	public void SetLimit(uint limit)
	{
		if (!ProtoPoolBase.CheckDefault(limit))
		{
			this.limit = limit;
		}
	}

	public bool ShouldSerializeLimit()
	{
		return __pbn__limit.HasValue;
	}

	public void ResetLimit()
	{
		__pbn__limit = null;
	}

	public void SetKnownMailboxVersion(ulong knownMailboxVersion)
	{
		if (!ProtoPoolBase.CheckDefault(knownMailboxVersion))
		{
			this.knownMailboxVersion = knownMailboxVersion;
		}
	}

	public bool ShouldSerializeKnownMailboxVersion()
	{
		return __pbn__knownMailboxVersion.HasValue;
	}

	public void ResetKnownMailboxVersion()
	{
		__pbn__knownMailboxVersion = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetListType();
		ResetCursor();
		ResetLimit();
		ResetKnownMailboxVersion();
	}
}
