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
	public SimulationGameGetExpectedIncomeAck(SimulationGameGetExpectedIncomeAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		ExpectedIncome_ = p1.ExpectedIncome_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SimulationGameGetExpectedIncomeAck Clone()
	{
		return new SimulationGameGetExpectedIncomeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SimulationGameGetExpectedIncomeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SimulationGameGetExpectedIncomeAck p1)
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
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (ExpectedIncome != p1.ExpectedIncome)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (ExpectedIncome != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ExpectedIncome);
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
	public void MergeFrom(SimulationGameGetExpectedIncomeAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.ExpectedIncome != 0)
			{
				ExpectedIncome = p1.ExpectedIncome;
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
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				ExpectedIncome = p1.ReadInt32();
				break;
			}
		}
	}
}
