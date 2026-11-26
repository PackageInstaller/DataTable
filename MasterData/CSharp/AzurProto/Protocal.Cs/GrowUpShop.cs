using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpShop : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	[ProtoMember(1, Name = "activity_id")]
	public uint activityId
	{
		get
		{
			return __pbn__activityId.GetValueOrDefault();
		}
		set
		{
			__pbn__activityId = value;
		}
	}

	[ProtoMember(2, Name = "datas")]
	public List<GrowUpShopAllGoodData> datas { get; } = new List<GrowUpShopAllGoodData>();

	[ProtoMember(3, Name = "sub_type_datas")]
	public List<GrowUpShopGoodSubTypeData> subTypeDatas { get; } = new List<GrowUpShopGoodSubTypeData>();

	[ProtoMember(4, Name = "effect_enable_ids")]
	public uint[] effectEnableIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetActivityId(uint activityId)
	{
		if (!ProtoPoolBase.CheckDefault(activityId))
		{
			this.activityId = activityId;
		}
	}

	public bool ShouldSerializeActivityId()
	{
		return __pbn__activityId.HasValue;
	}

	public void ResetActivityId()
	{
		__pbn__activityId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		foreach (GrowUpShopAllGoodData data in datas)
		{
			if (data != null)
			{
				ProtoFactory.Recycle(data);
			}
		}
		datas.Clear();
		foreach (GrowUpShopGoodSubTypeData subTypeData in subTypeDatas)
		{
			if (subTypeData != null)
			{
				ProtoFactory.Recycle(subTypeData);
			}
		}
		subTypeDatas.Clear();
		effectEnableIds = null;
	}
}
