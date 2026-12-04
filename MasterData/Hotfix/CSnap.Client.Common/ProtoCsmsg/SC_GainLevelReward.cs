using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GainLevelReward : IMessage<SC_GainLevelReward>, IMessage, IEquatable<SC_GainLevelReward>, IDeepCloneable<SC_GainLevelReward>
{
	private static readonly MessageParser<SC_GainLevelReward> _parser = new MessageParser<SC_GainLevelReward>(() => new SC_GainLevelReward());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_levelIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> levelIds_ = new RepeatedField<int>();

	public const int GainAllFieldNumber = 2;

	private bool gainAll_;

	public const int RewardFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_reward_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> reward_ = new MapField<int, long>();

	public const int ErrorCodeFieldNumber = 4;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_GainLevelReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UserReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> LevelIds => levelIds_;

	[DebuggerNonUserCode]
	public bool GainAll
	{
		get
		{
			return gainAll_;
		}
		set
		{
			gainAll_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> Reward => reward_;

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
	public SC_GainLevelReward()
	{
	}

	[DebuggerNonUserCode]
	public SC_GainLevelReward(SC_GainLevelReward other)
		: this()
	{
		levelIds_ = other.levelIds_.Clone();
		gainAll_ = other.gainAll_;
		reward_ = other.reward_.Clone();
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GainLevelReward Clone()
	{
		return new SC_GainLevelReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GainLevelReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GainLevelReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!levelIds_.Equals(other.levelIds_))
		{
			return false;
		}
		if (GainAll != other.GainAll)
		{
			return false;
		}
		if (!Reward.Equals(other.Reward))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= levelIds_.GetHashCode();
		if (GainAll)
		{
			num ^= GainAll.GetHashCode();
		}
		num ^= Reward.GetHashCode();
		if (ErrorCode != 0)
		{
			num ^= ErrorCode.GetHashCode();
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
		levelIds_.WriteTo(output, _repeated_levelIds_codec);
		if (GainAll)
		{
			output.WriteRawTag(16);
			output.WriteBool(GainAll);
		}
		reward_.WriteTo(output, _map_reward_codec);
		if (ErrorCode != 0)
		{
			output.WriteRawTag(32);
			output.WriteInt32(ErrorCode);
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
		num += levelIds_.CalculateSize(_repeated_levelIds_codec);
		if (GainAll)
		{
			num += 2;
		}
		num += reward_.CalculateSize(_map_reward_codec);
		if (ErrorCode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_GainLevelReward other)
	{
		if (other != null)
		{
			levelIds_.Add(other.levelIds_);
			if (other.GainAll)
			{
				GainAll = other.GainAll;
			}
			reward_.Add(other.reward_);
			if (other.ErrorCode != 0)
			{
				ErrorCode = other.ErrorCode;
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
			case 10u:
				levelIds_.AddEntriesFrom(input, _repeated_levelIds_codec);
				break;
			case 16u:
				GainAll = input.ReadBool();
				break;
			case 26u:
				reward_.AddEntriesFrom(input, _map_reward_codec);
				break;
			case 32u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
