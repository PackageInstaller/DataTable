using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class UserTowers : IMessage<UserTowers>, IMessage, IEquatable<UserTowers>, IDeepCloneable<UserTowers>
{
	private static readonly MessageParser<UserTowers> _parser = new MessageParser<UserTowers>(() => new UserTowers());

	private UnknownFieldSet _unknownFields;

	public const int LayerInfoFieldNumber = 1;

	private static readonly FieldCodec<UserTowerLayerInfo> _repeated_layerInfo_codec = FieldCodec.ForMessage(10u, UserTowerLayerInfo.Parser);

	private readonly RepeatedField<UserTowerLayerInfo> layerInfo_ = new RepeatedField<UserTowerLayerInfo>();

	public const int HasGainedMainTowerIdFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_hasGainedMainTowerId_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> hasGainedMainTowerId_ = new MapField<int, long>();

	public const int DailyRewardTimeFieldNumber = 4;

	private long dailyRewardTime_;

	[DebuggerNonUserCode]
	public static MessageParser<UserTowers> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleTowerReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<UserTowerLayerInfo> LayerInfo => layerInfo_;

	[DebuggerNonUserCode]
	public MapField<int, long> HasGainedMainTowerId => hasGainedMainTowerId_;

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
	public UserTowers()
	{
	}

	[DebuggerNonUserCode]
	public UserTowers(UserTowers other)
		: this()
	{
		layerInfo_ = other.layerInfo_.Clone();
		hasGainedMainTowerId_ = other.hasGainedMainTowerId_.Clone();
		dailyRewardTime_ = other.dailyRewardTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserTowers Clone()
	{
		return new UserTowers(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as UserTowers);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserTowers other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!layerInfo_.Equals(other.layerInfo_))
		{
			return false;
		}
		if (!HasGainedMainTowerId.Equals(other.HasGainedMainTowerId))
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
		num ^= layerInfo_.GetHashCode();
		num ^= HasGainedMainTowerId.GetHashCode();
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
		layerInfo_.WriteTo(output, _repeated_layerInfo_codec);
		hasGainedMainTowerId_.WriteTo(output, _map_hasGainedMainTowerId_codec);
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
		num += layerInfo_.CalculateSize(_repeated_layerInfo_codec);
		num += hasGainedMainTowerId_.CalculateSize(_map_hasGainedMainTowerId_codec);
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
	public void MergeFrom(UserTowers other)
	{
		if (other != null)
		{
			layerInfo_.Add(other.layerInfo_);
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
				layerInfo_.AddEntriesFrom(input, _repeated_layerInfo_codec);
				break;
			case 26u:
				hasGainedMainTowerId_.AddEntriesFrom(input, _map_hasGainedMainTowerId_codec);
				break;
			case 32u:
				DailyRewardTime = input.ReadInt64();
				break;
			}
		}
	}
}
