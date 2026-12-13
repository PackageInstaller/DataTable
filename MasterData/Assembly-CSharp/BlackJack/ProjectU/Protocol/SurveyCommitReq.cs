using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SurveyCommitReq : IMessage<SurveyCommitReq>, IMessage, IEquatable<SurveyCommitReq>, IDeepCloneable<SurveyCommitReq>
{
	private static readonly MessageParser<SurveyCommitReq> _parser = new MessageParser<SurveyCommitReq>(() => new SurveyCommitReq());

	private UnknownFieldSet _unknownFields;

	public const int surveyIndexFieldNumber = 1;

	private int surveyIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<SurveyCommitReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OperationalActivityReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SurveyCommitReq()
	{
	}

	[DebuggerNonUserCode]
	public SurveyCommitReq(SurveyCommitReq _1)
		: this()
	{
		surveyIndex_ = _1.surveyIndex_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SurveyCommitReq Clone()
	{
		return new SurveyCommitReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SurveyCommitReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SurveyCommitReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (surveyIndex != 0)
		{
			_1.WriteRawTag(8);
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
	public void MergeFrom(SurveyCommitReq _1)
	{
		if (_1 != null)
		{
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				surveyIndex = _1.ReadInt32();
			}
		}
	}
}
