using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCNestCoopCampaign : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private uint? __pbn__dungeonSceneId;

	private uint? __pbn__nestcoopSiteId;

	private uint? __pbn__lineId;

	[ProtoMember(2, Name = "summon_infos")]
	public List<NestCoopSummonInfo> summonInfos { get; } = new List<NestCoopSummonInfo>();

	[ProtoMember(3, Name = "starlink_list")]
	public List<NestCoopStarlinkResult> starlinkLists { get; } = new List<NestCoopStarlinkResult>();

	[ProtoMember(4, Name = "group_list")]
	public List<NestCoopGroup> groupLists { get; } = new List<NestCoopGroup>();

	[ProtoMember(5, Name = "cost_list")]
	public List<NestCoopCostInfo> costLists { get; } = new List<NestCoopCostInfo>();

	[ProtoMember(6, Name = "cards_list")]
	public List<NestCoopCards> cardsLists { get; } = new List<NestCoopCards>();

	[ProtoMember(7, Name = "dungeon_id")]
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

	[ProtoMember(19, Name = "nestcoop_site_id")]
	public uint nestcoopSiteId
	{
		get
		{
			return __pbn__nestcoopSiteId.GetValueOrDefault();
		}
		set
		{
			__pbn__nestcoopSiteId = value;
		}
	}

	[ProtoMember(9, Name = "line_id")]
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

	[ProtoMember(11, Name = "nest_status")]
	public NestCoopInfo nestStatus { get; set; }

	[ProtoMember(12, Name = "player_states")]
	public List<NestCoopPlayerStateInfo> playerStates { get; } = new List<NestCoopPlayerStateInfo>();

	[ProtoMember(13, Name = "npc_list")]
	public List<NestCoopNpcInfo> npcLists { get; } = new List<NestCoopNpcInfo>();

	[ProtoMember(14, Name = "kibo_list")]
	public List<NestCoopKibo> kiboLists { get; } = new List<NestCoopKibo>();

	[ProtoMember(15, Name = "stats")]
	public NestCoopStat stats { get; set; }

	[ProtoMember(16, Name = "buff_list")]
	public List<MapPlayerWorldBuff> buffLists { get; } = new List<MapPlayerWorldBuff>();

	[ProtoMember(17, Name = "area_list")]
	public List<NestCoopNeutralAreaInfo> areaLists { get; } = new List<NestCoopNeutralAreaInfo>();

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

	public void SetNestcoopSiteId(uint nestcoopSiteId)
	{
		if (!ProtoPoolBase.CheckDefault(nestcoopSiteId))
		{
			this.nestcoopSiteId = nestcoopSiteId;
		}
	}

	public bool ShouldSerializeNestcoopSiteId()
	{
		return __pbn__nestcoopSiteId.HasValue;
	}

	public void ResetNestcoopSiteId()
	{
		__pbn__nestcoopSiteId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (NestCoopSummonInfo summonInfo in summonInfos)
		{
			if (summonInfo != null)
			{
				ProtoFactory.Recycle(summonInfo);
			}
		}
		summonInfos.Clear();
		foreach (NestCoopStarlinkResult starlinkList in starlinkLists)
		{
			if (starlinkList != null)
			{
				ProtoFactory.Recycle(starlinkList);
			}
		}
		starlinkLists.Clear();
		foreach (NestCoopGroup groupList in groupLists)
		{
			if (groupList != null)
			{
				ProtoFactory.Recycle(groupList);
			}
		}
		groupLists.Clear();
		foreach (NestCoopCostInfo costList in costLists)
		{
			if (costList != null)
			{
				ProtoFactory.Recycle(costList);
			}
		}
		costLists.Clear();
		foreach (NestCoopCards cardsList in cardsLists)
		{
			if (cardsList != null)
			{
				ProtoFactory.Recycle(cardsList);
			}
		}
		cardsLists.Clear();
		ResetDungeonId();
		ResetDungeonSceneId();
		ResetNestcoopSiteId();
		ResetLineId();
		if (nestStatus != null)
		{
			ProtoFactory.Recycle(nestStatus);
			nestStatus = null;
		}
		foreach (NestCoopPlayerStateInfo playerState in playerStates)
		{
			if (playerState != null)
			{
				ProtoFactory.Recycle(playerState);
			}
		}
		playerStates.Clear();
		foreach (NestCoopNpcInfo npcList in npcLists)
		{
			if (npcList != null)
			{
				ProtoFactory.Recycle(npcList);
			}
		}
		npcLists.Clear();
		foreach (NestCoopKibo kiboList in kiboLists)
		{
			if (kiboList != null)
			{
				ProtoFactory.Recycle(kiboList);
			}
		}
		kiboLists.Clear();
		if (stats != null)
		{
			ProtoFactory.Recycle(stats);
			stats = null;
		}
		foreach (MapPlayerWorldBuff buffList in buffLists)
		{
			if (buffList != null)
			{
				ProtoFactory.Recycle(buffList);
			}
		}
		buffLists.Clear();
		foreach (NestCoopNeutralAreaInfo areaList in areaLists)
		{
			if (areaList != null)
			{
				ProtoFactory.Recycle(areaList);
			}
		}
		areaLists.Clear();
	}
}
