using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCKiboDuelArenaResultInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private KiboDuelFinType? __pbn__result;

	private KiboDuelArenaFinReason? __pbn__reason;

	private uint? __pbn__star;

	private ulong? __pbn__clearanceTime;

	private bool? __pbn__isCompetition;

	private bool? __pbn__isFirst;

	[ProtoMember(1, Name = "result")]
	[DefaultValue(KiboDuelFinType.KiboDuelFinInvalid)]
	public KiboDuelFinType result
	{
		get
		{
			return __pbn__result.GetValueOrDefault();
		}
		set
		{
			__pbn__result = value;
		}
	}

	[ProtoMember(2, Name = "reason")]
	[DefaultValue(KiboDuelArenaFinReason.KiboDuelArenaFinReasonInvalid)]
	public KiboDuelArenaFinReason reason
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

	[ProtoMember(3, Name = "star")]
	public uint star
	{
		get
		{
			return __pbn__star.GetValueOrDefault();
		}
		set
		{
			__pbn__star = value;
		}
	}

	[ProtoMember(4, Name = "clearance_time")]
	public ulong clearanceTime
	{
		get
		{
			return __pbn__clearanceTime.GetValueOrDefault();
		}
		set
		{
			__pbn__clearanceTime = value;
		}
	}

	[ProtoMember(5, Name = "is_competition")]
	public bool isCompetition
	{
		get
		{
			return __pbn__isCompetition == true;
		}
		set
		{
			__pbn__isCompetition = value;
		}
	}

	[ProtoMember(6, Name = "is_first")]
	public bool isFirst
	{
		get
		{
			return __pbn__isFirst == true;
		}
		set
		{
			__pbn__isFirst = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetResult(KiboDuelFinType result)
	{
		if (!ProtoPoolBase.CheckDefault(in result))
		{
			this.result = result;
		}
	}

	public bool ShouldSerializeResult()
	{
		return __pbn__result.HasValue;
	}

	public void ResetResult()
	{
		__pbn__result = null;
	}

	public void SetReason(KiboDuelArenaFinReason reason)
	{
		if (!ProtoPoolBase.CheckDefault(in reason))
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

	public void SetStar(uint star)
	{
		if (!ProtoPoolBase.CheckDefault(star))
		{
			this.star = star;
		}
	}

	public bool ShouldSerializeStar()
	{
		return __pbn__star.HasValue;
	}

	public void ResetStar()
	{
		__pbn__star = null;
	}

	public void SetClearanceTime(ulong clearanceTime)
	{
		if (!ProtoPoolBase.CheckDefault(clearanceTime))
		{
			this.clearanceTime = clearanceTime;
		}
	}

	public bool ShouldSerializeClearanceTime()
	{
		return __pbn__clearanceTime.HasValue;
	}

	public void ResetClearanceTime()
	{
		__pbn__clearanceTime = null;
	}

	public void SetIsCompetition(bool isCompetition)
	{
		if (!ProtoPoolBase.CheckDefault(isCompetition))
		{
			this.isCompetition = isCompetition;
		}
	}

	public bool ShouldSerializeIsCompetition()
	{
		return __pbn__isCompetition.HasValue;
	}

	public void ResetIsCompetition()
	{
		__pbn__isCompetition = null;
	}

	public void SetIsFirst(bool isFirst)
	{
		if (!ProtoPoolBase.CheckDefault(isFirst))
		{
			this.isFirst = isFirst;
		}
	}

	public bool ShouldSerializeIsFirst()
	{
		return __pbn__isFirst.HasValue;
	}

	public void ResetIsFirst()
	{
		__pbn__isFirst = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetResult();
		ResetReason();
		ResetStar();
		ResetClearanceTime();
		ResetIsCompetition();
		ResetIsFirst();
	}
}
