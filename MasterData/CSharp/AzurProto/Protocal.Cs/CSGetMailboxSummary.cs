using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSGetMailboxSummary : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__knownMailboxVersion;

	[ProtoMember(1, Name = "known_mailbox_version")]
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
		ResetKnownMailboxVersion();
	}
}
