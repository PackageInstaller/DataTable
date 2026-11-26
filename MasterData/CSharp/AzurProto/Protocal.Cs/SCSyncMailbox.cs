using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCSyncMailbox : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__lastVersion;

	private bool? __pbn__hasMore;

	private ulong? __pbn__mailboxVersion;

	private MailOperationCode? __pbn__code;

	[ProtoMember(1, Name = "deltas")]
	public List<MailboxDelta> deltas { get; } = new List<MailboxDelta>();

	[ProtoMember(2, Name = "last_version")]
	public ulong lastVersion
	{
		get
		{
			return __pbn__lastVersion.GetValueOrDefault();
		}
		set
		{
			__pbn__lastVersion = value;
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

	[ProtoMember(5, Name = "code")]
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

	public void SetLastVersion(ulong lastVersion)
	{
		if (!ProtoPoolBase.CheckDefault(lastVersion))
		{
			this.lastVersion = lastVersion;
		}
	}

	public bool ShouldSerializeLastVersion()
	{
		return __pbn__lastVersion.HasValue;
	}

	public void ResetLastVersion()
	{
		__pbn__lastVersion = null;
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
		foreach (MailboxDelta delta in deltas)
		{
			if (delta != null)
			{
				ProtoFactory.Recycle(delta);
			}
		}
		deltas.Clear();
		ResetLastVersion();
		ResetHasMore();
		ResetMailboxVersion();
		ResetCode();
	}
}
