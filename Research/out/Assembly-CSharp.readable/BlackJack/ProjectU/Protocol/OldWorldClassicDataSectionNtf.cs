using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class OldWorldClassicDataSectionNtf : IMessage<OldWorldClassicDataSectionNtf>, IMessage, IEquatable<OldWorldClassicDataSectionNtf>, IDeepCloneable<OldWorldClassicDataSectionNtf>
{
	private static readonly MessageParser<OldWorldClassicDataSectionNtf> _parser = new MessageParser<OldWorldClassicDataSectionNtf>(() => new OldWorldClassicDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int WeeklyTreasureBoxGetFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_WeeklyTreasureBoxGet_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> WeeklyTreasureBoxGet_ = new RepeatedField<int>();

	public const int WeeklyCurrencyGetFieldNumber = 3;

	private bool WeeklyCurrencyGet_;

	public const int OpenFunctionTypeOnWeeklyRefreshFieldNumber = 4;

	private static readonly FieldCodec<ProInt32List> _repeated_OpenFunctionTypeOnWeeklyRefresh_codec = FieldCodec.ForMessage(34u, ProInt32List.Parser);

	private readonly RepeatedField<ProInt32List> OpenFunctionTypeOnWeeklyRefresh_ = new RepeatedField<ProInt32List>();

	public const int LastCurrencyRefreshTimeFieldNumber = 5;

	private long LastCurrencyRefreshTime_;

	[DebuggerNonUserCode]
	public static MessageParser<OldWorldClassicDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(101);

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
	public RepeatedField<int> WeeklyTreasureBoxGet => WeeklyTreasureBoxGet_;

	[DebuggerNonUserCode]
	public bool WeeklyCurrencyGet
	{
		get
		{
			return WeeklyCurrencyGet_;
		}
		set
		{
			WeeklyCurrencyGet_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProInt32List> OpenFunctionTypeOnWeeklyRefresh => OpenFunctionTypeOnWeeklyRefresh_;

	[DebuggerNonUserCode]
	public long LastCurrencyRefreshTime
	{
		get
		{
			return LastCurrencyRefreshTime_;
		}
		set
		{
			LastCurrencyRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public OldWorldClassicDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public OldWorldClassicDataSectionNtf(OldWorldClassicDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		WeeklyTreasureBoxGet_ = p1.WeeklyTreasureBoxGet_.Clone();
		WeeklyCurrencyGet_ = p1.WeeklyCurrencyGet_;
		OpenFunctionTypeOnWeeklyRefresh_ = p1.OpenFunctionTypeOnWeeklyRefresh_.Clone();
		LastCurrencyRefreshTime_ = p1.LastCurrencyRefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OldWorldClassicDataSectionNtf Clone()
	{
		return new OldWorldClassicDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as OldWorldClassicDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(OldWorldClassicDataSectionNtf p1)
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
		if (!WeeklyTreasureBoxGet_.Equals(p1.WeeklyTreasureBoxGet_))
		{
			return false;
		}
		if (WeeklyCurrencyGet != p1.WeeklyCurrencyGet)
		{
			return false;
		}
		if (!OpenFunctionTypeOnWeeklyRefresh_.Equals(p1.OpenFunctionTypeOnWeeklyRefresh_))
		{
			return false;
		}
		if (LastCurrencyRefreshTime != p1.LastCurrencyRefreshTime)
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
		num ^= WeeklyTreasureBoxGet_.GetHashCode();
		if (WeeklyCurrencyGet)
		{
			num ^= WeeklyCurrencyGet.GetHashCode();
		}
		num ^= OpenFunctionTypeOnWeeklyRefresh_.GetHashCode();
		if (LastCurrencyRefreshTime != 0L)
		{
			num ^= LastCurrencyRefreshTime.GetHashCode();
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
		WeeklyTreasureBoxGet_.WriteTo(p1, _repeated_WeeklyTreasureBoxGet_codec);
		if (WeeklyCurrencyGet)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(WeeklyCurrencyGet);
		}
		OpenFunctionTypeOnWeeklyRefresh_.WriteTo(p1, _repeated_OpenFunctionTypeOnWeeklyRefresh_codec);
		if (LastCurrencyRefreshTime != 0L)
		{
			p1.WriteRawTag(40);
			p1.WriteInt64(LastCurrencyRefreshTime);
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
		num += WeeklyTreasureBoxGet_.CalculateSize(_repeated_WeeklyTreasureBoxGet_codec);
		if (WeeklyCurrencyGet)
		{
			num += 2;
		}
		num += OpenFunctionTypeOnWeeklyRefresh_.CalculateSize(_repeated_OpenFunctionTypeOnWeeklyRefresh_codec);
		if (LastCurrencyRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastCurrencyRefreshTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OldWorldClassicDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			WeeklyTreasureBoxGet_.Add(p1.WeeklyTreasureBoxGet_);
			if (p1.WeeklyCurrencyGet)
			{
				WeeklyCurrencyGet = p1.WeeklyCurrencyGet;
			}
			OpenFunctionTypeOnWeeklyRefresh_.Add(p1.OpenFunctionTypeOnWeeklyRefresh_);
			if (p1.LastCurrencyRefreshTime != 0L)
			{
				LastCurrencyRefreshTime = p1.LastCurrencyRefreshTime;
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
			case 18u:
				WeeklyTreasureBoxGet_.AddEntriesFrom(p1, _repeated_WeeklyTreasureBoxGet_codec);
				break;
			case 24u:
				WeeklyCurrencyGet = p1.ReadBool();
				break;
			case 34u:
				OpenFunctionTypeOnWeeklyRefresh_.AddEntriesFrom(p1, _repeated_OpenFunctionTypeOnWeeklyRefresh_codec);
				break;
			case 40u:
				LastCurrencyRefreshTime = p1.ReadInt64();
				break;
			}
		}
	}
}
