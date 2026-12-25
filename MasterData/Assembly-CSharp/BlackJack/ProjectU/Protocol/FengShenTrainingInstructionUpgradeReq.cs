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
	public FengShenTrainingInstructionUpgradeReq(FengShenTrainingInstructionUpgradeReq p1)
		: this()
	{
		InstructionId_ = p1.InstructionId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenTrainingInstructionUpgradeReq Clone()
	{
		return new FengShenTrainingInstructionUpgradeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FengShenTrainingInstructionUpgradeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenTrainingInstructionUpgradeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (InstructionId != p1.InstructionId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (InstructionId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(InstructionId);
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
	public void MergeFrom(FengShenTrainingInstructionUpgradeReq p1)
	{
		if (p1 != null)
		{
			if (p1.InstructionId != 0)
			{
				InstructionId = p1.InstructionId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				InstructionId = p1.ReadInt32();
			}
		}
	}
}
