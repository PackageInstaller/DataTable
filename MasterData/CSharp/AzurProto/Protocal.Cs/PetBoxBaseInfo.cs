using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetBoxBaseInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private byte[] __pbn__boxName;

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

	[ProtoMember(2, Name = "box_name")]
	public byte[] boxName
	{
		get
		{
			return __pbn__boxName;
		}
		set
		{
			__pbn__boxName = value;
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

	public void SetBoxName(byte[] boxName)
	{
		if (!ProtoPoolBase.CheckDefault(boxName))
		{
			this.boxName = boxName;
		}
	}

	public bool ShouldSerializeBoxName()
	{
		return __pbn__boxName != null;
	}

	public void ResetBoxName()
	{
		__pbn__boxName = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetBoxName();
	}
}
