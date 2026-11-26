using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerPlanInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__seedId;

	private uint? __pbn__planNum;

	[ProtoMember(1, Name = "seed_id")]
	public uint seedId
	{
		get
		{
			return __pbn__seedId.GetValueOrDefault();
		}
		set
		{
			__pbn__seedId = value;
		}
	}

	[ProtoMember(2, Name = "plan_num")]
	public uint planNum
	{
		get
		{
			return __pbn__planNum.GetValueOrDefault();
		}
		set
		{
			__pbn__planNum = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSeedId(uint seedId)
	{
		if (!ProtoPoolBase.CheckDefault(seedId))
		{
			this.seedId = seedId;
		}
	}

	public bool ShouldSerializeSeedId()
	{
		return __pbn__seedId.HasValue;
	}

	public void ResetSeedId()
	{
		__pbn__seedId = null;
	}

	public void SetPlanNum(uint planNum)
	{
		if (!ProtoPoolBase.CheckDefault(planNum))
		{
			this.planNum = planNum;
		}
	}

	public bool ShouldSerializePlanNum()
	{
		return __pbn__planNum.HasValue;
	}

	public void ResetPlanNum()
	{
		__pbn__planNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSeedId();
		ResetPlanNum();
	}
}
