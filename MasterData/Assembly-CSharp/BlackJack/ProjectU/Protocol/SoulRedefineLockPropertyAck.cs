using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulRedefineLockPropertyAck : IMessage<SoulRedefineLockPropertyAck>, IMessage, IEquatable<SoulRedefineLockPropertyAck>, IDeepCloneable<SoulRedefineLockPropertyAck>
{
	private static readonly MessageParser<SoulRedefineLockPropertyAck> _parser = new MessageParser<SoulRedefineLockPropertyAck>(() => new SoulRedefineLockPropertyAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int SoulStoneInsIdFieldNumber = 2;

	private long SoulStoneInsId_;

	public const int LockPropertyIdFieldNumber = 3;

	private int LockPropertyId_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulRedefineLockPropertyAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(9);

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
	public long SoulStoneInsId
	{
		get
		{
			return SoulStoneInsId_;
		}
		set
		{
			SoulStoneInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LockPropertyId
	{
		get
		{
			return LockPropertyId_;
		}
		set
		{
			LockPropertyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SoulRedefineLockPropertyAck()
	{
	}

	[DebuggerNonUserCode]
	public SoulRedefineLockPropertyAck(SoulRedefineLockPropertyAck _1)
		: this()
	{
		Result_ = _1.Result_;
		SoulStoneInsId_ = _1.SoulStoneInsId_;
		LockPropertyId_ = _1.LockPropertyId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulRedefineLockPropertyAck Clone()
	{
		return new SoulRedefineLockPropertyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulRedefineLockPropertyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulRedefineLockPropertyAck _1)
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
		if (SoulStoneInsId != _1.SoulStoneInsId)
		{
			return false;
		}
		if (LockPropertyId != _1.LockPropertyId)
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
		if (SoulStoneInsId != 0L)
		{
			num ^= SoulStoneInsId.GetHashCode();
		}
		if (LockPropertyId != 0)
		{
			num ^= LockPropertyId.GetHashCode();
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
		if (SoulStoneInsId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(SoulStoneInsId);
		}
		if (LockPropertyId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LockPropertyId);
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
		if (SoulStoneInsId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SoulStoneInsId);
		}
		if (LockPropertyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LockPropertyId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulRedefineLockPropertyAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.SoulStoneInsId != 0L)
			{
				SoulStoneInsId = _1.SoulStoneInsId;
			}
			if (_1.LockPropertyId != 0)
			{
				LockPropertyId = _1.LockPropertyId;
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
				SoulStoneInsId = _1.ReadInt64();
				break;
			case 24u:
				LockPropertyId = _1.ReadInt32();
				break;
			}
		}
	}
}
