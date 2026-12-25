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
	public SurveyCommitReq(SurveyCommitReq p1)
		: this()
	{
		surveyIndex_ = p1.surveyIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SurveyCommitReq Clone()
	{
		return new SurveyCommitReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SurveyCommitReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SurveyCommitReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (surveyIndex != p1.surveyIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (surveyIndex != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(surveyIndex);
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
	public void MergeFrom(SurveyCommitReq p1)
	{
		if (p1 != null)
		{
			if (p1.surveyIndex != 0)
			{
				surveyIndex = p1.surveyIndex;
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
				surveyIndex = p1.ReadInt32();
			}
		}
	}
}
