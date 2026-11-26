using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldMapCommonRepair : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__repairId;

	private uint? __pbn__objId;

	[ProtoMember(1, Name = "repair_id")]
	public uint repairId
	{
		get
		{
			return __pbn__repairId.GetValueOrDefault();
		}
		set
		{
			__pbn__repairId = value;
		}
	}

	[ProtoMember(2, Name = "obj_id")]
	public uint objId
	{
		get
		{
			return __pbn__objId.GetValueOrDefault();
		}
		set
		{
			__pbn__objId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRepairId(uint repairId)
	{
		if (!ProtoPoolBase.CheckDefault(repairId))
		{
			this.repairId = repairId;
		}
	}

	public bool ShouldSerializeRepairId()
	{
		return __pbn__repairId.HasValue;
	}

	public void ResetRepairId()
	{
		__pbn__repairId = null;
	}

	public void SetObjId(uint objId)
	{
		if (!ProtoPoolBase.CheckDefault(objId))
		{
			this.objId = objId;
		}
	}

	public bool ShouldSerializeObjId()
	{
		return __pbn__objId.HasValue;
	}

	public void ResetObjId()
	{
		__pbn__objId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRepairId();
		ResetObjId();
	}
}
