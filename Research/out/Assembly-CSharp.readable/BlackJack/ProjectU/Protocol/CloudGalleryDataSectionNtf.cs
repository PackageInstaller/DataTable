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
	public CloudGalleryDataSectionNtf(CloudGalleryDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		Entries_ = p1.Entries_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CloudGalleryDataSectionNtf Clone()
	{
		return new CloudGalleryDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CloudGalleryDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(CloudGalleryDataSectionNtf p1)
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
		if (!Entries_.Equals(p1.Entries_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		Entries_.WriteTo(p1, _repeated_Entries_codec);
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
		num += Entries_.CalculateSize(_repeated_Entries_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CloudGalleryDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			Entries_.Add(p1.Entries_);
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
				Entries_.AddEntriesFrom(p1, _repeated_Entries_codec);
				break;
			}
		}
	}
}
