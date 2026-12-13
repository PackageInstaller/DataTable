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
	public SoulRedefineReq(SoulRedefineReq _1)
		: this()
	{
		SoulStoneInsId_ = _1.SoulStoneInsId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulRedefineReq Clone()
	{
		return new SoulRedefineReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SoulRedefineReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulRedefineReq _1)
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulRedefineReq _1)
	{
		if (_1 != null)
		{
			if (_1.SoulStoneInsId != 0L)
			{
				SoulStoneInsId = _1.SoulStoneInsId;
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
			if (num != 8)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				SoulStoneInsId = _1.ReadInt64();
			}
		}
	}
}
