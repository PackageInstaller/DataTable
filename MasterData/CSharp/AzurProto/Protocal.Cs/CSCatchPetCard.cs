using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCatchPetCard : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__clientParam;

	private uint? __pbn__itemId;

	private bool? __pbn__isCreate;

	private uint? __pbn__catchKey;

	[ProtoMember(1, Name = "client_param")]
	public ulong clientParam
	{
		get
		{
			return __pbn__clientParam.GetValueOrDefault();
		}
		set
		{
			__pbn__clientParam = value;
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

	[ProtoMember(3, Name = "is_create")]
	public bool isCreate
	{
		get
		{
			return __pbn__isCreate == true;
		}
		set
		{
			__pbn__isCreate = value;
		}
	}

	[ProtoMember(4, Name = "catch_key")]
	public uint catchKey
	{
		get
		{
			return __pbn__catchKey.GetValueOrDefault();
		}
		set
		{
			__pbn__catchKey = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetClientParam(ulong clientParam)
	{
		if (!ProtoPoolBase.CheckDefault(clientParam))
		{
			this.clientParam = clientParam;
		}
	}

	public bool ShouldSerializeClientParam()
	{
		return __pbn__clientParam.HasValue;
	}

	public void ResetClientParam()
	{
		__pbn__clientParam = null;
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

	public void SetIsCreate(bool isCreate)
	{
		if (!ProtoPoolBase.CheckDefault(isCreate))
		{
			this.isCreate = isCreate;
		}
	}

	public bool ShouldSerializeIsCreate()
	{
		return __pbn__isCreate.HasValue;
	}

	public void ResetIsCreate()
	{
		__pbn__isCreate = null;
	}

	public void SetCatchKey(uint catchKey)
	{
		if (!ProtoPoolBase.CheckDefault(catchKey))
		{
			this.catchKey = catchKey;
		}
	}

	public bool ShouldSerializeCatchKey()
	{
		return __pbn__catchKey.HasValue;
	}

	public void ResetCatchKey()
	{
		__pbn__catchKey = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetClientParam();
		ResetItemId();
		ResetIsCreate();
		ResetCatchKey();
	}
}
