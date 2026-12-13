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
	public ConfigDataCardProbabilityDistribution(ConfigDataCardProbabilityDistribution _1)
		: this()
	{
		ID_ = _1.ID_;
		Times_ = _1.Times_;
		Rate_ = _1.Rate_;
		RateAdd_ = _1.RateAdd_;
		RateAddFake_ = _1.RateAddFake_;
		RateGroupId_ = _1.RateGroupId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCardProbabilityDistribution Clone()
	{
		return new ConfigDataCardProbabilityDistribution(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCardProbabilityDistribution);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCardProbabilityDistribution _1)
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
		if (Times != _1.Times)
		{
			return false;
		}
		if (Rate != _1.Rate)
		{
			return false;
		}
		if (RateAdd != _1.RateAdd)
		{
			return false;
		}
		if (RateAddFake != _1.RateAddFake)
		{
			return false;
		}
		if (RateGroupId != _1.RateGroupId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Times != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Times);
		}
		if (Rate != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Rate);
		}
		if (RateAdd != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(RateAdd);
		}
		if (RateAddFake != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(RateAddFake);
		}
		if (RateGroupId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(RateGroupId);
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
	public void MergeFrom(ConfigDataCardProbabilityDistribution _1)
	{
		if (_1 != null)
		{
			if (_1.ID != 0)
			{
				ID = _1.ID;
			}
			if (_1.Times != 0)
			{
				Times = _1.Times;
			}
			if (_1.Rate != 0)
			{
				Rate = _1.Rate;
			}
			if (_1.RateAdd != 0)
			{
				RateAdd = _1.RateAdd;
			}
			if (_1.RateAddFake != 0)
			{
				RateAddFake = _1.RateAddFake;
			}
			if (_1.RateGroupId != 0)
			{
				RateGroupId = _1.RateGroupId;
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
				Times = _1.ReadInt32();
				break;
			case 32u:
				Rate = _1.ReadInt32();
				break;
			case 40u:
				RateAdd = _1.ReadInt32();
				break;
			case 48u:
				RateAddFake = _1.ReadInt32();
				break;
			case 56u:
				RateGroupId = _1.ReadInt32();
				break;
			}
		}
	}
}
