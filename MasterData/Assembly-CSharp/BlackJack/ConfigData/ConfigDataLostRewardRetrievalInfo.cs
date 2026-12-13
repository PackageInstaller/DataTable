using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataLostRewardRetrievalInfo : IMessage<ConfigDataLostRewardRetrievalInfo>, IMessage, IEquatable<ConfigDataLostRewardRetrievalInfo>, IDeepCloneable<ConfigDataLostRewardRetrievalInfo>
{
	private static readonly MessageParser<ConfigDataLostRewardRetrievalInfo> _parser = new MessageParser<ConfigDataLostRewardRetrievalInfo>(() => new ConfigDataLostRewardRetrievalInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CommonItemRewardFieldNumber = 3;

	private int CommonItemReward_;

	public const int PaidRewardFieldNumber = 4;

	private int PaidReward_;

	public const int PayCountFieldNumber = 5;

	private int PayCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataLostRewardRetrievalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataLostRewardRetrievalInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CommonItemReward
	{
		get
		{
			return CommonItemReward_;
		}
		set
		{
			CommonItemReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PaidReward
	{
		get
		{
			return PaidReward_;
		}
		set
		{
			PaidReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PayCount
	{
		get
		{
			return PayCount_;
		}
		set
		{
			PayCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataLostRewardRetrievalInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataLostRewardRetrievalInfo(ConfigDataLostRewardRetrievalInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CommonItemReward_ = _1.CommonItemReward_;
		PaidReward_ = _1.PaidReward_;
		PayCount_ = _1.PayCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataLostRewardRetrievalInfo Clone()
	{
		return new ConfigDataLostRewardRetrievalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataLostRewardRetrievalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataLostRewardRetrievalInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (CommonItemReward != _1.CommonItemReward)
		{
			return false;
		}
		if (PaidReward != _1.PaidReward)
		{
			return false;
		}
		if (PayCount != _1.PayCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (CommonItemReward != 0)
		{
			num ^= CommonItemReward.GetHashCode();
		}
		if (PaidReward != 0)
		{
			num ^= PaidReward.GetHashCode();
		}
		if (PayCount != 0)
		{
			num ^= PayCount.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CommonItemReward != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(CommonItemReward);
		}
		if (PaidReward != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(PaidReward);
		}
		if (PayCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PayCount);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (CommonItemReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CommonItemReward);
		}
		if (PaidReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PaidReward);
		}
		if (PayCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PayCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataLostRewardRetrievalInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.CommonItemReward != 0)
			{
				CommonItemReward = _1.CommonItemReward;
			}
			if (_1.PaidReward != 0)
			{
				PaidReward = _1.PaidReward;
			}
			if (_1.PayCount != 0)
			{
				PayCount = _1.PayCount;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				CommonItemReward = _1.ReadInt32();
				break;
			case 32u:
				PaidReward = _1.ReadInt32();
				break;
			case 40u:
				PayCount = _1.ReadInt32();
				break;
			}
		}
	}
}
