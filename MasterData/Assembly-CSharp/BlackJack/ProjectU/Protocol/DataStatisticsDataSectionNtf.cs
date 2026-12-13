using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class DataStatisticsDataSectionNtf : IMessage<DataStatisticsDataSectionNtf>, IMessage, IEquatable<DataStatisticsDataSectionNtf>, IDeepCloneable<DataStatisticsDataSectionNtf>
{
	private static readonly MessageParser<DataStatisticsDataSectionNtf> _parser = new MessageParser<DataStatisticsDataSectionNtf>(() => new DataStatisticsDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int DatasFieldNumber = 2;

	private static readonly FieldCodec<ProStatisticalData> _repeated_Datas_codec = FieldCodec.ForMessage(18u, ProStatisticalData.Parser);

	private readonly RepeatedField<ProStatisticalData> Datas_ = new RepeatedField<ProStatisticalData>();

	public const int KeyDatasFieldNumber = 3;

	private static readonly FieldCodec<ProStatisticalKeyValueData> _repeated_KeyDatas_codec = FieldCodec.ForMessage(26u, ProStatisticalKeyValueData.Parser);

	private readonly RepeatedField<ProStatisticalKeyValueData> KeyDatas_ = new RepeatedField<ProStatisticalKeyValueData>();

	public const int DailyDatasFieldNumber = 4;

	private static readonly FieldCodec<ProStatisticalData> _repeated_DailyDatas_codec = FieldCodec.ForMessage(34u, ProStatisticalData.Parser);

	private readonly RepeatedField<ProStatisticalData> DailyDatas_ = new RepeatedField<ProStatisticalData>();

	public const int DailyKeyDatasFieldNumber = 5;

	private static readonly FieldCodec<ProStatisticalKeyValueData> _repeated_DailyKeyDatas_codec = FieldCodec.ForMessage(42u, ProStatisticalKeyValueData.Parser);

	private readonly RepeatedField<ProStatisticalKeyValueData> DailyKeyDatas_ = new RepeatedField<ProStatisticalKeyValueData>();

	public const int CharDatasFieldNumber = 6;

	private static readonly FieldCodec<ProCharStatisticalData> _repeated_CharDatas_codec = FieldCodec.ForMessage(50u, ProCharStatisticalData.Parser);

	private readonly RepeatedField<ProCharStatisticalData> CharDatas_ = new RepeatedField<ProCharStatisticalData>();

	public const int CharKeyDatasFieldNumber = 7;

	private static readonly FieldCodec<ProCharStatisticalKeyValueData> _repeated_CharKeyDatas_codec = FieldCodec.ForMessage(58u, ProCharStatisticalKeyValueData.Parser);

	private readonly RepeatedField<ProCharStatisticalKeyValueData> CharKeyDatas_ = new RepeatedField<ProCharStatisticalKeyValueData>();

	[DebuggerNonUserCode]
	public static MessageParser<DataStatisticsDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(15);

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
	public RepeatedField<ProStatisticalData> Datas => Datas_;

	[DebuggerNonUserCode]
	public RepeatedField<ProStatisticalKeyValueData> KeyDatas => KeyDatas_;

	[DebuggerNonUserCode]
	public RepeatedField<ProStatisticalData> DailyDatas => DailyDatas_;

	[DebuggerNonUserCode]
	public RepeatedField<ProStatisticalKeyValueData> DailyKeyDatas => DailyKeyDatas_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharStatisticalData> CharDatas => CharDatas_;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharStatisticalKeyValueData> CharKeyDatas => CharKeyDatas_;

	[DebuggerNonUserCode]
	public DataStatisticsDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public DataStatisticsDataSectionNtf(DataStatisticsDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		Datas_ = _1.Datas_.Clone();
		KeyDatas_ = _1.KeyDatas_.Clone();
		DailyDatas_ = _1.DailyDatas_.Clone();
		DailyKeyDatas_ = _1.DailyKeyDatas_.Clone();
		CharDatas_ = _1.CharDatas_.Clone();
		CharKeyDatas_ = _1.CharKeyDatas_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DataStatisticsDataSectionNtf Clone()
	{
		return new DataStatisticsDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as DataStatisticsDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(DataStatisticsDataSectionNtf _1)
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
		if (!Datas_.Equals(_1.Datas_))
		{
			return false;
		}
		if (!KeyDatas_.Equals(_1.KeyDatas_))
		{
			return false;
		}
		if (!DailyDatas_.Equals(_1.DailyDatas_))
		{
			return false;
		}
		if (!DailyKeyDatas_.Equals(_1.DailyKeyDatas_))
		{
			return false;
		}
		if (!CharDatas_.Equals(_1.CharDatas_))
		{
			return false;
		}
		if (!CharKeyDatas_.Equals(_1.CharKeyDatas_))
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
		num ^= Datas_.GetHashCode();
		num ^= KeyDatas_.GetHashCode();
		num ^= DailyDatas_.GetHashCode();
		num ^= DailyKeyDatas_.GetHashCode();
		num ^= CharDatas_.GetHashCode();
		num ^= CharKeyDatas_.GetHashCode();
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
		Datas_.WriteTo(_1, _repeated_Datas_codec);
		KeyDatas_.WriteTo(_1, _repeated_KeyDatas_codec);
		DailyDatas_.WriteTo(_1, _repeated_DailyDatas_codec);
		DailyKeyDatas_.WriteTo(_1, _repeated_DailyKeyDatas_codec);
		CharDatas_.WriteTo(_1, _repeated_CharDatas_codec);
		CharKeyDatas_.WriteTo(_1, _repeated_CharKeyDatas_codec);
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
		num += Datas_.CalculateSize(_repeated_Datas_codec);
		num += KeyDatas_.CalculateSize(_repeated_KeyDatas_codec);
		num += DailyDatas_.CalculateSize(_repeated_DailyDatas_codec);
		num += DailyKeyDatas_.CalculateSize(_repeated_DailyKeyDatas_codec);
		num += CharDatas_.CalculateSize(_repeated_CharDatas_codec);
		num += CharKeyDatas_.CalculateSize(_repeated_CharKeyDatas_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DataStatisticsDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			Datas_.Add(_1.Datas_);
			KeyDatas_.Add(_1.KeyDatas_);
			DailyDatas_.Add(_1.DailyDatas_);
			DailyKeyDatas_.Add(_1.DailyKeyDatas_);
			CharDatas_.Add(_1.CharDatas_);
			CharKeyDatas_.Add(_1.CharKeyDatas_);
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
			case 18u:
				Datas_.AddEntriesFrom(_1, _repeated_Datas_codec);
				break;
			case 26u:
				KeyDatas_.AddEntriesFrom(_1, _repeated_KeyDatas_codec);
				break;
			case 34u:
				DailyDatas_.AddEntriesFrom(_1, _repeated_DailyDatas_codec);
				break;
			case 42u:
				DailyKeyDatas_.AddEntriesFrom(_1, _repeated_DailyKeyDatas_codec);
				break;
			case 50u:
				CharDatas_.AddEntriesFrom(_1, _repeated_CharDatas_codec);
				break;
			case 58u:
				CharKeyDatas_.AddEntriesFrom(_1, _repeated_CharKeyDatas_codec);
				break;
			}
		}
	}
}
