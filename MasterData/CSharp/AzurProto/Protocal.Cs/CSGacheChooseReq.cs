using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSGacheChooseReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__poolId;

	private uint? __pbn__itemId;

	[ProtoMember(1, Name = "pool_id")]
	public uint poolId
	{
		get
		{
			return __pbn__poolId.GetValueOrDefault();
		}
		set
		{
			__pbn__poolId = value;
		}
	}

	[ProtoMember(2, Name = "item_id")]
	public uint itemId
	{
		get
		{
			return __pbn__itemId.GetValueOrDefault();
		}
		set
		{
			__pbn__itemId = value;
		}
	}

	[ProtoMember(3, Name = "item_id_repeated")]
	public uint[] itemIdRepeateds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPoolId(uint poolId)
	{
		if (!ProtoPoolBase.CheckDefault(poolId))
		{
			this.poolId = poolId;
		}
	}

	public bool ShouldSerializePoolId()
	{
		return __pbn__poolId.HasValue;
	}

	public void ResetPoolId()
	{
		__pbn__poolId = null;
	}

	public void SetItemId(uint itemId)
	{
		if (!ProtoPoolBase.CheckDefault(itemId))
		{
			this.itemId = itemId;
		}
	}

	public bool ShouldSerializeItemId()
	{
		return __pbn__itemId.HasValue;
	}

	public void ResetItemId()
	{
		__pbn__itemId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPoolId();
		ResetItemId();
		itemIdRepeateds = null;
	}
}
