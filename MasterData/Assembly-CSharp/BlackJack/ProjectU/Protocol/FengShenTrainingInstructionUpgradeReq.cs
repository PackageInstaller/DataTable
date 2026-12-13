using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FengShenTrainingInstructionUpgradeReq : IMessage<FengShenTrainingInstructionUpgradeReq>, IMessage, IEquatable<FengShenTrainingInstructionUpgradeReq>, IDeepCloneable<FengShenTrainingInstructionUpgradeReq>
{
	private static readonly MessageParser<FengShenTrainingInstructionUpgradeReq> _parser = new MessageParser<FengShenTrainingInstructionUpgradeReq>(() => new FengShenTrainingInstructionUpgradeReq());

	private UnknownFieldSet _unknownFields;

	public const int InstructionIdFieldNumber = 1;

	private int InstructionId_;

	[DebuggerNonUserCode]
	public static MessageParser<FengShenTrainingInstructionUpgradeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(31);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int InstructionId
	{
		get
		{
			return InstructionId_;
		}
		set
		{
			InstructionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FengShenTrainingInstructionUpgradeReq()
	{
	}

	[DebuggerNonUserCode]
	public FengShenTrainingInstructionUpgradeReq(FengShenTrainingInstructionUpgradeReq _1)
		: this()
	{
		InstructionId_ = _1.InstructionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenTrainingInstructionUpgradeReq Clone()
	{
		return new FengShenTrainingInstructionUpgradeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FengShenTrainingInstructionUpgradeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenTrainingInstructionUpgradeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (InstructionId != _1.InstructionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (InstructionId != 0)
		{
			num ^= InstructionId.GetHashCode();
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
		if (InstructionId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(InstructionId);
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
		if (InstructionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstructionId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FengShenTrainingInstructionUpgradeReq _1)
	{
		if (_1 != null)
		{
			if (_1.InstructionId != 0)
			{
				InstructionId = _1.InstructionId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				InstructionId = _1.ReadInt32();
			}
		}
	}
}
