using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaExpressionNtf : IMessage<PeakArenaExpressionNtf>, IMessage, IEquatable<PeakArenaExpressionNtf>, IDeepCloneable<PeakArenaExpressionNtf>
{
	private static readonly MessageParser<PeakArenaExpressionNtf> _parser = new MessageParser<PeakArenaExpressionNtf>(() => new PeakArenaExpressionNtf());

	private UnknownFieldSet _unknownFields;

	public const int ExpressionDataFieldNumber = 1;

	private ProPeakArenaExpression ExpressionData_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaExpressionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ProPeakArenaExpression ExpressionData
	{
		get
		{
			return ExpressionData_;
		}
		set
		{
			ExpressionData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaExpressionNtf()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaExpressionNtf(PeakArenaExpressionNtf p1)
		: this()
	{
		ExpressionData_ = ((p1.ExpressionData_ != null) ? p1.ExpressionData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaExpressionNtf Clone()
	{
		return new PeakArenaExpressionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaExpressionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaExpressionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!object.Equals(ExpressionData, p1.ExpressionData))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ExpressionData_ != null)
		{
			num ^= ExpressionData.GetHashCode();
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
		if (ExpressionData_ != null)
		{
			p1.WriteRawTag(10);
			p1.WriteMessage(ExpressionData);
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
		if (ExpressionData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ExpressionData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaExpressionNtf p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ExpressionData_ != null)
		{
			if (ExpressionData_ == null)
			{
				ExpressionData_ = new ProPeakArenaExpression();
			}
			ExpressionData.MergeFrom(p1.ExpressionData);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				continue;
			}
			if (ExpressionData_ == null)
			{
				ExpressionData_ = new ProPeakArenaExpression();
			}
			p1.ReadMessage(ExpressionData_);
		}
	}
}
