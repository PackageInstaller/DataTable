using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulRedefineLockPropertyReq : IMessage<SoulRedefineLockPropertyReq>, IMessage, IEquatable<SoulRedefineLockPropertyReq>, IDeepCloneable<SoulRedefineLockPropertyReq>
{
	private static readonly MessageParser<SoulRedefineLockPropertyReq> _parser = new MessageParser<SoulRedefineLockPropertyReq>(() => new SoulRedefineLockPropertyReq());

	private UnknownFieldSet _unknownFields;

	public const int SoulStoneInsIdFieldNumber = 1;

	private long SoulStoneInsId_;

	public const int LockPropertyIdFieldNumber = 2;

	private int LockPropertyId_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulRedefineLockPropertyReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public SoulRedefineLockPropertyReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulRedefineLockPropertyReq(SoulRedefineLockPropertyReq _1)
		: this()
	{
		SoulStoneInsId_ = _1.SoulStoneInsId_;
		LockPropertyId_ = _1.LockPropertyId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulRedefineLockPropertyReq Clone()
	{
		return new SoulRedefineLockPropertyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulRedefineLockPropertyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulRedefineLockPropertyReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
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
		if (SoulStoneInsId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(SoulStoneInsId);
		}
		if (LockPropertyId != 0)
		{
			_1.WriteRawTag(16);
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
	public void MergeFrom(SoulRedefineLockPropertyReq _1)
	{
		if (_1 != null)
		{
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
				SoulStoneInsId = _1.ReadInt64();
				break;
			case 16u:
				LockPropertyId = _1.ReadInt32();
				break;
			}
		}
	}
}
