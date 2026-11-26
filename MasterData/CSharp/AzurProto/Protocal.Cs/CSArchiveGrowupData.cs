using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSArchiveGrowupData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__startingId;

	private uint? __pbn__archiveId;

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

	[ProtoMember(3, Name = "archive_id")]
	public uint archiveId
	{
		get
		{
			return __pbn__archiveId.GetValueOrDefault();
		}
		set
		{
			__pbn__archiveId = value;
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

	public void SetArchiveId(uint archiveId)
	{
		if (!ProtoPoolBase.CheckDefault(archiveId))
		{
			this.archiveId = archiveId;
		}
	}

	public bool ShouldSerializeArchiveId()
	{
		return __pbn__archiveId.HasValue;
	}

	public void ResetArchiveId()
	{
		__pbn__archiveId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetStartingId();
		ResetArchiveId();
	}
}
