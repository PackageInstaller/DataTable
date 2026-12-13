using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UpdateSurveyNtf : IMessage<UpdateSurveyNtf>, IMessage, IEquatable<UpdateSurveyNtf>, IDeepCloneable<UpdateSurveyNtf>
{
	private static readonly MessageParser<UpdateSurveyNtf> _parser = new MessageParser<UpdateSurveyNtf>(() => new UpdateSurveyNtf());

	private UnknownFieldSet _unknownFields;

	public const int SurveyFieldNumber = 1;

	private ProSurvey Survey_;

	[DebuggerNonUserCode]
	public static MessageParser<UpdateSurveyNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SurveyReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProSurvey Survey
	{
		get
		{
			return Survey_;
		}
		set
		{
			Survey_ = value;
		}
	}

	[DebuggerNonUserCode]
	public UpdateSurveyNtf()
	{
	}

	[DebuggerNonUserCode]
	public UpdateSurveyNtf(UpdateSurveyNtf _1)
		: this()
	{
		Survey_ = ((_1.Survey_ != null) ? _1.Survey_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UpdateSurveyNtf Clone()
	{
		return new UpdateSurveyNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as UpdateSurveyNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(UpdateSurveyNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(Survey, _1.Survey))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Survey_ != null)
		{
			num ^= Survey.GetHashCode();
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
		if (Survey_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(Survey);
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
		if (Survey_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Survey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UpdateSurveyNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Survey_ != null)
		{
			if (Survey_ == null)
			{
				Survey_ = new ProSurvey();
			}
			Survey.MergeFrom(_1.Survey);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				continue;
			}
			if (Survey_ == null)
			{
				Survey_ = new ProSurvey();
			}
			_1.ReadMessage(Survey_);
		}
	}
}
