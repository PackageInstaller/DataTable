using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoDb;

public sealed class SeasonSettleInfo : IMessage<SeasonSettleInfo>, IMessage, IEquatable<SeasonSettleInfo>, IDeepCloneable<SeasonSettleInfo>
{
	private static readonly MessageParser<SeasonSettleInfo> _parser = new MessageParser<SeasonSettleInfo>(() => new SeasonSettleInfo());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int seasonId_;

	public const int SeasonSettleConfirmTimeFieldNumber = 2;

	private long seasonSettleConfirmTime_;

	public const int SettleRewardFieldNumber = 3;

	private static readonly MapField<int, long>.Codec _map_settleReward_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 26u);

	private readonly MapField<int, long> settleReward_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<SeasonSettleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SeasonId
	{
		get
		{
			return seasonId_;
		}
		set
		{
			seasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long SeasonSettleConfirmTime
	{
		get
		{
			return seasonSettleConfirmTime_;
		}
		set
		{
			seasonSettleConfirmTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> SettleReward => settleReward_;

	[DebuggerNonUserCode]
	public SeasonSettleInfo()
	{
	}

	[DebuggerNonUserCode]
	public SeasonSettleInfo(SeasonSettleInfo other)
		: this()
	{
		seasonId_ = other.seasonId_;
		seasonSettleConfirmTime_ = other.seasonSettleConfirmTime_;
		settleReward_ = other.settleReward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SeasonSettleInfo Clone()
	{
		return new SeasonSettleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SeasonSettleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SeasonSettleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SeasonId != other.SeasonId)
		{
			return false;
		}
		if (SeasonSettleConfirmTime != other.SeasonSettleConfirmTime)
		{
			return false;
		}
		if (!SettleReward.Equals(other.SettleReward))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (SeasonSettleConfirmTime != 0L)
		{
			num ^= SeasonSettleConfirmTime.GetHashCode();
		}
		num ^= SettleReward.GetHashCode();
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
		if (SeasonId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(SeasonId);
		}
		if (SeasonSettleConfirmTime != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(SeasonSettleConfirmTime);
		}
		settleReward_.WriteTo(output, _map_settleReward_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (SeasonSettleConfirmTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SeasonSettleConfirmTime);
		}
		num += settleReward_.CalculateSize(_map_settleReward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SeasonSettleInfo other)
	{
		if (other != null)
		{
			if (other.SeasonId != 0)
			{
				SeasonId = other.SeasonId;
			}
			if (other.SeasonSettleConfirmTime != 0L)
			{
				SeasonSettleConfirmTime = other.SeasonSettleConfirmTime;
			}
			settleReward_.Add(other.settleReward_);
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
				SeasonId = input.ReadInt32();
				break;
			case 16u:
				SeasonSettleConfirmTime = input.ReadInt64();
				break;
			case 26u:
				settleReward_.AddEntriesFrom(input, _map_settleReward_codec);
				break;
			}
		}
	}
}
