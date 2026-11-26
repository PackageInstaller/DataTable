using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DailyFavorInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__sourceType;

	private uint? __pbn__favorVal;

	[ProtoMember(1, Name = "source_type")]
	public uint sourceType
	{
		get
		{
			return __pbn__sourceType.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceType = value;
		}
	}

	[ProtoMember(2, Name = "favor_val")]
	public uint favorVal
	{
		get
		{
			return __pbn__favorVal.GetValueOrDefault();
		}
		set
		{
			__pbn__favorVal = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSourceType(uint sourceType)
	{
		if (!ProtoPoolBase.CheckDefault(sourceType))
		{
			this.sourceType = sourceType;
		}
	}

	public bool ShouldSerializeSourceType()
	{
		return __pbn__sourceType.HasValue;
	}

	public void ResetSourceType()
	{
		__pbn__sourceType = null;
	}

	public void SetFavorVal(uint favorVal)
	{
		if (!ProtoPoolBase.CheckDefault(favorVal))
		{
			this.favorVal = favorVal;
		}
	}

	public bool ShouldSerializeFavorVal()
	{
		return __pbn__favorVal.HasValue;
	}

	public void ResetFavorVal()
	{
		__pbn__favorVal = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSourceType();
		ResetFavorVal();
	}
}
