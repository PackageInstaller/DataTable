using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EntrustInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__entrustId;

	private uint? __pbn__entrustStar;

	private ulong? __pbn__successTime;

	private uint? __pbn__groupId;

	private uint? __pbn__difficultyId;

	private uint? __pbn__entrustStartBit;

	[ProtoMember(1, Name = "entrust_id")]
	public uint entrustId
	{
		get
		{
			return __pbn__entrustId.GetValueOrDefault();
		}
		set
		{
			__pbn__entrustId = value;
		}
	}

	[ProtoMember(2, Name = "entrust_star")]
	public uint entrustStar
	{
		get
		{
			return __pbn__entrustStar.GetValueOrDefault();
		}
		set
		{
			__pbn__entrustStar = value;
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

	[ProtoMember(4, Name = "group_id")]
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

	[ProtoMember(5, Name = "difficulty_id")]
	public uint difficultyId
	{
		get
		{
			return __pbn__difficultyId.GetValueOrDefault();
		}
		set
		{
			__pbn__difficultyId = value;
		}
	}

	[ProtoMember(6, Name = "entrust_start_bit")]
	public uint entrustStartBit
	{
		get
		{
			return __pbn__entrustStartBit.GetValueOrDefault();
		}
		set
		{
			__pbn__entrustStartBit = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEntrustId(uint entrustId)
	{
		if (!ProtoPoolBase.CheckDefault(entrustId))
		{
			this.entrustId = entrustId;
		}
	}

	public bool ShouldSerializeEntrustId()
	{
		return __pbn__entrustId.HasValue;
	}

	public void ResetEntrustId()
	{
		__pbn__entrustId = null;
	}

	public void SetEntrustStar(uint entrustStar)
	{
		if (!ProtoPoolBase.CheckDefault(entrustStar))
		{
			this.entrustStar = entrustStar;
		}
	}

	public bool ShouldSerializeEntrustStar()
	{
		return __pbn__entrustStar.HasValue;
	}

	public void ResetEntrustStar()
	{
		__pbn__entrustStar = null;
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

	public void SetDifficultyId(uint difficultyId)
	{
		if (!ProtoPoolBase.CheckDefault(difficultyId))
		{
			this.difficultyId = difficultyId;
		}
	}

	public bool ShouldSerializeDifficultyId()
	{
		return __pbn__difficultyId.HasValue;
	}

	public void ResetDifficultyId()
	{
		__pbn__difficultyId = null;
	}

	public void SetEntrustStartBit(uint entrustStartBit)
	{
		if (!ProtoPoolBase.CheckDefault(entrustStartBit))
		{
			this.entrustStartBit = entrustStartBit;
		}
	}

	public bool ShouldSerializeEntrustStartBit()
	{
		return __pbn__entrustStartBit.HasValue;
	}

	public void ResetEntrustStartBit()
	{
		__pbn__entrustStartBit = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEntrustId();
		ResetEntrustStar();
		ResetSuccessTime();
		ResetGroupId();
		ResetDifficultyId();
		ResetEntrustStartBit();
	}
}
