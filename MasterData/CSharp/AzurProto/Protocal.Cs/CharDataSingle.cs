using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CharDataSingle : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__typeId;

	[ProtoMember(1, Name = "type_id")]
	public uint typeId
	{
		get
		{
			return __pbn__typeId.GetValueOrDefault();
		}
		set
		{
			__pbn__typeId = value;
		}
	}

	[ProtoMember(2, Name = "record_id")]
	public uint[] recordIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTypeId(uint typeId)
	{
		if (!ProtoPoolBase.CheckDefault(typeId))
		{
			this.typeId = typeId;
		}
	}

	public bool ShouldSerializeTypeId()
	{
		return __pbn__typeId.HasValue;
	}

	public void ResetTypeId()
	{
		__pbn__typeId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTypeId();
		recordIds = null;
	}
}
