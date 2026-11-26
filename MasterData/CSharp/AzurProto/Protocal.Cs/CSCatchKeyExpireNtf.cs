using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCatchKeyExpireNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__catchKey;

	private int? __pbn__itemId;

	private uint? __pbn__error;

	[ProtoMember(1, Name = "catch_key")]
	public int catchKey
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

	[ProtoMember(2, Name = "item_id")]
	public int itemId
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

	[ProtoMember(3, Name = "error")]
	public uint error
	{
		get
		{
			return __pbn__error.GetValueOrDefault();
		}
		set
		{
			__pbn__error = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCatchKey(int catchKey)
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

	public void SetItemId(int itemId)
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

	public void SetError(uint error)
	{
		if (!ProtoPoolBase.CheckDefault(error))
		{
			this.error = error;
		}
	}

	public bool ShouldSerializeError()
	{
		return __pbn__error.HasValue;
	}

	public void ResetError()
	{
		__pbn__error = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCatchKey();
		ResetItemId();
		ResetError();
	}
}
