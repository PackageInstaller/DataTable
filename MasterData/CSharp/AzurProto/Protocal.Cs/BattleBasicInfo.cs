using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BattleBasicInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private uint? __pbn__battleLostTime;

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

	[ProtoMember(2, Name = "battle_lost_time")]
	public uint battleLostTime
	{
		get
		{
			return __pbn__battleLostTime.GetValueOrDefault();
		}
		set
		{
			__pbn__battleLostTime = value;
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

	public void SetBattleLostTime(uint battleLostTime)
	{
		if (!ProtoPoolBase.CheckDefault(battleLostTime))
		{
			this.battleLostTime = battleLostTime;
		}
	}

	public bool ShouldSerializeBattleLostTime()
	{
		return __pbn__battleLostTime.HasValue;
	}

	public void ResetBattleLostTime()
	{
		__pbn__battleLostTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		ResetBattleLostTime();
	}
}
