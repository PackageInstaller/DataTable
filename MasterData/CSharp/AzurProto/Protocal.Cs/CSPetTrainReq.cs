using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPetTrainReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private ulong? __pbn__trainPet;

	private ulong? __pbn__partnerTrainPet;

	private uint? __pbn__chooseType;

	[ProtoMember(1, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(2, Name = "train_pet")]
	public ulong trainPet
	{
		get
		{
			return __pbn__trainPet.GetValueOrDefault();
		}
		set
		{
			__pbn__trainPet = value;
		}
	}

	[ProtoMember(3, Name = "partner_train_pet")]
	public ulong partnerTrainPet
	{
		get
		{
			return __pbn__partnerTrainPet.GetValueOrDefault();
		}
		set
		{
			__pbn__partnerTrainPet = value;
		}
	}

	[ProtoMember(4, Name = "choose_type")]
	public uint chooseType
	{
		get
		{
			return __pbn__chooseType.GetValueOrDefault();
		}
		set
		{
			__pbn__chooseType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetTrainPet(ulong trainPet)
	{
		if (!ProtoPoolBase.CheckDefault(trainPet))
		{
			this.trainPet = trainPet;
		}
	}

	public bool ShouldSerializeTrainPet()
	{
		return __pbn__trainPet.HasValue;
	}

	public void ResetTrainPet()
	{
		__pbn__trainPet = null;
	}

	public void SetPartnerTrainPet(ulong partnerTrainPet)
	{
		if (!ProtoPoolBase.CheckDefault(partnerTrainPet))
		{
			this.partnerTrainPet = partnerTrainPet;
		}
	}

	public bool ShouldSerializePartnerTrainPet()
	{
		return __pbn__partnerTrainPet.HasValue;
	}

	public void ResetPartnerTrainPet()
	{
		__pbn__partnerTrainPet = null;
	}

	public void SetChooseType(uint chooseType)
	{
		if (!ProtoPoolBase.CheckDefault(chooseType))
		{
			this.chooseType = chooseType;
		}
	}

	public bool ShouldSerializeChooseType()
	{
		return __pbn__chooseType.HasValue;
	}

	public void ResetChooseType()
	{
		__pbn__chooseType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetTrainPet();
		ResetPartnerTrainPet();
		ResetChooseType();
	}
}
