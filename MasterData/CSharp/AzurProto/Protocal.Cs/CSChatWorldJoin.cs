using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSChatWorldJoin : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__sysId;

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
		ResetSysId();
	}
}
