using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSProductsOps : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private bool? __pbn__isAll;

	[ProtoMember(1, Name = "guid")]
	public uint guid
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

	[ProtoMember(2, Name = "product_guids")]
	public uint[] productGuids { get; set; }

	[ProtoMember(3, Name = "is_all")]
	public bool isAll
	{
		get
		{
			return __pbn__isAll == true;
		}
		set
		{
			__pbn__isAll = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(uint guid)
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

	public void SetIsAll(bool isAll)
	{
		if (!ProtoPoolBase.CheckDefault(isAll))
		{
			this.isAll = isAll;
		}
	}

	public bool ShouldSerializeIsAll()
	{
		return __pbn__isAll.HasValue;
	}

	public void ResetIsAll()
	{
		__pbn__isAll = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		productGuids = null;
		ResetIsAll();
	}
}
