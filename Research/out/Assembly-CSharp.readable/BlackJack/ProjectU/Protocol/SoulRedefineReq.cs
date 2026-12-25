using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulRedefineReq : IMessage<SoulRedefineReq>, IMessage, IEquatable<SoulRedefineReq>, IDeepCloneable<SoulRedefineReq>
{
	private static readonly MessageParser<SoulRedefineReq> _parser = new MessageParser<SoulRedefineReq>(() => new SoulRedefineReq());

	private UnknownFieldSet _unknownFields;

	public const int SoulStoneInsIdFieldNumber = 1;

	private long SoulStoneInsId_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulRedefineReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(10);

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
	public SoulRedefineReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulRedefineReq(SoulRedefineReq p1)
		: this()
	{
		SoulStoneInsId_ = p1.SoulStoneInsId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulRedefineReq Clone()
	{
		return new SoulRedefineReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulRedefineReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulRedefineReq p1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulRedefineReq p1)
	{
		if (p1 != null)
		{
			if (p1.SoulStoneInsId != 0L)
			{
				SoulStoneInsId = p1.SoulStoneInsId;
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
				SoulStoneInsId = p1.ReadInt64();
			}
		}
	}
}
