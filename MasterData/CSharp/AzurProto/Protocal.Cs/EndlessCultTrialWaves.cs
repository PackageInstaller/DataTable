using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EndlessCultTrialWaves : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__dungeonId;

	private uint? __pbn__waves;

	private uint? __pbn__objId;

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

	[ProtoMember(2, Name = "waves")]
	public uint waves
	{
		get
		{
			return __pbn__waves.GetValueOrDefault();
		}
		set
		{
			__pbn__waves = value;
		}
	}

	[ProtoMember(3, Name = "obj_id")]
	public uint objId
	{
		get
		{
			return __pbn__objId.GetValueOrDefault();
		}
		set
		{
			__pbn__objId = value;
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

	public void SetWaves(uint waves)
	{
		if (!ProtoPoolBase.CheckDefault(waves))
		{
			this.waves = waves;
		}
	}

	public bool ShouldSerializeWaves()
	{
		return __pbn__waves.HasValue;
	}

	public void ResetWaves()
	{
		__pbn__waves = null;
	}

	public void SetObjId(uint objId)
	{
		if (!ProtoPoolBase.CheckDefault(objId))
		{
			this.objId = objId;
		}
	}

	public bool ShouldSerializeObjId()
	{
		return __pbn__objId.HasValue;
	}

	public void ResetObjId()
	{
		__pbn__objId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDungeonId();
		ResetWaves();
		ResetObjId();
	}
}
