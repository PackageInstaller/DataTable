using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class OculusAreaInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__areaId;

	private uint? __pbn__submittedCount;

	private uint? __pbn__claimedStage;

	[ProtoMember(1, Name = "area_id")]
	public uint areaId
	{
		get
		{
			return __pbn__areaId.GetValueOrDefault();
		}
		set
		{
			__pbn__areaId = value;
		}
	}

	[ProtoMember(2, Name = "submitted_count")]
	public uint submittedCount
	{
		get
		{
			return __pbn__submittedCount.GetValueOrDefault();
		}
		set
		{
			__pbn__submittedCount = value;
		}
	}

	[ProtoMember(3, Name = "claimed_stage")]
	public uint claimedStage
	{
		get
		{
			return __pbn__claimedStage.GetValueOrDefault();
		}
		set
		{
			__pbn__claimedStage = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAreaId(uint areaId)
	{
		if (!ProtoPoolBase.CheckDefault(areaId))
		{
			this.areaId = areaId;
		}
	}

	public bool ShouldSerializeAreaId()
	{
		return __pbn__areaId.HasValue;
	}

	public void ResetAreaId()
	{
		__pbn__areaId = null;
	}

	public void SetSubmittedCount(uint submittedCount)
	{
		if (!ProtoPoolBase.CheckDefault(submittedCount))
		{
			this.submittedCount = submittedCount;
		}
	}

	public bool ShouldSerializeSubmittedCount()
	{
		return __pbn__submittedCount.HasValue;
	}

	public void ResetSubmittedCount()
	{
		__pbn__submittedCount = null;
	}

	public void SetClaimedStage(uint claimedStage)
	{
		if (!ProtoPoolBase.CheckDefault(claimedStage))
		{
			this.claimedStage = claimedStage;
		}
	}

	public bool ShouldSerializeClaimedStage()
	{
		return __pbn__claimedStage.HasValue;
	}

	public void ResetClaimedStage()
	{
		__pbn__claimedStage = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAreaId();
		ResetSubmittedCount();
		ResetClaimedStage();
	}
}
