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
	public SwordCompetitionDataSectionNtf(SwordCompetitionDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		ChapterInfos_ = _1.ChapterInfos_.Clone();
		SelectedChapter_ = _1.SelectedChapter_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SwordCompetitionDataSectionNtf Clone()
	{
		return new SwordCompetitionDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SwordCompetitionDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SwordCompetitionDataSectionNtf _1)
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
		if (!ChapterInfos_.Equals(_1.ChapterInfos_))
		{
			return false;
		}
		if (SelectedChapter != _1.SelectedChapter)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		ChapterInfos_.WriteTo(_1, _repeated_ChapterInfos_codec);
		if (SelectedChapter != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SelectedChapter);
		}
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
	public void MergeFrom(SwordCompetitionDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			ChapterInfos_.Add(_1.ChapterInfos_);
			if (_1.SelectedChapter != 0)
			{
				SelectedChapter = _1.SelectedChapter;
			}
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
				ChapterInfos_.AddEntriesFrom(_1, _repeated_ChapterInfos_codec);
				break;
			case 24u:
				SelectedChapter = _1.ReadInt32();
				break;
			}
		}
	}
}
