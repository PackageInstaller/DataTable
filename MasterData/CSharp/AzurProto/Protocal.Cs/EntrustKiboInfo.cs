using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EntrustKiboInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__kiboDuleId;

	private uint? __pbn__entrustStar;

	private ulong? __pbn__successTime;

	[ProtoMember(1, Name = "kibo_dule_id")]
	public uint kiboDuleId
	{
		get
		{
			return __pbn__kiboDuleId.GetValueOrDefault();
		}
		set
		{
			__pbn__kiboDuleId = value;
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetKiboDuleId(uint kiboDuleId)
	{
		if (!ProtoPoolBase.CheckDefault(kiboDuleId))
		{
			this.kiboDuleId = kiboDuleId;
		}
	}

	public bool ShouldSerializeKiboDuleId()
	{
		return __pbn__kiboDuleId.HasValue;
	}

	public void ResetKiboDuleId()
	{
		__pbn__kiboDuleId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetKiboDuleId();
		ResetEntrustStar();
		ResetSuccessTime();
	}
}
