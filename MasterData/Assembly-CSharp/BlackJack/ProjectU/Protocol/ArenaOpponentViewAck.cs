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
	public ArenaOpponentViewAck(ArenaOpponentViewAck p1)
		: this()
	{
		Result_ = p1.Result_;
		OpponentIndex_ = p1.OpponentIndex_;
		Characters_ = p1.Characters_.Clone();
		BattlePower_ = p1.BattlePower_;
		ArenaBattleId_ = p1.ArenaBattleId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ArenaOpponentViewAck Clone()
	{
		return new ArenaOpponentViewAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ArenaOpponentViewAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(ArenaOpponentViewAck p1)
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
		if (OpponentIndex != p1.OpponentIndex)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (OpponentIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(OpponentIndex);
		}
		Characters_.WriteTo(p1, _repeated_Characters_codec);
		if (BattlePower != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BattlePower);
		}
		if (ArenaBattleId != 0)
		{
			p1.WriteRawTag(40);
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
	public void MergeFrom(ArenaOpponentViewAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.OpponentIndex != 0)
			{
				OpponentIndex = p1.OpponentIndex;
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
				OpponentIndex = p1.ReadInt32();
				break;
			case 26u:
				Characters_.AddEntriesFrom(p1, _repeated_Characters_codec);
				break;
			case 32u:
				BattlePower = p1.ReadInt32();
				break;
			case 40u:
				ArenaBattleId = p1.ReadInt32();
				break;
			}
		}
	}
}
