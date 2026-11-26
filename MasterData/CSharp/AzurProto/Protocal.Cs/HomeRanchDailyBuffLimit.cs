using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeRanchDailyBuffLimit : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__buffType;

	private uint? __pbn__used;

	[ProtoMember(1, Name = "buff_type")]
	public uint buffType
	{
		get
		{
			return __pbn__buffType.GetValueOrDefault();
		}
		set
		{
			__pbn__buffType = value;
		}
	}

	[ProtoMember(2, Name = "used")]
	public uint used
	{
		get
		{
			return __pbn__used.GetValueOrDefault();
		}
		set
		{
			__pbn__used = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBuffType(uint buffType)
	{
		if (!ProtoPoolBase.CheckDefault(buffType))
		{
			this.buffType = buffType;
		}
	}

	public bool ShouldSerializeBuffType()
	{
		return __pbn__buffType.HasValue;
	}

	public void ResetBuffType()
	{
		__pbn__buffType = null;
	}

	public void SetUsed(uint used)
	{
		if (!ProtoPoolBase.CheckDefault(used))
		{
			this.used = used;
		}
	}

	public bool ShouldSerializeUsed()
	{
		return __pbn__used.HasValue;
	}

	public void ResetUsed()
	{
		__pbn__used = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBuffType();
		ResetUsed();
	}
}
