using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelPVPPlayerInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playerId;

	private uint? __pbn__playerCamp;

	private uint? __pbn__dungeonId;

	private string __pbn__name;

	private uint? __pbn__rank;

	private bool? __pbn__isRobot;

	private uint? __pbn__robotId;

	[ProtoMember(1, Name = "player_id")]
	public uint playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(2, Name = "player_camp")]
	public uint playerCamp
	{
		get
		{
			return __pbn__playerCamp.GetValueOrDefault();
		}
		set
		{
			__pbn__playerCamp = value;
		}
	}

	[ProtoMember(3, Name = "dungeon_id")]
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

	[ProtoMember(4, Name = "attr")]
	public KiboDuelAllPetAttrInfo attr { get; set; }

	[ProtoMember(5, Name = "kibo_guid")]
	public KiboGuid kiboGuid { get; set; }

	[ProtoMember(6, Name = "name")]
	[DefaultValue("")]
	public string name
	{
		get
		{
			return __pbn__name ?? "";
		}
		set
		{
			__pbn__name = value;
		}
	}

	[ProtoMember(7, Name = "rank")]
	public uint rank
	{
		get
		{
			return __pbn__rank.GetValueOrDefault();
		}
		set
		{
			__pbn__rank = value;
		}
	}

	[ProtoMember(8, Name = "is_robot")]
	public bool isRobot
	{
		get
		{
			return __pbn__isRobot == true;
		}
		set
		{
			__pbn__isRobot = value;
		}
	}

	[ProtoMember(9, Name = "robot_id")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayerId(uint playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
	}

	public void SetPlayerCamp(uint playerCamp)
	{
		if (!ProtoPoolBase.CheckDefault(playerCamp))
		{
			this.playerCamp = playerCamp;
		}
	}

	public bool ShouldSerializePlayerCamp()
	{
		return __pbn__playerCamp.HasValue;
	}

	public void ResetPlayerCamp()
	{
		__pbn__playerCamp = null;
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

	public void SetName(string name)
	{
		if (!ProtoPoolBase.CheckDefault(name))
		{
			this.name = name;
		}
	}

	public bool ShouldSerializeName()
	{
		return __pbn__name != null;
	}

	public void ResetName()
	{
		__pbn__name = null;
	}

	public void SetRank(uint rank)
	{
		if (!ProtoPoolBase.CheckDefault(rank))
		{
			this.rank = rank;
		}
	}

	public bool ShouldSerializeRank()
	{
		return __pbn__rank.HasValue;
	}

	public void ResetRank()
	{
		__pbn__rank = null;
	}

	public void SetIsRobot(bool isRobot)
	{
		if (!ProtoPoolBase.CheckDefault(isRobot))
		{
			this.isRobot = isRobot;
		}
	}

	public bool ShouldSerializeIsRobot()
	{
		return __pbn__isRobot.HasValue;
	}

	public void ResetIsRobot()
	{
		__pbn__isRobot = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlayerId();
		ResetPlayerCamp();
		ResetDungeonId();
		if (attr != null)
		{
			ProtoFactory.Recycle(attr);
			attr = null;
		}
		if (kiboGuid != null)
		{
			ProtoFactory.Recycle(kiboGuid);
			kiboGuid = null;
		}
		ResetName();
		ResetRank();
		ResetIsRobot();
		ResetRobotId();
	}
}
