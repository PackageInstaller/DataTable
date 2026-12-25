using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EveryDaySignAck : IMessage<EveryDaySignAck>, IMessage, IEquatable<EveryDaySignAck>, IDeepCloneable<EveryDaySignAck>
{
	private static readonly MessageParser<EveryDaySignAck> _parser = new MessageParser<EveryDaySignAck>(() => new EveryDaySignAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SignedYearFieldNumber = 2;

	private int SignedYear_;

	public const int SignedMonthFieldNumber = 3;

	private int SignedMonth_;

	public const int SignedDayFieldNumber = 4;

	private int SignedDay_;

	public const int SignedDaysFieldNumber = 5;

	private int SignedDays_;

	public const int SignedRewardFieldNumber = 6;

	private ProBagItemInfo SignedReward_;

	[DebuggerNonUserCode]
	public static MessageParser<EveryDaySignAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => EveryDaySignReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SignedYear
	{
		get
		{
			return SignedYear_;
		}
		set
		{
			SignedYear_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SignedMonth
	{
		get
		{
			return SignedMonth_;
		}
		set
		{
			SignedMonth_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SignedDay
	{
		get
		{
			return SignedDay_;
		}
		set
		{
			SignedDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SignedDays
	{
		get
		{
			return SignedDays_;
		}
		set
		{
			SignedDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBagItemInfo SignedReward
	{
		get
		{
			return SignedReward_;
		}
		set
		{
			SignedReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public EveryDaySignAck()
	{
	}

	[DebuggerNonUserCode]
	public EveryDaySignAck(EveryDaySignAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SignedYear_ = p1.SignedYear_;
		SignedMonth_ = p1.SignedMonth_;
		SignedDay_ = p1.SignedDay_;
		SignedDays_ = p1.SignedDays_;
		SignedReward_ = ((p1.SignedReward_ != null) ? p1.SignedReward_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EveryDaySignAck Clone()
	{
		return new EveryDaySignAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EveryDaySignAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(EveryDaySignAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (SignedYear != p1.SignedYear)
		{
			return false;
		}
		if (SignedMonth != p1.SignedMonth)
		{
			return false;
		}
		if (SignedDay != p1.SignedDay)
		{
			return false;
		}
		if (SignedDays != p1.SignedDays)
		{
			return false;
		}
		if (!object.Equals(SignedReward, p1.SignedReward))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (SignedYear != 0)
		{
			num ^= SignedYear.GetHashCode();
		}
		if (SignedMonth != 0)
		{
			num ^= SignedMonth.GetHashCode();
		}
		if (SignedDay != 0)
		{
			num ^= SignedDay.GetHashCode();
		}
		if (SignedDays != 0)
		{
			num ^= SignedDays.GetHashCode();
		}
		if (SignedReward_ != null)
		{
			num ^= SignedReward.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (SignedYear != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SignedYear);
		}
		if (SignedMonth != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SignedMonth);
		}
		if (SignedDay != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SignedDay);
		}
		if (SignedDays != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SignedDays);
		}
		if (SignedReward_ != null)
		{
			p1.WriteRawTag(50);
			p1.WriteMessage(SignedReward);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (SignedYear != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SignedYear);
		}
		if (SignedMonth != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SignedMonth);
		}
		if (SignedDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SignedDay);
		}
		if (SignedDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SignedDays);
		}
		if (SignedReward_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SignedReward);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EveryDaySignAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.SignedYear != 0)
		{
			SignedYear = p1.SignedYear;
		}
		if (p1.SignedMonth != 0)
		{
			SignedMonth = p1.SignedMonth;
		}
		if (p1.SignedDay != 0)
		{
			SignedDay = p1.SignedDay;
		}
		if (p1.SignedDays != 0)
		{
			SignedDays = p1.SignedDays;
		}
		if (p1.SignedReward_ != null)
		{
			if (SignedReward_ == null)
			{
				SignedReward_ = new ProBagItemInfo();
			}
			SignedReward.MergeFrom(p1.SignedReward);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				SignedYear = p1.ReadInt32();
				break;
			case 24u:
				SignedMonth = p1.ReadInt32();
				break;
			case 32u:
				SignedDay = p1.ReadInt32();
				break;
			case 40u:
				SignedDays = p1.ReadInt32();
				break;
			case 50u:
				if (SignedReward_ == null)
				{
					SignedReward_ = new ProBagItemInfo();
				}
				p1.ReadMessage(SignedReward_);
				break;
			}
		}
	}
}
