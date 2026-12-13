using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SimulationGameGetExpectedIncomeAck : IMessage<SimulationGameGetExpectedIncomeAck>, IMessage, IEquatable<SimulationGameGetExpectedIncomeAck>, IDeepCloneable<SimulationGameGetExpectedIncomeAck>
{
	private static readonly MessageParser<SimulationGameGetExpectedIncomeAck> _parser = new MessageParser<SimulationGameGetExpectedIncomeAck>(() => new SimulationGameGetExpectedIncomeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int ExpectedIncomeFieldNumber = 3;

	private int ExpectedIncome_;

	[DebuggerNonUserCode]
	public static MessageParser<SimulationGameGetExpectedIncomeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SimulationGameReflection.Descriptor.MessageTypes.get_Item(11);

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
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ExpectedIncome
	{
		get
		{
			return ExpectedIncome_;
		}
		set
		{
			ExpectedIncome_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SimulationGameGetExpectedIncomeAck()
	{
	}

	[DebuggerNonUserCode]
	public SimulationGameGetExpectedIncomeAck(SimulationGameGetExpectedIncomeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		EntryId_ = _1.EntryId_;
		ExpectedIncome_ = _1.ExpectedIncome_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SimulationGameGetExpectedIncomeAck Clone()
	{
		return new SimulationGameGetExpectedIncomeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SimulationGameGetExpectedIncomeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SimulationGameGetExpectedIncomeAck _1)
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
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (ExpectedIncome != _1.ExpectedIncome)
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
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (ExpectedIncome != 0)
		{
			num ^= ExpectedIncome.GetHashCode();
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (ExpectedIncome != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ExpectedIncome);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (ExpectedIncome != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExpectedIncome);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SimulationGameGetExpectedIncomeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.ExpectedIncome != 0)
			{
				ExpectedIncome = _1.ExpectedIncome;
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
				EntryId = _1.ReadInt32();
				break;
			case 24u:
				ExpectedIncome = _1.ReadInt32();
				break;
			}
		}
	}
}
