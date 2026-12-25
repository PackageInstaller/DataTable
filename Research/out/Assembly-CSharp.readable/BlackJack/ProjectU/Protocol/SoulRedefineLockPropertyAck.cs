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
	public SoulRedefineLockPropertyAck(SoulRedefineLockPropertyAck p1)
		: this()
	{
		Result_ = p1.Result_;
		SoulStoneInsId_ = p1.SoulStoneInsId_;
		LockPropertyId_ = p1.LockPropertyId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulRedefineLockPropertyAck Clone()
	{
		return new SoulRedefineLockPropertyAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulRedefineLockPropertyAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulRedefineLockPropertyAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (SoulStoneInsId != p1.SoulStoneInsId)
		{
			return false;
		}
		if (LockPropertyId != p1.LockPropertyId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (SoulStoneInsId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(SoulStoneInsId);
		}
		if (LockPropertyId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LockPropertyId);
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
	public void MergeFrom(SoulRedefineLockPropertyAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.SoulStoneInsId != 0L)
			{
				SoulStoneInsId = p1.SoulStoneInsId;
			}
			if (p1.LockPropertyId != 0)
			{
				LockPropertyId = p1.LockPropertyId;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				SoulStoneInsId = p1.ReadInt64();
				break;
			case 24u:
				LockPropertyId = p1.ReadInt32();
				break;
			}
		}
	}
}
