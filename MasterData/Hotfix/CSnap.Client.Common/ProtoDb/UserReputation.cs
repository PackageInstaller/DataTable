using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserReputation : IMessage<UserReputation>, IMessage, IEquatable<UserReputation>, IDeepCloneable<UserReputation>
{
	private static readonly MessageParser<UserReputation> _parser = new MessageParser<UserReputation>(() => new UserReputation());

	private UnknownFieldSet _unknownFields;

	public const int ReputationScoreFieldNumber = 1;

	private int reputationScore_;

	public const int BehaviorListFieldNumber = 2;

	private static readonly FieldCodec<UserReputationBehavior> _repeated_behaviorList_codec = FieldCodec.ForMessage(18u, UserReputationBehavior.Parser);

	private readonly RepeatedField<UserReputationBehavior> behaviorList_ = new RepeatedField<UserReputationBehavior>();

	public const int BehaviorStaticListFieldNumber = 3;

	private static readonly FieldCodec<ReputationBehaviorStatic> _repeated_behaviorStaticList_codec = FieldCodec.ForMessage(26u, ReputationBehaviorStatic.Parser);

	private readonly RepeatedField<ReputationBehaviorStatic> behaviorStaticList_ = new RepeatedField<ReputationBehaviorStatic>();

	public const int PunishListFieldNumber = 4;

	private static readonly FieldCodec<UserReputationPunish> _repeated_punishList_codec = FieldCodec.ForMessage(34u, UserReputationPunish.Parser);

	private readonly RepeatedField<UserReputationPunish> punishList_ = new RepeatedField<UserReputationPunish>();

	public const int GainedRewardFieldNumber = 5;

	private static readonly MapField<int, long>.Codec _map_gainedReward_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 42u);

	private readonly MapField<int, long> gainedReward_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<UserReputation> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ReputationScore
	{
		get
		{
			return reputationScore_;
		}
		set
		{
			reputationScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<UserReputationBehavior> BehaviorList => behaviorList_;

	[DebuggerNonUserCode]
	public RepeatedField<ReputationBehaviorStatic> BehaviorStaticList => behaviorStaticList_;

	[DebuggerNonUserCode]
	public RepeatedField<UserReputationPunish> PunishList => punishList_;

	[DebuggerNonUserCode]
	public MapField<int, long> GainedReward => gainedReward_;

	[DebuggerNonUserCode]
	public UserReputation()
	{
	}

	[DebuggerNonUserCode]
	public UserReputation(UserReputation other)
		: this()
	{
		reputationScore_ = other.reputationScore_;
		behaviorList_ = other.behaviorList_.Clone();
		behaviorStaticList_ = other.behaviorStaticList_.Clone();
		punishList_ = other.punishList_.Clone();
		gainedReward_ = other.gainedReward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserReputation Clone()
	{
		return new UserReputation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserReputation);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserReputation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ReputationScore != other.ReputationScore)
		{
			return false;
		}
		if (!behaviorList_.Equals(other.behaviorList_))
		{
			return false;
		}
		if (!behaviorStaticList_.Equals(other.behaviorStaticList_))
		{
			return false;
		}
		if (!punishList_.Equals(other.punishList_))
		{
			return false;
		}
		if (!GainedReward.Equals(other.GainedReward))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ReputationScore != 0)
		{
			num ^= ReputationScore.GetHashCode();
		}
		num ^= behaviorList_.GetHashCode();
		num ^= behaviorStaticList_.GetHashCode();
		num ^= punishList_.GetHashCode();
		num ^= GainedReward.GetHashCode();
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
		if (ReputationScore != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(ReputationScore);
		}
		behaviorList_.WriteTo(output, _repeated_behaviorList_codec);
		behaviorStaticList_.WriteTo(output, _repeated_behaviorStaticList_codec);
		punishList_.WriteTo(output, _repeated_punishList_codec);
		gainedReward_.WriteTo(output, _map_gainedReward_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ReputationScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReputationScore);
		}
		num += behaviorList_.CalculateSize(_repeated_behaviorList_codec);
		num += behaviorStaticList_.CalculateSize(_repeated_behaviorStaticList_codec);
		num += punishList_.CalculateSize(_repeated_punishList_codec);
		num += gainedReward_.CalculateSize(_map_gainedReward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserReputation other)
	{
		if (other != null)
		{
			if (other.ReputationScore != 0)
			{
				ReputationScore = other.ReputationScore;
			}
			behaviorList_.Add(other.behaviorList_);
			behaviorStaticList_.Add(other.behaviorStaticList_);
			punishList_.Add(other.punishList_);
			gainedReward_.Add(other.gainedReward_);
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
				ReputationScore = input.ReadInt32();
				break;
			case 18u:
				behaviorList_.AddEntriesFrom(input, _repeated_behaviorList_codec);
				break;
			case 26u:
				behaviorStaticList_.AddEntriesFrom(input, _repeated_behaviorStaticList_codec);
				break;
			case 34u:
				punishList_.AddEntriesFrom(input, _repeated_punishList_codec);
				break;
			case 42u:
				gainedReward_.AddEntriesFrom(input, _map_gainedReward_codec);
				break;
			}
		}
	}
}
