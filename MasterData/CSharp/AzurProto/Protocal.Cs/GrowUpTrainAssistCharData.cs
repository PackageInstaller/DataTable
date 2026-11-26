using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpTrainAssistCharData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__assistCharId;

	private uint? __pbn__bond;

	private bool? __pbn__isBondTrain;

	[ProtoMember(1, Name = "assist_char_id")]
	public uint assistCharId
	{
		get
		{
			return __pbn__assistCharId.GetValueOrDefault();
		}
		set
		{
			__pbn__assistCharId = value;
		}
	}

	[ProtoMember(2, Name = "bond")]
	public uint bond
	{
		get
		{
			return __pbn__bond.GetValueOrDefault();
		}
		set
		{
			__pbn__bond = value;
		}
	}

	[ProtoMember(3, Name = "is_bond_train")]
	public bool isBondTrain
	{
		get
		{
			return __pbn__isBondTrain == true;
		}
		set
		{
			__pbn__isBondTrain = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAssistCharId(uint assistCharId)
	{
		if (!ProtoPoolBase.CheckDefault(assistCharId))
		{
			this.assistCharId = assistCharId;
		}
	}

	public bool ShouldSerializeAssistCharId()
	{
		return __pbn__assistCharId.HasValue;
	}

	public void ResetAssistCharId()
	{
		__pbn__assistCharId = null;
	}

	public void SetBond(uint bond)
	{
		if (!ProtoPoolBase.CheckDefault(bond))
		{
			this.bond = bond;
		}
	}

	public bool ShouldSerializeBond()
	{
		return __pbn__bond.HasValue;
	}

	public void ResetBond()
	{
		__pbn__bond = null;
	}

	public void SetIsBondTrain(bool isBondTrain)
	{
		if (!ProtoPoolBase.CheckDefault(isBondTrain))
		{
			this.isBondTrain = isBondTrain;
		}
	}

	public bool ShouldSerializeIsBondTrain()
	{
		return __pbn__isBondTrain.HasValue;
	}

	public void ResetIsBondTrain()
	{
		__pbn__isBondTrain = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAssistCharId();
		ResetBond();
		ResetIsBondTrain();
	}
}
