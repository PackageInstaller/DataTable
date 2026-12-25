using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFaBaoLinbaoHandbookInfo : IMessage<ProFaBaoLinbaoHandbookInfo>, IMessage, IEquatable<ProFaBaoLinbaoHandbookInfo>, IDeepCloneable<ProFaBaoLinbaoHandbookInfo>
{
	private static readonly MessageParser<ProFaBaoLinbaoHandbookInfo> _parser = new MessageParser<ProFaBaoLinbaoHandbookInfo>(() => new ProFaBaoLinbaoHandbookInfo());

	private UnknownFieldSet _unknownFields;

	public const int LinbaoHandBookIdFieldNumber = 1;

	private int LinbaoHandBookId_;

	public const int LinbaoIdFieldNumber = 2;

	private int LinbaoId_;

	public const int FaBaoIdFieldNumber = 3;

	private int FaBaoId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFaBaoLinbaoHandbookInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FaBaoReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LinbaoHandBookId
	{
		get
		{
			return LinbaoHandBookId_;
		}
		set
		{
			LinbaoHandBookId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LinbaoId
	{
		get
		{
			return LinbaoId_;
		}
		set
		{
			LinbaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FaBaoId
	{
		get
		{
			return FaBaoId_;
		}
		set
		{
			FaBaoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFaBaoLinbaoHandbookInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFaBaoLinbaoHandbookInfo(ProFaBaoLinbaoHandbookInfo p1)
		: this()
	{
		LinbaoHandBookId_ = p1.LinbaoHandBookId_;
		LinbaoId_ = p1.LinbaoId_;
		FaBaoId_ = p1.FaBaoId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFaBaoLinbaoHandbookInfo Clone()
	{
		return new ProFaBaoLinbaoHandbookInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFaBaoLinbaoHandbookInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFaBaoLinbaoHandbookInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LinbaoHandBookId != p1.LinbaoHandBookId)
		{
			return false;
		}
		if (LinbaoId != p1.LinbaoId)
		{
			return false;
		}
		if (FaBaoId != p1.FaBaoId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LinbaoHandBookId != 0)
		{
			num ^= LinbaoHandBookId.GetHashCode();
		}
		if (LinbaoId != 0)
		{
			num ^= LinbaoId.GetHashCode();
		}
		if (FaBaoId != 0)
		{
			num ^= FaBaoId.GetHashCode();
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
		if (LinbaoHandBookId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LinbaoHandBookId);
		}
		if (LinbaoId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LinbaoId);
		}
		if (FaBaoId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(FaBaoId);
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
		if (LinbaoHandBookId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LinbaoHandBookId);
		}
		if (LinbaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LinbaoId);
		}
		if (FaBaoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FaBaoId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFaBaoLinbaoHandbookInfo p1)
	{
		if (p1 != null)
		{
			if (p1.LinbaoHandBookId != 0)
			{
				LinbaoHandBookId = p1.LinbaoHandBookId;
			}
			if (p1.LinbaoId != 0)
			{
				LinbaoId = p1.LinbaoId;
			}
			if (p1.FaBaoId != 0)
			{
				FaBaoId = p1.FaBaoId;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				LinbaoHandBookId = p1.ReadInt32();
				break;
			case 16u:
				LinbaoId = p1.ReadInt32();
				break;
			case 24u:
				FaBaoId = p1.ReadInt32();
				break;
			}
		}
	}
}
