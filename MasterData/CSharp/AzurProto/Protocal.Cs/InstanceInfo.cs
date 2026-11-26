using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class InstanceInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__insId;

	private uint? __pbn__insStar;

	private ulong? __pbn__successTime;

	private ulong? __pbn__score;

	private bool? __pbn__autoAfkUnlocked;

	private bool? __pbn__firstReward;

	[ProtoMember(1, Name = "ins_id")]
	public uint insId
	{
		get
		{
			return __pbn__insId.GetValueOrDefault();
		}
		set
		{
			__pbn__insId = value;
		}
	}

	[ProtoMember(2, Name = "ins_star")]
	public uint insStar
	{
		get
		{
			return __pbn__insStar.GetValueOrDefault();
		}
		set
		{
			__pbn__insStar = value;
		}
	}

	[ProtoMember(3, Name = "success_time")]
	public ulong successTime
	{
		get
		{
			return __pbn__successTime.GetValueOrDefault();
		}
		set
		{
			__pbn__successTime = value;
		}
	}

	[ProtoMember(4, Name = "score")]
	public ulong score
	{
		get
		{
			return __pbn__score.GetValueOrDefault();
		}
		set
		{
			__pbn__score = value;
		}
	}

	[ProtoMember(5, Name = "auto_afk_unlocked")]
	public bool autoAfkUnlocked
	{
		get
		{
			return __pbn__autoAfkUnlocked == true;
		}
		set
		{
			__pbn__autoAfkUnlocked = value;
		}
	}

	[ProtoMember(6, Name = "first_reward")]
	public bool firstReward
	{
		get
		{
			return __pbn__firstReward == true;
		}
		set
		{
			__pbn__firstReward = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetInsId(uint insId)
	{
		if (!ProtoPoolBase.CheckDefault(insId))
		{
			this.insId = insId;
		}
	}

	public bool ShouldSerializeInsId()
	{
		return __pbn__insId.HasValue;
	}

	public void ResetInsId()
	{
		__pbn__insId = null;
	}

	public void SetInsStar(uint insStar)
	{
		if (!ProtoPoolBase.CheckDefault(insStar))
		{
			this.insStar = insStar;
		}
	}

	public bool ShouldSerializeInsStar()
	{
		return __pbn__insStar.HasValue;
	}

	public void ResetInsStar()
	{
		__pbn__insStar = null;
	}

	public void SetSuccessTime(ulong successTime)
	{
		if (!ProtoPoolBase.CheckDefault(successTime))
		{
			this.successTime = successTime;
		}
	}

	public bool ShouldSerializeSuccessTime()
	{
		return __pbn__successTime.HasValue;
	}

	public void ResetSuccessTime()
	{
		__pbn__successTime = null;
	}

	public void SetScore(ulong score)
	{
		if (!ProtoPoolBase.CheckDefault(score))
		{
			this.score = score;
		}
	}

	public bool ShouldSerializeScore()
	{
		return __pbn__score.HasValue;
	}

	public void ResetScore()
	{
		__pbn__score = null;
	}

	public void SetAutoAfkUnlocked(bool autoAfkUnlocked)
	{
		if (!ProtoPoolBase.CheckDefault(autoAfkUnlocked))
		{
			this.autoAfkUnlocked = autoAfkUnlocked;
		}
	}

	public bool ShouldSerializeAutoAfkUnlocked()
	{
		return __pbn__autoAfkUnlocked.HasValue;
	}

	public void ResetAutoAfkUnlocked()
	{
		__pbn__autoAfkUnlocked = null;
	}

	public void SetFirstReward(bool firstReward)
	{
		if (!ProtoPoolBase.CheckDefault(firstReward))
		{
			this.firstReward = firstReward;
		}
	}

	public bool ShouldSerializeFirstReward()
	{
		return __pbn__firstReward.HasValue;
	}

	public void ResetFirstReward()
	{
		__pbn__firstReward = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetInsId();
		ResetInsStar();
		ResetSuccessTime();
		ResetScore();
		ResetAutoAfkUnlocked();
		ResetFirstReward();
	}
}
