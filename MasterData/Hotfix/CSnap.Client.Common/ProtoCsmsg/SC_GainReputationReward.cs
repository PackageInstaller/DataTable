using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GainReputationReward : IMessage<SC_GainReputationReward>, IMessage, IEquatable<SC_GainReputationReward>, IDeepCloneable<SC_GainReputationReward>
{
	private static readonly MessageParser<SC_GainReputationReward> _parser = new MessageParser<SC_GainReputationReward>(() => new SC_GainReputationReward());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int ErrorCodeFieldNumber = 2;

	private int errorCode_;

	public const int RewardFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_reward_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> reward_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_GainReputationReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ReputationReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> Reward => reward_;

	[DebuggerNonUserCode]
	public SC_GainReputationReward()
	{
	}

	[DebuggerNonUserCode]
	public SC_GainReputationReward(SC_GainReputationReward other)
		: this()
	{
		id_ = other.id_;
		errorCode_ = other.errorCode_;
		reward_ = other.reward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GainReputationReward Clone()
	{
		return new SC_GainReputationReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GainReputationReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GainReputationReward other)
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
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!Reward.Equals(other.Reward))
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
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
		}
		num ^= Reward.GetHashCode();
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
		if (ErrorCode != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(ErrorCode);
		}
		reward_.WriteTo(output, _map_reward_codec);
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
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		num += reward_.CalculateSize(_map_reward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GainReputationReward other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
			}
			reward_.Add(other.reward_);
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
			case 16u:
				ErrorCode = input.ReadInt32();
				break;
			case 26u:
				reward_.AddEntriesFrom(input, _map_reward_codec);
				break;
			}
		}
	}
}
