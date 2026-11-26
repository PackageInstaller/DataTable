using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboTourGroup : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__totalTimes;

	[ProtoMember(1, Name = "total_times")]
	public uint totalTimes
	{
		get
		{
			return __pbn__totalTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__totalTimes = value;
		}
	}

	[ProtoMember(2, Name = "tour_data")]
	public List<TourGroup> tourDatas { get; } = new List<TourGroup>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTotalTimes(uint totalTimes)
	{
		if (!ProtoPoolBase.CheckDefault(totalTimes))
		{
			this.totalTimes = totalTimes;
		}
	}

	public bool ShouldSerializeTotalTimes()
	{
		return __pbn__totalTimes.HasValue;
	}

	public void ResetTotalTimes()
	{
		__pbn__totalTimes = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTotalTimes();
		foreach (TourGroup tourData in tourDatas)
		{
			if (tourData != null)
			{
				ProtoFactory.Recycle(tourData);
			}
		}
		tourDatas.Clear();
	}
}
