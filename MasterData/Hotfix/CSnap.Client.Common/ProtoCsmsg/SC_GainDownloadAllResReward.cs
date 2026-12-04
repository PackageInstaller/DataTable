using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_GainDownloadAllResReward : IMessage<SC_GainDownloadAllResReward>, IMessage, IEquatable<SC_GainDownloadAllResReward>, IDeepCloneable<SC_GainDownloadAllResReward>
{
	private static readonly MessageParser<SC_GainDownloadAllResReward> _parser = new MessageParser<SC_GainDownloadAllResReward>(() => new SC_GainDownloadAllResReward());

	private UnknownFieldSet _unknownFields;

	public const int RewardFieldNumber = 1;

	private static readonly MapField<int, long>.Codec _map_reward_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 10u);

	private readonly MapField<int, long> reward_ = new MapField<int, long>();

	public const int ErrorCodeFieldNumber = 2;

	private int errorCode_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_GainDownloadAllResReward> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DecorationReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SC_GainDownloadAllResReward()
	{
	}

	[DebuggerNonUserCode]
	public SC_GainDownloadAllResReward(SC_GainDownloadAllResReward other)
		: this()
	{
		reward_ = other.reward_.Clone();
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_GainDownloadAllResReward Clone()
	{
		return new SC_GainDownloadAllResReward(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_GainDownloadAllResReward);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_GainDownloadAllResReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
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
		reward_.WriteTo(output, _map_reward_codec);
		if (ErrorCode != 0)
		{
			output.WriteRawTag(16);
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
	public void MergeFrom(SC_GainDownloadAllResReward other)
	{
		if (other != null)
		{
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
			case 10u:
				reward_.AddEntriesFrom(input, _map_reward_codec);
				break;
			case 16u:
				ErrorCode = input.ReadInt32();
				break;
			}
		}
	}
}
