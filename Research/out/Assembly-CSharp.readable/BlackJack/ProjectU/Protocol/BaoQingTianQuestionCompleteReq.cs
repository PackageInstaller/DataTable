using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BaoQingTianQuestionCompleteReq : IMessage<BaoQingTianQuestionCompleteReq>, IMessage, IEquatable<BaoQingTianQuestionCompleteReq>, IDeepCloneable<BaoQingTianQuestionCompleteReq>
{
	private static readonly MessageParser<BaoQingTianQuestionCompleteReq> _parser = new MessageParser<BaoQingTianQuestionCompleteReq>(() => new BaoQingTianQuestionCompleteReq());

	private UnknownFieldSet _unknownFields;

	public const int CaseIdFieldNumber = 1;

	private int CaseId_;

	public const int QuestionIdFieldNumber = 2;

	private int QuestionId_;

	public const int ClueIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ClueIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> ClueIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<BaoQingTianQuestionCompleteReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BaoQingTianReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public BaoQingTianQuestionCompleteReq()
	{
	}

	[DebuggerNonUserCode]
	public BaoQingTianQuestionCompleteReq(BaoQingTianQuestionCompleteReq p1)
		: this()
	{
		CaseId_ = p1.CaseId_;
		QuestionId_ = p1.QuestionId_;
		ClueIds_ = p1.ClueIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BaoQingTianQuestionCompleteReq Clone()
	{
		return new BaoQingTianQuestionCompleteReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BaoQingTianQuestionCompleteReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BaoQingTianQuestionCompleteReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CaseId != p1.CaseId)
		{
			return false;
		}
		if (QuestionId != p1.QuestionId)
		{
			return false;
		}
		if (!ClueIds_.Equals(p1.ClueIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (CaseId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CaseId);
		}
		if (QuestionId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(QuestionId);
		}
		ClueIds_.WriteTo(p1, _repeated_ClueIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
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
	public void MergeFrom(BaoQingTianQuestionCompleteReq p1)
	{
		if (p1 != null)
		{
			if (p1.CaseId != 0)
			{
				CaseId = p1.CaseId;
			}
			if (p1.QuestionId != 0)
			{
				QuestionId = p1.QuestionId;
			}
			ClueIds_.Add(p1.ClueIds_);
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
				CaseId = p1.ReadInt32();
				break;
			case 16u:
				QuestionId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				ClueIds_.AddEntriesFrom(p1, _repeated_ClueIds_codec);
				break;
			}
		}
	}
}
