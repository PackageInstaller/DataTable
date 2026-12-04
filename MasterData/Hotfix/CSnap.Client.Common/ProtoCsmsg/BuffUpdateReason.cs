using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace ProtoCsmsg;

public sealed class BuffUpdateReason : IMessage<BuffUpdateReason>, IMessage, IEquatable<BuffUpdateReason>, IDeepCloneable<BuffUpdateReason>
{
	private static readonly MessageParser<BuffUpdateReason> _parser = new MessageParser<BuffUpdateReason>(() => new BuffUpdateReason());

	private UnknownFieldSet _unknownFields;

	public const int UseGoldBoostCardFieldNumber = 1;

	private bool useGoldBoostCard_;

	public const int BattleIdFieldNumber = 2;

	private int battleId_;

	[DebuggerNonUserCode]
	public static MessageParser<BuffUpdateReason> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BuffReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool UseGoldBoostCard
	{
		get
		{
			return useGoldBoostCard_;
		}
		set
		{
			useGoldBoostCard_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleId
	{
		get
		{
			return battleId_;
		}
		set
		{
			battleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BuffUpdateReason()
	{
	}

	[DebuggerNonUserCode]
	public BuffUpdateReason(BuffUpdateReason other)
		: this()
	{
		useGoldBoostCard_ = other.useGoldBoostCard_;
		battleId_ = other.battleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuffUpdateReason Clone()
	{
		return new BuffUpdateReason(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as BuffUpdateReason);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuffUpdateReason other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UseGoldBoostCard != other.UseGoldBoostCard)
		{
			return false;
		}
		if (BattleId != other.BattleId)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (UseGoldBoostCard)
		{
			num ^= UseGoldBoostCard.GetHashCode();
		}
		if (BattleId != 0)
		{
			num ^= BattleId.GetHashCode();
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
		if (UseGoldBoostCard)
		{
			output.WriteRawTag(8);
			output.WriteBool(UseGoldBoostCard);
		}
		if (BattleId != 0)
		{
			output.WriteRawTag(16);
			output.WriteInt32(BattleId);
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
		if (UseGoldBoostCard)
		{
			num += 2;
		}
		if (BattleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BuffUpdateReason other)
	{
		if (other != null)
		{
			if (other.UseGoldBoostCard)
			{
				UseGoldBoostCard = other.UseGoldBoostCard;
			}
			if (other.BattleId != 0)
			{
				BattleId = other.BattleId;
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
			case 8u:
				UseGoldBoostCard = input.ReadBool();
				break;
			case 16u:
				BattleId = input.ReadInt32();
				break;
			}
		}
	}
}
