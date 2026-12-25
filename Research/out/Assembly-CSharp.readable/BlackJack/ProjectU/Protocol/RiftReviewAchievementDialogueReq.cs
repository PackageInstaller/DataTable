using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RiftReviewAchievementDialogueReq : IMessage<RiftReviewAchievementDialogueReq>, IMessage, IEquatable<RiftReviewAchievementDialogueReq>, IDeepCloneable<RiftReviewAchievementDialogueReq>
{
	private static readonly MessageParser<RiftReviewAchievementDialogueReq> _parser = new MessageParser<RiftReviewAchievementDialogueReq>(() => new RiftReviewAchievementDialogueReq());

	private UnknownFieldSet _unknownFields;

	public const int AchievementDialogueIdFieldNumber = 1;

	private int AchievementDialogueId_;

	[DebuggerNonUserCode]
	public static MessageParser<RiftReviewAchievementDialogueReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RiftReviewReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int AchievementDialogueId
	{
		get
		{
			return AchievementDialogueId_;
		}
		set
		{
			AchievementDialogueId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RiftReviewAchievementDialogueReq()
	{
	}

	[DebuggerNonUserCode]
	public RiftReviewAchievementDialogueReq(RiftReviewAchievementDialogueReq p1)
		: this()
	{
		AchievementDialogueId_ = p1.AchievementDialogueId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftReviewAchievementDialogueReq Clone()
	{
		return new RiftReviewAchievementDialogueReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RiftReviewAchievementDialogueReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftReviewAchievementDialogueReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (AchievementDialogueId != p1.AchievementDialogueId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AchievementDialogueId != 0)
		{
			num ^= AchievementDialogueId.GetHashCode();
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
		if (AchievementDialogueId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(AchievementDialogueId);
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
		if (AchievementDialogueId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AchievementDialogueId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RiftReviewAchievementDialogueReq p1)
	{
		if (p1 != null)
		{
			if (p1.AchievementDialogueId != 0)
			{
				AchievementDialogueId = p1.AchievementDialogueId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				AchievementDialogueId = p1.ReadInt32();
			}
		}
	}
}
