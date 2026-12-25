using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RiftReviewDataSectionNtf : IMessage<RiftReviewDataSectionNtf>, IMessage, IEquatable<RiftReviewDataSectionNtf>, IDeepCloneable<RiftReviewDataSectionNtf>
{
	private static readonly MessageParser<RiftReviewDataSectionNtf> _parser = new MessageParser<RiftReviewDataSectionNtf>(() => new RiftReviewDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int SectionInfosFieldNumber = 2;

	private static readonly FieldCodec<ProRiftReviewSectionInfo> _repeated_SectionInfos_codec = FieldCodec.ForMessage(18u, ProRiftReviewSectionInfo.Parser);

	private readonly RepeatedField<ProRiftReviewSectionInfo> SectionInfos_ = new RepeatedField<ProRiftReviewSectionInfo>();

	public const int AchievementDialogInfosFieldNumber = 3;

	private static readonly FieldCodec<ProRiftReviewAchievementDialogueInfo> _repeated_AchievementDialogInfos_codec = FieldCodec.ForMessage(26u, ProRiftReviewAchievementDialogueInfo.Parser);

	private readonly RepeatedField<ProRiftReviewAchievementDialogueInfo> AchievementDialogInfos_ = new RepeatedField<ProRiftReviewAchievementDialogueInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<RiftReviewDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(78);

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
	public RepeatedField<ProRiftReviewSectionInfo> SectionInfos => SectionInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProRiftReviewAchievementDialogueInfo> AchievementDialogInfos => AchievementDialogInfos_;

	[DebuggerNonUserCode]
	public RiftReviewDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public RiftReviewDataSectionNtf(RiftReviewDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		SectionInfos_ = p1.SectionInfos_.Clone();
		AchievementDialogInfos_ = p1.AchievementDialogInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftReviewDataSectionNtf Clone()
	{
		return new RiftReviewDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RiftReviewDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftReviewDataSectionNtf p1)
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
		if (!SectionInfos_.Equals(p1.SectionInfos_))
		{
			return false;
		}
		if (!AchievementDialogInfos_.Equals(p1.AchievementDialogInfos_))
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
		num ^= SectionInfos_.GetHashCode();
		num ^= AchievementDialogInfos_.GetHashCode();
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
		SectionInfos_.WriteTo(p1, _repeated_SectionInfos_codec);
		AchievementDialogInfos_.WriteTo(p1, _repeated_AchievementDialogInfos_codec);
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
		num += SectionInfos_.CalculateSize(_repeated_SectionInfos_codec);
		num += AchievementDialogInfos_.CalculateSize(_repeated_AchievementDialogInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RiftReviewDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			SectionInfos_.Add(p1.SectionInfos_);
			AchievementDialogInfos_.Add(p1.AchievementDialogInfos_);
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
				SectionInfos_.AddEntriesFrom(p1, _repeated_SectionInfos_codec);
				break;
			case 26u:
				AchievementDialogInfos_.AddEntriesFrom(p1, _repeated_AchievementDialogInfos_codec);
				break;
			}
		}
	}
}
