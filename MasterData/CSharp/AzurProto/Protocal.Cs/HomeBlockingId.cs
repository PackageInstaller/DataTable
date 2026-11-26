using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeBlockingId : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__floorId;

	private uint? __pbn__blockingId;

	[ProtoMember(1, Name = "floor_id")]
	public uint floorId
	{
		get
		{
			return __pbn__floorId.GetValueOrDefault();
		}
		set
		{
			__pbn__floorId = value;
		}
	}

	[ProtoMember(2, Name = "blocking_id")]
	public uint blockingId
	{
		get
		{
			return __pbn__blockingId.GetValueOrDefault();
		}
		set
		{
			__pbn__blockingId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFloorId(uint floorId)
	{
		if (!ProtoPoolBase.CheckDefault(floorId))
		{
			this.floorId = floorId;
		}
	}

	public bool ShouldSerializeFloorId()
	{
		return __pbn__floorId.HasValue;
	}

	public void ResetFloorId()
	{
		__pbn__floorId = null;
	}

	public void SetBlockingId(uint blockingId)
	{
		if (!ProtoPoolBase.CheckDefault(blockingId))
		{
			this.blockingId = blockingId;
		}
	}

	public bool ShouldSerializeBlockingId()
	{
		return __pbn__blockingId.HasValue;
	}

	public void ResetBlockingId()
	{
		__pbn__blockingId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetFloorId();
		ResetBlockingId();
	}
}
