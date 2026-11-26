using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSetPetBox : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	private uint? __pbn__boxId;

	private uint? __pbn__targetGuid;

	[ProtoMember(1, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "box_id")]
	public uint boxId
	{
		get
		{
			return __pbn__boxId.GetValueOrDefault();
		}
		set
		{
			__pbn__boxId = value;
		}
	}

	[ProtoMember(3, Name = "target_guid")]
	public uint targetGuid
	{
		get
		{
			return __pbn__targetGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__targetGuid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetBoxId(uint boxId)
	{
		if (!ProtoPoolBase.CheckDefault(boxId))
		{
			this.boxId = boxId;
		}
	}

	public bool ShouldSerializeBoxId()
	{
		return __pbn__boxId.HasValue;
	}

	public void ResetBoxId()
	{
		__pbn__boxId = null;
	}

	public void SetTargetGuid(uint targetGuid)
	{
		if (!ProtoPoolBase.CheckDefault(targetGuid))
		{
			this.targetGuid = targetGuid;
		}
	}

	public bool ShouldSerializeTargetGuid()
	{
		return __pbn__targetGuid.HasValue;
	}

	public void ResetTargetGuid()
	{
		__pbn__targetGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetBoxId();
		ResetTargetGuid();
	}
}
