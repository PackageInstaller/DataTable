using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpTrainOptionData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__trainOptionId;

	private uint? __pbn__trainLv;

	private uint? __pbn__trainExp;

	[ProtoMember(1, Name = "train_option_id")]
	public uint trainOptionId
	{
		get
		{
			return __pbn__trainOptionId.GetValueOrDefault();
		}
		set
		{
			__pbn__trainOptionId = value;
		}
	}

	[ProtoMember(2, Name = "train_lv")]
	public uint trainLv
	{
		get
		{
			return __pbn__trainLv.GetValueOrDefault();
		}
		set
		{
			__pbn__trainLv = value;
		}
	}

	[ProtoMember(3, Name = "assist_char_ids")]
	public uint[] assistCharIds { get; set; }

	[ProtoMember(4, Name = "train_exp")]
	public uint trainExp
	{
		get
		{
			return __pbn__trainExp.GetValueOrDefault();
		}
		set
		{
			__pbn__trainExp = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTrainOptionId(uint trainOptionId)
	{
		if (!ProtoPoolBase.CheckDefault(trainOptionId))
		{
			this.trainOptionId = trainOptionId;
		}
	}

	public bool ShouldSerializeTrainOptionId()
	{
		return __pbn__trainOptionId.HasValue;
	}

	public void ResetTrainOptionId()
	{
		__pbn__trainOptionId = null;
	}

	public void SetTrainLv(uint trainLv)
	{
		if (!ProtoPoolBase.CheckDefault(trainLv))
		{
			this.trainLv = trainLv;
		}
	}

	public bool ShouldSerializeTrainLv()
	{
		return __pbn__trainLv.HasValue;
	}

	public void ResetTrainLv()
	{
		__pbn__trainLv = null;
	}

	public void SetTrainExp(uint trainExp)
	{
		if (!ProtoPoolBase.CheckDefault(trainExp))
		{
			this.trainExp = trainExp;
		}
	}

	public bool ShouldSerializeTrainExp()
	{
		return __pbn__trainExp.HasValue;
	}

	public void ResetTrainExp()
	{
		__pbn__trainExp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTrainOptionId();
		ResetTrainLv();
		assistCharIds = null;
		ResetTrainExp();
	}
}
