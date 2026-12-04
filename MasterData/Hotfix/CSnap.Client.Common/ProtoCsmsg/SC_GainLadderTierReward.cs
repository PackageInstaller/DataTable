using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GainLadderTierReward : IMessage<SC_GainLadderTierReward>, IMessage, IEquatable<SC_GainLadderTierReward>, IDeepCloneable<SC_GainLadderTierReward>
{
	private static readonly MessageParser<SC_GainLadderTierReward> _parser = new MessageParser<SC_GainLadderTierReward>(() => new SC_GainLadderTierReward());

	private UnknownFieldSet _unknownFields;

	public const int DanIdFieldNumber = 1;

	private int danId_;

	public const int ErrorCodeFieldNumber = 2;

	private int errorCode_;

	public const int RewardFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_reward_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> reward_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_GainLadderTierReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DanId
	{
		get
		{
			return danId_;
		}
		set
		{
			danId_ = value;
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
	public SC_GainLadderTierReward()
	{
	}

	[DebuggerNonUserCode]
	public SC_GainLadderTierReward(SC_GainLadderTierReward other)
		: this()
	{
		danId_ = other.danId_;
		errorCode_ = other.errorCode_;
		reward_ = other.reward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GainLadderTierReward Clone()
	{
		return new SC_GainLadderTierReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GainLadderTierReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GainLadderTierReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DanId != other.DanId)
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
		if (DanId != 0)
		{
			num ^= DanId.GetHashCode();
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
		if (DanId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(DanId);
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
		if (DanId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DanId);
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
	public void MergeFrom(SC_GainLadderTierReward other)
	{
		if (other != null)
		{
			if (other.DanId != 0)
			{
				DanId = other.DanId;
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
				DanId = input.ReadInt32();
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
