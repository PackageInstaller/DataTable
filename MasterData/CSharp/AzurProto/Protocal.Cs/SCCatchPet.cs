using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCCatchPet : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__tarId;

	private bool? __pbn__success;

	private ulong? __pbn__guid;

	private float? __pbn__randRate;

	[ProtoMember(1, Name = "tar_id")]
	public ulong tarId
	{
		get
		{
			return __pbn__tarId.GetValueOrDefault();
		}
		set
		{
			__pbn__tarId = value;
		}
	}

	[ProtoMember(2, Name = "success")]
	public bool success
	{
		get
		{
			return __pbn__success == true;
		}
		set
		{
			__pbn__success = value;
		}
	}

	[ProtoMember(3, Name = "guid")]
	public ulong guid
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

	[ProtoMember(4, Name = "rand_rate")]
	public float randRate
	{
		get
		{
			return __pbn__randRate.GetValueOrDefault();
		}
		set
		{
			__pbn__randRate = value;
		}
	}

	[ProtoMember(5, Name = "rewards")]
	public Rewards rewards { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTarId(ulong tarId)
	{
		if (!ProtoPoolBase.CheckDefault(tarId))
		{
			this.tarId = tarId;
		}
	}

	public bool ShouldSerializeTarId()
	{
		return __pbn__tarId.HasValue;
	}

	public void ResetTarId()
	{
		__pbn__tarId = null;
	}

	public void SetSuccess(bool success)
	{
		if (!ProtoPoolBase.CheckDefault(success))
		{
			this.success = success;
		}
	}

	public bool ShouldSerializeSuccess()
	{
		return __pbn__success.HasValue;
	}

	public void ResetSuccess()
	{
		__pbn__success = null;
	}

	public void SetGuid(ulong guid)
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

	public void SetRandRate(float randRate)
	{
		if (!ProtoPoolBase.CheckDefault(randRate))
		{
			this.randRate = randRate;
		}
	}

	public bool ShouldSerializeRandRate()
	{
		return __pbn__randRate.HasValue;
	}

	public void ResetRandRate()
	{
		__pbn__randRate = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTarId();
		ResetSuccess();
		ResetGuid();
		ResetRandRate();
		if (rewards != null)
		{
			ProtoFactory.Recycle(rewards);
			rewards = null;
		}
	}
}
