using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SvrWorldMapReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__creatorId;

	private uint? __pbn__dungeonId;

	[ProtoMember(1, Name = "creator_id")]
	public uint creatorId
	{
		get
		{
			return __pbn__creatorId.GetValueOrDefault();
		}
		set
		{
			__pbn__creatorId = value;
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCreatorId(uint creatorId)
	{
		if (!ProtoPoolBase.CheckDefault(creatorId))
		{
			this.creatorId = creatorId;
		}
	}

	public bool ShouldSerializeCreatorId()
	{
		return __pbn__creatorId.HasValue;
	}

	public void ResetCreatorId()
	{
		__pbn__creatorId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCreatorId();
		ResetDungeonId();
	}
}
