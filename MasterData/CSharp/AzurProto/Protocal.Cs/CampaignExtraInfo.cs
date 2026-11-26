using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CampaignExtraInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__id;

	private uint? __pbn__level;

	private uint? __pbn__stage;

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

	[ProtoMember(2, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(3, Name = "level")]
	public uint level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	[ProtoMember(4, Name = "stage")]
	public uint stage
	{
		get
		{
			return __pbn__stage.GetValueOrDefault();
		}
		set
		{
			__pbn__stage = value;
		}
	}

	[ProtoMember(5, Name = "archive_id")]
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

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetLevel(uint level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public void SetStage(uint stage)
	{
		if (!ProtoPoolBase.CheckDefault(stage))
		{
			this.stage = stage;
		}
	}

	public bool ShouldSerializeStage()
	{
		return __pbn__stage.HasValue;
	}

	public void ResetStage()
	{
		__pbn__stage = null;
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
		ResetId();
		ResetLevel();
		ResetStage();
		ResetArchiveId();
	}
}
