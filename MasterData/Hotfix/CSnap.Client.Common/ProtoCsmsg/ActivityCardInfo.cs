using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class ActivityCardInfo : IMessage<ActivityCardInfo>, IMessage, IEquatable<ActivityCardInfo>, IDeepCloneable<ActivityCardInfo>
{
	private static readonly MessageParser<ActivityCardInfo> _parser = new MessageParser<ActivityCardInfo>(() => new ActivityCardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int CardInfoFieldNumber = 2;

	private static readonly FieldCodec<CardInfo> _repeated_cardInfo_codec = FieldCodec.ForMessage(18u, ProtoCsmsg.CardInfo.Parser);

	private readonly RepeatedField<CardInfo> cardInfo_ = new RepeatedField<CardInfo>();

	public const int RewardCountFieldNumber = 3;

	private int rewardCount_;

	[DebuggerNonUserCode]
	public static MessageParser<ActivityCardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ActivityOpenServerCelebrationReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CardInfo> CardInfo => cardInfo_;

	[DebuggerNonUserCode]
	public int RewardCount
	{
		get
		{
			return rewardCount_;
		}
		set
		{
			rewardCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ActivityCardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ActivityCardInfo(ActivityCardInfo other)
		: this()
	{
		id_ = other.id_;
		cardInfo_ = other.cardInfo_.Clone();
		rewardCount_ = other.rewardCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public ActivityCardInfo Clone()
	{
		return new ActivityCardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityCardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ActivityCardInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (!cardInfo_.Equals(other.cardInfo_))
		{
			return false;
		}
		if (RewardCount != other.RewardCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= cardInfo_.GetHashCode();
		if (RewardCount != 0)
		{
			num ^= RewardCount.GetHashCode();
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
	public void WriteTo(CodedOutputStream output)
	{
		if (Id != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Id);
		}
		cardInfo_.WriteTo(output, _repeated_cardInfo_codec);
		if (RewardCount != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(RewardCount);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += cardInfo_.CalculateSize(_repeated_cardInfo_codec);
		if (RewardCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ActivityCardInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			cardInfo_.Add(other.cardInfo_);
			if (other.RewardCount != 0)
			{
				RewardCount = other.RewardCount;
			}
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
			case 8u:
				Id = input.ReadInt32();
				break;
			case 18u:
				cardInfo_.AddEntriesFrom(input, _repeated_cardInfo_codec);
				break;
			case 24u:
				RewardCount = input.ReadInt32();
				break;
			}
		}
	}
}
