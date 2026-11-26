using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCTechnologyTypeSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__syncType;

	[ProtoMember(1, Name = "info")]
	public TechnologyTypeList info { get; set; }

	[ProtoMember(2, Name = "sync_type")]
	public uint syncType
	{
		get
		{
			return __pbn__syncType.GetValueOrDefault();
		}
		set
		{
			__pbn__syncType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSyncType(uint syncType)
	{
		if (!ProtoPoolBase.CheckDefault(syncType))
		{
			this.syncType = syncType;
		}
	}

	public bool ShouldSerializeSyncType()
	{
		return __pbn__syncType.HasValue;
	}

	public void ResetSyncType()
	{
		__pbn__syncType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (info != null)
		{
			ProtoFactory.Recycle(info);
			info = null;
		}
		ResetSyncType();
	}
}
