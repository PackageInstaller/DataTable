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
	public ConfigDataLostRewardRetrievalInfo(ConfigDataLostRewardRetrievalInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CommonItemReward_ = p1.CommonItemReward_;
		PaidReward_ = p1.PaidReward_;
		PayCount_ = p1.PayCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataLostRewardRetrievalInfo Clone()
	{
		return new ConfigDataLostRewardRetrievalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataLostRewardRetrievalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataLostRewardRetrievalInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (CommonItemReward != p1.CommonItemReward)
		{
			return false;
		}
		if (PaidReward != p1.PaidReward)
		{
			return false;
		}
		if (PayCount != p1.PayCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (CommonItemReward != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CommonItemReward);
		}
		if (PaidReward != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(PaidReward);
		}
		if (PayCount != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PayCount);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ConfigDataLostRewardRetrievalInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.CommonItemReward != 0)
			{
				CommonItemReward = p1.CommonItemReward;
			}
			if (p1.PaidReward != 0)
			{
				PaidReward = p1.PaidReward;
			}
			if (p1.PayCount != 0)
			{
				PayCount = p1.PayCount;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				CommonItemReward = p1.ReadInt32();
				break;
			case 32u:
				PaidReward = p1.ReadInt32();
				break;
			case 40u:
				PayCount = p1.ReadInt32();
				break;
			}
		}
	}
}
