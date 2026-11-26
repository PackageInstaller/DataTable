using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCNDayInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__unlockDay;

	private uint? __pbn__totalCount;

	[ProtoMember(1, Name = "unlock_day")]
	public uint unlockDay
	{
		get
		{
			return __pbn__unlockDay.GetValueOrDefault();
		}
		set
		{
			__pbn__unlockDay = value;
		}
	}

	[ProtoMember(2, Name = "total_count")]
	public uint totalCount
	{
		get
		{
			return __pbn__totalCount.GetValueOrDefault();
		}
		set
		{
			__pbn__totalCount = value;
		}
	}

	[ProtoMember(3, Name = "target_infos")]
	public List<NDayTargetActivity> targetInfos { get; } = new List<NDayTargetActivity>();

	[ProtoMember(4, Name = "total_infos")]
	public List<NDayTargetTotalInfo> totalInfos { get; } = new List<NDayTargetTotalInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetUnlockDay(uint unlockDay)
	{
		if (!ProtoPoolBase.CheckDefault(unlockDay))
		{
			this.unlockDay = unlockDay;
		}
	}

	public bool ShouldSerializeUnlockDay()
	{
		return __pbn__unlockDay.HasValue;
	}

	public void ResetUnlockDay()
	{
		__pbn__unlockDay = null;
	}

	public void SetTotalCount(uint totalCount)
	{
		if (!ProtoPoolBase.CheckDefault(totalCount))
		{
			this.totalCount = totalCount;
		}
	}

	public bool ShouldSerializeTotalCount()
	{
		return __pbn__totalCount.HasValue;
	}

	public void ResetTotalCount()
	{
		__pbn__totalCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetUnlockDay();
		ResetTotalCount();
		foreach (NDayTargetActivity targetInfo in targetInfos)
		{
			if (targetInfo != null)
			{
				ProtoFactory.Recycle(targetInfo);
			}
		}
		targetInfos.Clear();
		foreach (NDayTargetTotalInfo totalInfo in totalInfos)
		{
			if (totalInfo != null)
			{
				ProtoFactory.Recycle(totalInfo);
			}
		}
		totalInfos.Clear();
	}
}
