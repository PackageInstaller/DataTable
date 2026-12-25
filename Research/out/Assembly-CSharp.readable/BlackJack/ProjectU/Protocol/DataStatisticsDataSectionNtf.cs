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
	public DataStatisticsDataSectionNtf(DataStatisticsDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		Datas_ = p1.Datas_.Clone();
		KeyDatas_ = p1.KeyDatas_.Clone();
		DailyDatas_ = p1.DailyDatas_.Clone();
		DailyKeyDatas_ = p1.DailyKeyDatas_.Clone();
		CharDatas_ = p1.CharDatas_.Clone();
		CharKeyDatas_ = p1.CharKeyDatas_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public DataStatisticsDataSectionNtf Clone()
	{
		return new DataStatisticsDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as DataStatisticsDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(DataStatisticsDataSectionNtf p1)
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
		if (!Datas_.Equals(p1.Datas_))
		{
			return false;
		}
		if (!KeyDatas_.Equals(p1.KeyDatas_))
		{
			return false;
		}
		if (!DailyDatas_.Equals(p1.DailyDatas_))
		{
			return false;
		}
		if (!DailyKeyDatas_.Equals(p1.DailyKeyDatas_))
		{
			return false;
		}
		if (!CharDatas_.Equals(p1.CharDatas_))
		{
			return false;
		}
		if (!CharKeyDatas_.Equals(p1.CharKeyDatas_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		Datas_.WriteTo(p1, _repeated_Datas_codec);
		KeyDatas_.WriteTo(p1, _repeated_KeyDatas_codec);
		DailyDatas_.WriteTo(p1, _repeated_DailyDatas_codec);
		DailyKeyDatas_.WriteTo(p1, _repeated_DailyKeyDatas_codec);
		CharDatas_.WriteTo(p1, _repeated_CharDatas_codec);
		CharKeyDatas_.WriteTo(p1, _repeated_CharKeyDatas_codec);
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
	public void MergeFrom(DataStatisticsDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			Datas_.Add(p1.Datas_);
			KeyDatas_.Add(p1.KeyDatas_);
			DailyDatas_.Add(p1.DailyDatas_);
			DailyKeyDatas_.Add(p1.DailyKeyDatas_);
			CharDatas_.Add(p1.CharDatas_);
			CharKeyDatas_.Add(p1.CharKeyDatas_);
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
			case 18u:
				Datas_.AddEntriesFrom(p1, _repeated_Datas_codec);
				break;
			case 26u:
				KeyDatas_.AddEntriesFrom(p1, _repeated_KeyDatas_codec);
				break;
			case 34u:
				DailyDatas_.AddEntriesFrom(p1, _repeated_DailyDatas_codec);
				break;
			case 42u:
				DailyKeyDatas_.AddEntriesFrom(p1, _repeated_DailyKeyDatas_codec);
				break;
			case 50u:
				CharDatas_.AddEntriesFrom(p1, _repeated_CharDatas_codec);
				break;
			case 58u:
				CharKeyDatas_.AddEntriesFrom(p1, _repeated_CharKeyDatas_codec);
				break;
			}
		}
	}
}
