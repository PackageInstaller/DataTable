using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCardProbabilityDistribution : IMessage<ConfigDataCardProbabilityDistribution>, IMessage, IEquatable<ConfigDataCardProbabilityDistribution>, IDeepCloneable<ConfigDataCardProbabilityDistribution>
{
	private static readonly MessageParser<ConfigDataCardProbabilityDistribution> _parser = new MessageParser<ConfigDataCardProbabilityDistribution>(() => new ConfigDataCardProbabilityDistribution());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TimesFieldNumber = 3;

	private int Times_;

	public const int RateFieldNumber = 4;

	private int Rate_;

	public const int RateAddFieldNumber = 5;

	private int RateAdd_;

	public const int RateAddFakeFieldNumber = 6;

	private int RateAddFake_;

	public const int RateGroupIdFieldNumber = 7;

	private int RateGroupId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCardProbabilityDistribution> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCardProbabilityDistributionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Times
	{
		get
		{
			return Times_;
		}
		set
		{
			Times_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Rate
	{
		get
		{
			return Rate_;
		}
		set
		{
			Rate_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RateAdd
	{
		get
		{
			return RateAdd_;
		}
		set
		{
			RateAdd_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RateAddFake
	{
		get
		{
			return RateAddFake_;
		}
		set
		{
			RateAddFake_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RateGroupId
	{
		get
		{
			return RateGroupId_;
		}
		set
		{
			RateGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCardProbabilityDistribution()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCardProbabilityDistribution(ConfigDataCardProbabilityDistribution p1)
		: this()
	{
		ID_ = p1.ID_;
		Times_ = p1.Times_;
		Rate_ = p1.Rate_;
		RateAdd_ = p1.RateAdd_;
		RateAddFake_ = p1.RateAddFake_;
		RateGroupId_ = p1.RateGroupId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCardProbabilityDistribution Clone()
	{
		return new ConfigDataCardProbabilityDistribution(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCardProbabilityDistribution);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCardProbabilityDistribution p1)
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
		if (Times != p1.Times)
		{
			return false;
		}
		if (Rate != p1.Rate)
		{
			return false;
		}
		if (RateAdd != p1.RateAdd)
		{
			return false;
		}
		if (RateAddFake != p1.RateAddFake)
		{
			return false;
		}
		if (RateGroupId != p1.RateGroupId)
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
		if (Times != 0)
		{
			num ^= Times.GetHashCode();
		}
		if (Rate != 0)
		{
			num ^= Rate.GetHashCode();
		}
		if (RateAdd != 0)
		{
			num ^= RateAdd.GetHashCode();
		}
		if (RateAddFake != 0)
		{
			num ^= RateAddFake.GetHashCode();
		}
		if (RateGroupId != 0)
		{
			num ^= RateGroupId.GetHashCode();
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
		if (Times != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Times);
		}
		if (Rate != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Rate);
		}
		if (RateAdd != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(RateAdd);
		}
		if (RateAddFake != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(RateAddFake);
		}
		if (RateGroupId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(RateGroupId);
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
		if (Times != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Times);
		}
		if (Rate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rate);
		}
		if (RateAdd != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RateAdd);
		}
		if (RateAddFake != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RateAddFake);
		}
		if (RateGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RateGroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCardProbabilityDistribution p1)
	{
		if (p1 != null)
		{
			if (p1.ID != 0)
			{
				ID = p1.ID;
			}
			if (p1.Times != 0)
			{
				Times = p1.Times;
			}
			if (p1.Rate != 0)
			{
				Rate = p1.Rate;
			}
			if (p1.RateAdd != 0)
			{
				RateAdd = p1.RateAdd;
			}
			if (p1.RateAddFake != 0)
			{
				RateAddFake = p1.RateAddFake;
			}
			if (p1.RateGroupId != 0)
			{
				RateGroupId = p1.RateGroupId;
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
				Times = p1.ReadInt32();
				break;
			case 32u:
				Rate = p1.ReadInt32();
				break;
			case 40u:
				RateAdd = p1.ReadInt32();
				break;
			case 48u:
				RateAddFake = p1.ReadInt32();
				break;
			case 56u:
				RateGroupId = p1.ReadInt32();
				break;
			}
		}
	}
}
