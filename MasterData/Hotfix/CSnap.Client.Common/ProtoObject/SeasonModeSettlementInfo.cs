using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class SeasonModeSettlementInfo : IMessage<SeasonModeSettlementInfo>, IMessage, IEquatable<SeasonModeSettlementInfo>, IDeepCloneable<SeasonModeSettlementInfo>
{
	private static readonly MessageParser<SeasonModeSettlementInfo> _parser = new MessageParser<SeasonModeSettlementInfo>(() => new SeasonModeSettlementInfo());

	private UnknownFieldSet _unknownFields;

	public const int SettleRewardFieldNumber = 1;

	private static readonly MapField<int, long>.Codec _map_settleReward_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 10u);

	private readonly MapField<int, long> settleReward_ = new MapField<int, long>();

	public const int OrgDanFieldNumber = 2;

	private int orgDan_;

	public const int CurDanFieldNumber = 3;

	private int curDan_;

	[DebuggerNonUserCode]
	public static MessageParser<SeasonModeSettlementInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public MapField<int, long> SettleReward => settleReward_;

	[DebuggerNonUserCode]
	public int OrgDan
	{
		get
		{
			return orgDan_;
		}
		set
		{
			orgDan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CurDan
	{
		get
		{
			return curDan_;
		}
		set
		{
			curDan_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SeasonModeSettlementInfo()
	{
	}

	[DebuggerNonUserCode]
	public SeasonModeSettlementInfo(SeasonModeSettlementInfo other)
		: this()
	{
		settleReward_ = other.settleReward_.Clone();
		orgDan_ = other.orgDan_;
		curDan_ = other.curDan_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SeasonModeSettlementInfo Clone()
	{
		return new SeasonModeSettlementInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SeasonModeSettlementInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SeasonModeSettlementInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!SettleReward.Equals(other.SettleReward))
		{
			return false;
		}
		if (OrgDan != other.OrgDan)
		{
			return false;
		}
		if (CurDan != other.CurDan)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= SettleReward.GetHashCode();
		if (OrgDan != 0)
		{
			num ^= OrgDan.GetHashCode();
		}
		if (CurDan != 0)
		{
			num ^= CurDan.GetHashCode();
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
		settleReward_.WriteTo(output, _map_settleReward_codec);
		if (OrgDan != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(OrgDan);
		}
		if (CurDan != 0)
		{
			output.WriteRawTag(24);
			output.WriteInt32(CurDan);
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
		num += settleReward_.CalculateSize(_map_settleReward_codec);
		if (OrgDan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OrgDan);
		}
		if (CurDan != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurDan);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SeasonModeSettlementInfo other)
	{
		if (other != null)
		{
			settleReward_.Add(other.settleReward_);
			if (other.OrgDan != 0)
			{
				OrgDan = other.OrgDan;
			}
			if (other.CurDan != 0)
			{
				CurDan = other.CurDan;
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
				settleReward_.AddEntriesFrom(input, _map_settleReward_codec);
				break;
			case 16u:
				OrgDan = input.ReadInt32();
				break;
			case 24u:
				CurDan = input.ReadInt32();
				break;
			}
		}
	}
}
