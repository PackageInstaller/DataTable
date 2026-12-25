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
	public StorySummaryDataSectionNtf(StorySummaryDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		ItemInfos_ = p1.ItemInfos_.Clone();
		CataLogRewards_ = p1.CataLogRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StorySummaryDataSectionNtf Clone()
	{
		return new StorySummaryDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as StorySummaryDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(StorySummaryDataSectionNtf p1)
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
		if (!ItemInfos_.Equals(p1.ItemInfos_))
		{
			return false;
		}
		if (!CataLogRewards.Equals(p1.CataLogRewards))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		ItemInfos_.WriteTo(p1, _repeated_ItemInfos_codec);
		CataLogRewards_.WriteTo(p1, _map_CataLogRewards_codec);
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
		num += ItemInfos_.CalculateSize(_repeated_ItemInfos_codec);
		num += CataLogRewards_.CalculateSize(_map_CataLogRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(StorySummaryDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			ItemInfos_.Add(p1.ItemInfos_);
			CataLogRewards_.Add(p1.CataLogRewards_);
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
				ItemInfos_.AddEntriesFrom(p1, _repeated_ItemInfos_codec);
				break;
			case 26u:
				CataLogRewards_.AddEntriesFrom(p1, _map_CataLogRewards_codec);
				break;
			}
		}
	}
}
