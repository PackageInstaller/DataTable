using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FengShenTrainingAck : IMessage<FengShenTrainingAck>, IMessage, IEquatable<FengShenTrainingAck>, IDeepCloneable<FengShenTrainingAck>
{
	private static readonly MessageParser<FengShenTrainingAck> _parser = new MessageParser<FengShenTrainingAck>(() => new FengShenTrainingAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TrainingInfoFieldNumber = 2;

	private ProFengShenTrainingInfo TrainingInfo_;

	[DebuggerNonUserCode]
	public static MessageParser<FengShenTrainingAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(34);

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
	public ProFengShenTrainingInfo TrainingInfo
	{
		get
		{
			return TrainingInfo_;
		}
		set
		{
			TrainingInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FengShenTrainingAck()
	{
	}

	[DebuggerNonUserCode]
	public FengShenTrainingAck(FengShenTrainingAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TrainingInfo_ = ((_1.TrainingInfo_ != null) ? _1.TrainingInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenTrainingAck Clone()
	{
		return new FengShenTrainingAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FengShenTrainingAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenTrainingAck _1)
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
		if (!object.Equals(TrainingInfo, _1.TrainingInfo))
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
		if (TrainingInfo_ != null)
		{
			num ^= TrainingInfo.GetHashCode();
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
		if (TrainingInfo_ != null)
		{
			_1.WriteRawTag(18);
			_1.WriteMessage(TrainingInfo);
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
		if (TrainingInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(TrainingInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FengShenTrainingAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.TrainingInfo_ != null)
		{
			if (TrainingInfo_ == null)
			{
				TrainingInfo_ = new ProFengShenTrainingInfo();
			}
			TrainingInfo.MergeFrom(_1.TrainingInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 18u:
				if (TrainingInfo_ == null)
				{
					TrainingInfo_ = new ProFengShenTrainingInfo();
				}
				_1.ReadMessage(TrainingInfo_);
				break;
			}
		}
	}
}
