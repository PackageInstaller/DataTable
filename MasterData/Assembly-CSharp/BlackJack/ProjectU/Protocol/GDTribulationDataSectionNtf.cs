using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GDTribulationDataSectionNtf : IMessage<GDTribulationDataSectionNtf>, IMessage, IEquatable<GDTribulationDataSectionNtf>, IDeepCloneable<GDTribulationDataSectionNtf>
{
	private static readonly MessageParser<GDTribulationDataSectionNtf> _parser = new MessageParser<GDTribulationDataSectionNtf>(() => new GDTribulationDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int EntryInfosFieldNumber = 2;

	private static readonly FieldCodec<ProGDTribulationEntryInfo> _repeated_EntryInfos_codec = FieldCodec.ForMessage(18u, ProGDTribulationEntryInfo.Parser);

	private readonly RepeatedField<ProGDTribulationEntryInfo> EntryInfos_ = new RepeatedField<ProGDTribulationEntryInfo>();

	public const int ActInfosFieldNumber = 3;

	private static readonly FieldCodec<ProGDTribulationChallengeActInfo> _repeated_ActInfos_codec = FieldCodec.ForMessage(26u, ProGDTribulationChallengeActInfo.Parser);

	private readonly RepeatedField<ProGDTribulationChallengeActInfo> ActInfos_ = new RepeatedField<ProGDTribulationChallengeActInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<GDTribulationDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(93);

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
	public RepeatedField<ProGDTribulationEntryInfo> EntryInfos => EntryInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProGDTribulationChallengeActInfo> ActInfos => ActInfos_;

	[DebuggerNonUserCode]
	public GDTribulationDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public GDTribulationDataSectionNtf(GDTribulationDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		EntryInfos_ = p1.EntryInfos_.Clone();
		ActInfos_ = p1.ActInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationDataSectionNtf Clone()
	{
		return new GDTribulationDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GDTribulationDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationDataSectionNtf p1)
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
		if (!ActInfos_.Equals(p1.ActInfos_))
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
		num ^= ActInfos_.GetHashCode();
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
		ActInfos_.WriteTo(p1, _repeated_ActInfos_codec);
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
		num += ActInfos_.CalculateSize(_repeated_ActInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDTribulationDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			EntryInfos_.Add(p1.EntryInfos_);
			ActInfos_.Add(p1.ActInfos_);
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
			case 26u:
				ActInfos_.AddEntriesFrom(p1, _repeated_ActInfos_codec);
				break;
			}
		}
	}
}
