using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class StorySummaryDataSectionNtf : IMessage<StorySummaryDataSectionNtf>, IMessage, IEquatable<StorySummaryDataSectionNtf>, IDeepCloneable<StorySummaryDataSectionNtf>
{
	private static readonly MessageParser<StorySummaryDataSectionNtf> _parser = new MessageParser<StorySummaryDataSectionNtf>(() => new StorySummaryDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int ItemInfosFieldNumber = 2;

	private static readonly FieldCodec<ProStorySummaryItemOfClientInfo> _repeated_ItemInfos_codec = FieldCodec.ForMessage(18u, ProStorySummaryItemOfClientInfo.Parser);

	private readonly RepeatedField<ProStorySummaryItemOfClientInfo> ItemInfos_ = new RepeatedField<ProStorySummaryItemOfClientInfo>();

	public const int CataLogRewardsFieldNumber = 3;

	private static readonly MapField<int, int>.Codec _map_CataLogRewards_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 26u);

	private readonly MapField<int, int> CataLogRewards_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	public static MessageParser<StorySummaryDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(100);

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
	public RepeatedField<ProStorySummaryItemOfClientInfo> ItemInfos => ItemInfos_;

	[DebuggerNonUserCode]
	public MapField<int, int> CataLogRewards => CataLogRewards_;

	[DebuggerNonUserCode]
	public StorySummaryDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public StorySummaryDataSectionNtf(StorySummaryDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		ItemInfos_ = _1.ItemInfos_.Clone();
		CataLogRewards_ = _1.CataLogRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StorySummaryDataSectionNtf Clone()
	{
		return new StorySummaryDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as StorySummaryDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(StorySummaryDataSectionNtf _1)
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
		if (!ItemInfos_.Equals(_1.ItemInfos_))
		{
			return false;
		}
		if (!CataLogRewards.Equals(_1.CataLogRewards))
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
		num ^= ItemInfos_.GetHashCode();
		num ^= CataLogRewards.GetHashCode();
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
		ItemInfos_.WriteTo(_1, _repeated_ItemInfos_codec);
		CataLogRewards_.WriteTo(_1, _map_CataLogRewards_codec);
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
		num += ItemInfos_.CalculateSize(_repeated_ItemInfos_codec);
		num += CataLogRewards_.CalculateSize(_map_CataLogRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(StorySummaryDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			ItemInfos_.Add(_1.ItemInfos_);
			CataLogRewards_.Add(_1.CataLogRewards_);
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
				ItemInfos_.AddEntriesFrom(_1, _repeated_ItemInfos_codec);
				break;
			case 26u:
				CataLogRewards_.AddEntriesFrom(_1, _map_CataLogRewards_codec);
				break;
			}
		}
	}
}
