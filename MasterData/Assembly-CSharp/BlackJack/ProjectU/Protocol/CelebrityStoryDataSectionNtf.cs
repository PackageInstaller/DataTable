using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class CelebrityStoryDataSectionNtf : IMessage<CelebrityStoryDataSectionNtf>, IMessage, IEquatable<CelebrityStoryDataSectionNtf>, IDeepCloneable<CelebrityStoryDataSectionNtf>
{
	private static readonly MessageParser<CelebrityStoryDataSectionNtf> _parser = new MessageParser<CelebrityStoryDataSectionNtf>(() => new CelebrityStoryDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int EntryInfosFieldNumber = 2;

	private static readonly FieldCodec<ProCelebrityStoryEntryInfo> _repeated_EntryInfos_codec = FieldCodec.ForMessage(18u, ProCelebrityStoryEntryInfo.Parser);

	private readonly RepeatedField<ProCelebrityStoryEntryInfo> EntryInfos_ = new RepeatedField<ProCelebrityStoryEntryInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<CelebrityStoryDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(99);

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
	public RepeatedField<ProCelebrityStoryEntryInfo> EntryInfos => EntryInfos_;

	[DebuggerNonUserCode]
	public CelebrityStoryDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public CelebrityStoryDataSectionNtf(CelebrityStoryDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		EntryInfos_ = _1.EntryInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public CelebrityStoryDataSectionNtf Clone()
	{
		return new CelebrityStoryDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as CelebrityStoryDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(CelebrityStoryDataSectionNtf _1)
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
		if (!EntryInfos_.Equals(_1.EntryInfos_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		EntryInfos_.WriteTo(_1, _repeated_EntryInfos_codec);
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
		num += EntryInfos_.CalculateSize(_repeated_EntryInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CelebrityStoryDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			EntryInfos_.Add(_1.EntryInfos_);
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
				EntryInfos_.AddEntriesFrom(_1, _repeated_EntryInfos_codec);
				break;
			}
		}
	}
}
