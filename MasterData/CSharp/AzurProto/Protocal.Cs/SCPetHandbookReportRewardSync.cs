using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPetHandbookReportRewardSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__petId;

	private uint? __pbn__reportRewardTimes;

	private ulong? __pbn__petGuid;

	[ProtoMember(1, Name = "pet_id")]
	public uint petId
	{
		get
		{
			return __pbn__petId.GetValueOrDefault();
		}
		set
		{
			__pbn__petId = value;
		}
	}

	[ProtoMember(2, Name = "reward")]
	public Rewards reward { get; set; }

	[ProtoMember(3, Name = "report_reward_times")]
	public uint reportRewardTimes
	{
		get
		{
			return __pbn__reportRewardTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__reportRewardTimes = value;
		}
	}

	[ProtoMember(4, Name = "pet_guid")]
	public ulong petGuid
	{
		get
		{
			return __pbn__petGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__petGuid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPetId(uint petId)
	{
		if (!ProtoPoolBase.CheckDefault(petId))
		{
			this.petId = petId;
		}
	}

	public bool ShouldSerializePetId()
	{
		return __pbn__petId.HasValue;
	}

	public void ResetPetId()
	{
		__pbn__petId = null;
	}

	public void SetReportRewardTimes(uint reportRewardTimes)
	{
		if (!ProtoPoolBase.CheckDefault(reportRewardTimes))
		{
			this.reportRewardTimes = reportRewardTimes;
		}
	}

	public bool ShouldSerializeReportRewardTimes()
	{
		return __pbn__reportRewardTimes.HasValue;
	}

	public void ResetReportRewardTimes()
	{
		__pbn__reportRewardTimes = null;
	}

	public void SetPetGuid(ulong petGuid)
	{
		if (!ProtoPoolBase.CheckDefault(petGuid))
		{
			this.petGuid = petGuid;
		}
	}

	public bool ShouldSerializePetGuid()
	{
		return __pbn__petGuid.HasValue;
	}

	public void ResetPetGuid()
	{
		__pbn__petGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetId();
		if (reward != null)
		{
			ProtoFactory.Recycle(reward);
			reward = null;
		}
		ResetReportRewardTimes();
		ResetPetGuid();
	}
}
