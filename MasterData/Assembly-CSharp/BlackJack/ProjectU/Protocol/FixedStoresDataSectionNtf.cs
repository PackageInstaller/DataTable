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
	public FixedStoresDataSectionNtf(FixedStoresDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		FixedStores_ = _1.FixedStores_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FixedStoresDataSectionNtf Clone()
	{
		return new FixedStoresDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FixedStoresDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(FixedStoresDataSectionNtf _1)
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
		if (!FixedStores_.Equals(_1.FixedStores_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		FixedStores_.WriteTo(_1, _repeated_FixedStores_codec);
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
		num += FixedStores_.CalculateSize(_repeated_FixedStores_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FixedStoresDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			FixedStores_.Add(_1.FixedStores_);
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
				FixedStores_.AddEntriesFrom(_1, _repeated_FixedStores_codec);
				break;
			}
		}
	}
}
