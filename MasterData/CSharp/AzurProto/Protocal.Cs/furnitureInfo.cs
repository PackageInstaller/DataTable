using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class furnitureInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__furnitureId;

	private uint? __pbn__state;

	[ProtoMember(1, Name = "furniture_id")]
	public uint furnitureId
	{
		get
		{
			return __pbn__furnitureId.GetValueOrDefault();
		}
		set
		{
			__pbn__furnitureId = value;
		}
	}

	[ProtoMember(2, Name = "state")]
	public uint state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFurnitureId(uint furnitureId)
	{
		if (!ProtoPoolBase.CheckDefault(furnitureId))
		{
			this.furnitureId = furnitureId;
		}
	}

	public bool ShouldSerializeFurnitureId()
	{
		return __pbn__furnitureId.HasValue;
	}

	public void ResetFurnitureId()
	{
		__pbn__furnitureId = null;
	}

	public void SetState(uint state)
	{
		if (!ProtoPoolBase.CheckDefault(state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetFurnitureId();
		ResetState();
	}
}
