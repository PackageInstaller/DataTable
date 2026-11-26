using System.Collections.Generic;
using ProtoBuf;
using Protocal.Scene;

namespace Protocal.Cs;

[ProtoContract]
public class MultiCampaignBaseInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private uint? __pbn__dungeonSceneId;

	[ProtoMember(1, Name = "player_list")]
	public List<InitMapMember> playerLists { get; } = new List<InitMapMember>();

	[ProtoMember(2, Name = "team_option_list")]
	public List<MultiCampaignPlayerTeamOption> teamOptionLists { get; } = new List<MultiCampaignPlayerTeamOption>();

	[ProtoMember(3, Name = "player_attr_list")]
	public List<TeamMemberAttr> playerAttrLists { get; } = new List<TeamMemberAttr>();

	[ProtoMember(4, Name = "dungeon_id")]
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

	[ProtoMember(5, Name = "dungeon_scene_id")]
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

	[ProtoMember(6, Name = "player_status_list")]
	public List<MultiCampaignPlayerStatus> playerStatusLists { get; } = new List<MultiCampaignPlayerStatus>();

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (InitMapMember playerList in playerLists)
		{
			if (playerList != null)
			{
				ProtoFactory.Recycle(playerList);
			}
		}
		playerLists.Clear();
		foreach (MultiCampaignPlayerTeamOption teamOptionList in teamOptionLists)
		{
			if (teamOptionList != null)
			{
				ProtoFactory.Recycle(teamOptionList);
			}
		}
		teamOptionLists.Clear();
		foreach (TeamMemberAttr playerAttrList in playerAttrLists)
		{
			if (playerAttrList != null)
			{
				ProtoFactory.Recycle(playerAttrList);
			}
		}
		playerAttrLists.Clear();
		ResetDungeonId();
		ResetDungeonSceneId();
		foreach (MultiCampaignPlayerStatus playerStatusList in playerStatusLists)
		{
			if (playerStatusList != null)
			{
				ProtoFactory.Recycle(playerStatusList);
			}
		}
		playerStatusLists.Clear();
	}
}
