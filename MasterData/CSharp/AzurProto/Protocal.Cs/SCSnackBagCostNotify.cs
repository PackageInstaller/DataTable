using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCSnackBagCostNotify : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__bagType;

	private uint? __pbn__satietyVal;

	private ulong? __pbn__targetId;

	[ProtoMember(1, Name = "bag_type")]
	public uint bagType
	{
		get
		{
			return __pbn__bagType.GetValueOrDefault();
		}
		set
		{
			__pbn__bagType = value;
		}
	}

	[ProtoMember(2, Name = "satiety_val")]
	public uint satietyVal
	{
		get
		{
			return __pbn__satietyVal.GetValueOrDefault();
		}
		set
		{
			__pbn__satietyVal = value;
		}
	}

	[ProtoMember(3, Name = "cost_items")]
	public List<SnackSlot> costItems { get; } = new List<SnackSlot>();

	[ProtoMember(4, Name = "target_id")]
	public ulong targetId
	{
		get
		{
			return __pbn__targetId.GetValueOrDefault();
		}
		set
		{
			__pbn__targetId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBagType(uint bagType)
	{
		if (!ProtoPoolBase.CheckDefault(bagType))
		{
			this.bagType = bagType;
		}
	}

	public bool ShouldSerializeBagType()
	{
		return __pbn__bagType.HasValue;
	}

	public void ResetBagType()
	{
		__pbn__bagType = null;
	}

	public void SetSatietyVal(uint satietyVal)
	{
		if (!ProtoPoolBase.CheckDefault(satietyVal))
		{
			this.satietyVal = satietyVal;
		}
	}

	public bool ShouldSerializeSatietyVal()
	{
		return __pbn__satietyVal.HasValue;
	}

	public void ResetSatietyVal()
	{
		__pbn__satietyVal = null;
	}

	public void SetTargetId(ulong targetId)
	{
		if (!ProtoPoolBase.CheckDefault(targetId))
		{
			this.targetId = targetId;
		}
	}

	public bool ShouldSerializeTargetId()
	{
		return __pbn__targetId.HasValue;
	}

	public void ResetTargetId()
	{
		__pbn__targetId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBagType();
		ResetSatietyVal();
		foreach (SnackSlot costItem in costItems)
		{
			if (costItem != null)
			{
				ProtoFactory.Recycle(costItem);
			}
		}
		costItems.Clear();
		ResetTargetId();
	}
}
