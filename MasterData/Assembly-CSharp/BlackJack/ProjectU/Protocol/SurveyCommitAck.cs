using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SurveyCommitAck : IMessage<SurveyCommitAck>, IMessage, IEquatable<SurveyCommitAck>, IDeepCloneable<SurveyCommitAck>
{
	private static readonly MessageParser<SurveyCommitAck> _parser = new MessageParser<SurveyCommitAck>(() => new SurveyCommitAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int surveyIndexFieldNumber = 2;

	private int surveyIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<SurveyCommitAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(10);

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
	public int surveyIndex
	{
		get
		{
			return surveyIndex_;
		}
		set
		{
			surveyIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SurveyCommitAck()
	{
	}

	[DebuggerNonUserCode]
	public SurveyCommitAck(SurveyCommitAck _1)
		: this()
	{
		Result_ = _1.Result_;
		surveyIndex_ = _1.surveyIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SurveyCommitAck Clone()
	{
		return new SurveyCommitAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SurveyCommitAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SurveyCommitAck _1)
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
		if (surveyIndex != _1.surveyIndex)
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
		if (surveyIndex != 0)
		{
			num ^= surveyIndex.GetHashCode();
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
		if (surveyIndex != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(surveyIndex);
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
		if (surveyIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(surveyIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SurveyCommitAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.surveyIndex != 0)
			{
				surveyIndex = _1.surveyIndex;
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
				surveyIndex = _1.ReadInt32();
				break;
			}
		}
	}
}
