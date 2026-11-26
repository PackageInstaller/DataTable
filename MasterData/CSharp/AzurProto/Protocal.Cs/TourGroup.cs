using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TourGroup : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__tourId;

	private ulong? __pbn__startTime;

	private ulong? __pbn__endTime;

	private ActivityRewardState? __pbn__state;

	[ProtoMember(1, Name = "tour_id")]
	public uint tourId
	{
		get
		{
			return __pbn__tourId.GetValueOrDefault();
		}
		set
		{
			__pbn__tourId = value;
		}
	}

	[ProtoMember(2, Name = "start_time")]
	public ulong startTime
	{
		get
		{
			return __pbn__startTime.GetValueOrDefault();
		}
		set
		{
			__pbn__startTime = value;
		}
	}

	[ProtoMember(3, Name = "end_time")]
	public ulong endTime
	{
		get
		{
			return __pbn__endTime.GetValueOrDefault();
		}
		set
		{
			__pbn__endTime = value;
		}
	}

	[ProtoMember(4, Name = "state")]
	[DefaultValue(ActivityRewardState.ArsNone)]
	public ActivityRewardState state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	[ProtoMember(5, Name = "pet_ids")]
	public ulong[] petIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTourId(uint tourId)
	{
		if (!ProtoPoolBase.CheckDefault(tourId))
		{
			this.tourId = tourId;
		}
	}

	public bool ShouldSerializeTourId()
	{
		return __pbn__tourId.HasValue;
	}

	public void ResetTourId()
	{
		__pbn__tourId = null;
	}

	public void SetStartTime(ulong startTime)
	{
		if (!ProtoPoolBase.CheckDefault(startTime))
		{
			this.startTime = startTime;
		}
	}

	public bool ShouldSerializeStartTime()
	{
		return __pbn__startTime.HasValue;
	}

	public void ResetStartTime()
	{
		__pbn__startTime = null;
	}

	public void SetEndTime(ulong endTime)
	{
		if (!ProtoPoolBase.CheckDefault(endTime))
		{
			this.endTime = endTime;
		}
	}

	public bool ShouldSerializeEndTime()
	{
		return __pbn__endTime.HasValue;
	}

	public void ResetEndTime()
	{
		__pbn__endTime = null;
	}

	public void SetState(ActivityRewardState state)
	{
		if (!ProtoPoolBase.CheckDefault(in state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTourId();
		ResetStartTime();
		ResetEndTime();
		ResetState();
		petIds = null;
	}
}
