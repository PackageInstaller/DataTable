using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FObjInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__uid;

	private FightObjType? __pbn__objType;

	private uint? __pbn__guid;

	private uint? __pbn__id;

	private uint? __pbn__level;

	private uint? __pbn__enemyPack;

	private uint? __pbn__time;

	private uint? __pbn__hp;

	private uint? __pbn__sp;

	private uint? __pbn__special;

	private uint? __pbn__playerId;

	private uint? __pbn__color;

	private uint? __pbn__catchPetSeed;

	private uint? __pbn__difficultyLevel;

	private uint? __pbn__petLenId;

	private uint? __pbn__mobCfgId;

	private uint? __pbn__areaId;

	private uint? __pbn__colorful;

	private uint? __pbn__playId;

	[ProtoMember(1, Name = "uid")]
	public ulong uid
	{
		get
		{
			return __pbn__uid.GetValueOrDefault();
		}
		set
		{
			__pbn__uid = value;
		}
	}

	[ProtoMember(2, Name = "obj_type")]
	[DefaultValue(FightObjType.FONone)]
	public FightObjType objType
	{
		get
		{
			return __pbn__objType.GetValueOrDefault();
		}
		set
		{
			__pbn__objType = value;
		}
	}

	[ProtoMember(3, Name = "guid")]
	public uint guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(4, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(5, Name = "level")]
	public uint level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	[ProtoMember(6, Name = "obj_key")]
	public ObjKey objKey { get; set; }

	[ProtoMember(7, Name = "enemy_pack")]
	public uint enemyPack
	{
		get
		{
			return __pbn__enemyPack.GetValueOrDefault();
		}
		set
		{
			__pbn__enemyPack = value;
		}
	}

	[ProtoMember(40)]
	public uint[] randPropSkills { get; set; }

	[ProtoMember(8, Name = "time")]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	[ProtoMember(9, Name = "hp")]
	public uint hp
	{
		get
		{
			return __pbn__hp.GetValueOrDefault();
		}
		set
		{
			__pbn__hp = value;
		}
	}

	[ProtoMember(10, Name = "sp")]
	public uint sp
	{
		get
		{
			return __pbn__sp.GetValueOrDefault();
		}
		set
		{
			__pbn__sp = value;
		}
	}

	[ProtoMember(11, Name = "skills")]
	public List<SkillCD> skills { get; } = new List<SkillCD>();

	[ProtoMember(12, Name = "buffs")]
	public List<BuffInfo> buffs { get; } = new List<BuffInfo>();

	[ProtoMember(13, Name = "move")]
	public MoveInfo move { get; set; }

	[ProtoMember(14, Name = "special")]
	public uint special
	{
		get
		{
			return __pbn__special.GetValueOrDefault();
		}
		set
		{
			__pbn__special = value;
		}
	}

	[ProtoMember(15)]
	public BreakVal breakVal { get; set; }

	[ProtoMember(16, Name = "player_id")]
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

	[ProtoMember(17, Name = "color")]
	public uint color
	{
		get
		{
			return __pbn__color.GetValueOrDefault();
		}
		set
		{
			__pbn__color = value;
		}
	}

	[ProtoMember(18, Name = "catch_pet_seed")]
	public uint catchPetSeed
	{
		get
		{
			return __pbn__catchPetSeed.GetValueOrDefault();
		}
		set
		{
			__pbn__catchPetSeed = value;
		}
	}

	[ProtoMember(19, Name = "catch_pet_times")]
	public List<CatchPetTimes> catchPetTimes { get; } = new List<CatchPetTimes>();

	[ProtoMember(20, Name = "difficulty_level")]
	public uint difficultyLevel
	{
		get
		{
			return __pbn__difficultyLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__difficultyLevel = value;
		}
	}

	[ProtoMember(21, Name = "pet_len_id")]
	public uint petLenId
	{
		get
		{
			return __pbn__petLenId.GetValueOrDefault();
		}
		set
		{
			__pbn__petLenId = value;
		}
	}

	[ProtoMember(22, Name = "mob_cfg_id")]
	public uint mobCfgId
	{
		get
		{
			return __pbn__mobCfgId.GetValueOrDefault();
		}
		set
		{
			__pbn__mobCfgId = value;
		}
	}

	[ProtoMember(23, Name = "area_id")]
	public uint areaId
	{
		get
		{
			return __pbn__areaId.GetValueOrDefault();
		}
		set
		{
			__pbn__areaId = value;
		}
	}

	[ProtoMember(24, Name = "colorful")]
	public uint colorful
	{
		get
		{
			return __pbn__colorful.GetValueOrDefault();
		}
		set
		{
			__pbn__colorful = value;
		}
	}

	[ProtoMember(25, Name = "dungeon_attr_info")]
	public MonsterDungeonAttrInfo dungeonAttrInfo { get; set; }

	[ProtoMember(26, Name = "play_id")]
	public uint playId
	{
		get
		{
			return __pbn__playId.GetValueOrDefault();
		}
		set
		{
			__pbn__playId = value;
		}
	}

	[ProtoMember(41, Name = "syn_client_elements")]
	public uint[] synClientElements { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUid(ulong uid)
	{
		if (!ProtoPoolBase.CheckDefault(uid))
		{
			this.uid = uid;
		}
	}

	public bool ShouldSerializeUid()
	{
		return __pbn__uid.HasValue;
	}

	public void ResetUid()
	{
		__pbn__uid = null;
	}

	public void SetObjType(FightObjType objType)
	{
		if (!ProtoPoolBase.CheckDefault(in objType))
		{
			this.objType = objType;
		}
	}

	public bool ShouldSerializeObjType()
	{
		return __pbn__objType.HasValue;
	}

	public void ResetObjType()
	{
		__pbn__objType = null;
	}

	public void SetGuid(uint guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetLevel(uint level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public void SetEnemyPack(uint enemyPack)
	{
		if (!ProtoPoolBase.CheckDefault(enemyPack))
		{
			this.enemyPack = enemyPack;
		}
	}

	public bool ShouldSerializeEnemyPack()
	{
		return __pbn__enemyPack.HasValue;
	}

	public void ResetEnemyPack()
	{
		__pbn__enemyPack = null;
	}

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public void SetHp(uint hp)
	{
		if (!ProtoPoolBase.CheckDefault(hp))
		{
			this.hp = hp;
		}
	}

	public bool ShouldSerializeHp()
	{
		return __pbn__hp.HasValue;
	}

	public void ResetHp()
	{
		__pbn__hp = null;
	}

	public void SetSp(uint sp)
	{
		if (!ProtoPoolBase.CheckDefault(sp))
		{
			this.sp = sp;
		}
	}

	public bool ShouldSerializeSp()
	{
		return __pbn__sp.HasValue;
	}

	public void ResetSp()
	{
		__pbn__sp = null;
	}

	public void SetSpecial(uint special)
	{
		if (!ProtoPoolBase.CheckDefault(special))
		{
			this.special = special;
		}
	}

	public bool ShouldSerializeSpecial()
	{
		return __pbn__special.HasValue;
	}

	public void ResetSpecial()
	{
		__pbn__special = null;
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

	public void SetColor(uint color)
	{
		if (!ProtoPoolBase.CheckDefault(color))
		{
			this.color = color;
		}
	}

	public bool ShouldSerializeColor()
	{
		return __pbn__color.HasValue;
	}

	public void ResetColor()
	{
		__pbn__color = null;
	}

	public void SetCatchPetSeed(uint catchPetSeed)
	{
		if (!ProtoPoolBase.CheckDefault(catchPetSeed))
		{
			this.catchPetSeed = catchPetSeed;
		}
	}

	public bool ShouldSerializeCatchPetSeed()
	{
		return __pbn__catchPetSeed.HasValue;
	}

	public void ResetCatchPetSeed()
	{
		__pbn__catchPetSeed = null;
	}

	public void SetDifficultyLevel(uint difficultyLevel)
	{
		if (!ProtoPoolBase.CheckDefault(difficultyLevel))
		{
			this.difficultyLevel = difficultyLevel;
		}
	}

	public bool ShouldSerializeDifficultyLevel()
	{
		return __pbn__difficultyLevel.HasValue;
	}

	public void ResetDifficultyLevel()
	{
		__pbn__difficultyLevel = null;
	}

	public void SetPetLenId(uint petLenId)
	{
		if (!ProtoPoolBase.CheckDefault(petLenId))
		{
			this.petLenId = petLenId;
		}
	}

	public bool ShouldSerializePetLenId()
	{
		return __pbn__petLenId.HasValue;
	}

	public void ResetPetLenId()
	{
		__pbn__petLenId = null;
	}

	public void SetMobCfgId(uint mobCfgId)
	{
		if (!ProtoPoolBase.CheckDefault(mobCfgId))
		{
			this.mobCfgId = mobCfgId;
		}
	}

	public bool ShouldSerializeMobCfgId()
	{
		return __pbn__mobCfgId.HasValue;
	}

	public void ResetMobCfgId()
	{
		__pbn__mobCfgId = null;
	}

	public void SetAreaId(uint areaId)
	{
		if (!ProtoPoolBase.CheckDefault(areaId))
		{
			this.areaId = areaId;
		}
	}

	public bool ShouldSerializeAreaId()
	{
		return __pbn__areaId.HasValue;
	}

	public void ResetAreaId()
	{
		__pbn__areaId = null;
	}

	public void SetColorful(uint colorful)
	{
		if (!ProtoPoolBase.CheckDefault(colorful))
		{
			this.colorful = colorful;
		}
	}

	public bool ShouldSerializeColorful()
	{
		return __pbn__colorful.HasValue;
	}

	public void ResetColorful()
	{
		__pbn__colorful = null;
	}

	public void SetPlayId(uint playId)
	{
		if (!ProtoPoolBase.CheckDefault(playId))
		{
			this.playId = playId;
		}
	}

	public bool ShouldSerializePlayId()
	{
		return __pbn__playId.HasValue;
	}

	public void ResetPlayId()
	{
		__pbn__playId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUid();
		ResetObjType();
		ResetGuid();
		ResetId();
		ResetLevel();
		if (objKey != null)
		{
			ProtoFactory.Recycle(objKey);
			objKey = null;
		}
		ResetEnemyPack();
		randPropSkills = null;
		ResetTime();
		ResetHp();
		ResetSp();
		foreach (SkillCD skill in skills)
		{
			if (skill != null)
			{
				ProtoFactory.Recycle(skill);
			}
		}
		skills.Clear();
		foreach (BuffInfo buff in buffs)
		{
			if (buff != null)
			{
				ProtoFactory.Recycle(buff);
			}
		}
		buffs.Clear();
		if (move != null)
		{
			ProtoFactory.Recycle(move);
			move = null;
		}
		ResetSpecial();
		if (breakVal != null)
		{
			ProtoFactory.Recycle(breakVal);
			breakVal = null;
		}
		ResetPlayerId();
		ResetColor();
		ResetCatchPetSeed();
		foreach (CatchPetTimes catchPetTime in catchPetTimes)
		{
			if (catchPetTime != null)
			{
				ProtoFactory.Recycle(catchPetTime);
			}
		}
		catchPetTimes.Clear();
		ResetDifficultyLevel();
		ResetPetLenId();
		ResetMobCfgId();
		ResetAreaId();
		ResetColorful();
		if (dungeonAttrInfo != null)
		{
			ProtoFactory.Recycle(dungeonAttrInfo);
			dungeonAttrInfo = null;
		}
		ResetPlayId();
		synClientElements = null;
	}
}
