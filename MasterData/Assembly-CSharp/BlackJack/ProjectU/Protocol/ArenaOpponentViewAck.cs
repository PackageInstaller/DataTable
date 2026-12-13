using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ArenaOpponentViewAck : IMessage<ArenaOpponentViewAck>, IMessage, IEquatable<ArenaOpponentViewAck>, IDeepCloneable<ArenaOpponentViewAck>
{
	private static readonly MessageParser<ArenaOpponentViewAck> _parser = new MessageParser<ArenaOpponentViewAck>(() => new ArenaOpponentViewAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int OpponentIndexFieldNumber = 2;

	private int OpponentIndex_;

	public const int CharactersFieldNumber = 3;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationMember> _repeated_Characters_codec = FieldCodec.ForMessage(26u, ProPlayerTeamBattleFormationMember.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationMember> Characters_ = new RepeatedField<ProPlayerTeamBattleFormationMember>();

	public const int BattlePowerFieldNumber = 4;

	private int BattlePower_;

	public const int ArenaBattleIdFieldNumber = 5;

	private int ArenaBattleId_;

	[DebuggerNonUserCode]
	public static MessageParser<ArenaOpponentViewAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ArenaProtocolReflection.Descriptor.MessageTypes.get_Item(3);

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
	public int OpponentIndex
	{
		get
		{
			return OpponentIndex_;
		}
		set
		{
			OpponentIndex_ = value;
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
	public ArenaOpponentViewAck()
	{
	}

	[DebuggerNonUserCode]
	public ArenaOpponentViewAck(ArenaOpponentViewAck _1)
		: this()
	{
		Result_ = _1.Result_;
		OpponentIndex_ = _1.OpponentIndex_;
		Characters_ = _1.Characters_.Clone();
		BattlePower_ = _1.BattlePower_;
		ArenaBattleId_ = _1.ArenaBattleId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaOpponentViewAck Clone()
	{
		return new ArenaOpponentViewAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ArenaOpponentViewAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaOpponentViewAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (OpponentIndex != _1.OpponentIndex)
		{
			return false;
		}
		if (!Characters_.Equals(_1.Characters_))
		{
			return false;
		}
		if (BattlePower != _1.BattlePower)
		{
			return false;
		}
		if (ArenaBattleId != _1.ArenaBattleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (OpponentIndex != 0)
		{
			num ^= OpponentIndex.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (OpponentIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(OpponentIndex);
		}
		Characters_.WriteTo(_1, _repeated_Characters_codec);
		if (BattlePower != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BattlePower);
		}
		if (ArenaBattleId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(ArenaBattleId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		if (OpponentIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OpponentIndex);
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
	public void MergeFrom(ArenaOpponentViewAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.OpponentIndex != 0)
			{
				OpponentIndex = _1.OpponentIndex;
			}
			Characters_.Add(_1.Characters_);
			if (_1.BattlePower != 0)
			{
				BattlePower = _1.BattlePower;
			}
			if (_1.ArenaBattleId != 0)
			{
				ArenaBattleId = _1.ArenaBattleId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				OpponentIndex = _1.ReadInt32();
				break;
			case 26u:
				Characters_.AddEntriesFrom(_1, _repeated_Characters_codec);
				break;
			case 32u:
				BattlePower = _1.ReadInt32();
				break;
			case 40u:
				ArenaBattleId = _1.ReadInt32();
				break;
			}
		}
	}
}
