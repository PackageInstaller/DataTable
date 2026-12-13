using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PetSetReq : IMessage<PetSetReq>, IMessage, IEquatable<PetSetReq>, IDeepCloneable<PetSetReq>
{
	private static readonly MessageParser<PetSetReq> _parser = new MessageParser<PetSetReq>(() => new PetSetReq());

	private UnknownFieldSet _unknownFields;

	public const int PetIdFieldNumber = 1;

	private int PetId_;

	[DebuggerNonUserCode]
	public static MessageParser<PetSetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PetReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int PetId
	{
		get
		{
			return PetId_;
		}
		set
		{
			PetId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PetSetReq()
	{
	}

	[DebuggerNonUserCode]
	public PetSetReq(PetSetReq _1)
		: this()
	{
		PetId_ = _1.PetId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PetSetReq Clone()
	{
		return new PetSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as PetSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PetSetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (PetId != _1.PetId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PetId != 0)
		{
			num ^= PetId.GetHashCode();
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
		if (PetId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(PetId);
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
		if (PetId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PetId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PetSetReq _1)
	{
		if (_1 != null)
		{
			if (_1.PetId != 0)
			{
				PetId = _1.PetId;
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
				PetId = _1.ReadInt32();
			}
		}
	}
}
