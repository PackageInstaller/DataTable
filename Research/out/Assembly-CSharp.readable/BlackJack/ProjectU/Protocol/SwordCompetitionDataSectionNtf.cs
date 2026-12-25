using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SwordCompetitionDataSectionNtf : IMessage<SwordCompetitionDataSectionNtf>, IMessage, IEquatable<SwordCompetitionDataSectionNtf>, IDeepCloneable<SwordCompetitionDataSectionNtf>
{
	private static readonly MessageParser<SwordCompetitionDataSectionNtf> _parser = new MessageParser<SwordCompetitionDataSectionNtf>(() => new SwordCompetitionDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int ChapterInfosFieldNumber = 2;

	private static readonly FieldCodec<ProSwordCompetitionChapterInfo> _repeated_ChapterInfos_codec = FieldCodec.ForMessage(18u, ProSwordCompetitionChapterInfo.Parser);

	private readonly RepeatedField<ProSwordCompetitionChapterInfo> ChapterInfos_ = new RepeatedField<ProSwordCompetitionChapterInfo>();

	public const int SelectedChapterFieldNumber = 3;

	private int SelectedChapter_;

	[DebuggerNonUserCode]
	public static MessageParser<SwordCompetitionDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(56);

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
	public RepeatedField<ProSwordCompetitionChapterInfo> ChapterInfos => ChapterInfos_;

	[DebuggerNonUserCode]
	public int SelectedChapter
	{
		get
		{
			return SelectedChapter_;
		}
		set
		{
			SelectedChapter_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SwordCompetitionDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public SwordCompetitionDataSectionNtf(SwordCompetitionDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		ChapterInfos_ = p1.ChapterInfos_.Clone();
		SelectedChapter_ = p1.SelectedChapter_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SwordCompetitionDataSectionNtf Clone()
	{
		return new SwordCompetitionDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SwordCompetitionDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SwordCompetitionDataSectionNtf p1)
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
		if (!ChapterInfos_.Equals(p1.ChapterInfos_))
		{
			return false;
		}
		if (SelectedChapter != p1.SelectedChapter)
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
		num ^= ChapterInfos_.GetHashCode();
		if (SelectedChapter != 0)
		{
			num ^= SelectedChapter.GetHashCode();
		}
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
		ChapterInfos_.WriteTo(p1, _repeated_ChapterInfos_codec);
		if (SelectedChapter != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SelectedChapter);
		}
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
		num += ChapterInfos_.CalculateSize(_repeated_ChapterInfos_codec);
		if (SelectedChapter != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectedChapter);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SwordCompetitionDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			ChapterInfos_.Add(p1.ChapterInfos_);
			if (p1.SelectedChapter != 0)
			{
				SelectedChapter = p1.SelectedChapter;
			}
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
				ChapterInfos_.AddEntriesFrom(p1, _repeated_ChapterInfos_codec);
				break;
			case 24u:
				SelectedChapter = p1.ReadInt32();
				break;
			}
		}
	}
}
