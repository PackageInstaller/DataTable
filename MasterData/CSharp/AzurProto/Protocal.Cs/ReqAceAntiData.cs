using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ReqAceAntiData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dataType;

	[ProtoMember(1, Name = "data_type")]
	public uint dataType
	{
		get
		{
			return __pbn__dataType.GetValueOrDefault();
		}
		set
		{
			__pbn__dataType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDataType(uint dataType)
	{
		if (!ProtoPoolBase.CheckDefault(dataType))
		{
			this.dataType = dataType;
		}
	}

	public bool ShouldSerializeDataType()
	{
		return __pbn__dataType.HasValue;
	}

	public void ResetDataType()
	{
		__pbn__dataType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDataType();
	}
}
