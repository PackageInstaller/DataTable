using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ShrineShowChangeReq : IMessage<ShrineShowChangeReq>, IMessage, IEquatable<ShrineShowChangeReq>, IDeepCloneable<ShrineShowChangeReq>
{
	private static readonly MessageParser<ShrineShowChangeReq> _parser = new MessageParser<ShrineShowChangeReq>(() => new ShrineShowChangeReq());

	private UnknownFieldSet _unknownFields;

	public const int ShrineIdFieldNumber = 2;

	private int ShrineId_;

	[DebuggerNonUserCode]
	public static MessageParser<ShrineShowChangeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ShrineReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ShrineId
	{
		get
		{
			return ShrineId_;
		}
		set
		{
			ShrineId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ShrineShowChangeReq()
	{
	}

	[DebuggerNonUserCode]
	public ShrineShowChangeReq(ShrineShowChangeReq _1)
		: this()
	{
		ShrineId_ = _1.ShrineId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ShrineShowChangeReq Clone()
	{
		return new ShrineShowChangeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ShrineShowChangeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ShrineShowChangeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ShrineId != _1.ShrineId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ShrineId != 0)
		{
			num ^= ShrineId.GetHashCode();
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
		if (ShrineId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ShrineId);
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
		if (ShrineId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShrineId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ShrineShowChangeReq _1)
	{
		if (_1 != null)
		{
			if (_1.ShrineId != 0)
			{
				ShrineId = _1.ShrineId;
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
			if (num != 16)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				ShrineId = _1.ReadInt32();
			}
		}
	}
}
