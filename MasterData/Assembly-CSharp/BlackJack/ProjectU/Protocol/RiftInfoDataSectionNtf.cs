using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RiftInfoDataSectionNtf : IMessage<RiftInfoDataSectionNtf>, IMessage, IEquatable<RiftInfoDataSectionNtf>, IDeepCloneable<RiftInfoDataSectionNtf>
{
	private static readonly MessageParser<RiftInfoDataSectionNtf> _parser = new MessageParser<RiftInfoDataSectionNtf>(() => new RiftInfoDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int CompletedSectionsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CompletedSections_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CompletedSections_ = new RepeatedField<int>();

	public const int LevelInfosFieldNumber = 3;

	private static readonly FieldCodec<ProRiftSectionLevelInfo> _repeated_LevelInfos_codec = FieldCodec.ForMessage(26u, ProRiftSectionLevelInfo.Parser);

	private readonly RepeatedField<ProRiftSectionLevelInfo> LevelInfos_ = new RepeatedField<ProRiftSectionLevelInfo>();

	public const int ChapterInfosFieldNumber = 4;

	private static readonly FieldCodec<ProRiftChapterInfo> _repeated_ChapterInfos_codec = FieldCodec.ForMessage(34u, ProRiftChapterInfo.Parser);

	private readonly RepeatedField<ProRiftChapterInfo> ChapterInfos_ = new RepeatedField<ProRiftChapterInfo>();

	public const int TotalStarCountFieldNumber = 5;

	private int TotalStarCount_;

	public const int TotalAchievementCountFieldNumber = 6;

	private int TotalAchievementCount_;

	[DebuggerNonUserCode]
	public static MessageParser<RiftInfoDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(3);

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
	public RepeatedField<int> CompletedSections => CompletedSections_;

	[DebuggerNonUserCode]
	public RepeatedField<ProRiftSectionLevelInfo> LevelInfos => LevelInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProRiftChapterInfo> ChapterInfos => ChapterInfos_;

	[DebuggerNonUserCode]
	public int TotalStarCount
	{
		get
		{
			return TotalStarCount_;
		}
		set
		{
			TotalStarCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TotalAchievementCount
	{
		get
		{
			return TotalAchievementCount_;
		}
		set
		{
			TotalAchievementCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RiftInfoDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public RiftInfoDataSectionNtf(RiftInfoDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		CompletedSections_ = _1.CompletedSections_.Clone();
		LevelInfos_ = _1.LevelInfos_.Clone();
		ChapterInfos_ = _1.ChapterInfos_.Clone();
		TotalStarCount_ = _1.TotalStarCount_;
		TotalAchievementCount_ = _1.TotalAchievementCount_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftInfoDataSectionNtf Clone()
	{
		return new RiftInfoDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RiftInfoDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftInfoDataSectionNtf _1)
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
		if (!CompletedSections_.Equals(_1.CompletedSections_))
		{
			return false;
		}
		if (!LevelInfos_.Equals(_1.LevelInfos_))
		{
			return false;
		}
		if (!ChapterInfos_.Equals(_1.ChapterInfos_))
		{
			return false;
		}
		if (TotalStarCount != _1.TotalStarCount)
		{
			return false;
		}
		if (TotalAchievementCount != _1.TotalAchievementCount)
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
		num ^= CompletedSections_.GetHashCode();
		num ^= LevelInfos_.GetHashCode();
		num ^= ChapterInfos_.GetHashCode();
		if (TotalStarCount != 0)
		{
			num ^= TotalStarCount.GetHashCode();
		}
		if (TotalAchievementCount != 0)
		{
			num ^= TotalAchievementCount.GetHashCode();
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
		CompletedSections_.WriteTo(_1, _repeated_CompletedSections_codec);
		LevelInfos_.WriteTo(_1, _repeated_LevelInfos_codec);
		ChapterInfos_.WriteTo(_1, _repeated_ChapterInfos_codec);
		if (TotalStarCount != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TotalStarCount);
		}
		if (TotalAchievementCount != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(TotalAchievementCount);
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
		num += CompletedSections_.CalculateSize(_repeated_CompletedSections_codec);
		num += LevelInfos_.CalculateSize(_repeated_LevelInfos_codec);
		num += ChapterInfos_.CalculateSize(_repeated_ChapterInfos_codec);
		if (TotalStarCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalStarCount);
		}
		if (TotalAchievementCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalAchievementCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RiftInfoDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			CompletedSections_.Add(_1.CompletedSections_);
			LevelInfos_.Add(_1.LevelInfos_);
			ChapterInfos_.Add(_1.ChapterInfos_);
			if (_1.TotalStarCount != 0)
			{
				TotalStarCount = _1.TotalStarCount;
			}
			if (_1.TotalAchievementCount != 0)
			{
				TotalAchievementCount = _1.TotalAchievementCount;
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
			case 16u:
			case 18u:
				CompletedSections_.AddEntriesFrom(_1, _repeated_CompletedSections_codec);
				break;
			case 26u:
				LevelInfos_.AddEntriesFrom(_1, _repeated_LevelInfos_codec);
				break;
			case 34u:
				ChapterInfos_.AddEntriesFrom(_1, _repeated_ChapterInfos_codec);
				break;
			case 40u:
				TotalStarCount = _1.ReadInt32();
				break;
			case 48u:
				TotalAchievementCount = _1.ReadInt32();
				break;
			}
		}
	}
}
