using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FaBaoLinbaoExtractReq : IMessage<FaBaoLinbaoExtractReq>, IMessage, IEquatable<FaBaoLinbaoExtractReq>, IDeepCloneable<FaBaoLinbaoExtractReq>
{
	private static readonly MessageParser<FaBaoLinbaoExtractReq> _parser = new MessageParser<FaBaoLinbaoExtractReq>(() => new FaBaoLinbaoExtractReq());

	private UnknownFieldSet _unknownFields;

	public const int ExtractCountFieldNumber = 1;

	private int ExtractCount_;

	[DebuggerNonUserCode]
	public static MessageParser<FaBaoLinbaoExtractReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ExtractCount
	{
		get
		{
			return ExtractCount_;
		}
		set
		{
			ExtractCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FaBaoLinbaoExtractReq()
	{
	}

	[DebuggerNonUserCode]
	public FaBaoLinbaoExtractReq(FaBaoLinbaoExtractReq p1)
		: this()
	{
		ExtractCount_ = p1.ExtractCount_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FaBaoLinbaoExtractReq Clone()
	{
		return new FaBaoLinbaoExtractReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as FaBaoLinbaoExtractReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(FaBaoLinbaoExtractReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ExtractCount != p1.ExtractCount)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ExtractCount != 0)
		{
			num ^= ExtractCount.GetHashCode();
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
		if (ExtractCount != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ExtractCount);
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
		if (ExtractCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExtractCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FaBaoLinbaoExtractReq p1)
	{
		if (p1 != null)
		{
			if (p1.ExtractCount != 0)
			{
				ExtractCount = p1.ExtractCount;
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
				ExtractCount = p1.ReadInt32();
			}
		}
	}
}
