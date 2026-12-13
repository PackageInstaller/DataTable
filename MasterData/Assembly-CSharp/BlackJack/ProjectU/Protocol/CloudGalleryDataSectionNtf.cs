using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CloudGalleryDataSectionNtf : IMessage<CloudGalleryDataSectionNtf>, IMessage, IEquatable<CloudGalleryDataSectionNtf>, IDeepCloneable<CloudGalleryDataSectionNtf>
{
	private static readonly MessageParser<CloudGalleryDataSectionNtf> _parser = new MessageParser<CloudGalleryDataSectionNtf>(() => new CloudGalleryDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int EntriesFieldNumber = 2;

	private static readonly FieldCodec<ProCloudGalleryEntryInfo> _repeated_Entries_codec = FieldCodec.ForMessage(18u, ProCloudGalleryEntryInfo.Parser);

	private readonly RepeatedField<ProCloudGalleryEntryInfo> Entries_ = new RepeatedField<ProCloudGalleryEntryInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CloudGalleryDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(87);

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
	public RepeatedField<ProCloudGalleryEntryInfo> Entries => Entries_;

	[DebuggerNonUserCode]
	public CloudGalleryDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public CloudGalleryDataSectionNtf(CloudGalleryDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		Entries_ = _1.Entries_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CloudGalleryDataSectionNtf Clone()
	{
		return new CloudGalleryDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CloudGalleryDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(CloudGalleryDataSectionNtf _1)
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
		if (!Entries_.Equals(_1.Entries_))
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
		num ^= Entries_.GetHashCode();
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
		Entries_.WriteTo(_1, _repeated_Entries_codec);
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
		num += Entries_.CalculateSize(_repeated_Entries_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CloudGalleryDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			Entries_.Add(_1.Entries_);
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
				Entries_.AddEntriesFrom(_1, _repeated_Entries_codec);
				break;
			}
		}
	}
}
