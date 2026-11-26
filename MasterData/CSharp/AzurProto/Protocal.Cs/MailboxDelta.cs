using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MailboxDelta : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__baseVersion;

	private ulong? __pbn__mailboxVersion;

	private bool? __pbn__resetRequired;

	[ProtoMember(1, Name = "base_version")]
	public ulong baseVersion
	{
		get
		{
			return __pbn__baseVersion.GetValueOrDefault();
		}
		set
		{
			__pbn__baseVersion = value;
		}
	}

	[ProtoMember(2, Name = "mailbox_version")]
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

	[ProtoMember(3, Name = "summary")]
	public MailboxSummary summary { get; set; }

	[ProtoMember(4, Name = "changes")]
	public List<MailboxChange> changes { get; } = new List<MailboxChange>();

	[ProtoMember(5, Name = "reset_required")]
	public bool resetRequired
	{
		get
		{
			return __pbn__resetRequired == true;
		}
		set
		{
			__pbn__resetRequired = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBaseVersion(ulong baseVersion)
	{
		if (!ProtoPoolBase.CheckDefault(baseVersion))
		{
			this.baseVersion = baseVersion;
		}
	}

	public bool ShouldSerializeBaseVersion()
	{
		return __pbn__baseVersion.HasValue;
	}

	public void ResetBaseVersion()
	{
		__pbn__baseVersion = null;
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

	public void SetResetRequired(bool resetRequired)
	{
		if (!ProtoPoolBase.CheckDefault(resetRequired))
		{
			this.resetRequired = resetRequired;
		}
	}

	public bool ShouldSerializeResetRequired()
	{
		return __pbn__resetRequired.HasValue;
	}

	public void ResetResetRequired()
	{
		__pbn__resetRequired = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBaseVersion();
		ResetMailboxVersion();
		if (summary != null)
		{
			ProtoFactory.Recycle(summary);
			summary = null;
		}
		foreach (MailboxChange change in changes)
		{
			if (change != null)
			{
				ProtoFactory.Recycle(change);
			}
		}
		changes.Clear();
		ResetResetRequired();
	}
}
