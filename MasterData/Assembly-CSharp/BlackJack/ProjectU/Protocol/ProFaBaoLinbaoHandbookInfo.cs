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
	public ProFaBaoLinbaoHandbookInfo(ProFaBaoLinbaoHandbookInfo _1)
		: this()
	{
		LinbaoHandBookId_ = _1.LinbaoHandBookId_;
		LinbaoId_ = _1.LinbaoId_;
		FaBaoId_ = _1.FaBaoId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFaBaoLinbaoHandbookInfo Clone()
	{
		return new ProFaBaoLinbaoHandbookInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFaBaoLinbaoHandbookInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFaBaoLinbaoHandbookInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (LinbaoHandBookId != _1.LinbaoHandBookId)
		{
			return false;
		}
		if (LinbaoId != _1.LinbaoId)
		{
			return false;
		}
		if (FaBaoId != _1.FaBaoId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (LinbaoHandBookId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(LinbaoHandBookId);
		}
		if (LinbaoId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LinbaoId);
		}
		if (FaBaoId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(FaBaoId);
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
	public void MergeFrom(ProFaBaoLinbaoHandbookInfo _1)
	{
		if (_1 != null)
		{
			if (_1.LinbaoHandBookId != 0)
			{
				LinbaoHandBookId = _1.LinbaoHandBookId;
			}
			if (_1.LinbaoId != 0)
			{
				LinbaoId = _1.LinbaoId;
			}
			if (_1.FaBaoId != 0)
			{
				FaBaoId = _1.FaBaoId;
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
				LinbaoHandBookId = _1.ReadInt32();
				break;
			case 16u:
				LinbaoId = _1.ReadInt32();
				break;
			case 24u:
				FaBaoId = _1.ReadInt32();
				break;
			}
		}
	}
}
