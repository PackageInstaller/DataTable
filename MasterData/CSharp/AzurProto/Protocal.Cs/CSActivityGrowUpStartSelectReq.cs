using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSActivityGrowUpStartSelectReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__startingId;

	private uint? __pbn__startingDifficultLv;

	[ProtoMember(1, Name = "activity_id")]
	public uint activityId
	{
		get
		{
			return __pbn__activityId.GetValueOrDefault();
		}
		set
		{
			__pbn__activityId = value;
		}
	}

	[ProtoMember(2, Name = "starting_id")]
	public uint startingId
	{
		get
		{
			return __pbn__startingId.GetValueOrDefault();
		}
		set
		{
			__pbn__startingId = value;
		}
	}

	[ProtoMember(3, Name = "select_assist_char_ids")]
	public uint[] selectAssistCharIds { get; set; }

	[ProtoMember(4, Name = "starting_difficult_lv")]
	public uint startingDifficultLv
	{
		get
		{
			return __pbn__startingDifficultLv.GetValueOrDefault();
		}
		set
		{
			__pbn__startingDifficultLv = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetActivityId(uint activityId)
	{
		if (!ProtoPoolBase.CheckDefault(activityId))
		{
			this.activityId = activityId;
		}
	}

	public bool ShouldSerializeActivityId()
	{
		return __pbn__activityId.HasValue;
	}

	public void ResetActivityId()
	{
		__pbn__activityId = null;
	}

	public void SetStartingId(uint startingId)
	{
		if (!ProtoPoolBase.CheckDefault(startingId))
		{
			this.startingId = startingId;
		}
	}

	public bool ShouldSerializeStartingId()
	{
		return __pbn__startingId.HasValue;
	}

	public void ResetStartingId()
	{
		__pbn__startingId = null;
	}

	public void SetStartingDifficultLv(uint startingDifficultLv)
	{
		if (!ProtoPoolBase.CheckDefault(startingDifficultLv))
		{
			this.startingDifficultLv = startingDifficultLv;
		}
	}

	public bool ShouldSerializeStartingDifficultLv()
	{
		return __pbn__startingDifficultLv.HasValue;
	}

	public void ResetStartingDifficultLv()
	{
		__pbn__startingDifficultLv = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetStartingId();
		selectAssistCharIds = null;
		ResetStartingDifficultLv();
	}
}
