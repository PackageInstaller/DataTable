using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EveryDaySignDataSectionNtf : IMessage<EveryDaySignDataSectionNtf>, IMessage, IEquatable<EveryDaySignDataSectionNtf>, IDeepCloneable<EveryDaySignDataSectionNtf>
{
	private static readonly MessageParser<EveryDaySignDataSectionNtf> _parser = new MessageParser<EveryDaySignDataSectionNtf>(() => new EveryDaySignDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int SignedDaysFieldNumber = 2;

	private int SignedDays_;

	public const int SignedYearFieldNumber = 3;

	private int SignedYear_;

	public const int SignedMonthFieldNumber = 4;

	private int SignedMonth_;

	public const int SignedDayFieldNumber = 5;

	private int SignedDay_;

	[DebuggerNonUserCode]
	public static MessageParser<EveryDaySignDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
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
	public EveryDaySignDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public EveryDaySignDataSectionNtf(EveryDaySignDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		SignedDays_ = _1.SignedDays_;
		SignedYear_ = _1.SignedYear_;
		SignedMonth_ = _1.SignedMonth_;
		SignedDay_ = _1.SignedDay_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EveryDaySignDataSectionNtf Clone()
	{
		return new EveryDaySignDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as EveryDaySignDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(EveryDaySignDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (SignedDays != _1.SignedDays)
		{
			return false;
		}
		if (SignedYear != _1.SignedYear)
		{
			return false;
		}
		if (SignedMonth != _1.SignedMonth)
		{
			return false;
		}
		if (SignedDay != _1.SignedDay)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (SignedDays != 0)
		{
			num ^= SignedDays.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		if (SignedDays != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(SignedDays);
		}
		if (SignedYear != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SignedYear);
		}
		if (SignedMonth != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SignedMonth);
		}
		if (SignedDay != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SignedDay);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		if (SignedDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SignedDays);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EveryDaySignDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.SignedDays != 0)
			{
				SignedDays = _1.SignedDays;
			}
			if (_1.SignedYear != 0)
			{
				SignedYear = _1.SignedYear;
			}
			if (_1.SignedMonth != 0)
			{
				SignedMonth = _1.SignedMonth;
			}
			if (_1.SignedDay != 0)
			{
				SignedDay = _1.SignedDay;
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
			case 8u:
				Version = _1.ReadUInt32();
				break;
			case 16u:
				SignedDays = _1.ReadInt32();
				break;
			case 24u:
				SignedYear = _1.ReadInt32();
				break;
			case 32u:
				SignedMonth = _1.ReadInt32();
				break;
			case 40u:
				SignedDay = _1.ReadInt32();
				break;
			}
		}
	}
}
