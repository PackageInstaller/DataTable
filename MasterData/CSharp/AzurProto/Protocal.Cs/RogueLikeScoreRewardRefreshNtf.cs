using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueLikeScoreRewardRefreshNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__timeType;

	private uint? __pbn__scoreType;

	private ulong? __pbn__timeStamp;

	private bool? __pbn__isNew;

	[ProtoMember(1, Name = "time_type")]
	public uint timeType
	{
		get
		{
			return __pbn__timeType.GetValueOrDefault();
		}
		set
		{
			__pbn__timeType = value;
		}
	}

	[ProtoMember(2, Name = "score_type")]
	public uint scoreType
	{
		get
		{
			return __pbn__scoreType.GetValueOrDefault();
		}
		set
		{
			__pbn__scoreType = value;
		}
	}

	[ProtoMember(3, Name = "time_stamp")]
	public ulong timeStamp
	{
		get
		{
			return __pbn__timeStamp.GetValueOrDefault();
		}
		set
		{
			__pbn__timeStamp = value;
		}
	}

	[ProtoMember(4, Name = "is_new")]
	public bool isNew
	{
		get
		{
			return __pbn__isNew == true;
		}
		set
		{
			__pbn__isNew = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTimeType(uint timeType)
	{
		if (!ProtoPoolBase.CheckDefault(timeType))
		{
			this.timeType = timeType;
		}
	}

	public bool ShouldSerializeTimeType()
	{
		return __pbn__timeType.HasValue;
	}

	public void ResetTimeType()
	{
		__pbn__timeType = null;
	}

	public void SetScoreType(uint scoreType)
	{
		if (!ProtoPoolBase.CheckDefault(scoreType))
		{
			this.scoreType = scoreType;
		}
	}

	public bool ShouldSerializeScoreType()
	{
		return __pbn__scoreType.HasValue;
	}

	public void ResetScoreType()
	{
		__pbn__scoreType = null;
	}

	public void SetTimeStamp(ulong timeStamp)
	{
		if (!ProtoPoolBase.CheckDefault(timeStamp))
		{
			this.timeStamp = timeStamp;
		}
	}

	public bool ShouldSerializeTimeStamp()
	{
		return __pbn__timeStamp.HasValue;
	}

	public void ResetTimeStamp()
	{
		__pbn__timeStamp = null;
	}

	public void SetIsNew(bool isNew)
	{
		if (!ProtoPoolBase.CheckDefault(isNew))
		{
			this.isNew = isNew;
		}
	}

	public bool ShouldSerializeIsNew()
	{
		return __pbn__isNew.HasValue;
	}

	public void ResetIsNew()
	{
		__pbn__isNew = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTimeType();
		ResetScoreType();
		ResetTimeStamp();
		ResetIsNew();
	}
}
