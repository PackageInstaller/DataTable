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
	public OldWorldClassicDataSectionNtf(OldWorldClassicDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		WeeklyTreasureBoxGet_ = _1.WeeklyTreasureBoxGet_.Clone();
		WeeklyCurrencyGet_ = _1.WeeklyCurrencyGet_;
		OpenFunctionTypeOnWeeklyRefresh_ = _1.OpenFunctionTypeOnWeeklyRefresh_.Clone();
		LastCurrencyRefreshTime_ = _1.LastCurrencyRefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OldWorldClassicDataSectionNtf Clone()
	{
		return new OldWorldClassicDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as OldWorldClassicDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(OldWorldClassicDataSectionNtf _1)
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
		if (!WeeklyTreasureBoxGet_.Equals(_1.WeeklyTreasureBoxGet_))
		{
			return false;
		}
		if (WeeklyCurrencyGet != _1.WeeklyCurrencyGet)
		{
			return false;
		}
		if (!OpenFunctionTypeOnWeeklyRefresh_.Equals(_1.OpenFunctionTypeOnWeeklyRefresh_))
		{
			return false;
		}
		if (LastCurrencyRefreshTime != _1.LastCurrencyRefreshTime)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		WeeklyTreasureBoxGet_.WriteTo(_1, _repeated_WeeklyTreasureBoxGet_codec);
		if (WeeklyCurrencyGet)
		{
			_1.WriteRawTag(24);
			_1.WriteBool(WeeklyCurrencyGet);
		}
		OpenFunctionTypeOnWeeklyRefresh_.WriteTo(_1, _repeated_OpenFunctionTypeOnWeeklyRefresh_codec);
		if (LastCurrencyRefreshTime != 0L)
		{
			_1.WriteRawTag(40);
			_1.WriteInt64(LastCurrencyRefreshTime);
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
	public void MergeFrom(OldWorldClassicDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			WeeklyTreasureBoxGet_.Add(_1.WeeklyTreasureBoxGet_);
			if (_1.WeeklyCurrencyGet)
			{
				WeeklyCurrencyGet = _1.WeeklyCurrencyGet;
			}
			OpenFunctionTypeOnWeeklyRefresh_.Add(_1.OpenFunctionTypeOnWeeklyRefresh_);
			if (_1.LastCurrencyRefreshTime != 0L)
			{
				LastCurrencyRefreshTime = _1.LastCurrencyRefreshTime;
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
			case 18u:
				WeeklyTreasureBoxGet_.AddEntriesFrom(_1, _repeated_WeeklyTreasureBoxGet_codec);
				break;
			case 24u:
				WeeklyCurrencyGet = _1.ReadBool();
				break;
			case 34u:
				OpenFunctionTypeOnWeeklyRefresh_.AddEntriesFrom(_1, _repeated_OpenFunctionTypeOnWeeklyRefresh_codec);
				break;
			case 40u:
				LastCurrencyRefreshTime = _1.ReadInt64();
				break;
			}
		}
	}
}
