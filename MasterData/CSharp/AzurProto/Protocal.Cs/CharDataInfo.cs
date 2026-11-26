using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CharDataInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dataId;

	private uint? __pbn__dataVal;

	[ProtoMember(1, Name = "data_id")]
	public uint dataId
	{
		get
		{
			return __pbn__dataId.GetValueOrDefault();
		}
		set
		{
			__pbn__dataId = value;
		}
	}

	[ProtoMember(2, Name = "data_val")]
	public uint dataVal
	{
		get
		{
			return __pbn__dataVal.GetValueOrDefault();
		}
		set
		{
			__pbn__dataVal = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDataId(uint dataId)
	{
		if (!ProtoPoolBase.CheckDefault(dataId))
		{
			this.dataId = dataId;
		}
	}

	public bool ShouldSerializeDataId()
	{
		return __pbn__dataId.HasValue;
	}

	public void ResetDataId()
	{
		__pbn__dataId = null;
	}

	public void SetDataVal(uint dataVal)
	{
		if (!ProtoPoolBase.CheckDefault(dataVal))
		{
			this.dataVal = dataVal;
		}
	}

	public bool ShouldSerializeDataVal()
	{
		return __pbn__dataVal.HasValue;
	}

	public void ResetDataVal()
	{
		__pbn__dataVal = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDataId();
		ResetDataVal();
	}
}
