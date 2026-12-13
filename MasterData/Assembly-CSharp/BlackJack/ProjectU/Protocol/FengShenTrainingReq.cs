using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FengShenTrainingReq : IMessage<FengShenTrainingReq>, IMessage, IEquatable<FengShenTrainingReq>, IDeepCloneable<FengShenTrainingReq>
{
	private static readonly MessageParser<FengShenTrainingReq> _parser = new MessageParser<FengShenTrainingReq>(() => new FengShenTrainingReq());

	private UnknownFieldSet _unknownFields;

	public const int InstructionIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_InstructionIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> InstructionIds_ = new RepeatedField<int>();

	public const int TrainingBufIdFieldNumber = 2;

	private int TrainingBufId_;

	[DebuggerNonUserCode]
	public static MessageParser<FengShenTrainingReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> InstructionIds => InstructionIds_;

	[DebuggerNonUserCode]
	public int TrainingBufId
	{
		get
		{
			return TrainingBufId_;
		}
		set
		{
			TrainingBufId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FengShenTrainingReq()
	{
	}

	[DebuggerNonUserCode]
	public FengShenTrainingReq(FengShenTrainingReq _1)
		: this()
	{
		InstructionIds_ = _1.InstructionIds_.Clone();
		TrainingBufId_ = _1.TrainingBufId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenTrainingReq Clone()
	{
		return new FengShenTrainingReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FengShenTrainingReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenTrainingReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!InstructionIds_.Equals(_1.InstructionIds_))
		{
			return false;
		}
		if (TrainingBufId != _1.TrainingBufId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= InstructionIds_.GetHashCode();
		if (TrainingBufId != 0)
		{
			num ^= TrainingBufId.GetHashCode();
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
		InstructionIds_.WriteTo(_1, _repeated_InstructionIds_codec);
		if (TrainingBufId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TrainingBufId);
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
		num += InstructionIds_.CalculateSize(_repeated_InstructionIds_codec);
		if (TrainingBufId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrainingBufId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FengShenTrainingReq _1)
	{
		if (_1 != null)
		{
			InstructionIds_.Add(_1.InstructionIds_);
			if (_1.TrainingBufId != 0)
			{
				TrainingBufId = _1.TrainingBufId;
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
			case 10u:
				InstructionIds_.AddEntriesFrom(_1, _repeated_InstructionIds_codec);
				break;
			case 16u:
				TrainingBufId = _1.ReadInt32();
				break;
			}
		}
	}
}
