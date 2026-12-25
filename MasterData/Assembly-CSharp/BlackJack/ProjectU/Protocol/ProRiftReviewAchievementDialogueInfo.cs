using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProRiftReviewAchievementDialogueInfo : IMessage<ProRiftReviewAchievementDialogueInfo>, IMessage, IEquatable<ProRiftReviewAchievementDialogueInfo>, IDeepCloneable<ProRiftReviewAchievementDialogueInfo>
{
	private static readonly MessageParser<ProRiftReviewAchievementDialogueInfo> _parser = new MessageParser<ProRiftReviewAchievementDialogueInfo>(() => new ProRiftReviewAchievementDialogueInfo());

	private UnknownFieldSet _unknownFields;

	public const int RiftReviewInfoIdFieldNumber = 1;

	private int RiftReviewInfoId_;

	public const int AchievementDialogueIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_AchievementDialogueIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> AchievementDialogueIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProRiftReviewAchievementDialogueInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(380);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int RiftReviewInfoId
	{
		get
		{
			return RiftReviewInfoId_;
		}
		set
		{
			RiftReviewInfoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> AchievementDialogueIds => AchievementDialogueIds_;

	[DebuggerNonUserCode]
	public ProRiftReviewAchievementDialogueInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProRiftReviewAchievementDialogueInfo(ProRiftReviewAchievementDialogueInfo p1)
		: this()
	{
		RiftReviewInfoId_ = p1.RiftReviewInfoId_;
		AchievementDialogueIds_ = p1.AchievementDialogueIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRiftReviewAchievementDialogueInfo Clone()
	{
		return new ProRiftReviewAchievementDialogueInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProRiftReviewAchievementDialogueInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRiftReviewAchievementDialogueInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (RiftReviewInfoId != p1.RiftReviewInfoId)
		{
			return false;
		}
		if (!AchievementDialogueIds_.Equals(p1.AchievementDialogueIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (RiftReviewInfoId != 0)
		{
			num ^= RiftReviewInfoId.GetHashCode();
		}
		num ^= AchievementDialogueIds_.GetHashCode();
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
		if (RiftReviewInfoId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(RiftReviewInfoId);
		}
		AchievementDialogueIds_.WriteTo(p1, _repeated_AchievementDialogueIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (RiftReviewInfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RiftReviewInfoId);
		}
		num += AchievementDialogueIds_.CalculateSize(_repeated_AchievementDialogueIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProRiftReviewAchievementDialogueInfo p1)
	{
		if (p1 != null)
		{
			if (p1.RiftReviewInfoId != 0)
			{
				RiftReviewInfoId = p1.RiftReviewInfoId;
			}
			AchievementDialogueIds_.Add(p1.AchievementDialogueIds_);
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
				RiftReviewInfoId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				AchievementDialogueIds_.AddEntriesFrom(p1, _repeated_AchievementDialogueIds_codec);
				break;
			}
		}
	}
}
