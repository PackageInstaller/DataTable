using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FengShenTrainingInstructionUpgradeAck : IMessage<FengShenTrainingInstructionUpgradeAck>, IMessage, IEquatable<FengShenTrainingInstructionUpgradeAck>, IDeepCloneable<FengShenTrainingInstructionUpgradeAck>
{
	private static readonly MessageParser<FengShenTrainingInstructionUpgradeAck> _parser = new MessageParser<FengShenTrainingInstructionUpgradeAck>(() => new FengShenTrainingInstructionUpgradeAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int InstructionIdFieldNumber = 2;

	private int InstructionId_;

	[DebuggerNonUserCode]
	public static MessageParser<FengShenTrainingInstructionUpgradeAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(32);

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
	public FengShenTrainingInstructionUpgradeAck()
	{
	}

	[DebuggerNonUserCode]
	public FengShenTrainingInstructionUpgradeAck(FengShenTrainingInstructionUpgradeAck _1)
		: this()
	{
		Result_ = _1.Result_;
		InstructionId_ = _1.InstructionId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenTrainingInstructionUpgradeAck Clone()
	{
		return new FengShenTrainingInstructionUpgradeAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FengShenTrainingInstructionUpgradeAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenTrainingInstructionUpgradeAck _1)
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
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (InstructionId != 0)
		{
			_1.WriteRawTag(16);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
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
	public void MergeFrom(FengShenTrainingInstructionUpgradeAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				InstructionId = _1.ReadInt32();
				break;
			}
		}
	}
}
