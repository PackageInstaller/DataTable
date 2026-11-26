using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MatchTeamData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__teamId;

	private uint? __pbn__dungeonId;

	private uint? __pbn__captain;

	private uint? __pbn__matchStartTime;

	private ulong? __pbn__dungeonEndTime;

	private uint? __pbn__sceneType;

	private uint? __pbn__siteId;

	[ProtoMember(1, Name = "team_id")]
	public uint teamId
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

	[ProtoMember(2, Name = "dungeon_id")]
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

	[ProtoMember(3, Name = "captain")]
	public uint captain
	{
		get
		{
			return __pbn__captain.GetValueOrDefault();
		}
		set
		{
			__pbn__captain = value;
		}
	}

	[ProtoMember(4, Name = "members")]
	public List<MatchTeamMemberData> members { get; } = new List<MatchTeamMemberData>();

	[ProtoMember(5, Name = "match_start_time")]
	public uint matchStartTime
	{
		get
		{
			return __pbn__matchStartTime.GetValueOrDefault();
		}
		set
		{
			__pbn__matchStartTime = value;
		}
	}

	[ProtoMember(6, Name = "ready_players")]
	public uint[] readyPlayers { get; set; }

	[ProtoMember(7, Name = "dungeon_end_time")]
	public ulong dungeonEndTime
	{
		get
		{
			return __pbn__dungeonEndTime.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonEndTime = value;
		}
	}

	[ProtoMember(8, Name = "scene_type")]
	public uint sceneType
	{
		get
		{
			return __pbn__sceneType.GetValueOrDefault();
		}
		set
		{
			__pbn__sceneType = value;
		}
	}

	[ProtoMember(9, Name = "limit")]
	public MatchTeamLimitData limit { get; set; }

	[ProtoMember(10, Name = "online_players")]
	public uint[] onlinePlayers { get; set; }

	[ProtoMember(11, Name = "site_id")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTeamId(uint teamId)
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

	public void SetCaptain(uint captain)
	{
		if (!ProtoPoolBase.CheckDefault(captain))
		{
			this.captain = captain;
		}
	}

	public bool ShouldSerializeCaptain()
	{
		return __pbn__captain.HasValue;
	}

	public void ResetCaptain()
	{
		__pbn__captain = null;
	}

	public void SetMatchStartTime(uint matchStartTime)
	{
		if (!ProtoPoolBase.CheckDefault(matchStartTime))
		{
			this.matchStartTime = matchStartTime;
		}
	}

	public bool ShouldSerializeMatchStartTime()
	{
		return __pbn__matchStartTime.HasValue;
	}

	public void ResetMatchStartTime()
	{
		__pbn__matchStartTime = null;
	}

	public void SetDungeonEndTime(ulong dungeonEndTime)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonEndTime))
		{
			this.dungeonEndTime = dungeonEndTime;
		}
	}

	public bool ShouldSerializeDungeonEndTime()
	{
		return __pbn__dungeonEndTime.HasValue;
	}

	public void ResetDungeonEndTime()
	{
		__pbn__dungeonEndTime = null;
	}

	public void SetSceneType(uint sceneType)
	{
		if (!ProtoPoolBase.CheckDefault(sceneType))
		{
			this.sceneType = sceneType;
		}
	}

	public bool ShouldSerializeSceneType()
	{
		return __pbn__sceneType.HasValue;
	}

	public void ResetSceneType()
	{
		__pbn__sceneType = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTeamId();
		ResetDungeonId();
		ResetCaptain();
		foreach (MatchTeamMemberData member in members)
		{
			if (member != null)
			{
				ProtoFactory.Recycle(member);
			}
		}
		members.Clear();
		ResetMatchStartTime();
		readyPlayers = null;
		ResetDungeonEndTime();
		ResetSceneType();
		if (limit != null)
		{
			ProtoFactory.Recycle(limit);
			limit = null;
		}
		onlinePlayers = null;
		ResetSiteId();
	}
}
