using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MultiCampaignInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private MultiCampaignStatus? __pbn__status;

	private ulong? __pbn__startTime;

	private ulong? __pbn__endTime;

	private uint? __pbn__star;

	private uint? __pbn__score;

	private uint? __pbn__dungeonSceneId;

	private uint? __pbn__enableEndTime;

	private uint? __pbn__mapId;

	private uint? __pbn__lineId;

	private ulong? __pbn__timelineTime;

	private uint? __pbn__dungeonPlayerNum;

	private uint? __pbn__stageId;

	private ulong? __pbn__clearanceTime;

	private uint? __pbn__rewardClaimedNum;

	[ProtoMember(1, Name = "dungeon_id")]
	public uint dungeonId
	{
		get
		{
			return __pbn__dungeonId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonId = value;
		}
	}

	[ProtoMember(2, Name = "status")]
	[DefaultValue(MultiCampaignStatus.McstNone)]
	public MultiCampaignStatus status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	[ProtoMember(3, Name = "start_time")]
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

	[ProtoMember(4, Name = "end_time")]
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

	[ProtoMember(6, Name = "star")]
	public uint star
	{
		get
		{
			return __pbn__star.GetValueOrDefault();
		}
		set
		{
			__pbn__star = value;
		}
	}

	[ProtoMember(7, Name = "score")]
	public uint score
	{
		get
		{
			return __pbn__score.GetValueOrDefault();
		}
		set
		{
			__pbn__score = value;
		}
	}

	[ProtoMember(8, Name = "dungeon_scene_id")]
	public uint dungeonSceneId
	{
		get
		{
			return __pbn__dungeonSceneId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonSceneId = value;
		}
	}

	[ProtoMember(9, Name = "enable_end_time")]
	public uint enableEndTime
	{
		get
		{
			return __pbn__enableEndTime.GetValueOrDefault();
		}
		set
		{
			__pbn__enableEndTime = value;
		}
	}

	[ProtoMember(10, Name = "map_id")]
	public uint mapId
	{
		get
		{
			return __pbn__mapId.GetValueOrDefault();
		}
		set
		{
			__pbn__mapId = value;
		}
	}

	[ProtoMember(11, Name = "line_id")]
	public uint lineId
	{
		get
		{
			return __pbn__lineId.GetValueOrDefault();
		}
		set
		{
			__pbn__lineId = value;
		}
	}

	[ProtoMember(12, Name = "timeline_time")]
	public ulong timelineTime
	{
		get
		{
			return __pbn__timelineTime.GetValueOrDefault();
		}
		set
		{
			__pbn__timelineTime = value;
		}
	}

	[ProtoMember(13, Name = "dungeon_player_num")]
	public uint dungeonPlayerNum
	{
		get
		{
			return __pbn__dungeonPlayerNum.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonPlayerNum = value;
		}
	}

	[ProtoMember(14, Name = "stage_id")]
	public uint stageId
	{
		get
		{
			return __pbn__stageId.GetValueOrDefault();
		}
		set
		{
			__pbn__stageId = value;
		}
	}

	[ProtoMember(15, Name = "clearance_time")]
	public ulong clearanceTime
	{
		get
		{
			return __pbn__clearanceTime.GetValueOrDefault();
		}
		set
		{
			__pbn__clearanceTime = value;
		}
	}

	[ProtoMember(16, Name = "reward_claimed_num")]
	public uint rewardClaimedNum
	{
		get
		{
			return __pbn__rewardClaimedNum.GetValueOrDefault();
		}
		set
		{
			__pbn__rewardClaimedNum = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDungeonId(uint dungeonId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonId))
		{
			this.dungeonId = dungeonId;
		}
	}

	public bool ShouldSerializeDungeonId()
	{
		return __pbn__dungeonId.HasValue;
	}

	public void ResetDungeonId()
	{
		__pbn__dungeonId = null;
	}

	public void SetStatus(MultiCampaignStatus status)
	{
		if (!ProtoPoolBase.CheckDefault(in status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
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

	public void SetStar(uint star)
	{
		if (!ProtoPoolBase.CheckDefault(star))
		{
			this.star = star;
		}
	}

	public bool ShouldSerializeStar()
	{
		return __pbn__star.HasValue;
	}

	public void ResetStar()
	{
		__pbn__star = null;
	}

	public void SetScore(uint score)
	{
		if (!ProtoPoolBase.CheckDefault(score))
		{
			this.score = score;
		}
	}

	public bool ShouldSerializeScore()
	{
		return __pbn__score.HasValue;
	}

	public void ResetScore()
	{
		__pbn__score = null;
	}

	public void SetDungeonSceneId(uint dungeonSceneId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonSceneId))
		{
			this.dungeonSceneId = dungeonSceneId;
		}
	}

	public bool ShouldSerializeDungeonSceneId()
	{
		return __pbn__dungeonSceneId.HasValue;
	}

	public void ResetDungeonSceneId()
	{
		__pbn__dungeonSceneId = null;
	}

	public void SetEnableEndTime(uint enableEndTime)
	{
		if (!ProtoPoolBase.CheckDefault(enableEndTime))
		{
			this.enableEndTime = enableEndTime;
		}
	}

	public bool ShouldSerializeEnableEndTime()
	{
		return __pbn__enableEndTime.HasValue;
	}

	public void ResetEnableEndTime()
	{
		__pbn__enableEndTime = null;
	}

	public void SetMapId(uint mapId)
	{
		if (!ProtoPoolBase.CheckDefault(mapId))
		{
			this.mapId = mapId;
		}
	}

	public bool ShouldSerializeMapId()
	{
		return __pbn__mapId.HasValue;
	}

	public void ResetMapId()
	{
		__pbn__mapId = null;
	}

	public void SetLineId(uint lineId)
	{
		if (!ProtoPoolBase.CheckDefault(lineId))
		{
			this.lineId = lineId;
		}
	}

	public bool ShouldSerializeLineId()
	{
		return __pbn__lineId.HasValue;
	}

	public void ResetLineId()
	{
		__pbn__lineId = null;
	}

	public void SetTimelineTime(ulong timelineTime)
	{
		if (!ProtoPoolBase.CheckDefault(timelineTime))
		{
			this.timelineTime = timelineTime;
		}
	}

	public bool ShouldSerializeTimelineTime()
	{
		return __pbn__timelineTime.HasValue;
	}

	public void ResetTimelineTime()
	{
		__pbn__timelineTime = null;
	}

	public void SetDungeonPlayerNum(uint dungeonPlayerNum)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonPlayerNum))
		{
			this.dungeonPlayerNum = dungeonPlayerNum;
		}
	}

	public bool ShouldSerializeDungeonPlayerNum()
	{
		return __pbn__dungeonPlayerNum.HasValue;
	}

	public void ResetDungeonPlayerNum()
	{
		__pbn__dungeonPlayerNum = null;
	}

	public void SetStageId(uint stageId)
	{
		if (!ProtoPoolBase.CheckDefault(stageId))
		{
			this.stageId = stageId;
		}
	}

	public bool ShouldSerializeStageId()
	{
		return __pbn__stageId.HasValue;
	}

	public void ResetStageId()
	{
		__pbn__stageId = null;
	}

	public void SetClearanceTime(ulong clearanceTime)
	{
		if (!ProtoPoolBase.CheckDefault(clearanceTime))
		{
			this.clearanceTime = clearanceTime;
		}
	}

	public bool ShouldSerializeClearanceTime()
	{
		return __pbn__clearanceTime.HasValue;
	}

	public void ResetClearanceTime()
	{
		__pbn__clearanceTime = null;
	}

	public void SetRewardClaimedNum(uint rewardClaimedNum)
	{
		if (!ProtoPoolBase.CheckDefault(rewardClaimedNum))
		{
			this.rewardClaimedNum = rewardClaimedNum;
		}
	}

	public bool ShouldSerializeRewardClaimedNum()
	{
		return __pbn__rewardClaimedNum.HasValue;
	}

	public void ResetRewardClaimedNum()
	{
		__pbn__rewardClaimedNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		ResetStatus();
		ResetStartTime();
		ResetEndTime();
		ResetStar();
		ResetScore();
		ResetDungeonSceneId();
		ResetEnableEndTime();
		ResetMapId();
		ResetLineId();
		ResetTimelineTime();
		ResetDungeonPlayerNum();
		ResetStageId();
		ResetClearanceTime();
		ResetRewardClaimedNum();
	}
}
