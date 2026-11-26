using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlatformTeamCount : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private uint? __pbn__teamNum;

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

	[ProtoMember(2, Name = "team_num")]
	public uint teamNum
	{
		get
		{
			return __pbn__teamNum.GetValueOrDefault();
		}
		set
		{
			__pbn__teamNum = value;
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

	public void SetTeamNum(uint teamNum)
	{
		if (!ProtoPoolBase.CheckDefault(teamNum))
		{
			this.teamNum = teamNum;
		}
	}

	public bool ShouldSerializeTeamNum()
	{
		return __pbn__teamNum.HasValue;
	}

	public void ResetTeamNum()
	{
		__pbn__teamNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		ResetTeamNum();
	}
}
