using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeBuff : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__buffId;

	private uint? __pbn__buffVal;

	[ProtoMember(1, Name = "buff_id")]
	public uint buffId
	{
		get
		{
			return __pbn__buffId.GetValueOrDefault();
		}
		set
		{
			__pbn__buffId = value;
		}
	}

	[ProtoMember(2, Name = "buff_val")]
	public uint buffVal
	{
		get
		{
			return __pbn__buffVal.GetValueOrDefault();
		}
		set
		{
			__pbn__buffVal = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBuffId(uint buffId)
	{
		if (!ProtoPoolBase.CheckDefault(buffId))
		{
			this.buffId = buffId;
		}
	}

	public bool ShouldSerializeBuffId()
	{
		return __pbn__buffId.HasValue;
	}

	public void ResetBuffId()
	{
		__pbn__buffId = null;
	}

	public void SetBuffVal(uint buffVal)
	{
		if (!ProtoPoolBase.CheckDefault(buffVal))
		{
			this.buffVal = buffVal;
		}
	}

	public bool ShouldSerializeBuffVal()
	{
		return __pbn__buffVal.HasValue;
	}

	public void ResetBuffVal()
	{
		__pbn__buffVal = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBuffId();
		ResetBuffVal();
	}
}
