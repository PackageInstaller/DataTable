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
	public ProRiftReviewAchievementDialogueInfo(ProRiftReviewAchievementDialogueInfo _1)
		: this()
	{
		RiftReviewInfoId_ = _1.RiftReviewInfoId_;
		AchievementDialogueIds_ = _1.AchievementDialogueIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProRiftReviewAchievementDialogueInfo Clone()
	{
		return new ProRiftReviewAchievementDialogueInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProRiftReviewAchievementDialogueInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProRiftReviewAchievementDialogueInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (RiftReviewInfoId != _1.RiftReviewInfoId)
		{
			return false;
		}
		if (!AchievementDialogueIds_.Equals(_1.AchievementDialogueIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (RiftReviewInfoId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(RiftReviewInfoId);
		}
		AchievementDialogueIds_.WriteTo(_1, _repeated_AchievementDialogueIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(ProRiftReviewAchievementDialogueInfo _1)
	{
		if (_1 != null)
		{
			if (_1.RiftReviewInfoId != 0)
			{
				RiftReviewInfoId = _1.RiftReviewInfoId;
			}
			AchievementDialogueIds_.Add(_1.AchievementDialogueIds_);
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
				RiftReviewInfoId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				AchievementDialogueIds_.AddEntriesFrom(_1, _repeated_AchievementDialogueIds_codec);
				break;
			}
		}
	}
}
