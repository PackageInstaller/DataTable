using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPetEatFinish : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__petGuid;

	private uint? __pbn__foodId;

	[ProtoMember(1, Name = "pet_guid")]
	public ulong petGuid
	{
		get
		{
			return __pbn__petGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__petGuid = value;
		}
	}

	[ProtoMember(2, Name = "food_id")]
	public uint foodId
	{
		get
		{
			return __pbn__foodId.GetValueOrDefault();
		}
		set
		{
			__pbn__foodId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPetGuid(ulong petGuid)
	{
		if (!ProtoPoolBase.CheckDefault(petGuid))
		{
			this.petGuid = petGuid;
		}
	}

	public bool ShouldSerializePetGuid()
	{
		return __pbn__petGuid.HasValue;
	}

	public void ResetPetGuid()
	{
		__pbn__petGuid = null;
	}

	public void SetFoodId(uint foodId)
	{
		if (!ProtoPoolBase.CheckDefault(foodId))
		{
			this.foodId = foodId;
		}
	}

	public bool ShouldSerializeFoodId()
	{
		return __pbn__foodId.HasValue;
	}

	public void ResetFoodId()
	{
		__pbn__foodId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetGuid();
		ResetFoodId();
	}
}
