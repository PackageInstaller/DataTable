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
	public SoulRedefineLockPropertyReq(SoulRedefineLockPropertyReq p1)
		: this()
	{
		SoulStoneInsId_ = p1.SoulStoneInsId_;
		LockPropertyId_ = p1.LockPropertyId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulRedefineLockPropertyReq Clone()
	{
		return new SoulRedefineLockPropertyReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulRedefineLockPropertyReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulRedefineLockPropertyReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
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
		if (SoulStoneInsId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(SoulStoneInsId);
		}
		if (LockPropertyId != 0)
		{
			p1.WriteRawTag(16);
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
	public void MergeFrom(SoulRedefineLockPropertyReq p1)
	{
		if (p1 != null)
		{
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
				SoulStoneInsId = p1.ReadInt64();
				break;
			case 16u:
				LockPropertyId = p1.ReadInt32();
				break;
			}
		}
	}
}
