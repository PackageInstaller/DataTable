using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

namespace ProtoCsmsg;

public sealed class SC_SeasonSettleInfo : IMessage<SC_SeasonSettleInfo>, IMessage, IEquatable<SC_SeasonSettleInfo>, IDeepCloneable<SC_SeasonSettleInfo>
{
	private static readonly MessageParser<SC_SeasonSettleInfo> _parser = new MessageParser<SC_SeasonSettleInfo>(() => new SC_SeasonSettleInfo());

	private UnknownFieldSet _unknownFields;

	public const int CurSeasonIdFieldNumber = 1;

	private int curSeasonId_;

	public const int SettleSeasonIdFieldNumber = 2;

	private int settleSeasonId_;

	public const int SeasonSettleInfoFieldNumber = 3;

	private static readonly FieldCodec<SeasonModeSettlementInfo> _repeated_seasonSettleInfo_codec = FieldCodec.ForMessage(26u, SeasonModeSettlementInfo.Parser);

	private readonly RepeatedField<SeasonModeSettlementInfo> seasonSettleInfo_ = new RepeatedField<SeasonModeSettlementInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SC_SeasonSettleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleSeasonReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CurSeasonId
	{
		get
		{
			return curSeasonId_;
		}
		set
		{
			curSeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SettleSeasonId
	{
		get
		{
			return settleSeasonId_;
		}
		set
		{
			settleSeasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<SeasonModeSettlementInfo> SeasonSettleInfo => seasonSettleInfo_;

	[DebuggerNonUserCode]
	public SC_SeasonSettleInfo()
	{
	}

	[DebuggerNonUserCode]
	public SC_SeasonSettleInfo(SC_SeasonSettleInfo other)
		: this()
	{
		curSeasonId_ = other.curSeasonId_;
		settleSeasonId_ = other.settleSeasonId_;
		seasonSettleInfo_ = other.seasonSettleInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public SC_SeasonSettleInfo Clone()
	{
		return new SC_SeasonSettleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as SC_SeasonSettleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(SC_SeasonSettleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurSeasonId != other.CurSeasonId)
		{
			return false;
		}
		if (SettleSeasonId != other.SettleSeasonId)
		{
			return false;
		}
		if (!seasonSettleInfo_.Equals(other.seasonSettleInfo_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CurSeasonId != 0)
		{
			num ^= CurSeasonId.GetHashCode();
		}
		if (SettleSeasonId != 0)
		{
			num ^= SettleSeasonId.GetHashCode();
		}
		num ^= seasonSettleInfo_.GetHashCode();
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
		if (CurSeasonId != 0)
		{
			output.WriteRawTag(8);
			output.WriteInt32(CurSeasonId);
		}
		if (SettleSeasonId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(SettleSeasonId);
		}
		seasonSettleInfo_.WriteTo(output, _repeated_seasonSettleInfo_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CurSeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurSeasonId);
		}
		if (SettleSeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SettleSeasonId);
		}
		num += seasonSettleInfo_.CalculateSize(_repeated_seasonSettleInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SC_SeasonSettleInfo other)
	{
		if (other != null)
		{
			if (other.CurSeasonId != 0)
			{
				CurSeasonId = other.CurSeasonId;
			}
			if (other.SettleSeasonId != 0)
			{
				SettleSeasonId = other.SettleSeasonId;
			}
			seasonSettleInfo_.Add(other.seasonSettleInfo_);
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
				CurSeasonId = input.ReadInt32();
				break;
			case 16u:
				SettleSeasonId = input.ReadInt32();
				break;
			case 26u:
				seasonSettleInfo_.AddEntriesFrom(input, _repeated_seasonSettleInfo_codec);
				break;
			}
		}
	}
}
