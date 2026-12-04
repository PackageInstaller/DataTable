using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_NotifyUserReputation : IMessage<SC_NotifyUserReputation>, IMessage, IEquatable<SC_NotifyUserReputation>, IDeepCloneable<SC_NotifyUserReputation>
{
	private static readonly MessageParser<SC_NotifyUserReputation> _parser = new MessageParser<SC_NotifyUserReputation>(() => new SC_NotifyUserReputation());

	private UnknownFieldSet _unknownFields;

	public const int ReputationScoreFieldNumber = 1;

	private int reputationScore_;

	public const int GainedReputationIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_gainedReputationIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> gainedReputationIds_ = new RepeatedField<int>();

	public const int Punish2ExpirationTimeFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_punish2ExpirationTime_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> punish2ExpirationTime_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_NotifyUserReputation> Parser => _parser;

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
	public RepeatedField<int> GainedReputationIds => gainedReputationIds_;

	[DebuggerNonUserCode]
	public MapField<int, long> Punish2ExpirationTime => punish2ExpirationTime_;

	[DebuggerNonUserCode]
	public SC_NotifyUserReputation()
	{
	}

	[DebuggerNonUserCode]
	public SC_NotifyUserReputation(SC_NotifyUserReputation other)
		: this()
	{
		reputationScore_ = other.reputationScore_;
		gainedReputationIds_ = other.gainedReputationIds_.Clone();
		punish2ExpirationTime_ = other.punish2ExpirationTime_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_NotifyUserReputation Clone()
	{
		return new SC_NotifyUserReputation(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_NotifyUserReputation);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_NotifyUserReputation other)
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
		if (!gainedReputationIds_.Equals(other.gainedReputationIds_))
		{
			return false;
		}
		if (!Punish2ExpirationTime.Equals(other.Punish2ExpirationTime))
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
		num ^= gainedReputationIds_.GetHashCode();
		num ^= Punish2ExpirationTime.GetHashCode();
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
		gainedReputationIds_.WriteTo(output, _repeated_gainedReputationIds_codec);
		punish2ExpirationTime_.WriteTo(output, _map_punish2ExpirationTime_codec);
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
		num += gainedReputationIds_.CalculateSize(_repeated_gainedReputationIds_codec);
		num += punish2ExpirationTime_.CalculateSize(_map_punish2ExpirationTime_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_NotifyUserReputation other)
	{
		if (other != null)
		{
			if (other.ReputationScore != 0)
			{
				ReputationScore = other.ReputationScore;
			}
			gainedReputationIds_.Add(other.gainedReputationIds_);
			punish2ExpirationTime_.Add(other.punish2ExpirationTime_);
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
			case 16u:
			case 18u:
				gainedReputationIds_.AddEntriesFrom(input, _repeated_gainedReputationIds_codec);
				break;
			case 26u:
				punish2ExpirationTime_.AddEntriesFrom(input, _map_punish2ExpirationTime_codec);
				break;
			}
		}
	}
}
