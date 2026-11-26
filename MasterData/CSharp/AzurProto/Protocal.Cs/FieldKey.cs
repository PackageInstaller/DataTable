using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FieldKey : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__fieldId;

	private uint? __pbn__blockId;

	[ProtoMember(1, Name = "field_id")]
	public uint fieldId
	{
		get
		{
			return __pbn__fieldId.GetValueOrDefault();
		}
		set
		{
			__pbn__fieldId = value;
		}
	}

	[ProtoMember(2, Name = "block_id")]
	public uint blockId
	{
		get
		{
			return __pbn__blockId.GetValueOrDefault();
		}
		set
		{
			__pbn__blockId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFieldId(uint fieldId)
	{
		if (!ProtoPoolBase.CheckDefault(fieldId))
		{
			this.fieldId = fieldId;
		}
	}

	public bool ShouldSerializeFieldId()
	{
		return __pbn__fieldId.HasValue;
	}

	public void ResetFieldId()
	{
		__pbn__fieldId = null;
	}

	public void SetBlockId(uint blockId)
	{
		if (!ProtoPoolBase.CheckDefault(blockId))
		{
			this.blockId = blockId;
		}
	}

	public bool ShouldSerializeBlockId()
	{
		return __pbn__blockId.HasValue;
	}

	public void ResetBlockId()
	{
		__pbn__blockId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetFieldId();
		ResetBlockId();
	}
}
