using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CultivateContext : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__attrType;

	private int? __pbn__trainCountAllAttrAddPer;

	private int? __pbn__workCountAllAttrAddPer;

	private int? __pbn__bountyCountAllAttrAddPer;

	[ProtoMember(1, Name = "character")]
	public CultivateCharacter character { get; set; }

	[ProtoMember(2, Name = "attr_type")]
	public uint attrType
	{
		get
		{
			return __pbn__attrType.GetValueOrDefault();
		}
		set
		{
			__pbn__attrType = value;
		}
	}

	[ProtoMember(3, Name = "train_count_all_attr_add_per")]
	public int trainCountAllAttrAddPer
	{
		get
		{
			return __pbn__trainCountAllAttrAddPer.GetValueOrDefault();
		}
		set
		{
			__pbn__trainCountAllAttrAddPer = value;
		}
	}

	[ProtoMember(4, Name = "work_count_all_attr_add_per")]
	public int workCountAllAttrAddPer
	{
		get
		{
			return __pbn__workCountAllAttrAddPer.GetValueOrDefault();
		}
		set
		{
			__pbn__workCountAllAttrAddPer = value;
		}
	}

	[ProtoMember(5, Name = "bounty_count_all_attr_add_per")]
	public int bountyCountAllAttrAddPer
	{
		get
		{
			return __pbn__bountyCountAllAttrAddPer.GetValueOrDefault();
		}
		set
		{
			__pbn__bountyCountAllAttrAddPer = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAttrType(uint attrType)
	{
		if (!ProtoPoolBase.CheckDefault(attrType))
		{
			this.attrType = attrType;
		}
	}

	public bool ShouldSerializeAttrType()
	{
		return __pbn__attrType.HasValue;
	}

	public void ResetAttrType()
	{
		__pbn__attrType = null;
	}

	public void SetTrainCountAllAttrAddPer(int trainCountAllAttrAddPer)
	{
		if (!ProtoPoolBase.CheckDefault(trainCountAllAttrAddPer))
		{
			this.trainCountAllAttrAddPer = trainCountAllAttrAddPer;
		}
	}

	public bool ShouldSerializeTrainCountAllAttrAddPer()
	{
		return __pbn__trainCountAllAttrAddPer.HasValue;
	}

	public void ResetTrainCountAllAttrAddPer()
	{
		__pbn__trainCountAllAttrAddPer = null;
	}

	public void SetWorkCountAllAttrAddPer(int workCountAllAttrAddPer)
	{
		if (!ProtoPoolBase.CheckDefault(workCountAllAttrAddPer))
		{
			this.workCountAllAttrAddPer = workCountAllAttrAddPer;
		}
	}

	public bool ShouldSerializeWorkCountAllAttrAddPer()
	{
		return __pbn__workCountAllAttrAddPer.HasValue;
	}

	public void ResetWorkCountAllAttrAddPer()
	{
		__pbn__workCountAllAttrAddPer = null;
	}

	public void SetBountyCountAllAttrAddPer(int bountyCountAllAttrAddPer)
	{
		if (!ProtoPoolBase.CheckDefault(bountyCountAllAttrAddPer))
		{
			this.bountyCountAllAttrAddPer = bountyCountAllAttrAddPer;
		}
	}

	public bool ShouldSerializeBountyCountAllAttrAddPer()
	{
		return __pbn__bountyCountAllAttrAddPer.HasValue;
	}

	public void ResetBountyCountAllAttrAddPer()
	{
		__pbn__bountyCountAllAttrAddPer = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (character != null)
		{
			ProtoFactory.Recycle(character);
			character = null;
		}
		ResetAttrType();
		ResetTrainCountAllAttrAddPer();
		ResetWorkCountAllAttrAddPer();
		ResetBountyCountAllAttrAddPer();
	}
}
