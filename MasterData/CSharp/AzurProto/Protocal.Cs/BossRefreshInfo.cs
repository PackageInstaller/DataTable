using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BossRefreshInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__bossId;

	private uint? __pbn__refreshCount;

	private ulong? __pbn__lastRefreshTime;

	[ProtoMember(1, Name = "boss_id")]
	public uint bossId
	{
		get
		{
			return __pbn__bossId.GetValueOrDefault();
		}
		set
		{
			__pbn__bossId = value;
		}
	}

	[ProtoMember(2, Name = "refresh_count")]
	public uint refreshCount
	{
		get
		{
			return __pbn__refreshCount.GetValueOrDefault();
		}
		set
		{
			__pbn__refreshCount = value;
		}
	}

	[ProtoMember(3, Name = "last_refresh_time")]
	public ulong lastRefreshTime
	{
		get
		{
			return __pbn__lastRefreshTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastRefreshTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBossId(uint bossId)
	{
		if (!ProtoPoolBase.CheckDefault(bossId))
		{
			this.bossId = bossId;
		}
	}

	public bool ShouldSerializeBossId()
	{
		return __pbn__bossId.HasValue;
	}

	public void ResetBossId()
	{
		__pbn__bossId = null;
	}

	public void SetRefreshCount(uint refreshCount)
	{
		if (!ProtoPoolBase.CheckDefault(refreshCount))
		{
			this.refreshCount = refreshCount;
		}
	}

	public bool ShouldSerializeRefreshCount()
	{
		return __pbn__refreshCount.HasValue;
	}

	public void ResetRefreshCount()
	{
		__pbn__refreshCount = null;
	}

	public void SetLastRefreshTime(ulong lastRefreshTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastRefreshTime))
		{
			this.lastRefreshTime = lastRefreshTime;
		}
	}

	public bool ShouldSerializeLastRefreshTime()
	{
		return __pbn__lastRefreshTime.HasValue;
	}

	public void ResetLastRefreshTime()
	{
		__pbn__lastRefreshTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBossId();
		ResetRefreshCount();
		ResetLastRefreshTime();
	}
}
