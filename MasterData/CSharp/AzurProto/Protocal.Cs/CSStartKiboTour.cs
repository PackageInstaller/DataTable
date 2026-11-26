using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSStartKiboTour : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__tourId;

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

	[ProtoMember(2, Name = "tour_id")]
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

	[ProtoMember(3, Name = "pet_id_list")]
	public ulong[] petIdLists { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetTourId();
		petIdLists = null;
	}
}
