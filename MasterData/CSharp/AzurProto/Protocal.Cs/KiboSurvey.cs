using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboSurvey : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__refreshTime;

	private uint? __pbn__dayCount;

	[ProtoMember(1, Name = "data")]
	public List<KiboSurveyInfo> datas { get; } = new List<KiboSurveyInfo>();

	[ProtoMember(2, Name = "refresh_time")]
	public uint refreshTime
	{
		get
		{
			return __pbn__refreshTime.GetValueOrDefault();
		}
		set
		{
			__pbn__refreshTime = value;
		}
	}

	[ProtoMember(3, Name = "day_count")]
	public uint dayCount
	{
		get
		{
			return __pbn__dayCount.GetValueOrDefault();
		}
		set
		{
			__pbn__dayCount = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRefreshTime(uint refreshTime)
	{
		if (!ProtoPoolBase.CheckDefault(refreshTime))
		{
			this.refreshTime = refreshTime;
		}
	}

	public bool ShouldSerializeRefreshTime()
	{
		return __pbn__refreshTime.HasValue;
	}

	public void ResetRefreshTime()
	{
		__pbn__refreshTime = null;
	}

	public void SetDayCount(uint dayCount)
	{
		if (!ProtoPoolBase.CheckDefault(dayCount))
		{
			this.dayCount = dayCount;
		}
	}

	public bool ShouldSerializeDayCount()
	{
		return __pbn__dayCount.HasValue;
	}

	public void ResetDayCount()
	{
		__pbn__dayCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (KiboSurveyInfo data in datas)
		{
			if (data != null)
			{
				ProtoFactory.Recycle(data);
			}
		}
		datas.Clear();
		ResetRefreshTime();
		ResetDayCount();
	}
}
