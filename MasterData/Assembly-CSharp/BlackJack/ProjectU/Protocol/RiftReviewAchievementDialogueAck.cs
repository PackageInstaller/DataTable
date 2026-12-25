using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RiftReviewAchievementDialogueAck : IMessage<RiftReviewAchievementDialogueAck>, IMessage, IEquatable<RiftReviewAchievementDialogueAck>, IDeepCloneable<RiftReviewAchievementDialogueAck>
{
	private static readonly MessageParser<RiftReviewAchievementDialogueAck> _parser = new MessageParser<RiftReviewAchievementDialogueAck>(() => new RiftReviewAchievementDialogueAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int AchievementDialogueIdFieldNumber = 2;

	private int AchievementDialogueId_;

	[DebuggerNonUserCode]
	public static MessageParser<RiftReviewAchievementDialogueAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RiftReviewReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public RiftReviewAchievementDialogueAck()
	{
	}

	[DebuggerNonUserCode]
	public RiftReviewAchievementDialogueAck(RiftReviewAchievementDialogueAck p1)
		: this()
	{
		Result_ = p1.Result_;
		AchievementDialogueId_ = p1.AchievementDialogueId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftReviewAchievementDialogueAck Clone()
	{
		return new RiftReviewAchievementDialogueAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RiftReviewAchievementDialogueAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftReviewAchievementDialogueAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (AchievementDialogueId != 0)
		{
			p1.WriteRawTag(16);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(RiftReviewAchievementDialogueAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				AchievementDialogueId = p1.ReadInt32();
				break;
			}
		}
	}
}
