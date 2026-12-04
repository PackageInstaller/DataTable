using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class SC_ConfirmSeasonSettlement : IMessage<SC_ConfirmSeasonSettlement>, IMessage, IEquatable<SC_ConfirmSeasonSettlement>, IDeepCloneable<SC_ConfirmSeasonSettlement>
{
	private static readonly MessageParser<SC_ConfirmSeasonSettlement> _parser = new MessageParser<SC_ConfirmSeasonSettlement>(() => new SC_ConfirmSeasonSettlement());

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int seasonId_;

	public const int SettlementRewardFieldNumber = 2;

	private static readonly MapField<int, long>.Codec _map_settlementReward_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 18u);

	private readonly MapField<int, long> settlementReward_ = new MapField<int, long>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_ConfirmSeasonSettlement> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(7);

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
	public MapField<int, long> SettlementReward => settlementReward_;

	[DebuggerNonUserCode]
	public SC_ConfirmSeasonSettlement()
	{
	}

	[DebuggerNonUserCode]
	public SC_ConfirmSeasonSettlement(SC_ConfirmSeasonSettlement other)
		: this()
	{
		seasonId_ = other.seasonId_;
		settlementReward_ = other.settlementReward_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_ConfirmSeasonSettlement Clone()
	{
		return new SC_ConfirmSeasonSettlement(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_ConfirmSeasonSettlement);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_ConfirmSeasonSettlement other)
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
		if (!SettlementReward.Equals(other.SettlementReward))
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
		num ^= SettlementReward.GetHashCode();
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
		settlementReward_.WriteTo(output, _map_settlementReward_codec);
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
		num += settlementReward_.CalculateSize(_map_settlementReward_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_ConfirmSeasonSettlement other)
	{
		if (other != null)
		{
			if (other.SeasonId != 0)
			{
				SeasonId = other.SeasonId;
			}
			settlementReward_.Add(other.settlementReward_);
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
			case 18u:
				settlementReward_.AddEntriesFrom(input, _map_settlementReward_codec);
				break;
			}
		}
	}
}
