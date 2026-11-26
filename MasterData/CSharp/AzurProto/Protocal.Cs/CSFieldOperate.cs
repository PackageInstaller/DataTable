using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSFieldOperate : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__fieldType;

	[ProtoMember(1, Name = "locate")]
	public HomeBuildLocate locate { get; set; }

	[ProtoMember(2, Name = "field_type")]
	public uint fieldType
	{
		get
		{
			return __pbn__fieldType.GetValueOrDefault();
		}
		set
		{
			__pbn__fieldType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFieldType(uint fieldType)
	{
		if (!ProtoPoolBase.CheckDefault(fieldType))
		{
			this.fieldType = fieldType;
		}
	}

	public bool ShouldSerializeFieldType()
	{
		return __pbn__fieldType.HasValue;
	}

	public void ResetFieldType()
	{
		__pbn__fieldType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (locate != null)
		{
			ProtoFactory.Recycle(locate);
			locate = null;
		}
		ResetFieldType();
	}
}
