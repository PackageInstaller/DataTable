using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSFishSet : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__baitId;

	private uint? __pbn__rodId;

	[ProtoMember(1, Name = "bait_id")]
	public uint baitId
	{
		get
		{
			return __pbn__baitId.GetValueOrDefault();
		}
		set
		{
			__pbn__baitId = value;
		}
	}

	[ProtoMember(2, Name = "rod_id")]
	public uint rodId
	{
		get
		{
			return __pbn__rodId.GetValueOrDefault();
		}
		set
		{
			__pbn__rodId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBaitId(uint baitId)
	{
		if (!ProtoPoolBase.CheckDefault(baitId))
		{
			this.baitId = baitId;
		}
	}

	public bool ShouldSerializeBaitId()
	{
		return __pbn__baitId.HasValue;
	}

	public void ResetBaitId()
	{
		__pbn__baitId = null;
	}

	public void SetRodId(uint rodId)
	{
		if (!ProtoPoolBase.CheckDefault(rodId))
		{
			this.rodId = rodId;
		}
	}

	public bool ShouldSerializeRodId()
	{
		return __pbn__rodId.HasValue;
	}

	public void ResetRodId()
	{
		__pbn__rodId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBaitId();
		ResetRodId();
	}
}
