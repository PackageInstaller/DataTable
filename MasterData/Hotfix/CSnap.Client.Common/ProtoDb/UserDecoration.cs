using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserDecoration : IMessage<UserDecoration>, IMessage, IEquatable<UserDecoration>, IDeepCloneable<UserDecoration>
{
	private static readonly MessageParser<UserDecoration> _parser = new MessageParser<UserDecoration>(() => new UserDecoration());

	private UnknownFieldSet _unknownFields;

	public const int OwnedFieldNumber = 1;

	private static readonly FieldCodec<DecorationInfo> _repeated_owned_codec = FieldCodec.ForMessage(10u, DecorationInfo.Parser);

	private readonly RepeatedField<DecorationInfo> owned_ = new RepeatedField<DecorationInfo>();

	public const int ChatFrameIdFieldNumber = 2;

	private int chatFrameId_;

	public const int DecorationRedsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_decorationReds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> decorationReds_ = new RepeatedField<int>();

	public const int GainedDownloadRewardFieldNumber = 5;

	private bool gainedDownloadReward_;

	public const int PersonalityShowingLikeUserFieldNumber = 6;

	private static readonly FieldCodec<uint> _repeated_personalityShowingLikeUser_codec = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> personalityShowingLikeUser_ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<UserDecoration> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DecorationReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<DecorationInfo> Owned => owned_;

	[DebuggerNonUserCode]
	public int ChatFrameId
	{
		get
		{
			return chatFrameId_;
		}
		set
		{
			chatFrameId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DecorationReds => decorationReds_;

	[DebuggerNonUserCode]
	public bool GainedDownloadReward
	{
		get
		{
			return gainedDownloadReward_;
		}
		set
		{
			gainedDownloadReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PersonalityShowingLikeUser => personalityShowingLikeUser_;

	[DebuggerNonUserCode]
	public UserDecoration()
	{
	}

	[DebuggerNonUserCode]
	public UserDecoration(UserDecoration other)
		: this()
	{
		owned_ = other.owned_.Clone();
		chatFrameId_ = other.chatFrameId_;
		decorationReds_ = other.decorationReds_.Clone();
		gainedDownloadReward_ = other.gainedDownloadReward_;
		personalityShowingLikeUser_ = other.personalityShowingLikeUser_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserDecoration Clone()
	{
		return new UserDecoration(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserDecoration);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserDecoration other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!owned_.Equals(other.owned_))
		{
			return false;
		}
		if (ChatFrameId != other.ChatFrameId)
		{
			return false;
		}
		if (!decorationReds_.Equals(other.decorationReds_))
		{
			return false;
		}
		if (GainedDownloadReward != other.GainedDownloadReward)
		{
			return false;
		}
		if (!personalityShowingLikeUser_.Equals(other.personalityShowingLikeUser_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= owned_.GetHashCode();
		if (ChatFrameId != 0)
		{
			num ^= ChatFrameId.GetHashCode();
		}
		num ^= decorationReds_.GetHashCode();
		if (GainedDownloadReward)
		{
			num ^= GainedDownloadReward.GetHashCode();
		}
		num ^= personalityShowingLikeUser_.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		owned_.WriteTo(output, _repeated_owned_codec);
		if (ChatFrameId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ChatFrameId);
		}
		decorationReds_.WriteTo(output, _repeated_decorationReds_codec);
		if (GainedDownloadReward)
		{
			output.WriteRawTag(40);
			output.WriteBool(GainedDownloadReward);
		}
		personalityShowingLikeUser_.WriteTo(output, _repeated_personalityShowingLikeUser_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += owned_.CalculateSize(_repeated_owned_codec);
		if (ChatFrameId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChatFrameId);
		}
		num += decorationReds_.CalculateSize(_repeated_decorationReds_codec);
		if (GainedDownloadReward)
		{
			num += 2;
		}
		num += personalityShowingLikeUser_.CalculateSize(_repeated_personalityShowingLikeUser_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserDecoration other)
	{
		if (other != null)
		{
			owned_.Add(other.owned_);
			if (other.ChatFrameId != 0)
			{
				ChatFrameId = other.ChatFrameId;
			}
			decorationReds_.Add(other.decorationReds_);
			if (other.GainedDownloadReward)
			{
				GainedDownloadReward = other.GainedDownloadReward;
			}
			personalityShowingLikeUser_.Add(other.personalityShowingLikeUser_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				owned_.AddEntriesFrom(input, _repeated_owned_codec);
				break;
			case 16u:
				ChatFrameId = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				decorationReds_.AddEntriesFrom(input, _repeated_decorationReds_codec);
				break;
			case 40u:
				GainedDownloadReward = input.ReadBool();
				break;
			case 48u:
			case 50u:
				personalityShowingLikeUser_.AddEntriesFrom(input, _repeated_personalityShowingLikeUser_codec);
				break;
			}
		}
	}
}
