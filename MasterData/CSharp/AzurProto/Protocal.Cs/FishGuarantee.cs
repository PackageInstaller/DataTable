using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FishGuarantee : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__failTime;

	private uint? __pbn__failCount;

	private uint? __pbn__successCount;

	[ProtoMember(1, Name = "fail_time")]
	public uint failTime
	{
		get
		{
			return __pbn__failTime.GetValueOrDefault();
		}
		set
		{
			__pbn__failTime = value;
		}
	}

	[ProtoMember(2, Name = "fail_count")]
	public uint failCount
	{
		get
		{
			return __pbn__failCount.GetValueOrDefault();
		}
		set
		{
			__pbn__failCount = value;
		}
	}

	[ProtoMember(3, Name = "success_count")]
	public uint successCount
	{
		get
		{
			return __pbn__successCount.GetValueOrDefault();
		}
		set
		{
			__pbn__successCount = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFailTime(uint failTime)
	{
		if (!ProtoPoolBase.CheckDefault(failTime))
		{
			this.failTime = failTime;
		}
	}

	public bool ShouldSerializeFailTime()
	{
		return __pbn__failTime.HasValue;
	}

	public void ResetFailTime()
	{
		__pbn__failTime = null;
	}

	public void SetFailCount(uint failCount)
	{
		if (!ProtoPoolBase.CheckDefault(failCount))
		{
			this.failCount = failCount;
		}
	}

	public bool ShouldSerializeFailCount()
	{
		return __pbn__failCount.HasValue;
	}

	public void ResetFailCount()
	{
		__pbn__failCount = null;
	}

	public void SetSuccessCount(uint successCount)
	{
		if (!ProtoPoolBase.CheckDefault(successCount))
		{
			this.successCount = successCount;
		}
	}

	public bool ShouldSerializeSuccessCount()
	{
		return __pbn__successCount.HasValue;
	}

	public void ResetSuccessCount()
	{
		__pbn__successCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetFailTime();
		ResetFailCount();
		ResetSuccessCount();
	}
}
