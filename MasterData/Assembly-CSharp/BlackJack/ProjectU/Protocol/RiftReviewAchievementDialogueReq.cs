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
	public RiftReviewAchievementDialogueReq(RiftReviewAchievementDialogueReq _1)
		: this()
	{
		AchievementDialogueId_ = _1.AchievementDialogueId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftReviewAchievementDialogueReq Clone()
	{
		return new RiftReviewAchievementDialogueReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RiftReviewAchievementDialogueReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftReviewAchievementDialogueReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (AchievementDialogueId != _1.AchievementDialogueId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (AchievementDialogueId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(AchievementDialogueId);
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
	public void MergeFrom(RiftReviewAchievementDialogueReq _1)
	{
		if (_1 != null)
		{
			if (_1.AchievementDialogueId != 0)
			{
				AchievementDialogueId = _1.AchievementDialogueId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				AchievementDialogueId = _1.ReadInt32();
			}
		}
	}
}
