using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCListMails : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__cursor;

	private bool? __pbn__hasMore;

	private ulong? __pbn__mailboxVersion;

	private MailOperationCode? __pbn__code;

	[ProtoMember(1, Name = "mails")]
	public List<MailView> mails { get; } = new List<MailView>();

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

	[ProtoMember(3, Name = "has_more")]
	public bool hasMore
	{
		get
		{
			return __pbn__hasMore == true;
		}
		set
		{
			__pbn__hasMore = value;
		}
	}

	[ProtoMember(4, Name = "mailbox_version")]
	public ulong mailboxVersion
	{
		get
		{
			return __pbn__mailboxVersion.GetValueOrDefault();
		}
		set
		{
			__pbn__mailboxVersion = value;
		}
	}

	[ProtoMember(5, Name = "summary")]
	public MailboxSummary summary { get; set; }

	[ProtoMember(6, Name = "code")]
	[DefaultValue(MailOperationCode.MailOperationOk)]
	public MailOperationCode code
	{
		get
		{
			return __pbn__code.GetValueOrDefault();
		}
		set
		{
			__pbn__code = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetHasMore(bool hasMore)
	{
		if (!ProtoPoolBase.CheckDefault(hasMore))
		{
			this.hasMore = hasMore;
		}
	}

	public bool ShouldSerializeHasMore()
	{
		return __pbn__hasMore.HasValue;
	}

	public void ResetHasMore()
	{
		__pbn__hasMore = null;
	}

	public void SetMailboxVersion(ulong mailboxVersion)
	{
		if (!ProtoPoolBase.CheckDefault(mailboxVersion))
		{
			this.mailboxVersion = mailboxVersion;
		}
	}

	public bool ShouldSerializeMailboxVersion()
	{
		return __pbn__mailboxVersion.HasValue;
	}

	public void ResetMailboxVersion()
	{
		__pbn__mailboxVersion = null;
	}

	public void SetCode(MailOperationCode code)
	{
		if (!ProtoPoolBase.CheckDefault(in code))
		{
			this.code = code;
		}
	}

	public bool ShouldSerializeCode()
	{
		return __pbn__code.HasValue;
	}

	public void ResetCode()
	{
		__pbn__code = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (MailView mail in mails)
		{
			if (mail != null)
			{
				ProtoFactory.Recycle(mail);
			}
		}
		mails.Clear();
		ResetCursor();
		ResetHasMore();
		ResetMailboxVersion();
		if (summary != null)
		{
			ProtoFactory.Recycle(summary);
			summary = null;
		}
		ResetCode();
	}
}
