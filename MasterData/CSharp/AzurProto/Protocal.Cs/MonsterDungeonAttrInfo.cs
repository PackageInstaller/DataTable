using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MonsterDungeonAttrInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private uint? __pbn__dungeonGroupId;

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

	[ProtoMember(2, Name = "dungeon_group_id")]
	public uint dungeonGroupId
	{
		get
		{
			return __pbn__dungeonGroupId.GetValueOrDefault();
		}
		set
		{
			__pbn__dungeonGroupId = value;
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

	public void SetDungeonGroupId(uint dungeonGroupId)
	{
		if (!ProtoPoolBase.CheckDefault(dungeonGroupId))
		{
			this.dungeonGroupId = dungeonGroupId;
		}
	}

	public bool ShouldSerializeDungeonGroupId()
	{
		return __pbn__dungeonGroupId.HasValue;
	}

	public void ResetDungeonGroupId()
	{
		__pbn__dungeonGroupId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		ResetDungeonGroupId();
	}
}
