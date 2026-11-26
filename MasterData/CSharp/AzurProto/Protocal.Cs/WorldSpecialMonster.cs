using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldSpecialMonster : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mapId;

	private uint? __pbn__objId;

	private uint? __pbn__specialType;

	private ulong? __pbn__expireTime;

	private uint? __pbn__index;

	private bool? __pbn__init;

	private bool? __pbn__isRandomMonster;

	private uint? __pbn__groupId;

	private uint? __pbn__petId;

	[ProtoMember(1, Name = "map_id")]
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

	[ProtoMember(2, Name = "obj_id")]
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

	[ProtoMember(3, Name = "special_type")]
	public uint specialType
	{
		get
		{
			return __pbn__specialType.GetValueOrDefault();
		}
		set
		{
			__pbn__specialType = value;
		}
	}

	[ProtoMember(4, Name = "expire_time")]
	public ulong expireTime
	{
		get
		{
			return __pbn__expireTime.GetValueOrDefault();
		}
		set
		{
			__pbn__expireTime = value;
		}
	}

	[ProtoMember(5, Name = "index")]
	public uint index
	{
		get
		{
			return __pbn__index.GetValueOrDefault();
		}
		set
		{
			__pbn__index = value;
		}
	}

	[ProtoMember(6, Name = "init")]
	public bool init
	{
		get
		{
			return __pbn__init == true;
		}
		set
		{
			__pbn__init = value;
		}
	}

	[ProtoMember(7, Name = "is_random_monster")]
	public bool isRandomMonster
	{
		get
		{
			return __pbn__isRandomMonster == true;
		}
		set
		{
			__pbn__isRandomMonster = value;
		}
	}

	[ProtoMember(8, Name = "group_id")]
	public uint groupId
	{
		get
		{
			return __pbn__groupId.GetValueOrDefault();
		}
		set
		{
			__pbn__groupId = value;
		}
	}

	[ProtoMember(9, Name = "pet_id")]
	public uint petId
	{
		get
		{
			return __pbn__petId.GetValueOrDefault();
		}
		set
		{
			__pbn__petId = value;
		}
	}

	[ProtoMember(10, Name = "pos")]
	public Position pos { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetSpecialType(uint specialType)
	{
		if (!ProtoPoolBase.CheckDefault(specialType))
		{
			this.specialType = specialType;
		}
	}

	public bool ShouldSerializeSpecialType()
	{
		return __pbn__specialType.HasValue;
	}

	public void ResetSpecialType()
	{
		__pbn__specialType = null;
	}

	public void SetExpireTime(ulong expireTime)
	{
		if (!ProtoPoolBase.CheckDefault(expireTime))
		{
			this.expireTime = expireTime;
		}
	}

	public bool ShouldSerializeExpireTime()
	{
		return __pbn__expireTime.HasValue;
	}

	public void ResetExpireTime()
	{
		__pbn__expireTime = null;
	}

	public void SetIndex(uint index)
	{
		if (!ProtoPoolBase.CheckDefault(index))
		{
			this.index = index;
		}
	}

	public bool ShouldSerializeIndex()
	{
		return __pbn__index.HasValue;
	}

	public void ResetIndex()
	{
		__pbn__index = null;
	}

	public void SetInit(bool init)
	{
		if (!ProtoPoolBase.CheckDefault(init))
		{
			this.init = init;
		}
	}

	public bool ShouldSerializeInit()
	{
		return __pbn__init.HasValue;
	}

	public void ResetInit()
	{
		__pbn__init = null;
	}

	public void SetIsRandomMonster(bool isRandomMonster)
	{
		if (!ProtoPoolBase.CheckDefault(isRandomMonster))
		{
			this.isRandomMonster = isRandomMonster;
		}
	}

	public bool ShouldSerializeIsRandomMonster()
	{
		return __pbn__isRandomMonster.HasValue;
	}

	public void ResetIsRandomMonster()
	{
		__pbn__isRandomMonster = null;
	}

	public void SetGroupId(uint groupId)
	{
		if (!ProtoPoolBase.CheckDefault(groupId))
		{
			this.groupId = groupId;
		}
	}

	public bool ShouldSerializeGroupId()
	{
		return __pbn__groupId.HasValue;
	}

	public void ResetGroupId()
	{
		__pbn__groupId = null;
	}

	public void SetPetId(uint petId)
	{
		if (!ProtoPoolBase.CheckDefault(petId))
		{
			this.petId = petId;
		}
	}

	public bool ShouldSerializePetId()
	{
		return __pbn__petId.HasValue;
	}

	public void ResetPetId()
	{
		__pbn__petId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMapId();
		ResetObjId();
		ResetSpecialType();
		ResetExpireTime();
		ResetIndex();
		ResetInit();
		ResetIsRandomMonster();
		ResetGroupId();
		ResetPetId();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
	}
}
