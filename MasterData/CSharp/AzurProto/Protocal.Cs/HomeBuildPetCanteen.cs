using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeBuildPetCanteen : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__foodValue;

	[ProtoMember(1, Name = "pets")]
	public List<PetEatInfo> pets { get; } = new List<PetEatInfo>();

	[ProtoMember(2, Name = "food_value")]
	public uint foodValue
	{
		get
		{
			return __pbn__foodValue.GetValueOrDefault();
		}
		set
		{
			__pbn__foodValue = value;
		}
	}

	[ProtoMember(3, Name = "foods")]
	public List<CommonItem> foods { get; } = new List<CommonItem>();

	[ProtoMember(5, Name = "food_extra_ids")]
	public uint[] foodExtraIds { get; set; }

	[ProtoMember(6, Name = "food_extra_values")]
	public uint[] foodExtraValues { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFoodValue(uint foodValue)
	{
		if (!ProtoPoolBase.CheckDefault(foodValue))
		{
			this.foodValue = foodValue;
		}
	}

	public bool ShouldSerializeFoodValue()
	{
		return __pbn__foodValue.HasValue;
	}

	public void ResetFoodValue()
	{
		__pbn__foodValue = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (PetEatInfo pet in pets)
		{
			if (pet != null)
			{
				ProtoFactory.Recycle(pet);
			}
		}
		pets.Clear();
		ResetFoodValue();
		foreach (CommonItem food in foods)
		{
			if (food != null)
			{
				ProtoFactory.Recycle(food);
			}
		}
		foods.Clear();
		foodExtraIds = null;
		foodExtraValues = null;
	}
}
