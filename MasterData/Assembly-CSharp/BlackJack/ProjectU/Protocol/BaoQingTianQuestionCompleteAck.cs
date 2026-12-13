using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BaoQingTianQuestionCompleteAck : IMessage<BaoQingTianQuestionCompleteAck>, IMessage, IEquatable<BaoQingTianQuestionCompleteAck>, IDeepCloneable<BaoQingTianQuestionCompleteAck>
{
	private static readonly MessageParser<BaoQingTianQuestionCompleteAck> _parser = new MessageParser<BaoQingTianQuestionCompleteAck>(() => new BaoQingTianQuestionCompleteAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CaseIdFieldNumber = 2;

	private int CaseId_;

	public const int QuestionIdFieldNumber = 3;

	private int QuestionId_;

	public const int ClueIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ClueIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> ClueIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<BaoQingTianQuestionCompleteAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BaoQingTianReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int CaseId
	{
		get
		{
			return CaseId_;
		}
		set
		{
			CaseId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int QuestionId
	{
		get
		{
			return QuestionId_;
		}
		set
		{
			QuestionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ClueIds => ClueIds_;

	[DebuggerNonUserCode]
	public BaoQingTianQuestionCompleteAck()
	{
	}

	[DebuggerNonUserCode]
	public BaoQingTianQuestionCompleteAck(BaoQingTianQuestionCompleteAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CaseId_ = _1.CaseId_;
		QuestionId_ = _1.QuestionId_;
		ClueIds_ = _1.ClueIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BaoQingTianQuestionCompleteAck Clone()
	{
		return new BaoQingTianQuestionCompleteAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BaoQingTianQuestionCompleteAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BaoQingTianQuestionCompleteAck _1)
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
		if (CaseId != _1.CaseId)
		{
			return false;
		}
		if (QuestionId != _1.QuestionId)
		{
			return false;
		}
		if (!ClueIds_.Equals(_1.ClueIds_))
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
		if (CaseId != 0)
		{
			num ^= CaseId.GetHashCode();
		}
		if (QuestionId != 0)
		{
			num ^= QuestionId.GetHashCode();
		}
		num ^= ClueIds_.GetHashCode();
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
		if (CaseId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CaseId);
		}
		if (QuestionId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(QuestionId);
		}
		ClueIds_.WriteTo(_1, _repeated_ClueIds_codec);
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
		if (CaseId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CaseId);
		}
		if (QuestionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuestionId);
		}
		num += ClueIds_.CalculateSize(_repeated_ClueIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BaoQingTianQuestionCompleteAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CaseId != 0)
			{
				CaseId = _1.CaseId;
			}
			if (_1.QuestionId != 0)
			{
				QuestionId = _1.QuestionId;
			}
			ClueIds_.Add(_1.ClueIds_);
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
				CaseId = _1.ReadInt32();
				break;
			case 24u:
				QuestionId = _1.ReadInt32();
				break;
			case 32u:
			case 34u:
				ClueIds_.AddEntriesFrom(_1, _repeated_ClueIds_codec);
				break;
			}
		}
	}
}
