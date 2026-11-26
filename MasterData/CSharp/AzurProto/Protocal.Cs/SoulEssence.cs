using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SoulEssence : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__id;

	private uint? __pbn__lv;

	private ulong? __pbn__wearHero;

	private uint? __pbn__advance;

	private uint? __pbn__exp;

	private bool? __pbn__lock;

	private uint? __pbn__rank;

	private uint? __pbn__nums;

	private bool? __pbn__zombie;

	private ulong? __pbn__getTime;

	[ProtoMember(1, Name = "guid")]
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

	[ProtoMember(2, Name = "id")]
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

	[ProtoMember(3, Name = "lv")]
	public uint lv
	{
		get
		{
			return __pbn__lv.GetValueOrDefault();
		}
		set
		{
			__pbn__lv = value;
		}
	}

	[ProtoMember(5, Name = "wear_hero")]
	public ulong wearHero
	{
		get
		{
			return __pbn__wearHero.GetValueOrDefault();
		}
		set
		{
			__pbn__wearHero = value;
		}
	}

	[ProtoMember(6, Name = "advance")]
	public uint advance
	{
		get
		{
			return __pbn__advance.GetValueOrDefault();
		}
		set
		{
			__pbn__advance = value;
		}
	}

	[ProtoMember(7, Name = "exp")]
	public uint exp
	{
		get
		{
			return __pbn__exp.GetValueOrDefault();
		}
		set
		{
			__pbn__exp = value;
		}
	}

	[ProtoMember(9, Name = "lock")]
	public bool @lock
	{
		get
		{
			return __pbn__lock == true;
		}
		set
		{
			__pbn__lock = value;
		}
	}

	[ProtoMember(10, Name = "rank")]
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

	[ProtoMember(11, Name = "nums")]
	public uint nums
	{
		get
		{
			return __pbn__nums.GetValueOrDefault();
		}
		set
		{
			__pbn__nums = value;
		}
	}

	[ProtoMember(12, Name = "zombie")]
	public bool zombie
	{
		get
		{
			return __pbn__zombie == true;
		}
		set
		{
			__pbn__zombie = value;
		}
	}

	[ProtoMember(13, Name = "get_time")]
	public ulong getTime
	{
		get
		{
			return __pbn__getTime.GetValueOrDefault();
		}
		set
		{
			__pbn__getTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetLv(uint lv)
	{
		if (!ProtoPoolBase.CheckDefault(lv))
		{
			this.lv = lv;
		}
	}

	public bool ShouldSerializeLv()
	{
		return __pbn__lv.HasValue;
	}

	public void ResetLv()
	{
		__pbn__lv = null;
	}

	public void SetWearHero(ulong wearHero)
	{
		if (!ProtoPoolBase.CheckDefault(wearHero))
		{
			this.wearHero = wearHero;
		}
	}

	public bool ShouldSerializeWearHero()
	{
		return __pbn__wearHero.HasValue;
	}

	public void ResetWearHero()
	{
		__pbn__wearHero = null;
	}

	public void SetAdvance(uint advance)
	{
		if (!ProtoPoolBase.CheckDefault(advance))
		{
			this.advance = advance;
		}
	}

	public bool ShouldSerializeAdvance()
	{
		return __pbn__advance.HasValue;
	}

	public void ResetAdvance()
	{
		__pbn__advance = null;
	}

	public void SetExp(uint exp)
	{
		if (!ProtoPoolBase.CheckDefault(exp))
		{
			this.exp = exp;
		}
	}

	public bool ShouldSerializeExp()
	{
		return __pbn__exp.HasValue;
	}

	public void ResetExp()
	{
		__pbn__exp = null;
	}

	public void SetLock(bool @lock)
	{
		if (!ProtoPoolBase.CheckDefault(@lock))
		{
			this.@lock = @lock;
		}
	}

	public bool ShouldSerializeLock()
	{
		return __pbn__lock.HasValue;
	}

	public void ResetLock()
	{
		__pbn__lock = null;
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

	public void SetNums(uint nums)
	{
		if (!ProtoPoolBase.CheckDefault(nums))
		{
			this.nums = nums;
		}
	}

	public bool ShouldSerializeNums()
	{
		return __pbn__nums.HasValue;
	}

	public void ResetNums()
	{
		__pbn__nums = null;
	}

	public void SetZombie(bool zombie)
	{
		if (!ProtoPoolBase.CheckDefault(zombie))
		{
			this.zombie = zombie;
		}
	}

	public bool ShouldSerializeZombie()
	{
		return __pbn__zombie.HasValue;
	}

	public void ResetZombie()
	{
		__pbn__zombie = null;
	}

	public void SetGetTime(ulong getTime)
	{
		if (!ProtoPoolBase.CheckDefault(getTime))
		{
			this.getTime = getTime;
		}
	}

	public bool ShouldSerializeGetTime()
	{
		return __pbn__getTime.HasValue;
	}

	public void ResetGetTime()
	{
		__pbn__getTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetId();
		ResetLv();
		ResetWearHero();
		ResetAdvance();
		ResetExp();
		ResetLock();
		ResetRank();
		ResetNums();
		ResetZombie();
		ResetGetTime();
	}
}
