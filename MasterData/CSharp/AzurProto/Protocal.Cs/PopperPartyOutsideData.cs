using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PopperPartyOutsideData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__full;

	private ulong? __pbn__heroId;

	private long? __pbn__banTime;

	[ProtoMember(1, Name = "full")]
	public bool full
	{
		get
		{
			return __pbn__full == true;
		}
		set
		{
			__pbn__full = value;
		}
	}

	[ProtoMember(2, Name = "hero_id")]
	public ulong heroId
	{
		get
		{
			return __pbn__heroId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroId = value;
		}
	}

	[ProtoMember(3, Name = "ban_time")]
	public long banTime
	{
		get
		{
			return __pbn__banTime.GetValueOrDefault();
		}
		set
		{
			__pbn__banTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFull(bool full)
	{
		if (!ProtoPoolBase.CheckDefault(full))
		{
			this.full = full;
		}
	}

	public bool ShouldSerializeFull()
	{
		return __pbn__full.HasValue;
	}

	public void ResetFull()
	{
		__pbn__full = null;
	}

	public void SetHeroId(ulong heroId)
	{
		if (!ProtoPoolBase.CheckDefault(heroId))
		{
			this.heroId = heroId;
		}
	}

	public bool ShouldSerializeHeroId()
	{
		return __pbn__heroId.HasValue;
	}

	public void ResetHeroId()
	{
		__pbn__heroId = null;
	}

	public void SetBanTime(long banTime)
	{
		if (!ProtoPoolBase.CheckDefault(banTime))
		{
			this.banTime = banTime;
		}
	}

	public bool ShouldSerializeBanTime()
	{
		return __pbn__banTime.HasValue;
	}

	public void ResetBanTime()
	{
		__pbn__banTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetFull();
		ResetHeroId();
		ResetBanTime();
	}
}
