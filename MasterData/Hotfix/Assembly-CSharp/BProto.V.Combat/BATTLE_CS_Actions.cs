using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BProto.V.Combat;

public sealed class BATTLE_CS_Actions : IMessage<BATTLE_CS_Actions>, IMessage, IEquatable<BATTLE_CS_Actions>, IDeepCloneable<BATTLE_CS_Actions>
{
	private static readonly MessageParser<BATTLE_CS_Actions> _parser = new MessageParser<BATTLE_CS_Actions>(() => new BATTLE_CS_Actions());

	private UnknownFieldSet _unknownFields;

	public const int GameIdFieldNumber = 1;

	private long gameId_;

	public const int StepIdFieldNumber = 2;

	private long stepId_;

	public const int CombatActionsFieldNumber = 3;

	private static readonly FieldCodec<CombatAction> _repeated_combatActions_codec = FieldCodec.ForMessage(26u, CombatAction.Parser);

	private readonly RepeatedField<CombatAction> combatActions_ = new RepeatedField<CombatAction>();

	[DebuggerNonUserCode]
	public static MessageParser<BATTLE_CS_Actions> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CombatReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long GameId
	{
		get
		{
			return gameId_;
		}
		set
		{
			gameId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long StepId
	{
		get
		{
			return stepId_;
		}
		set
		{
			stepId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CombatAction> CombatActions => combatActions_;

	[DebuggerNonUserCode]
	public BATTLE_CS_Actions()
	{
	}

	[DebuggerNonUserCode]
	public BATTLE_CS_Actions(BATTLE_CS_Actions other)
		: this()
	{
		gameId_ = other.gameId_;
		stepId_ = other.stepId_;
		combatActions_ = other.combatActions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public BATTLE_CS_Actions Clone()
	{
		return new BATTLE_CS_Actions(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as BATTLE_CS_Actions);
	}

	[DebuggerNonUserCode]
	public bool Equals(BATTLE_CS_Actions other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GameId != other.GameId)
		{
			return false;
		}
		if (StepId != other.StepId)
		{
			return false;
		}
		if (!combatActions_.Equals(other.combatActions_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GameId != 0L)
		{
			num ^= GameId.GetHashCode();
		}
		if (StepId != 0L)
		{
			num ^= StepId.GetHashCode();
		}
		num ^= combatActions_.GetHashCode();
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
		if (GameId != 0L)
		{
			output.WriteRawTag(8);
			output.WriteInt64(GameId);
		}
		if (StepId != 0L)
		{
			output.WriteRawTag(16);
			output.WriteInt64(StepId);
		}
		combatActions_.WriteTo(output, _repeated_combatActions_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GameId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GameId);
		}
		if (StepId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StepId);
		}
		num += combatActions_.CalculateSize(_repeated_combatActions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BATTLE_CS_Actions other)
	{
		if (other != null)
		{
			if (other.GameId != 0L)
			{
				GameId = other.GameId;
			}
			if (other.StepId != 0L)
			{
				StepId = other.StepId;
			}
			combatActions_.Add(other.combatActions_);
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
				GameId = input.ReadInt64();
				break;
			case 16u:
				StepId = input.ReadInt64();
				break;
			case 26u:
				combatActions_.AddEntriesFrom(input, _repeated_combatActions_codec);
				break;
			}
		}
	}
}
