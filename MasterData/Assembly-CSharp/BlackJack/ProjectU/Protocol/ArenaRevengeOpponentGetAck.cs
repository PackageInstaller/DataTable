using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaRevengeOpponentGetAck : IMessage<ArenaRevengeOpponentGetAck>, IMessage, IEquatable<ArenaRevengeOpponentGetAck>, IDeepCloneable<ArenaRevengeOpponentGetAck>
{
	private static readonly MessageParser<ArenaRevengeOpponentGetAck> _parser = new MessageParser<ArenaRevengeOpponentGetAck>(() => new ArenaRevengeOpponentGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ArenaBattleReportInstanceIdFieldNumber = 2;

	private ulong ArenaBattleReportInstanceId_;

	public const int OpponentFieldNumber = 3;

	private ProArenaPlayerSimpleInfo Opponent_;

	public const int CharactersFieldNumber = 4;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationMember> _repeated_Characters_codec = FieldCodec.ForMessage(34u, ProPlayerTeamBattleFormationMember.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationMember> Characters_ = new RepeatedField<ProPlayerTeamBattleFormationMember>();

	public const int BattlePowerFieldNumber = 5;

	private int BattlePower_;

	public const int ArenaBattleIdFieldNumber = 6;

	private int ArenaBattleId_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaRevengeOpponentGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong ArenaBattleReportInstanceId
	{
		get
		{
			return ArenaBattleReportInstanceId_;
		}
		set
		{
			ArenaBattleReportInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProArenaPlayerSimpleInfo Opponent
	{
		get
		{
			return Opponent_;
		}
		set
		{
			Opponent_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationMember> Characters => Characters_;

	[DebuggerNonUserCode]
	public int BattlePower
	{
		get
		{
			return BattlePower_;
		}
		set
		{
			BattlePower_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ArenaBattleId
	{
		get
		{
			return ArenaBattleId_;
		}
		set
		{
			ArenaBattleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ArenaRevengeOpponentGetAck()
	{
	}

	[DebuggerNonUserCode]
	public ArenaRevengeOpponentGetAck(ArenaRevengeOpponentGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ArenaBattleReportInstanceId_ = p1.ArenaBattleReportInstanceId_;
		Opponent_ = ((p1.Opponent_ != null) ? p1.Opponent_.Clone() : null);
		Characters_ = p1.Characters_.Clone();
		BattlePower_ = p1.BattlePower_;
		ArenaBattleId_ = p1.ArenaBattleId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaRevengeOpponentGetAck Clone()
	{
		return new ArenaRevengeOpponentGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaRevengeOpponentGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaRevengeOpponentGetAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (ArenaBattleReportInstanceId != p1.ArenaBattleReportInstanceId)
		{
			return false;
		}
		if (!object.Equals(Opponent, p1.Opponent))
		{
			return false;
		}
		if (!Characters_.Equals(p1.Characters_))
		{
			return false;
		}
		if (BattlePower != p1.BattlePower)
		{
			return false;
		}
		if (ArenaBattleId != p1.ArenaBattleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (ArenaBattleReportInstanceId != 0L)
		{
			num ^= ArenaBattleReportInstanceId.GetHashCode();
		}
		if (Opponent_ != null)
		{
			num ^= Opponent.GetHashCode();
		}
		num ^= Characters_.GetHashCode();
		if (BattlePower != 0)
		{
			num ^= BattlePower.GetHashCode();
		}
		if (ArenaBattleId != 0)
		{
			num ^= ArenaBattleId.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (ArenaBattleReportInstanceId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(ArenaBattleReportInstanceId);
		}
		if (Opponent_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(Opponent);
		}
		Characters_.WriteTo(p1, _repeated_Characters_codec);
		if (BattlePower != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BattlePower);
		}
		if (ArenaBattleId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ArenaBattleId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (ArenaBattleReportInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ArenaBattleReportInstanceId);
		}
		if (Opponent_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Opponent);
		}
		num += Characters_.CalculateSize(_repeated_Characters_codec);
		if (BattlePower != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattlePower);
		}
		if (ArenaBattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArenaBattleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ArenaRevengeOpponentGetAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.ArenaBattleReportInstanceId != 0L)
		{
			ArenaBattleReportInstanceId = p1.ArenaBattleReportInstanceId;
		}
		if (p1.Opponent_ != null)
		{
			if (Opponent_ == null)
			{
				Opponent_ = new ProArenaPlayerSimpleInfo();
			}
			Opponent.MergeFrom(p1.Opponent);
		}
		Characters_.Add(p1.Characters_);
		if (p1.BattlePower != 0)
		{
			BattlePower = p1.BattlePower;
		}
		if (p1.ArenaBattleId != 0)
		{
			ArenaBattleId = p1.ArenaBattleId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				Result = p1.ReadInt32();
				break;
			case 16u:
				ArenaBattleReportInstanceId = p1.ReadUInt64();
				break;
			case 26u:
				if (Opponent_ == null)
				{
					Opponent_ = new ProArenaPlayerSimpleInfo();
				}
				p1.ReadMessage(Opponent_);
				break;
			case 34u:
				Characters_.AddEntriesFrom(p1, _repeated_Characters_codec);
				break;
			case 40u:
				BattlePower = p1.ReadInt32();
				break;
			case 48u:
				ArenaBattleId = p1.ReadInt32();
				break;
			}
		}
	}
}
