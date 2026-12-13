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
	public PeakArenaExpressionNtf(PeakArenaExpressionNtf _1)
		: this()
	{
		ExpressionData_ = ((_1.ExpressionData_ != null) ? _1.ExpressionData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaExpressionNtf Clone()
	{
		return new PeakArenaExpressionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PeakArenaExpressionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaExpressionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!object.Equals(ExpressionData, _1.ExpressionData))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ExpressionData_ != null)
		{
			_1.WriteRawTag(10);
			_1.WriteMessage(ExpressionData);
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
	public void MergeFrom(PeakArenaExpressionNtf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ExpressionData_ != null)
		{
			if (ExpressionData_ == null)
			{
				ExpressionData_ = new ProPeakArenaExpression();
			}
			ExpressionData.MergeFrom(_1.ExpressionData);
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
			if (ExpressionData_ == null)
			{
				ExpressionData_ = new ProPeakArenaExpression();
			}
			_1.ReadMessage(ExpressionData_);
		}
	}
}
