using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PopperPartyCampaignInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private uint? __pbn__mapId;

	private uint? __pbn__lineId;

	private long? __pbn__createTime;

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

	[ProtoMember(2, Name = "map_id")]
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

	[ProtoMember(3, Name = "line_id")]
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

	[ProtoMember(4, Name = "state_info")]
	public PopperPartyStateInfo stateInfo { get; set; }

	[ProtoMember(5, Name = "player_state_list")]
	public List<PopperPartyPlayerStateInfo> playerStateLists { get; } = new List<PopperPartyPlayerStateInfo>();

	[ProtoMember(6, Name = "bomp_info")]
	public PopperPartyBompInfo bompInfo { get; set; }

	[ProtoMember(7, Name = "skill_list")]
	public List<PopperPartySkill> skillLists { get; } = new List<PopperPartySkill>();

	[ProtoMember(8, Name = "player_info_list")]
	public List<PopperPartyPlayerInfo> playerInfoLists { get; } = new List<PopperPartyPlayerInfo>();

	[ProtoMember(9, Name = "campaign_hero")]
	public CampaignHero campaignHero { get; set; }

	[ProtoMember(10, Name = "play_state_list")]
	public List<PopperPartyPlayerPlayStateInfo> playStateLists { get; } = new List<PopperPartyPlayerPlayStateInfo>();

	[ProtoMember(11, Name = "create_time")]
	public long createTime
	{
		get
		{
			return __pbn__createTime.GetValueOrDefault();
		}
		set
		{
			__pbn__createTime = value;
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

	public void SetCreateTime(long createTime)
	{
		if (!ProtoPoolBase.CheckDefault(createTime))
		{
			this.createTime = createTime;
		}
	}

	public bool ShouldSerializeCreateTime()
	{
		return __pbn__createTime.HasValue;
	}

	public void ResetCreateTime()
	{
		__pbn__createTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		ResetMapId();
		ResetLineId();
		if (stateInfo != null)
		{
			ProtoFactory.Recycle(stateInfo);
			stateInfo = null;
		}
		foreach (PopperPartyPlayerStateInfo playerStateList in playerStateLists)
		{
			if (playerStateList != null)
			{
				ProtoFactory.Recycle(playerStateList);
			}
		}
		playerStateLists.Clear();
		if (bompInfo != null)
		{
			ProtoFactory.Recycle(bompInfo);
			bompInfo = null;
		}
		foreach (PopperPartySkill skillList in skillLists)
		{
			if (skillList != null)
			{
				ProtoFactory.Recycle(skillList);
			}
		}
		skillLists.Clear();
		foreach (PopperPartyPlayerInfo playerInfoList in playerInfoLists)
		{
			if (playerInfoList != null)
			{
				ProtoFactory.Recycle(playerInfoList);
			}
		}
		playerInfoLists.Clear();
		if (campaignHero != null)
		{
			ProtoFactory.Recycle(campaignHero);
			campaignHero = null;
		}
		foreach (PopperPartyPlayerPlayStateInfo playStateList in playStateLists)
		{
			if (playStateList != null)
			{
				ProtoFactory.Recycle(playStateList);
			}
		}
		playStateLists.Clear();
		ResetCreateTime();
	}
}
