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
	public RiftReviewAchievementDialogueAck(RiftReviewAchievementDialogueAck _1)
		: this()
	{
		Result_ = _1.Result_;
		AchievementDialogueId_ = _1.AchievementDialogueId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RiftReviewAchievementDialogueAck Clone()
	{
		return new RiftReviewAchievementDialogueAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RiftReviewAchievementDialogueAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(RiftReviewAchievementDialogueAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (AchievementDialogueId != 0)
		{
			_1.WriteRawTag(16);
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
	public void MergeFrom(RiftReviewAchievementDialogueAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				AchievementDialogueId = _1.ReadInt32();
				break;
			}
		}
	}
}
