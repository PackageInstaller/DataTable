using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CTriditionalStyleDataSectionNtf : IMessage<CTriditionalStyleDataSectionNtf>, IMessage, IEquatable<CTriditionalStyleDataSectionNtf>, IDeepCloneable<CTriditionalStyleDataSectionNtf>
{
	private static readonly MessageParser<CTriditionalStyleDataSectionNtf> _parser = new MessageParser<CTriditionalStyleDataSectionNtf>(() => new CTriditionalStyleDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int EntryInfosFieldNumber = 2;

	private static readonly FieldCodec<ProCTriditionalStyleEntryInfo> _repeated_EntryInfos_codec = FieldCodec.ForMessage(18u, ProCTriditionalStyleEntryInfo.Parser);

	private readonly RepeatedField<ProCTriditionalStyleEntryInfo> EntryInfos_ = new RepeatedField<ProCTriditionalStyleEntryInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CTriditionalStyleDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(95);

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
	public RepeatedField<ProCTriditionalStyleEntryInfo> EntryInfos => EntryInfos_;

	[DebuggerNonUserCode]
	public CTriditionalStyleDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public CTriditionalStyleDataSectionNtf(CTriditionalStyleDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		EntryInfos_ = p1.EntryInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CTriditionalStyleDataSectionNtf Clone()
	{
		return new CTriditionalStyleDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as CTriditionalStyleDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(CTriditionalStyleDataSectionNtf p1)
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
		if (!EntryInfos_.Equals(p1.EntryInfos_))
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
		num ^= EntryInfos_.GetHashCode();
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
		EntryInfos_.WriteTo(p1, _repeated_EntryInfos_codec);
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
		num += EntryInfos_.CalculateSize(_repeated_EntryInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CTriditionalStyleDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			EntryInfos_.Add(p1.EntryInfos_);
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
				EntryInfos_.AddEntriesFrom(p1, _repeated_EntryInfos_codec);
				break;
			}
		}
	}
}
