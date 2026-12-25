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
	public EveryDaySignDataSectionNtf(EveryDaySignDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		SignedDays_ = p1.SignedDays_;
		SignedYear_ = p1.SignedYear_;
		SignedMonth_ = p1.SignedMonth_;
		SignedDay_ = p1.SignedDay_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EveryDaySignDataSectionNtf Clone()
	{
		return new EveryDaySignDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EveryDaySignDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(EveryDaySignDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (SignedDays != p1.SignedDays)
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
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		if (SignedDays != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(SignedDays);
		}
		if (SignedYear != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SignedYear);
		}
		if (SignedMonth != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(SignedMonth);
		}
		if (SignedDay != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(SignedDay);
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
	public void MergeFrom(EveryDaySignDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.SignedDays != 0)
			{
				SignedDays = p1.SignedDays;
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
			case 8u:
				Version = p1.ReadUInt32();
				break;
			case 16u:
				SignedDays = p1.ReadInt32();
				break;
			case 24u:
				SignedYear = p1.ReadInt32();
				break;
			case 32u:
				SignedMonth = p1.ReadInt32();
				break;
			case 40u:
				SignedDay = p1.ReadInt32();
				break;
			}
		}
	}
}
