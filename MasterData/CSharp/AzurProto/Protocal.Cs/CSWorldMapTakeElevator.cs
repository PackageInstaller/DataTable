using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldMapTakeElevator : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__objId;

	private uint? __pbn__floor;

	[ProtoMember(1, Name = "obj_id")]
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

	[ProtoMember(2, Name = "floor")]
	public uint floor
	{
		get
		{
			return __pbn__floor.GetValueOrDefault();
		}
		set
		{
			__pbn__floor = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetFloor(uint floor)
	{
		if (!ProtoPoolBase.CheckDefault(floor))
		{
			this.floor = floor;
		}
	}

	public bool ShouldSerializeFloor()
	{
		return __pbn__floor.HasValue;
	}

	public void ResetFloor()
	{
		__pbn__floor = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetObjId();
		ResetFloor();
	}
}
