using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PopperPartyMatchSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private long? __pbn__matchTime;

	private int? __pbn__reason;

	[ProtoMember(1, Name = "match_time")]
	public long matchTime
	{
		get
		{
			return __pbn__matchTime.GetValueOrDefault();
		}
		set
		{
			__pbn__matchTime = value;
		}
	}

	[ProtoMember(2, Name = "reason")]
	public int reason
	{
		get
		{
			return __pbn__reason.GetValueOrDefault();
		}
		set
		{
			__pbn__reason = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMatchTime(long matchTime)
	{
		if (!ProtoPoolBase.CheckDefault(matchTime))
		{
			this.matchTime = matchTime;
		}
	}

	public bool ShouldSerializeMatchTime()
	{
		return __pbn__matchTime.HasValue;
	}

	public void ResetMatchTime()
	{
		__pbn__matchTime = null;
	}

	public void SetReason(int reason)
	{
		if (!ProtoPoolBase.CheckDefault(reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason.HasValue;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMatchTime();
		ResetReason();
	}
}
