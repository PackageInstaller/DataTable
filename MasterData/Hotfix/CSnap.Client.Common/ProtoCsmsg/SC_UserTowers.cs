using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_UserTowers : IMessage<SC_UserTowers>, IMessage, IEquatable<SC_UserTowers>, IDeepCloneable<SC_UserTowers>
{
	private static readonly MessageParser<SC_UserTowers> _parser = new MessageParser<SC_UserTowers>(() => new SC_UserTowers());

	private UnknownFieldSet _unknownFields;

	public const int DataFieldNumber = 1;

	private static readonly FieldCodec<UserTowerLayerInfo> _repeated_data_codec = FieldCodec.ForMessage(10u, UserTowerLayerInfo.Parser);

	private readonly RepeatedField<UserTowerLayerInfo> data_ = new RepeatedField<UserTowerLayerInfo>();

	public const int HasGainedMainTowerIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_hasGainedMainTowerId_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> hasGainedMainTowerId_ = new RepeatedField<int>();

	public const int DailyRewardTimeFieldNumber = 4;

	private long dailyRewardTime_;

	[DebuggerNonUserCode]
	public static MessageParser<SC_UserTowers> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleTowerReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<UserTowerLayerInfo> Data => data_;

	[DebuggerNonUserCode]
	public RepeatedField<int> HasGainedMainTowerId => hasGainedMainTowerId_;

	[DebuggerNonUserCode]
	public long DailyRewardTime
	{
		get
		{
			return dailyRewardTime_;
		}
		set
		{
			dailyRewardTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SC_UserTowers()
	{
	}

	[DebuggerNonUserCode]
	public SC_UserTowers(SC_UserTowers other)
		: this()
	{
		data_ = other.data_.Clone();
		hasGainedMainTowerId_ = other.hasGainedMainTowerId_.Clone();
		dailyRewardTime_ = other.dailyRewardTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_UserTowers Clone()
	{
		return new SC_UserTowers(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_UserTowers);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_UserTowers other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!data_.Equals(other.data_))
		{
			return false;
		}
		if (!hasGainedMainTowerId_.Equals(other.hasGainedMainTowerId_))
		{
			return false;
		}
		if (DailyRewardTime != other.DailyRewardTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= data_.GetHashCode();
		num ^= hasGainedMainTowerId_.GetHashCode();
		if (DailyRewardTime != 0L)
		{
			num ^= DailyRewardTime.GetHashCode();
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
		data_.WriteTo(output, _repeated_data_codec);
		hasGainedMainTowerId_.WriteTo(output, _repeated_hasGainedMainTowerId_codec);
		if (DailyRewardTime != 0L)
		{
			output.WriteRawTag(32);
			output.WriteInt64(DailyRewardTime);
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
		num += data_.CalculateSize(_repeated_data_codec);
		num += hasGainedMainTowerId_.CalculateSize(_repeated_hasGainedMainTowerId_codec);
		if (DailyRewardTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DailyRewardTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_UserTowers other)
	{
		if (other != null)
		{
			data_.Add(other.data_);
			hasGainedMainTowerId_.Add(other.hasGainedMainTowerId_);
			if (other.DailyRewardTime != 0L)
			{
				DailyRewardTime = other.DailyRewardTime;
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
				data_.AddEntriesFrom(input, _repeated_data_codec);
				break;
			case 24u:
			case 26u:
				hasGainedMainTowerId_.AddEntriesFrom(input, _repeated_hasGainedMainTowerId_codec);
				break;
			case 32u:
				DailyRewardTime = input.ReadInt64();
				break;
			}
		}
	}
}
