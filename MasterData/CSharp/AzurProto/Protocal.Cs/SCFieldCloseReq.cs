using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCFieldCloseReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__fieldId;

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetFieldId();
	}
}
