using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomePetAutoWorkInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__plantPet;

	private ulong? __pbn__waterPet;

	private ulong? __pbn__harvestPet;

	private uint? __pbn__blockId;

	private uint? __pbn__waterTarget;

	[ProtoMember(1, Name = "plant_pet")]
	public ulong plantPet
	{
		get
		{
			return __pbn__plantPet.GetValueOrDefault();
		}
		set
		{
			__pbn__plantPet = value;
		}
	}

	[ProtoMember(2, Name = "water_pet")]
	public ulong waterPet
	{
		get
		{
			return __pbn__waterPet.GetValueOrDefault();
		}
		set
		{
			__pbn__waterPet = value;
		}
	}

	[ProtoMember(3, Name = "harvest_pet")]
	public ulong harvestPet
	{
		get
		{
			return __pbn__harvestPet.GetValueOrDefault();
		}
		set
		{
			__pbn__harvestPet = value;
		}
	}

	[ProtoMember(4, Name = "seeds")]
	public List<CommonItem> seeds { get; } = new List<CommonItem>();

	[ProtoMember(5, Name = "crops")]
	public List<CommonItem> crops { get; } = new List<CommonItem>();

	[ProtoMember(6, Name = "block_id")]
	public uint blockId
	{
		get
		{
			return __pbn__blockId.GetValueOrDefault();
		}
		set
		{
			__pbn__blockId = value;
		}
	}

	[ProtoMember(7, Name = "water_target")]
	public uint waterTarget
	{
		get
		{
			return __pbn__waterTarget.GetValueOrDefault();
		}
		set
		{
			__pbn__waterTarget = value;
		}
	}

	[ProtoMember(8, Name = "got_crops")]
	public List<CommonItem> gotCrops { get; } = new List<CommonItem>();

	[ProtoMember(14, Name = "slot_satiety_reduce")]
	public List<SlotSatietyReduceInfo> slotSatietyReduces { get; } = new List<SlotSatietyReduceInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlantPet(ulong plantPet)
	{
		if (!ProtoPoolBase.CheckDefault(plantPet))
		{
			this.plantPet = plantPet;
		}
	}

	public bool ShouldSerializePlantPet()
	{
		return __pbn__plantPet.HasValue;
	}

	public void ResetPlantPet()
	{
		__pbn__plantPet = null;
	}

	public void SetWaterPet(ulong waterPet)
	{
		if (!ProtoPoolBase.CheckDefault(waterPet))
		{
			this.waterPet = waterPet;
		}
	}

	public bool ShouldSerializeWaterPet()
	{
		return __pbn__waterPet.HasValue;
	}

	public void ResetWaterPet()
	{
		__pbn__waterPet = null;
	}

	public void SetHarvestPet(ulong harvestPet)
	{
		if (!ProtoPoolBase.CheckDefault(harvestPet))
		{
			this.harvestPet = harvestPet;
		}
	}

	public bool ShouldSerializeHarvestPet()
	{
		return __pbn__harvestPet.HasValue;
	}

	public void ResetHarvestPet()
	{
		__pbn__harvestPet = null;
	}

	public void SetBlockId(uint blockId)
	{
		if (!ProtoPoolBase.CheckDefault(blockId))
		{
			this.blockId = blockId;
		}
	}

	public bool ShouldSerializeBlockId()
	{
		return __pbn__blockId.HasValue;
	}

	public void ResetBlockId()
	{
		__pbn__blockId = null;
	}

	public void SetWaterTarget(uint waterTarget)
	{
		if (!ProtoPoolBase.CheckDefault(waterTarget))
		{
			this.waterTarget = waterTarget;
		}
	}

	public bool ShouldSerializeWaterTarget()
	{
		return __pbn__waterTarget.HasValue;
	}

	public void ResetWaterTarget()
	{
		__pbn__waterTarget = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPlantPet();
		ResetWaterPet();
		ResetHarvestPet();
		foreach (CommonItem seed in seeds)
		{
			if (seed != null)
			{
				ProtoFactory.Recycle(seed);
			}
		}
		seeds.Clear();
		foreach (CommonItem crop in crops)
		{
			if (crop != null)
			{
				ProtoFactory.Recycle(crop);
			}
		}
		crops.Clear();
		ResetBlockId();
		ResetWaterTarget();
		foreach (CommonItem gotCrop in gotCrops)
		{
			if (gotCrop != null)
			{
				ProtoFactory.Recycle(gotCrop);
			}
		}
		gotCrops.Clear();
		foreach (SlotSatietyReduceInfo slotSatietyReduce in slotSatietyReduces)
		{
			if (slotSatietyReduce != null)
			{
				ProtoFactory.Recycle(slotSatietyReduce);
			}
		}
		slotSatietyReduces.Clear();
	}
}
