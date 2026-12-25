using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FixedStoresDataSectionNtf : IMessage<FixedStoresDataSectionNtf>, IMessage, IEquatable<FixedStoresDataSectionNtf>, IDeepCloneable<FixedStoresDataSectionNtf>
{
	private static readonly MessageParser<FixedStoresDataSectionNtf> _parser = new MessageParser<FixedStoresDataSectionNtf>(() => new FixedStoresDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int FixedStoresFieldNumber = 2;

	private static readonly FieldCodec<ProFixedStoreInfo> _repeated_FixedStores_codec = FieldCodec.ForMessage(18u, ProFixedStoreInfo.Parser);

	private readonly RepeatedField<ProFixedStoreInfo> FixedStores_ = new RepeatedField<ProFixedStoreInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<FixedStoresDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(16);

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
	public RepeatedField<ProFixedStoreInfo> FixedStores => FixedStores_;

	[DebuggerNonUserCode]
	public FixedStoresDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public FixedStoresDataSectionNtf(FixedStoresDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		FixedStores_ = p1.FixedStores_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FixedStoresDataSectionNtf Clone()
	{
		return new FixedStoresDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FixedStoresDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FixedStoresDataSectionNtf p1)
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
		if (!FixedStores_.Equals(p1.FixedStores_))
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
		num ^= FixedStores_.GetHashCode();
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
		FixedStores_.WriteTo(p1, _repeated_FixedStores_codec);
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
		num += FixedStores_.CalculateSize(_repeated_FixedStores_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FixedStoresDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			FixedStores_.Add(p1.FixedStores_);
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
				FixedStores_.AddEntriesFrom(p1, _repeated_FixedStores_codec);
				break;
			}
		}
	}
}
