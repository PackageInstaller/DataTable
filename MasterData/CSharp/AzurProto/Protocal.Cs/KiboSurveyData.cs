using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboSurveyData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__kiboId;

	private uint? __pbn__num;

	[ProtoMember(1, Name = "kibo_id")]
	public uint kiboId
	{
		get
		{
			return __pbn__kiboId.GetValueOrDefault();
		}
		set
		{
			__pbn__kiboId = value;
		}
	}

	[ProtoMember(2, Name = "num")]
	public uint num
	{
		get
		{
			return __pbn__num.GetValueOrDefault();
		}
		set
		{
			__pbn__num = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetKiboId(uint kiboId)
	{
		if (!ProtoPoolBase.CheckDefault(kiboId))
		{
			this.kiboId = kiboId;
		}
	}

	public bool ShouldSerializeKiboId()
	{
		return __pbn__kiboId.HasValue;
	}

	public void ResetKiboId()
	{
		__pbn__kiboId = null;
	}

	public void SetNum(uint num)
	{
		if (!ProtoPoolBase.CheckDefault(num))
		{
			this.num = num;
		}
	}

	public bool ShouldSerializeNum()
	{
		return __pbn__num.HasValue;
	}

	public void ResetNum()
	{
		__pbn__num = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetKiboId();
		ResetNum();
	}
}
