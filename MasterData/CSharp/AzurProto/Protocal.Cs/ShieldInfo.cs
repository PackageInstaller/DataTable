using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ShieldInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private int? __pbn__val;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "val")]
	public int val
	{
		get
		{
			return __pbn__val.GetValueOrDefault();
		}
		set
		{
			__pbn__val = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetVal(int val)
	{
		if (!ProtoPoolBase.CheckDefault(val))
		{
			this.val = val;
		}
	}

	public bool ShouldSerializeVal()
	{
		return __pbn__val.HasValue;
	}

	public void ResetVal()
	{
		__pbn__val = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetVal();
	}
}
