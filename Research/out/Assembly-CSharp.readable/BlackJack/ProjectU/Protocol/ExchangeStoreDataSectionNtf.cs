using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ExchangeStoreDataSectionNtf : IMessage<ExchangeStoreDataSectionNtf>, IMessage, IEquatable<ExchangeStoreDataSectionNtf>, IDeepCloneable<ExchangeStoreDataSectionNtf>
{
	private static readonly MessageParser<ExchangeStoreDataSectionNtf> _parser = new MessageParser<ExchangeStoreDataSectionNtf>(() => new ExchangeStoreDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int ExchangeStoresFieldNumber = 2;

	private static readonly FieldCodec<ProExchangeStoreInfo> _repeated_ExchangeStores_codec = FieldCodec.ForMessage(18u, ProExchangeStoreInfo.Parser);

	private readonly RepeatedField<ProExchangeStoreInfo> ExchangeStores_ = new RepeatedField<ProExchangeStoreInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<ExchangeStoreDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(37);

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
	public RepeatedField<ProExchangeStoreInfo> ExchangeStores => ExchangeStores_;

	[DebuggerNonUserCode]
	public ExchangeStoreDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public ExchangeStoreDataSectionNtf(ExchangeStoreDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		ExchangeStores_ = p1.ExchangeStores_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ExchangeStoreDataSectionNtf Clone()
	{
		return new ExchangeStoreDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ExchangeStoreDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ExchangeStoreDataSectionNtf p1)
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
		if (!ExchangeStores_.Equals(p1.ExchangeStores_))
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
		num ^= ExchangeStores_.GetHashCode();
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
		ExchangeStores_.WriteTo(p1, _repeated_ExchangeStores_codec);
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
		num += ExchangeStores_.CalculateSize(_repeated_ExchangeStores_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ExchangeStoreDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			ExchangeStores_.Add(p1.ExchangeStores_);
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
				ExchangeStores_.AddEntriesFrom(p1, _repeated_ExchangeStores_codec);
				break;
			}
		}
	}
}
