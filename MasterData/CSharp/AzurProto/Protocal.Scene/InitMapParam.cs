using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;
using Protocal.Cs;

namespace Protocal.Scene;

[ProtoContract]
public class InitMapParam : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__captainId;

	private uint? __pbn__siteId;

	private uint? __pbn__siteLv;

	private uint? __pbn__dungeonId;

	private uint? __pbn__dungeonSceneId;

	private uint? __pbn__areaId;

	private uint? __pbn__areaLine;

	private uint? __pbn__stageId;

	private long? __pbn__teamId;

	private KiboDuelArenaPvpEnterType? __pbn__enterType;

	private uint? __pbn__robotId;

	private bool? __pbn__isMultiPlay;

	[ProtoMember(1, Name = "captain_id")]
	public uint captainId
	{
		get
		{
			return __pbn__captainId.GetValueOrDefault();
		}
		set
		{
			__pbn__captainId = value;
		}
	}

	[ProtoMember(2, Name = "player_ids")]
	public uint[] playerIds { get; set; }

	[ProtoMember(3, Name = "npc_ids")]
	public uint[] npcIds { get; set; }

	[ProtoMember(4, Name = "site_id")]
	public uint siteId
	{
		get
		{
			return __pbn__siteId.GetValueOrDefault();
		}
		set
		{
			__pbn__siteId = value;
		}
	}

	[ProtoMember(5, Name = "site_lv")]
	public uint siteLv
	{
		get
		{
			return __pbn__siteLv.GetValueOrDefault();
		}
		set
		{
			__pbn__siteLv = value;
		}
	}

	[ProtoMember(6, Name = "dungeon_id")]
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

	[ProtoMember(7, Name = "member_list")]
	public List<InitMapMember> memberLists { get; } = new List<InitMapMember>();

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

	[ProtoMember(9, Name = "area_id")]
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

	[ProtoMember(10, Name = "area_line")]
	public uint areaLine
	{
		get
		{
			return __pbn__areaLine.GetValueOrDefault();
		}
		set
		{
			__pbn__areaLine = value;
		}
	}

	[ProtoMember(11, Name = "stage_id")]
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

	[ProtoMember(13, Name = "team_id")]
	public long teamId
	{
		get
		{
			return __pbn__teamId.GetValueOrDefault();
		}
		set
		{
			__pbn__teamId = value;
		}
	}

	[ProtoMember(14, Name = "enter_type")]
	[DefaultValue(KiboDuelArenaPvpEnterType.Normal)]
	public KiboDuelArenaPvpEnterType enterType
	{
		get
		{
			return __pbn__enterType.GetValueOrDefault();
		}
		set
		{
			__pbn__enterType = value;
		}
	}

	[ProtoMember(15, Name = "robot_id")]
	public uint robotId
	{
		get
		{
			return __pbn__robotId.GetValueOrDefault();
		}
		set
		{
			__pbn__robotId = value;
		}
	}

	[ProtoMember(16)]
	public bool isMultiPlay
	{
		get
		{
			return __pbn__isMultiPlay == true;
		}
		set
		{
			__pbn__isMultiPlay = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCaptainId(uint captainId)
	{
		if (!ProtoPoolBase.CheckDefault(captainId))
		{
			this.captainId = captainId;
		}
	}

	public bool ShouldSerializeCaptainId()
	{
		return __pbn__captainId.HasValue;
	}

	public void ResetCaptainId()
	{
		__pbn__captainId = null;
	}

	public void SetSiteId(uint siteId)
	{
		if (!ProtoPoolBase.CheckDefault(siteId))
		{
			this.siteId = siteId;
		}
	}

	public bool ShouldSerializeSiteId()
	{
		return __pbn__siteId.HasValue;
	}

	public void ResetSiteId()
	{
		__pbn__siteId = null;
	}

	public void SetSiteLv(uint siteLv)
	{
		if (!ProtoPoolBase.CheckDefault(siteLv))
		{
			this.siteLv = siteLv;
		}
	}

	public bool ShouldSerializeSiteLv()
	{
		return __pbn__siteLv.HasValue;
	}

	public void ResetSiteLv()
	{
		__pbn__siteLv = null;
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

	public void SetAreaLine(uint areaLine)
	{
		if (!ProtoPoolBase.CheckDefault(areaLine))
		{
			this.areaLine = areaLine;
		}
	}

	public bool ShouldSerializeAreaLine()
	{
		return __pbn__areaLine.HasValue;
	}

	public void ResetAreaLine()
	{
		__pbn__areaLine = null;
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

	public void SetTeamId(long teamId)
	{
		if (!ProtoPoolBase.CheckDefault(teamId))
		{
			this.teamId = teamId;
		}
	}

	public bool ShouldSerializeTeamId()
	{
		return __pbn__teamId.HasValue;
	}

	public void ResetTeamId()
	{
		__pbn__teamId = null;
	}

	public void SetEnterType(KiboDuelArenaPvpEnterType enterType)
	{
		if (!ProtoPoolBase.CheckDefault(in enterType))
		{
			this.enterType = enterType;
		}
	}

	public bool ShouldSerializeEnterType()
	{
		return __pbn__enterType.HasValue;
	}

	public void ResetEnterType()
	{
		__pbn__enterType = null;
	}

	public void SetRobotId(uint robotId)
	{
		if (!ProtoPoolBase.CheckDefault(robotId))
		{
			this.robotId = robotId;
		}
	}

	public bool ShouldSerializeRobotId()
	{
		return __pbn__robotId.HasValue;
	}

	public void ResetRobotId()
	{
		__pbn__robotId = null;
	}

	public void SetIsMultiPlay(bool isMultiPlay)
	{
		if (!ProtoPoolBase.CheckDefault(isMultiPlay))
		{
			this.isMultiPlay = isMultiPlay;
		}
	}

	public bool ShouldSerializeIsMultiPlay()
	{
		return __pbn__isMultiPlay.HasValue;
	}

	public void ResetIsMultiPlay()
	{
		__pbn__isMultiPlay = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCaptainId();
		playerIds = null;
		npcIds = null;
		ResetSiteId();
		ResetSiteLv();
		ResetDungeonId();
		foreach (InitMapMember memberList in memberLists)
		{
			if (memberList != null)
			{
				ProtoFactory.Recycle(memberList);
			}
		}
		memberLists.Clear();
		ResetDungeonSceneId();
		ResetAreaId();
		ResetAreaLine();
		ResetStageId();
		ResetTeamId();
		ResetEnterType();
		ResetRobotId();
		ResetIsMultiPlay();
	}
}
