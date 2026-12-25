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
	public FengShenTrainingReq(FengShenTrainingReq p1)
		: this()
	{
		InstructionIds_ = p1.InstructionIds_.Clone();
		TrainingBufId_ = p1.TrainingBufId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenTrainingReq Clone()
	{
		return new FengShenTrainingReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FengShenTrainingReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenTrainingReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!InstructionIds_.Equals(p1.InstructionIds_))
		{
			return false;
		}
		if (TrainingBufId != p1.TrainingBufId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		InstructionIds_.WriteTo(p1, _repeated_InstructionIds_codec);
		if (TrainingBufId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TrainingBufId);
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
	public void MergeFrom(FengShenTrainingReq p1)
	{
		if (p1 != null)
		{
			InstructionIds_.Add(p1.InstructionIds_);
			if (p1.TrainingBufId != 0)
			{
				TrainingBufId = p1.TrainingBufId;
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
			case 10u:
				InstructionIds_.AddEntriesFrom(p1, _repeated_InstructionIds_codec);
				break;
			case 16u:
				TrainingBufId = p1.ReadInt32();
				break;
			}
		}
	}
}
